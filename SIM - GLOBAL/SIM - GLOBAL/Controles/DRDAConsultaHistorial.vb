Imports SIM___GLOBAL.Modelo
Imports System.Net
Imports System.Net.Http
Imports System.Text
Imports System.Text.RegularExpressions
Imports Newtonsoft.Json.Linq

Namespace Controles

    ''' <summary>
    ''' Consulta a MinSalud (IHCE) los Resúmenes Digitales de Atención (RDA) que cualquier
    ''' institución haya registrado para un paciente, y arma una vista legible de cada uno.
    '''
    ''' Operaciones oficiales (Manual de operaciones IHCE):
    '''  - POST /Composition/$consultar-rda-paciente: Parameters con identifier (type, value)
    '''    y humanuser (profesional que consulta, obligatorio y auditado por MinSalud).
    '''    Devuelve un Bundle de Composition, paginado con link "next".
    '''  - GET  /siguiente-pagina/{id}: página siguiente (el enlace vence).
    '''  - GET  /Composition/{id}/$document: el RDA completo con sus recursos.
    ''' Solo lectura: no guarda en la base los datos clínicos consultados.
    ''' </summary>
    Public Class DRDAConsultaHistorial

        Private Const TIEMPO_ESPERA_SEGUNDOS As Integer = 60

        ''' <summary>Un RDA de la lista (lo que trae la consulta, antes de abrirlo).</summary>
        Public Class ResumenRda
            Public Property Id As String = ""
            Public Property Fecha As DateTime?
            Public Property Tipo As String = ""
            Public Property Titulo As String = ""
            Public Property Institucion As String = ""
            Public Property Profesional As String = ""
            Public Property Estado As String = ""
        End Class

        Public Class ResultadoConsulta
            Public Property Exitoso As Boolean
            Public Property CodigoHttp As Integer?
            Public Property Mensaje As String = ""
            Public Property Respuesta As String = ""
            Public Property Rdas As New List(Of ResumenRda)()
            Public Property SiguientePagina As String = ""
        End Class

        Public Class ResultadoDocumento
            Public Property Exitoso As Boolean
            Public Property CodigoHttp As Integer?
            Public Property Mensaje As String = ""
            Public Property Respuesta As String = ""
            Public Property Documento As JObject
        End Class

        Public Class Adjunto
            Public Property Titulo As String = ""
            Public Property TipoContenido As String = ""
            Public Property DatosBase64 As String = ""
        End Class

        Public Class VistaRda
            Public Property Html As String = ""
            Public Property Adjuntos As New List(Of Adjunto)()
            Public Property Institucion As String = ""
            Public Property Profesional As String = ""
        End Class

        Private ReadOnly config As ConfigInteropApi
        Private token As String = ""

        Public Sub New(configuracion As ConfigInteropApi)
            config = configuracion
        End Sub

        Public ReadOnly Property Ambiente As String
            Get
                Return If(config Is Nothing, "", DRDA.NormalizarAmbiente(config.Ambiente))
            End Get
        End Property

        Private ReadOnly Property BaseApi As String
            Get
                Return config.UrlBaseApi.TrimEnd("/"c)
            End Get
        End Property

#Region "Consultas HTTP"
        Private Async Function AsegurarToken() As Task(Of String)
            If token <> "" Then Return ""
            Dim servicio As New DRDA()
            token = Await servicio.TraerToken(config.Id)
            If String.IsNullOrWhiteSpace(token) Then
                token = ""
                Return "No fue posible autenticarse con MinSalud. " & servicio.UltimoError
            End If
            Return ""
        End Function

        Private Async Function Enviar(metodo As HttpMethod, url As String, cuerpo As String) As Task(Of (Ok As Boolean, Codigo As Integer?, Texto As String))
            Using client As New HttpClient()
                client.Timeout = TimeSpan.FromSeconds(TIEMPO_ESPERA_SEGUNDOS)
                Dim peticion As New HttpRequestMessage(metodo, url)
                peticion.Headers.Add("Authorization", "Bearer " & token)
                peticion.Headers.Add("Accept", "application/fhir+json")
                If Not String.IsNullOrWhiteSpace(config.SubscriptionKey) Then
                    peticion.Headers.Add("Ocp-Apim-Subscription-Key", config.SubscriptionKey)
                End If
                If cuerpo IsNot Nothing Then peticion.Content = New StringContent(cuerpo, Encoding.UTF8, "application/fhir+json")
                Try
                    Dim respuesta As HttpResponseMessage = Await client.SendAsync(peticion)
                    Dim texto As String = Await respuesta.Content.ReadAsStringAsync()
                    Return (respuesta.IsSuccessStatusCode, CInt(respuesta.StatusCode), texto)
                Catch ex As TaskCanceledException
                    Return (False, Nothing, "MinSalud tardó más de " & TIEMPO_ESPERA_SEGUNDOS & " segundos en responder.")
                Catch ex As Exception
                    Return (False, Nothing, "No fue posible comunicarse con MinSalud: " & ex.Message)
                End Try
            End Using
        End Function

        ''' <summary>Primera página de RDA del paciente.</summary>
        ''' <param name="humanUser">Profesional que consulta, "CC-12345" (MinSalud lo audita).</param>
        Public Async Function ConsultarRdasPacienteAsync(tipoDocumento As String, numeroDocumento As String, humanUser As String) As Task(Of ResultadoConsulta)
            Dim resultado As New ResultadoConsulta()
            Dim errorToken As String = Await AsegurarToken()
            If errorToken <> "" Then
                resultado.Mensaje = errorToken
                Return resultado
            End If
            Dim parametros As New JObject(
                New JProperty("resourceType", "Parameters"),
                New JProperty("parameter", New JArray(
                    New JObject(
                        New JProperty("name", "identifier"),
                        New JProperty("part", New JArray(
                            New JObject(New JProperty("name", "type"), New JProperty("valueString", tipoDocumento)),
                            New JObject(New JProperty("name", "value"), New JProperty("valueString", numeroDocumento))))),
                    New JObject(
                        New JProperty("name", "humanuser"),
                        New JProperty("valueString", humanUser)))))
            Dim r = Await Enviar(HttpMethod.Post, BaseApi & "/Composition/$consultar-rda-paciente", parametros.ToString())
            Return LeerLista(r.Ok, r.Codigo, r.Texto)
        End Function

        ''' <summary>Página siguiente de una consulta (enlace "next" de MinSalud).</summary>
        Public Async Function SiguientePaginaAsync(enlace As String) As Task(Of ResultadoConsulta)
            Dim errorToken As String = Await AsegurarToken()
            If errorToken <> "" Then Return New ResultadoConsulta With {.Mensaje = errorToken}
            Dim r = Await Enviar(HttpMethod.Get, UrlSiguientePagina(enlace), Nothing)
            Dim resultado As ResultadoConsulta = LeerLista(r.Ok, r.Codigo, r.Texto)
            If Not resultado.Exitoso AndAlso r.Codigo.HasValue AndAlso (r.Codigo.Value = 400 OrElse r.Codigo.Value = 404 OrElse r.Codigo.Value = 410) Then
                resultado.Mensaje = "El enlace de la página siguiente venció. Pulse Consultar de nuevo."
            End If
            Return resultado
        End Function

        ''' <summary>El enlace puede venir absoluto (con el host interno de MinSalud) o relativo: se arma sobre la URL base configurada.</summary>
        Public Function UrlSiguientePagina(enlace As String) As String
            Dim m As Match = Regex.Match(enlace, "siguiente-pagina/(?<id>[^/?#]+)", RegexOptions.IgnoreCase)
            If m.Success Then Return BaseApi & "/siguiente-pagina/" & m.Groups("id").Value
            If enlace.StartsWith("http", StringComparison.OrdinalIgnoreCase) Then Return enlace
            Return BaseApi & "/" & enlace.TrimStart("/"c)
        End Function

        ''' <summary>RDA completo ($document).</summary>
        Public Async Function DocumentoAsync(compositionId As String) As Task(Of ResultadoDocumento)
            Dim resultado As New ResultadoDocumento()
            Dim errorToken As String = Await AsegurarToken()
            If errorToken <> "" Then
                resultado.Mensaje = errorToken
                Return resultado
            End If
            Dim r = Await Enviar(HttpMethod.Get, BaseApi & "/Composition/" & Uri.EscapeDataString(compositionId) & "/$document", Nothing)
            resultado.CodigoHttp = r.Codigo
            resultado.Respuesta = r.Texto
            If Not r.Ok Then
                resultado.Mensaje = MensajeError(r.Codigo, r.Texto)
                Return resultado
            End If
            Try
                resultado.Documento = JObject.Parse(r.Texto)
                resultado.Exitoso = True
            Catch
                resultado.Mensaje = "MinSalud devolvió una respuesta que no se pudo leer."
            End Try
            Return resultado
        End Function
