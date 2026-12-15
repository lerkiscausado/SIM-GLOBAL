Imports SIM___GLOBAL.My.Controles
Imports SIM___GLOBAL.Modelo
Imports System.Data.Odbc
Imports System.Net.Http
Imports System.Text
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq

Namespace Controles

    ''' <summary>
    ''' Envía a MinSalud las notas aclaratorias de una historia ya reportada en el RDA
    ''' (operación IHCE POST /Composition/{id}/$enviar-nota-aclaratoria).
    '''
    ''' Cómo funciona:
    '''  1. Busca el RDA-Consulta Externa ACEPTADO de la orden en el ambiente activo
    '''     (rda_envios.composition_id). Si aún no hay uno aceptado, la nota queda PENDIENTE y
    '''     se envía sola cuando ese RDA se acepte (ver DRDAConsultaExterna) o con Reenviar.
    '''  2. Descarga el documento con GET /Composition/{id}/$document para conocer los ids que
    '''     MinSalud asignó al paciente, al encuentro y al profesional (las referencias de la
    '''     nota deben usar esos ids, como en el ejemplo oficial Bundle-ObservationClarificationNotes).
    '''  3. Envía un Bundle "transaction" con la Observation (perfil ObservationClarificationNoteRDA,
    '''     SNOMED 445664008 "informe enmendado") con request POST, y el Practitioner con request GET.
    '''  4. Registra el intento en rda_envios (tipo RDA-NOTA-ACLARATORIA, id_referencia = id de la
    '''     nota) y actualiza historia_clinica_adendas.rda_estado (ENVIADA / ERROR / PENDIENTE).
    ''' La nota la firma quien firmó la historia, que es el autor del RDA (performer = autor).
    ''' Nunca bloquea el flujo clínico: la nota ya quedó guardada en el SIM antes del envío.
    ''' </summary>
    Public Class DRDANotaAclaratoria

        Public Const TIPO_DOCUMENTO As String = "RDA-NOTA-ACLARATORIA"
        Private Const PERFIL_NOTA As String = "https://fhir.minsalud.gov.co/rda/StructureDefinition/ObservationClarificationNoteRDA"

        ''' <summary>Envía la nota en segundo plano (no bloquea la pantalla).</summary>
        Public Shared Async Sub EnviarEnSegundoPlano(idNota As Integer, Optional onProgreso As Action(Of String) = Nothing)
            Try
                Await EnviarAsync(idNota, onProgreso)
            Catch
                ' El detalle queda en rda_envios.
            End Try
        End Sub

        ''' <summary>Envía las notas PENDIENTES o con ERROR de una orden (p. ej. cuando por fin se acepta su RDA-CE).</summary>
        Public Shared Async Function EnviarPendientesAsync(idOrden As Integer) As Task
            For Each idNota As Integer In DHistoriaClinica.NotasPorEnviar(idOrden)
                Try
                    Await EnviarAsync(idNota, Nothing)
                Catch
                End Try
            Next
        End Function

        ''' <summary>Envía una nota. Devuelve True si MinSalud la aceptó.</summary>
        Public Shared Async Function EnviarAsync(idNota As Integer, Optional onProgreso As Action(Of String) = Nothing) As Task(Of Boolean)
            Dim nota As DataRow = DHistoriaClinica.CargarNota(idNota)
            If nota Is Nothing Then Return False
            Dim idOrden As Integer = Convert.ToInt32(nota("id_orden"))
            Dim texto As String = nota("texto").ToString()
            Dim motivo As String = If(IsDBNull(nota("motivo")), "", nota("motivo").ToString())

            onProgreso?.Invoke("⏳ Preparando la nota aclaratoria…")
            Dim config As ConfigInteropApi = DRDA.Cargar()
            If config Is Nothing Then
                Registrar(idOrden, idNota, False, "Sin configuración de interoperabilidad RDA.", Nothing, Nothing, "ERROR")
                onProgreso?.Invoke("❌ Sin configuración de interoperabilidad")
                Return False
            End If

            ' 1. RDA-Consulta Externa aceptado de esta orden, en el ambiente activo
            Dim compositionId As String = ComposicionAceptada(idOrden)
            If compositionId = "" Then
                Registrar(idOrden, idNota, False,
                          "La nota quedó PENDIENTE: el RDA de esta atención todavía no ha sido aceptado por MinSalud. " &
                          "Se enviará automáticamente cuando se acepte el RDA (o con Reenviar).", Nothing, Nothing, "PENDIENTE")
                onProgreso?.Invoke("⏸ Nota guardada; se enviará cuando MinSalud acepte el RDA de la atención")
                Return False
            End If

            Dim servicio As New DRDA()
            Dim token As String = Await servicio.TraerToken(config.Id)
            If String.IsNullOrWhiteSpace(token) Then
                Registrar(idOrden, idNota, False, "No fue posible obtener un token de MinSalud. " & servicio.UltimoError, Nothing, Nothing, "ERROR")
                onProgreso?.Invoke("❌ No se pudo autenticar con MinSalud")
                Return False
            End If

            Dim baseApi As String = config.UrlBaseApi.TrimEnd("/"c)
            Using client As New HttpClient()
                client.Timeout = TimeSpan.FromSeconds(60)

                ' 2. Documento enviado, para conocer los ids que asignó MinSalud
                onProgreso?.Invoke("⏳ Consultando el RDA enviado…")
                Dim documento As JObject = Nothing
                Dim codigoDoc As Integer
                Try
                    Dim peticion As New HttpRequestMessage(HttpMethod.Get, baseApi & "/Composition/" & compositionId & "/$document")
                    AgregarEncabezados(peticion, token, config)
                    Dim respuesta As HttpResponseMessage = Await client.SendAsync(peticion)
                    codigoDoc = CInt(respuesta.StatusCode)
                    Dim cuerpo As String = Await respuesta.Content.ReadAsStringAsync()
                    If Not respuesta.IsSuccessStatusCode Then
                        Registrar(idOrden, idNota, False, "No se pudo consultar el RDA " & compositionId & " ($document). Respuesta: " & cuerpo, codigoDoc, Nothing, "ERROR")
                        onProgreso?.Invoke($"❌ MinSalud no devolvió el RDA (HTTP {codigoDoc})")
                        Return False
                    End If
                    documento = JObject.Parse(cuerpo)
                Catch ex As Exception
                    Registrar(idOrden, idNota, False, "Error consultando el RDA " & compositionId & " ($document): " & ex.Message, Nothing, Nothing, "ERROR")
                    onProgreso?.Invoke("❌ MinSalud no respondió")
                    Return False
                End Try

                Dim refs As ReferenciasRda = LeerReferencias(documento, compositionId)
                If refs.Paciente = "" OrElse refs.Profesional = "" Then
                    Registrar(idOrden, idNota, False, "El RDA " & compositionId & " no trae las referencias del paciente y del profesional; no se puede armar la nota.", Nothing, Nothing, "ERROR")
                    onProgreso?.Invoke("❌ No se pudo armar la nota")
                    Return False
                End If

                ' 3. Bundle transaction con la nota
                Dim fechaNota As DateTime = If(IsDBNull(nota("fecha_hora")), DateTime.Now, Convert.ToDateTime(nota("fecha_hora")))
                Dim bundle As JObject = ConstruirBundle(refs, compositionId, motivo, texto, fechaNota)
                Dim bundleJson As String = bundle.ToString(Formatting.None)

                onProgreso?.Invoke("⏳ Enviando la nota aclaratoria a MinSalud…")
                Try
                    Dim peticion As New HttpRequestMessage(HttpMethod.Post, baseApi & "/Composition/" & compositionId & "/$enviar-nota-aclaratoria")
                    AgregarEncabezados(peticion, token, config)
                    peticion.Content = New StringContent(bundleJson, Encoding.UTF8, "application/fhir+json")
                    Dim respuesta As HttpResponseMessage = Await client.SendAsync(peticion)
                    Dim cuerpo As String = Await respuesta.Content.ReadAsStringAsync()
                    Dim ok As Boolean = respuesta.IsSuccessStatusCode
                    Registrar(idOrden, idNota, ok, cuerpo, CInt(respuesta.StatusCode), bundleJson, If(ok, "ENVIADA", "ERROR"))
                    onProgreso?.Invoke(If(ok, "✅ MinSalud recibió la nota aclaratoria", $"❌ MinSalud rechazó la nota (HTTP {CInt(respuesta.StatusCode)})"))
                    Return ok
                Catch ex As Exception
                    Registrar(idOrden, idNota, False, "Error enviando la nota aclaratoria: " & ex.Message, Nothing, bundleJson, "ERROR")
                    onProgreso?.Invoke("❌ MinSalud no respondió")
                    Return False
                End Try
            End Using
        End Function

#Region "Armado"
        Private Class ReferenciasRda
            Public Paciente As String = ""
            Public Encuentro As String = ""
            Public Profesional As String = ""
            Public RecursoProfesional As JObject
        End Class

        ''' <summary>"https://.../Patient/abc" o "Patient/abc/_history/1" → "Patient/abc".</summary>
        Private Shared Function Relativa(referencia As String) As String
            If String.IsNullOrWhiteSpace(referencia) Then Return ""
            Dim partes As String() = referencia.Split("/"c)
            Dim i As Integer = Array.IndexOf(partes, "_history")
            If i > 0 Then partes = partes.Take(i).ToArray()
            If partes.Length >= 2 Then Return partes(partes.Length - 2) & "/" & partes(partes.Length - 1)
            Return referencia
        End Function

        Private Shared Function LeerReferencias(documento As JObject, compositionId As String) As ReferenciasRda
            Dim refs As New ReferenciasRda()
            Dim entradas As JArray = TryCast(documento("entry"), JArray)
            If entradas Is Nothing Then Return refs
            Dim composicion As JObject = Nothing
            For Each e As JToken In entradas
                Dim r As JObject = TryCast(e("resource"), JObject)
                If r IsNot Nothing AndAlso r.Value(Of String)("resourceType") = "Composition" Then
                    composicion = r
                    If r.Value(Of String)("id") = compositionId Then Exit For
                End If
            Next
            If composicion Is Nothing Then Return refs
            refs.Paciente = Relativa(composicion.SelectToken("subject.reference")?.ToString())
            refs.Encuentro = Relativa(composicion.SelectToken("encounter.reference")?.ToString())
            For Each autor As JToken In If(TryCast(composicion("author"), JArray), New JArray())
                Dim ref As String = Relativa(autor.Value(Of String)("reference"))
                If ref.StartsWith("Practitioner/") Then
                    refs.Profesional = ref
                    Exit For
                End If
            Next
            ' Recurso Practitioner del documento (va en el Bundle con request GET)
            If refs.Profesional <> "" Then
                Dim idProf As String = refs.Profesional.Substring("Practitioner/".Length)
                For Each e As JToken In entradas
                    Dim r As JObject = TryCast(e("resource"), JObject)
                    If r IsNot Nothing AndAlso r.Value(Of String)("resourceType") = "Practitioner" AndAlso r.Value(Of String)("id") = idProf Then
                        refs.RecursoProfesional = r
                        Exit For
                    End If
                Next
            End If
            Return refs
        End Function

        Private Shared Function ConstruirBundle(refs As ReferenciasRda, compositionId As String, motivo As String, texto As String, fecha As DateTime) As JObject
            Dim valor As String = If(motivo <> "", "Motivo: " & motivo.Trim() & ". ", "") & texto.Trim()
            Dim observacion As New JObject(
                New JProperty("resourceType", "Observation"),
                New JProperty("meta", New JObject(New JProperty("profile", New JArray(PERFIL_NOTA)))),
                New JProperty("status", "final"),
                New JProperty("code", New JObject(
                    New JProperty("coding", New JArray(New JObject(
                        New JProperty("system", "http://snomed.info/sct"),
                        New JProperty("code", "445664008"),
                        New JProperty("display", "informe enmendado")))),
                    New JProperty("text", "Nota aclaratoria"))),
                New JProperty("subject", New JObject(New JProperty("reference", refs.Paciente))),
                New JProperty("focus", New JArray(New JObject(New JProperty("reference", "Composition/" & compositionId)))),
                New JProperty("effectiveDateTime", New DateTimeOffset(fecha).ToString("yyyy-MM-ddTHH:mm:sszzz")),
                New JProperty("performer", New JArray(New JObject(New JProperty("reference", refs.Profesional)))),
                New JProperty("valueString", valor))
            If refs.Encuentro <> "" Then
                observacion.Property("focus").AddAfterSelf(New JProperty("encounter", New JObject(New JProperty("reference", refs.Encuentro))))
            End If

            Dim entradas As New JArray(
                New JObject(
                    New JProperty("fullUrl", "urn:uuid:" & Guid.NewGuid().ToString()),
                    New JProperty("resource", observacion),
                    New JProperty("request", New JObject(New JProperty("method", "POST"), New JProperty("url", "Observation")))))
            Dim profesional As New JObject(
                New JProperty("request", New JObject(New JProperty("method", "GET"), New JProperty("url", refs.Profesional))))
            If refs.RecursoProfesional IsNot Nothing Then profesional.AddFirst(New JProperty("resource", refs.RecursoProfesional))
            entradas.Add(profesional)

            Return New JObject(
                New JProperty("resourceType", "Bundle"),
                New JProperty("type", "transaction"),
                New JProperty("entry", entradas))
        End Function

        Private Shared Sub AgregarEncabezados(peticion As HttpRequestMessage, token As String, config As ConfigInteropApi)
            peticion.Headers.Add("Authorization", "Bearer " & token)
            If Not String.IsNullOrWhiteSpace(config.SubscriptionKey) Then
                peticion.Headers.Add("Ocp-Apim-Subscription-Key", config.SubscriptionKey)
            End If
        End Sub
#End Region

#Region "Datos"
        ''' <summary>Id de la nota que originó un registro de rda_envios (columna id_referencia); 0 si no se conoce.</summary>
        Public Shared Function NotaDeEnvio(idEnvio As Integer) As Integer
            Try
                Using conn As OdbcConnection = ConexionODBC.Open()
                    Using cmd As New OdbcCommand("SELECT id_referencia FROM rda_envios WHERE id = ?", conn)
                        cmd.Parameters.AddWithValue("?", idEnvio)
                        Dim v As Object = cmd.ExecuteScalar()
                        Return If(v Is Nothing OrElse IsDBNull(v), 0, Convert.ToInt32(v))
                    End Using
                End Using
            Catch
                Return 0
            End Try
        End Function

        ''' <summary>composition_id del último RDA-Consulta Externa aceptado de la orden en el ambiente activo; "" si no hay.</summary>
        Public Shared Function ComposicionAceptada(idOrden As Integer) As String
            For Each sql As String In {
                "SELECT composition_id FROM rda_envios WHERE id_orden = ? AND tipo_documento = 'RDA-CONSULTA-EXTERNA' AND exitoso = 1 " &
                "AND composition_id IS NOT NULL AND composition_id <> '' " &
                "AND IFNULL(ambiente, 'SANDBOX') = (SELECT c.ambiente FROM config_interop_api c ORDER BY c.estado DESC, c.fecha_actualizacion DESC, c.id DESC LIMIT 1) " &
                "ORDER BY id DESC LIMIT 1",
                "SELECT composition_id FROM rda_envios WHERE id_orden = ? AND tipo_documento = 'RDA-CONSULTA-EXTERNA' AND exitoso = 1 " &
                "AND composition_id IS NOT NULL AND composition_id <> '' ORDER BY id DESC LIMIT 1"}
                Try
                    Using conn As OdbcConnection = ConexionODBC.Open()
                        Using cmd As New OdbcCommand(sql, conn)
                            cmd.Parameters.AddWithValue("?", idOrden)
                            Dim v As Object = cmd.ExecuteScalar()
                            Return If(v Is Nothing OrElse IsDBNull(v), "", v.ToString())
                        End Using
                    End Using
                Catch
                    ' Sin la columna ambiente: consulta sin ese filtro.
                End Try
            Next
            Return ""
        End Function

        ''' <summary>Registra el intento en rda_envios (con el id de la nota) y actualiza el estado de la nota.</summary>
        Private Shared Sub Registrar(idOrden As Integer, idNota As Integer, exitoso As Boolean, detalle As String,
                                     codigoHttp As Integer?, bundleJson As String, estadoNota As String)
            If estadoNota = "PENDIENTE" Then
                ' Aún no hay RDA aceptado al cual asociarla: no es un rechazo de MinSalud, así que
                ' no se registra en el historial de envíos; solo queda marcada en la nota.
                DHistoriaClinica.ActualizarEstadoNota(idNota, estadoNota)
                Return
            End If
            DRDAPaciente.RegistrarIntento(idOrden, exitoso, detalle, codigoHttp, TIPO_DOCUMENTO, bundleJson)
            Try
                Using conn As OdbcConnection = ConexionODBC.Open()
                    Using cmd As New OdbcCommand("UPDATE rda_envios SET id_referencia = ? WHERE id = (SELECT x.id FROM (SELECT MAX(id) AS id FROM rda_envios WHERE id_orden = ? AND tipo_documento = ?) x)", conn)
                        cmd.Parameters.AddWithValue("?", idNota)
                        cmd.Parameters.AddWithValue("?", idOrden)
                        cmd.Parameters.AddWithValue("?", TIPO_DOCUMENTO)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using
            Catch
                ' Sin la columna id_referencia (falta Sql/rda_notas_aclaratorias.sql).
            End Try
            DHistoriaClinica.ActualizarEstadoNota(idNota, estadoNota)
        End Sub
#End Region
    End Class
End Namespace