#End Region

#Region "Lectura de la lista"
        Public Shared Function LeerLista(ok As Boolean, codigo As Integer?, texto As String) As ResultadoConsulta
            Dim resultado As New ResultadoConsulta With {.CodigoHttp = codigo, .Respuesta = texto}
            If Not ok Then
                ' 404 con "no encontrado" = el paciente no tiene RDA: no es un error.
                If codigo.HasValue AndAlso codigo.Value = 404 AndAlso Not EsErrorDePaciente(texto) Then
                    resultado.Exitoso = True
                    Return resultado
                End If
                resultado.Mensaje = MensajeError(codigo, texto)
                Return resultado
            End If
            Dim raiz As JObject
            Try
                raiz = JObject.Parse(texto)
            Catch
                resultado.Mensaje = "MinSalud devolvió una respuesta que no se pudo leer."
                Return resultado
            End Try
            resultado.Exitoso = True
            If raiz.Value(Of String)("resourceType") = "OperationOutcome" Then
                ' Algunas respuestas 200 traen solo un aviso (p. ej. "sin resultados").
                Dim aviso As String = TextoOperationOutcome(raiz)
                If aviso <> "" AndAlso Not Regex.IsMatch(aviso, "no (se )?encontr|sin resultados|no existen|no hay", RegexOptions.IgnoreCase) Then
                    resultado.Exitoso = False
                    resultado.Mensaje = aviso
                End If
                Return resultado
            End If
            For Each enlace As JToken In If(TryCast(raiz("link"), JArray), New JArray())
                If enlace.Value(Of String)("relation") = "next" Then resultado.SiguientePagina = enlace.Value(Of String)("url")
            Next
            Dim indice As Dictionary(Of String, JObject) = IndiceRecursos(raiz)
            For Each entrada As JToken In If(TryCast(raiz("entry"), JArray), New JArray())
                Dim recurso As JObject = TryCast(entrada("resource"), JObject)
                If recurso Is Nothing Then Continue For
                Select Case recurso.Value(Of String)("resourceType")
                    Case "Composition"
                        resultado.Rdas.Add(LeerComposition(recurso, indice))
                    Case "Bundle"
                        ' Por si la lista trae cada RDA como Bundle documento.
                        Dim interno As Dictionary(Of String, JObject) = IndiceRecursos(recurso)
                        Dim primera As JObject = TryCast(recurso.SelectToken("entry[0].resource"), JObject)
                        If primera IsNot Nothing AndAlso primera.Value(Of String)("resourceType") = "Composition" Then
                            resultado.Rdas.Add(LeerComposition(primera, interno))
                        End If
                End Select
            Next
            resultado.Rdas = resultado.Rdas.OrderByDescending(Function(x) If(x.Fecha, DateTime.MinValue)).ToList()
            Return resultado
        End Function

        Private Shared Function LeerComposition(c As JObject, indice As Dictionary(Of String, JObject)) As ResumenRda
            Dim r As New ResumenRda()
            r.Id = If(c.Value(Of String)("id"), "")
            r.Fecha = Fecha(c.Value(Of String)("date"))
            r.Titulo = If(c.Value(Of String)("title"), "")
            r.Tipo = TipoDocumento(c)
            r.Estado = If(c.Value(Of String)("status"), "")
            r.Institucion = NombreReferencia(c("custodian"), indice)
            If r.Institucion = "" Then r.Institucion = NombreReferencia(c.SelectToken("attester[0].party"), indice)
            r.Profesional = NombreReferencia(c.SelectToken("author[0]"), indice)
            Return r
        End Function

        ''' <summary>Nombre corto del tipo de RDA a partir del perfil o del código LOINC.</summary>
        Public Shared Function TipoDocumento(c As JObject) As String
            Dim perfil As String = If(c.SelectToken("meta.profile[0]")?.ToString(), "")
            Dim codigo As String = If(c.SelectToken("type.coding[0].code")?.ToString(), "")
            If perfil.EndsWith("PatientStatementRDA") OrElse codigo = "102089-0" Then Return "Antecedentes del paciente"
            If perfil.EndsWith("AmbulatoryRDA") OrElse codigo = "51845-6" Then Return "Consulta externa"
            If perfil.Contains("Emergency") OrElse perfil.Contains("Urgenc") Then Return "Urgencias"
            If perfil.Contains("Inpatient") OrElse perfil.Contains("Hospital") Then Return "Hospitalización"
            Dim texto As String = TextoConcepto(c("type"))
            Return If(texto <> "", texto, If(c.Value(Of String)("title"), "RDA"))
        End Function
#End Region

#Region "Vista del RDA"
        ''' <summary>Arma el HTML legible de un RDA ($document) y la lista de PDF adjuntos.</summary>
        Public Shared Function ArmarVista(documento As JObject, ambiente As String) As VistaRda
            Dim vista As New VistaRda()
            Dim indice As Dictionary(Of String, JObject) = IndiceRecursos(documento)
            Dim c As JObject = Nothing
            For Each entrada As JToken In If(TryCast(documento("entry"), JArray), New JArray())
                Dim r As JObject = TryCast(entrada("resource"), JObject)
                If r IsNot Nothing AndAlso r.Value(Of String)("resourceType") = "Composition" Then c = r : Exit For
            Next
            If c Is Nothing AndAlso documento.Value(Of String)("resourceType") = "Composition" Then c = documento
            Dim sb As New StringBuilder()
            sb.Append(EncabezadoHtml())
            If c Is Nothing Then
                sb.Append("<p class='aviso'>El documento no trae la información del RDA.</p></body></html>")
                vista.Html = sb.ToString()
                Return vista
            End If

            vista.Institucion = NombreReferencia(c("custodian"), indice)
            If vista.Institucion = "" Then vista.Institucion = NombreReferencia(c.SelectToken("attester[0].party"), indice)
            vista.Profesional = NombreReferencia(c.SelectToken("author[0]"), indice)

            Dim fechaDoc As DateTime? = Fecha(c.Value(Of String)("date"))
            sb.Append("<div class='cabeza'><div class='tipo'>").Append(H(TipoDocumento(c))).Append("</div>")
            sb.Append("<h1>").Append(H(If(c.Value(Of String)("title"), "Resumen Digital de Atención"))).Append("</h1>")
            If ambiente = DRDA.AMBIENTE_SANDBOX Then sb.Append("<div class='sandbox'>Ambiente de PRUEBAS: datos de ensayo, no son atenciones reales</div>")
            sb.Append("<table class='datos'>")
            Fila(sb, "Fecha del documento", FechaTexto(fechaDoc))
            Fila(sb, "Institución", vista.Institucion)
            Fila(sb, "Profesional", vista.Profesional)
            Dim paciente As JObject = Resolver(c.SelectToken("subject.reference")?.ToString(), indice)
            If paciente IsNot Nothing Then
                Fila(sb, "Paciente", NombrePersona(paciente) & DocumentoPersona(paciente))
                Dim nacimiento As DateTime? = Fecha(paciente.Value(Of String)("birthDate"))
                If nacimiento.HasValue Then Fila(sb, "Nacimiento", nacimiento.Value.ToString("dd/MM/yyyy"))
            End If
            Dim encuentro As JObject = Resolver(c.SelectToken("encounter.reference")?.ToString(), indice)
            If encuentro IsNot Nothing Then
                Dim inicio As DateTime? = Fecha(encuentro.SelectToken("period.start")?.ToString())
                Dim fin As DateTime? = Fecha(encuentro.SelectToken("period.end")?.ToString())
                If inicio.HasValue Then Fila(sb, "Atención", FechaTexto(inicio) & If(fin.HasValue, " a " & FechaTexto(fin), ""))
                Dim servicio As String = TextoConcepto(encuentro.SelectToken("serviceType"))
                If servicio <> "" Then Fila(sb, "Servicio", servicio)
                Dim motivo As String = TextoConcepto(encuentro.SelectToken("reasonCode[0]"))
                If motivo <> "" Then Fila(sb, "Motivo", motivo)
            End If
            sb.Append("</table></div>")

            Dim secciones As JArray = TryCast(c("section"), JArray)
            If secciones Is Nothing OrElse secciones.Count = 0 Then
                sb.Append("<p class='aviso'>El RDA no tiene secciones.</p>")
            Else
                For Each s As JToken In secciones
                    Seccion(sb, TryCast(s, JObject), indice, vista.Adjuntos, 2)
                Next
            End If

            ' Documentos que trae el RDA pero no están en ninguna sección: también se muestran.
            Dim mostrados As New HashSet(Of JObject)(ReferenciasEnSecciones(secciones, indice))
            Dim sueltos As New List(Of JObject)()
            For Each entradaDoc As JToken In If(TryCast(documento("entry"), JArray), New JArray())
                Dim recursoDoc As JObject = TryCast(entradaDoc("resource"), JObject)
                If recursoDoc IsNot Nothing AndAlso recursoDoc.Value(Of String)("resourceType") = "DocumentReference" AndAlso Not mostrados.Contains(recursoDoc) Then sueltos.Add(recursoDoc)
            Next
            If sueltos.Count > 0 Then
                sb.Append("<div class='seccion'><h2>Documentos adjuntos</h2><ul>")
                For Each suelto As JObject In sueltos
                    sb.Append("<li>").Append(ResumenRecurso(suelto, indice, vista.Adjuntos)).Append("</li>")
                Next
                sb.Append("</ul></div>")
            End If
            sb.Append("<p class='pie'>Documento consultado en MinSalud (Interoperabilidad de Historia Clínica). Identificador: ").Append(H(c.Value(Of String)("id"))).Append("</p>")
            sb.Append("</body></html>")
            vista.Html = sb.ToString()
            Return vista
        End Function

        Private Shared Iterator Function ReferenciasEnSecciones(secciones As JArray, indice As Dictionary(Of String, JObject)) As IEnumerable(Of JObject)
            If secciones Is Nothing Then Return
            For Each s As JToken In secciones
                For Each e As JToken In If(TryCast(s("entry"), JArray), New JArray())
                    Dim r As JObject = Resolver(e.Value(Of String)("reference"), indice)
                    If r IsNot Nothing Then Yield r
                Next
                For Each anidado As JObject In ReferenciasEnSecciones(TryCast(s("section"), JArray), indice)
                    Yield anidado
                Next
            Next
        End Function

        Private Shared Sub Seccion(sb As StringBuilder, s As JObject, indice As Dictionary(Of String, JObject), adjuntos As List(Of Adjunto), nivel As Integer)
            If s Is Nothing Then Return
            Dim titulo As String = If(s.Value(Of String)("title"), TextoConcepto(s("code")))
            Dim entradas As JArray = TryCast(s("entry"), JArray)
            Dim subSecciones As JArray = TryCast(s("section"), JArray)
            Dim narrativa As String = If(s.SelectToken("text.div")?.ToString(), "")
            Dim vacia As Boolean = (entradas Is Nothing OrElse entradas.Count = 0) AndAlso (subSecciones Is Nothing OrElse subSecciones.Count = 0)

            sb.Append("<div class='seccion'><h").Append(Math.Min(nivel, 4)).Append(">").Append(H(If(titulo, "Sección"))).Append("</h").Append(Math.Min(nivel, 4)).Append(">")
            If vacia Then
                Dim razon As String = TextoConcepto(s("emptyReason"))
                If narrativa <> "" Then
                    sb.Append("<div class='narrativa'>").Append(LimpiarNarrativa(narrativa)).Append("</div>")
                Else
                    sb.Append("<p class='vacio'>").Append(H(If(razon <> "", "Sin información (" & razon & ")", "Sin información"))).Append("</p>")
                End If
            Else
                If entradas IsNot Nothing AndAlso entradas.Count > 0 Then
                    sb.Append("<ul>")
                    For Each e As JToken In entradas
                        Dim recurso As JObject = Resolver(e.Value(Of String)("reference"), indice)
                        sb.Append("<li>")
                        If recurso Is Nothing Then
                            sb.Append(H(If(e.Value(Of String)("display"), "(registro no incluido en el documento)")))
                        Else
                            sb.Append(ResumenRecurso(recurso, indice, adjuntos))
                        End If
                        sb.Append("</li>")
                    Next
                    sb.Append("</ul>")
                ElseIf narrativa <> "" Then
                    sb.Append("<div class='narrativa'>").Append(LimpiarNarrativa(narrativa)).Append("</div>")
                End If
                If subSecciones IsNot Nothing Then
                    For Each sub1 As JToken In subSecciones
                        Seccion(sb, TryCast(sub1, JObject), indice, adjuntos, nivel + 1)
                    Next
                End If
            End If
            sb.Append("</div>")
        End Sub

        ''' <summary>Una línea legible por recurso clínico.</summary>
        Public Shared Function ResumenRecurso(r As JObject, indice As Dictionary(Of String, JObject), adjuntos As List(Of Adjunto)) As String
            Dim tipo As String = If(r.Value(Of String)("resourceType"), "")
            Dim sb As New StringBuilder()
            Select Case tipo
                Case "Condition"
                    sb.Append("<b>").Append(H(TextoConCodigo(r("code")))).Append("</b>")
                    Detalle(sb, TextoConcepto(r("clinicalStatus")))
                    Detalle(sb, FechaTexto(Fecha(If(r.Value(Of String)("recordedDate"), r.Value(Of String)("onsetDateTime")))))
                Case "Procedure", "ServiceRequest"
                    sb.Append("<b>").Append(H(TextoConCodigo(r("code")))).Append("</b>")
                    Detalle(sb, FechaTexto(Fecha(If(r.Value(Of String)("performedDateTime"), If(r.SelectToken("performedPeriod.start")?.ToString(), r.Value(Of String)("authoredOn"))))))
                Case "MedicationStatement", "MedicationRequest", "MedicationAdministration"
                    Dim med As String = TextoConCodigo(r("medicationCodeableConcept"))
                    If med = "" Then
                        Dim m As JObject = Resolver(r.SelectToken("medicationReference.reference")?.ToString(), indice)
                        med = If(m IsNot Nothing, TextoConCodigo(m("code")), If(r.SelectToken("medicationReference.display")?.ToString(), ""))
                    End If
                    sb.Append("<b>").Append(H(If(med <> "", med, "Medicamento"))).Append("</b>")
                    Detalle(sb, If(r.SelectToken("dosage[0].text")?.ToString(), r.SelectToken("dosageInstruction[0].text")?.ToString()))
                    Detalle(sb, FechaTexto(Fecha(If(r.Value(Of String)("authoredOn"), r.Value(Of String)("dateAsserted")))))
                Case "AllergyIntolerance"
                    sb.Append("<b>").Append(H(TextoConCodigo(r("code")))).Append("</b>")
                    Detalle(sb, TextoConcepto(r.SelectToken("reaction[0].manifestation[0]")))
                    Detalle(sb, TextoConcepto(r("clinicalStatus")))
                Case "Observation"
                    sb.Append("<b>").Append(H(TextoConCodigo(r("code")))).Append("</b>")
                    Dim valor As String = ValorObservacion(r)
                    If valor <> "" Then sb.Append(": ").Append(H(valor))
                    Detalle(sb, FechaTexto(Fecha(If(r.Value(Of String)("effectiveDateTime"), r.Value(Of String)("issued")))))
                    Dim autor As String = NombreReferencia(r.SelectToken("performer[0]"), indice)
                    If autor <> "" Then Detalle(sb, autor)
                Case "FamilyMemberHistory"
                    sb.Append("<b>").Append(H(TextoConcepto(r("relationship")))).Append("</b>")
                    Dim condiciones As New List(Of String)()
                    For Each cond As JToken In If(TryCast(r("condition"), JArray), New JArray())
                        Dim t As String = TextoConCodigo(cond("code"))
                        If t <> "" Then condiciones.Add(t)
                    Next
                    If condiciones.Count > 0 Then sb.Append(": ").Append(H(String.Join("; ", condiciones)))
                Case "Immunization"
                    sb.Append("<b>").Append(H(TextoConCodigo(r("vaccineCode")))).Append("</b>")
                    Detalle(sb, FechaTexto(Fecha(r.Value(Of String)("occurrenceDateTime"))))
                Case "DocumentReference"
                    Dim desc As String = If(r.Value(Of String)("description"), TextoConcepto(r("type")))
                    sb.Append("<b>").Append(H(If(desc <> "", desc, "Documento de soporte"))).Append("</b>")
                    For Each contenido As JToken In If(TryCast(r("content"), JArray), New JArray())
                        Dim adj As JObject = TryCast(contenido("attachment"), JObject)
                        If adj Is Nothing Then Continue For
                        Dim datos As String = If(adj.Value(Of String)("data"), "")
                        Dim tituloAdj As String = If(adj.Value(Of String)("title"), If(desc <> "", desc, "documento"))
                        ' El perfil EPI de MinSalud lleva el tipo en content.format.code, no en contentType.
                        Dim tipoContenido As String = If(adj.Value(Of String)("contentType"), If(contenido.SelectToken("format.code")?.ToString(), ""))
                        If tipoContenido = "" AndAlso datos.StartsWith("JVBER") Then tipoContenido = "application/pdf" ' "%PDF" en base64
                        If datos <> "" Then
                            adjuntos.Add(New Adjunto With {.Titulo = tituloAdj, .TipoContenido = tipoContenido, .DatosBase64 = datos})
                            sb.Append(" &nbsp;<a href='http://sim.local/adjunto/").Append(adjuntos.Count - 1).Append("'>Abrir ").
                               Append(H(If(tipoContenido.ToLowerInvariant().Contains("pdf"), "PDF", "archivo"))).Append("</a>")
                        Else
                            sb.Append(" <span class='det'>(archivo disponible solo en MinSalud)</span>")
                        End If
                    Next
                Case Else
                    Dim texto As String = TextoConCodigo(r("code"))
                    If texto = "" Then texto = NombrePersona(r)
                    sb.Append("<b>").Append(H(If(texto <> "", texto, tipo))).Append("</b>")
            End Select
            For Each nota As JToken In If(TryCast(r("note"), JArray), New JArray())
                Dim t As String = nota.Value(Of String)("text")
                If Not String.IsNullOrWhiteSpace(t) Then sb.Append("<div class='nota'>").Append(H(t)).Append("</div>")
            Next
            Return sb.ToString()
        End Function

        Private Shared Function ValorObservacion(r As JObject) As String
            If r("valueString") IsNot Nothing Then Return r.Value(Of String)("valueString")
            If r("valueQuantity") IsNot Nothing Then Return (r.SelectToken("valueQuantity.value")?.ToString() & " " & If(r.SelectToken("valueQuantity.unit")?.ToString(), "")).Trim()
            If r("valueCodeableConcept") IsNot Nothing Then Return TextoConcepto(r("valueCodeableConcept"))
            If r("valueBoolean") IsNot Nothing Then Return If(r.Value(Of Boolean)("valueBoolean"), "Sí", "No")
            If r("valueInteger") IsNot Nothing Then Return r("valueInteger").ToString()
            If r("valueDateTime") IsNot Nothing Then Return FechaTexto(Fecha(r.Value(Of String)("valueDateTime")))
            Return ""
        End Function

        Private Shared Sub Detalle(sb As StringBuilder, texto As String)
            If Not String.IsNullOrWhiteSpace(texto) Then sb.Append(" <span class='det'>· ").Append(H(texto)).Append("</span>")
        End Sub

        Private Shared Sub Fila(sb As StringBuilder, etiqueta As String, valor As String)
            If String.IsNullOrWhiteSpace(valor) Then Return
            sb.Append("<tr><th>").Append(H(etiqueta)).Append("</th><td>").Append(H(valor)).Append("</td></tr>")
        End Sub

        Public Shared Function EncabezadoHtml() As String
            Return "<!DOCTYPE html><html><head><meta charset='utf-8'><meta http-equiv='X-UA-Compatible' content='IE=edge'>" &
                "<style>" &
                "body{font-family:'Segoe UI',Arial,sans-serif;font-size:13px;color:#212529;margin:0;padding:16px 22px;background:#fff}" &
                ".cabeza{border-bottom:2px solid #005493;padding-bottom:10px;margin-bottom:12px}" &
                ".tipo{color:#005493;font-weight:bold;text-transform:uppercase;font-size:11px;letter-spacing:1px}" &
                "h1{font-size:18px;margin:4px 0 8px 0;color:#1c2b3a}" &
                "h2{font-size:14px;color:#005493;margin:16px 0 6px 0;border-bottom:1px solid #d6e4f5;padding-bottom:3px}" &
                "h3,h4{font-size:13px;color:#33475b;margin:10px 0 4px 0}" &
                "table.datos{border-collapse:collapse}table.datos th{text-align:left;color:#6b7a90;font-weight:normal;padding:2px 14px 2px 0;vertical-align:top;white-space:nowrap}" &
                "table.datos td{padding:2px 0}" &
                "ul{margin:4px 0 4px 18px;padding:0}li{margin:3px 0}" &
                ".det{color:#6b7a90}.vacio{color:#8a96a8;font-style:italic;margin:2px 0}" &
                ".nota{margin:2px 0 0 0;padding:4px 8px;background:#f4f7fb;border-left:3px solid #b8cde6}" &
                ".narrativa{margin:4px 0}.narrativa table{border-collapse:collapse}.narrativa td,.narrativa th{border:1px solid #d0d7e2;padding:2px 6px}" &
                ".sandbox{background:#fff3cd;color:#7a5600;padding:4px 8px;margin:4px 0 8px 0;font-weight:bold}" &
                ".aviso{color:#b4282e}.pie{color:#8a96a8;font-size:11px;margin-top:22px;border-top:1px solid #e3e8ef;padding-top:6px}" &
                "a{color:#005493;font-weight:bold}" &
                "</style></head><body>"
        End Function

        ''' <summary>Página simple con un mensaje (cargando, error, sin selección).</summary>
        Public Shared Function HtmlMensaje(titulo As String, texto As String, Optional esError As Boolean = False) As String
            Return EncabezadoHtml() & "<div style='margin-top:40px;text-align:center'><h1 style='font-size:16px" &
                If(esError, ";color:#b4282e", "") & "'>" & H(titulo) & "</h1><p class='det'>" &
                H(texto).Replace(vbLf, "<br>") & "</p></div></body></html>"
        End Function

        ''' <summary>
        ''' La narrativa XHTML viene de otra institución: se quitan scripts, objetos, estilos
        ''' externos, eventos y enlaces activos antes de mostrarla.
        ''' </summary>
        Public Shared Function LimpiarNarrativa(html As String) As String
            Dim t As String = html
            t = Regex.Replace(t, "<\s*(script|style|iframe|object|embed|form|link|meta|base)[^>]*>.*?<\s*/\s*\1\s*>", "", RegexOptions.IgnoreCase Or RegexOptions.Singleline)
            t = Regex.Replace(t, "<\s*/?\s*(script|style|iframe|object|embed|form|link|meta|base|input|button)[^>]*>", "", RegexOptions.IgnoreCase)
            t = Regex.Replace(t, "\s+on[a-z]+\s*=\s*(""[^""]*""|'[^']*'|[^\s>]+)", "", RegexOptions.IgnoreCase)
            t = Regex.Replace(t, "\s+(href|src|style)\s*=\s*(""[^""]*""|'[^']*'|[^\s>]+)", "", RegexOptions.IgnoreCase)
            Return t
        End Function
#End Region

#Region "Utilidades FHIR"
        ''' <summary>Recursos del Bundle indexados por fullUrl, "Tipo/id" e id.</summary>
        Public Shared Function IndiceRecursos(bundle As JObject) As Dictionary(Of String, JObject)
            Dim indice As New Dictionary(Of String, JObject)(StringComparer.OrdinalIgnoreCase)
            For Each entrada As JToken In If(TryCast(bundle("entry"), JArray), New JArray())
                Dim r As JObject = TryCast(entrada("resource"), JObject)
                If r Is Nothing Then Continue For
                Dim fullUrl As String = If(entrada.Value(Of String)("fullUrl"), "")
                Dim tipo As String = If(r.Value(Of String)("resourceType"), "")
                Dim id As String = If(r.Value(Of String)("id"), "")
                If fullUrl <> "" Then indice(fullUrl) = r
                If tipo <> "" AndAlso id <> "" Then indice(tipo & "/" & id) = r
                If id <> "" AndAlso Not indice.ContainsKey(id) Then indice(id) = r
            Next
            Return indice
        End Function

        Public Shared Function Resolver(referencia As String, indice As Dictionary(Of String, JObject)) As JObject
            If String.IsNullOrWhiteSpace(referencia) Then Return Nothing
            Dim r As JObject = Nothing
            If indice.TryGetValue(referencia, r) Then Return r
            Dim limpia As String = Regex.Replace(referencia, "/_history/.*$", "").TrimStart("#"c)
            Dim partes As String() = limpia.Split("/"c)
            If partes.Length >= 2 AndAlso indice.TryGetValue(partes(partes.Length - 2) & "/" & partes(partes.Length - 1), r) Then Return r
            If indice.TryGetValue(partes(partes.Length - 1), r) Then Return r
            Return Nothing
        End Function

        Private Shared Function NombreReferencia(ref As JToken, indice As Dictionary(Of String, JObject)) As String
            If ref Is Nothing Then Return ""
            Dim recurso As JObject = Resolver(ref.Value(Of String)("reference"), indice)
            If recurso IsNot Nothing Then
                Dim nombre As String = NombrePersona(recurso)
                If nombre <> "" Then Return nombre
            End If
            Return If(ref.Value(Of String)("display"), "")
        End Function

        ''' <summary>Nombre de Patient/Practitioner (HumanName) u Organization/Location (name).</summary>
        Public Shared Function NombrePersona(r As JObject) As String
            Dim nombre As JToken = r("name")
            If nombre Is Nothing Then Return ""
            If nombre.Type = JTokenType.String Then Return nombre.ToString()
            Dim n As JToken = If(TryCast(nombre, JArray)?.FirstOrDefault(), nombre)
            If n Is Nothing Then Return ""
            Dim texto As String = n.Value(Of String)("text")
            If Not String.IsNullOrWhiteSpace(texto) Then Return texto.Trim()
            Dim partes As New List(Of String)()
            For Each g As JToken In If(TryCast(n("given"), JArray), New JArray())
                partes.Add(g.ToString())
            Next
            If n("family") IsNot Nothing Then
                Dim apellido As String = n.Value(Of String)("family")
                If String.IsNullOrWhiteSpace(apellido) Then
                    ' Perfil colombiano: primer y segundo apellido en extensiones de family.
                    For Each ext As JToken In If(TryCast(n.SelectToken("_family.extension"), JArray), New JArray())
                        If ext("valueString") IsNot Nothing Then partes.Add(ext.Value(Of String)("valueString"))
                    Next
                Else
                    partes.Add(apellido)
                End If
            End If
            Return String.Join(" ", partes.Where(Function(p) Not String.IsNullOrWhiteSpace(p))).Trim()
        End Function

        Private Shared Function DocumentoPersona(r As JObject) As String
            Dim id As JToken = TryCast(r("identifier"), JArray)?.FirstOrDefault()
            If id Is Nothing Then Return ""
            Dim tipo As String = If(id.SelectToken("type.coding[0].code")?.ToString(), "")
            Dim valor As String = If(id.Value(Of String)("value"), "")
            Return If(valor <> "", " (" & (tipo & " " & valor).Trim() & ")", "")
        End Function

        Public Shared Function TextoConcepto(cc As JToken) As String
            If cc Is Nothing OrElse cc.Type <> JTokenType.Object Then Return ""
            Dim texto As String = cc.Value(Of String)("text")
            If Not String.IsNullOrWhiteSpace(texto) Then Return texto.Trim()
            Dim primera As JToken = TryCast(cc("coding"), JArray)?.FirstOrDefault()
            If primera Is Nothing Then Return ""
            Return If(primera.Value(Of String)("display"), If(primera.Value(Of String)("code"), "")).Trim()
        End Function

        ''' <summary>"Descripción (código)" de un CodeableConcept.</summary>
        Public Shared Function TextoConCodigo(cc As JToken) As String
            If cc Is Nothing OrElse cc.Type <> JTokenType.Object Then Return ""
            Dim primera As JToken = TryCast(cc("coding"), JArray)?.FirstOrDefault()
            Dim display As String = If(primera?.Value(Of String)("display"), "")
            Dim codigo As String = If(primera?.Value(Of String)("code"), "")
            Dim texto As String = If(cc.Value(Of String)("text"), "")
            Dim principal As String = If(display <> "", display, If(texto <> "", texto, codigo))
            If codigo <> "" AndAlso principal <> codigo Then principal &= " (" & codigo & ")"
            Return principal.Trim()
        End Function

        Public Shared Function Fecha(texto As String) As DateTime?
            If String.IsNullOrWhiteSpace(texto) Then Return Nothing
            Dim d As DateTimeOffset
            If DateTimeOffset.TryParse(texto, Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.AssumeLocal, d) Then
                ' Solo fecha (yyyy-MM-dd): sin conversión de zona horaria.
                If texto.Length <= 10 Then Return d.Date
                Return d.ToLocalTime().DateTime
            End If
            Return Nothing
        End Function

        Public Shared Function FechaTexto(f As DateTime?) As String
            If Not f.HasValue Then Return ""
            Return If(f.Value.TimeOfDay = TimeSpan.Zero, f.Value.ToString("dd/MM/yyyy"), f.Value.ToString("dd/MM/yyyy HH:mm"))
        End Function

        Private Shared Function H(texto As String) As String
            Return WebUtility.HtmlEncode(If(texto, ""))
        End Function

        Private Shared Function TextoOperationOutcome(oo As JObject) As String
            Dim textos As New List(Of String)()
            For Each issue As JToken In If(TryCast(oo("issue"), JArray), New JArray())
                Dim t As String = If(issue.Value(Of String)("diagnostics"), issue.SelectToken("details.text")?.ToString())
                If Not String.IsNullOrWhiteSpace(t) Then textos.Add(t.Trim())
            Next
            Return String.Join(" ", textos)
        End Function

        Private Shared Function EsErrorDePaciente(texto As String) As Boolean
            Return Regex.IsMatch(If(texto, ""), "MPI-\d", RegexOptions.IgnoreCase)
        End Function

        ''' <summary>Mensaje en lenguaje sencillo para una respuesta de error de MinSalud.</summary>
        Public Shared Function MensajeError(codigo As Integer?, texto As String) As String
            Dim detalle As String = ""
            Try
                Dim raiz As JObject = JObject.Parse(texto)
                If raiz.Value(Of String)("resourceType") = "OperationOutcome" Then detalle = TextoOperationOutcome(raiz)
            Catch
                detalle = If(texto, "")
                If detalle.Length > 300 Then detalle = detalle.Substring(0, 300) & "…"
            End Try
            If Not codigo.HasValue Then Return If(detalle <> "", detalle, "No hubo respuesta de MinSalud.")
            Dim c As Integer = codigo.Value
            If c = 401 OrElse c = 403 Then
                Return "MinSalud no autorizó la consulta (HTTP " & c & "). Puede que la institución aún no tenga habilitada la consulta de RDA en este ambiente." &
                       If(detalle <> "", vbLf & "Detalle: " & detalle, "")
            End If
            If c = 404 Then Return If(detalle <> "", detalle, "MinSalud no encontró la información solicitada.")
            If c = 429 Then Return "MinSalud recibió demasiadas consultas seguidas. Espere un minuto y vuelva a intentarlo."
            If c >= 500 Then
                Return "El servicio de MinSalud no está disponible en este momento (HTTP " & c & "). Intente más tarde." &
                       If(detalle <> "", vbLf & "Detalle: " & detalle, "")
            End If
            Return "MinSalud rechazó la consulta (HTTP " & c & ")." & If(detalle <> "", vbLf & detalle, "")
        End Function
#End Region
    End Class
End Namespace
