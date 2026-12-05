﻿Imports SIM___GLOBAL.My.Controles
Imports System.Data.Common
Imports System.Data.Odbc
Imports SIM___GLOBAL.Modelo
Imports System.Net.Http
Namespace Controles
    ''' <summary>
    ''' Configuración de interoperabilidad RDA (tabla config_interop_api) y token de MinSalud.
    '''
    ''' Puede haber una fila por ambiente (SANDBOX y PRODUCCION). Solo UNA está activa
    ''' (estado = 1): es la que usan todos los envíos. Se cambia con ActivarAmbiente desde la
    ''' pantalla Interoperabilidad (frmRDA).
    '''
    ''' IMPORTANTE: los envíos RDA-Paciente y RDA-Consulta Externa corren en paralelo en
    ''' segundo plano, por eso aquí NO se usan variables compartidas (Shared) para la conexión
    ''' ni el DataSet: antes una lectura le dañaba la otra y el envío quedaba como
    ''' "Sin configuración de interoperabilidad RDA".
    ''' </summary>
    Public Class DRDA
        Public Const AMBIENTE_SANDBOX As String = "SANDBOX"
        Public Const AMBIENTE_PRODUCCION As String = "PRODUCCION"

        ''' <summary>Scope del sandbox (valor histórico). Se usa solo si la fila no tiene scope configurado.</summary>
        Public Const SCOPE_POR_DEFECTO As String = "api://ca9a5155-3135-4e44-a644-b92175eb4d21/.default"

        ''' <summary>Margen para renovar el token antes de que expire (evita que expire a mitad de un envío).</summary>
        Private Const MARGEN_TOKEN_SEGUNDOS As Integer = 300

        ''' <summary>Motivo del último fallo de TraerToken en ESTA instancia (para dejarlo en rda_envios).</summary>
        Public Property UltimoError As String = ""

        ''' <summary>
        ''' Configuración ACTIVA (estado = 1). Si por alguna razón no hay ninguna marcada como
        ''' activa, toma la primera fila (comportamiento anterior). Reintenta hasta 3 veces ante
        ''' errores pasajeros de conexión. Devuelve Nothing si no hay configuración.
        ''' </summary>
        Public Shared Function Cargar() As ConfigInteropApi
            Return CargarConFiltro("ORDER BY estado DESC, fecha_actualizacion DESC, id DESC LIMIT 1", Nothing)
        End Function

        ''' <summary>Configuración guardada para un ambiente (SANDBOX / PRODUCCION), activa o no. Nothing si no existe.</summary>
        Public Shared Function CargarPorAmbiente(ambiente As String) As ConfigInteropApi
            Return CargarConFiltro("WHERE ambiente = ? ORDER BY estado DESC, id DESC LIMIT 1", ambiente)
        End Function

        ''' <summary>Ambiente que usan hoy los envíos ("SANDBOX", "PRODUCCION") o "" si no hay configuración.</summary>
        Public Shared Function AmbienteActivo() As String
            Dim config As ConfigInteropApi = Cargar()
            If config Is Nothing OrElse Not config.Estado Then Return ""
            Return NormalizarAmbiente(config.Ambiente)
        End Function

        Public Shared Function NormalizarAmbiente(ambiente As String) As String
            If String.IsNullOrWhiteSpace(ambiente) Then Return AMBIENTE_SANDBOX
            Dim a As String = ambiente.Trim().ToUpperInvariant()
            Return If(a.StartsWith("PROD"), AMBIENTE_PRODUCCION, AMBIENTE_SANDBOX)
        End Function

        Private Shared Function CargarConFiltro(condicion As String, parametro As String) As ConfigInteropApi
            For intento As Integer = 1 To 3
                Try
                    Dim tabla As New DataTable()
                    Using conn As OdbcConnection = ConexionODBC.Open()
                        Using comando As New OdbcCommand("SELECT * FROM config_interop_api " & condicion, conn)
                            If parametro IsNot Nothing Then comando.Parameters.AddWithValue("?", parametro)
                            Using adaptador As New OdbcDataAdapter(comando)
                                adaptador.Fill(tabla)
                            End Using
                        End Using
                    End Using
                    If tabla.Rows.Count = 0 Then Return Nothing
                    Return DesdeFila(tabla, tabla.Rows(0))
                Catch
                    ' Error pasajero (conexión ocupada, red): se espera un momento y se reintenta.
                    If intento < 3 Then System.Threading.Thread.Sleep(400 * intento)
                End Try
            Next
            Return Nothing
        End Function

        ''' <summary>Lee la fila por NOMBRE de columna (no por posición), tolerando columnas que aún no existan.</summary>
        Private Shared Function DesdeFila(tabla As DataTable, fila As DataRow) As ConfigInteropApi
            Dim texto = Function(columna As String) As String
                            If Not tabla.Columns.Contains(columna) OrElse IsDBNull(fila(columna)) Then Return ""
                            Return fila(columna).ToString()
                        End Function
            Dim config As New ConfigInteropApi With {
                .Id = If(texto("id") = "", 0, CInt(texto("id"))),
                .Ambiente = NormalizarAmbiente(texto("ambiente")),
                .TenantId = texto("tenant_id"),
                .ClientId = texto("client_id"),
                .ClientSecret = texto("client_secret"),
                .SubscriptionKey = texto("subscription_key"),
                .UrlAuthServer = texto("url_auth_server"),
                .UrlBaseApi = texto("url_base_api"),
                .CodigoPrestadorReps = texto("codigo_prestador_reps"),
                .NitPrestador = texto("nit_prestador"),
                .Scope = texto("scope"),
                .Estado = (texto("estado") = "1" OrElse texto("estado").ToLowerInvariant() = "true")
            }
            Return config
        End Function

        ''' <summary>
        ''' Nombre del prestador para Organization.name / Location.name del RDA, leído de la
        ''' tabla 'empresa' (antes estaba fijo como "Gastrocaribe" en el código). Si no se
        ''' puede leer, devuelve "IPS" para no bloquear el envío.
        ''' </summary>
        Public Shared Function NombrePrestador() As String
            Try
                Using conn As OdbcConnection = ConexionODBC.Open()
                    Using comando As New OdbcCommand("SELECT nombre FROM empresa ORDER BY id LIMIT 1", conn)
                        Dim valor As Object = comando.ExecuteScalar()
                        If valor IsNot Nothing AndAlso Not IsDBNull(valor) AndAlso Not String.IsNullOrWhiteSpace(valor.ToString()) Then
                            Return valor.ToString().Trim()
                        End If
                    End Using
                End Using
            Catch
                ' Se usa el valor por defecto.
            End Try
            Return "IPS"
        End Function

        ''' <summary>
        ''' Inserta la configuración de un ambiente. Queda ACTIVA solo si no hay otra activa;
        ''' para cambiar de ambiente se usa ActivarAmbiente. Devuelve el id insertado.
        ''' </summary>
        Public Function Guardar(ByVal _ConfigInteropApi As ConfigInteropApi) As Boolean
            Try
                Using conn As OdbcConnection = ConexionODBC.Open()
                    Dim hayActiva As Boolean
                    Using comandoActiva As New OdbcCommand("SELECT COUNT(*) FROM config_interop_api WHERE estado = 1", conn)
                        hayActiva = Convert.ToInt32(comandoActiva.ExecuteScalar()) > 0
                    End Using

                    Dim query As String = "INSERT INTO config_interop_api " &
                        "(ambiente, tenant_id, client_id, client_secret, subscription_key, url_auth_server, url_base_api, " &
                        "codigo_prestador_reps, nit_prestador, scope, estado, fecha_registro, fecha_actualizacion) " &
                        "VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, NOW(), NOW())"
                    Using comando As New OdbcCommand(query, conn)
                        comando.Parameters.AddWithValue("?", NormalizarAmbiente(_ConfigInteropApi.Ambiente))
                        comando.Parameters.AddWithValue("?", _ConfigInteropApi.TenantId)
                        comando.Parameters.AddWithValue("?", _ConfigInteropApi.ClientId)
                        comando.Parameters.AddWithValue("?", _ConfigInteropApi.ClientSecret)
                        comando.Parameters.AddWithValue("?", _ConfigInteropApi.SubscriptionKey)
                        comando.Parameters.AddWithValue("?", _ConfigInteropApi.UrlAuthServer)
                        comando.Parameters.AddWithValue("?", _ConfigInteropApi.UrlBaseApi)
                        comando.Parameters.AddWithValue("?", _ConfigInteropApi.CodigoPrestadorReps)
                        comando.Parameters.AddWithValue("?", _ConfigInteropApi.NitPrestador)
                        comando.Parameters.AddWithValue("?", If(_ConfigInteropApi.Scope, ""))
                        comando.Parameters.AddWithValue("?", If(hayActiva, 0, 1))
                        comando.ExecuteNonQuery()
                    End Using
                End Using
                Return True
            Catch ex As Exception
                Throw New Exception("Error al guardar la configuración de interoperabilidad: " & ex.Message, ex)
            End Try
        End Function

        Public Sub GuardarTokenCache(configId As Integer,
                               accessToken As String,
                               tokenType As String,
                               expiresIn As Integer)
            Try
                Dim sql As String = "UPDATE interop_token_cache SET " &
                            "access_token = ?, " &
                            "token_type = ?, " &
                            "expires_in = ?, " &
                            "fecha_expiracion = DATE_ADD(NOW(), INTERVAL ? SECOND), " &
                            "fecha_captura = NOW() " &
                            "WHERE config_id = ?"

                Using conn As OdbcConnection = ConexionODBC.Open()
                    Dim filasAfectadas As Integer
                    Using comando As New OdbcCommand(sql, conn)
                        comando.Parameters.AddWithValue("?", accessToken)
                        comando.Parameters.AddWithValue("?", "Bearer")
                        comando.Parameters.AddWithValue("?", expiresIn)
                        comando.Parameters.AddWithValue("?", expiresIn)  ' para el DATE_ADD
                        comando.Parameters.AddWithValue("?", configId)   ' token de ESTA configuración (antes fijo en 1)
                        filasAfectadas = comando.ExecuteNonQuery()
                    End Using

                    ' ── Si no existe el registro, lo insertamos ───────────────
                    If filasAfectadas = 0 Then
                        Dim sqlInsert As String = "INSERT INTO interop_token_cache " &
                                         "(config_id, access_token, token_type, expires_in, fecha_expiracion, fecha_captura) " &
                                         "VALUES (?, ?, ?, ?, DATE_ADD(NOW(), INTERVAL ? SECOND), NOW())"
                        Using comandoInsert As New OdbcCommand(sqlInsert, conn)
                            comandoInsert.Parameters.AddWithValue("?", configId)
                            comandoInsert.Parameters.AddWithValue("?", accessToken)
                            comandoInsert.Parameters.AddWithValue("?", If(String.IsNullOrWhiteSpace(tokenType), "Bearer", tokenType))
                            comandoInsert.Parameters.AddWithValue("?", expiresIn)
                            comandoInsert.Parameters.AddWithValue("?", expiresIn)
                            comandoInsert.ExecuteNonQuery()
                        End Using
                    End If
                End Using
            Catch
                ' El token en caché es una optimización: si no se puede guardar, el siguiente
                ' envío simplemente pide uno nuevo. No se muestra mensaje (corre en segundo plano).
            End Try
        End Sub

        ''' <summary>Actualiza la fila de configuración indicada en config.Id (antes siempre la fila 1).</summary>
        Public Shared Function Actualizar(config As ConfigInteropApi) As Boolean
            Try
                Dim query As String =
                    "UPDATE config_interop_api SET " &
                    "ambiente = ?, tenant_id = ?, client_id = ?, client_secret = ?, subscription_key = ?, " &
                    "url_auth_server = ?, url_base_api = ?, codigo_prestador_reps = ?, nit_prestador = ?, " &
                    "scope = ?, fecha_actualizacion = NOW() " &
                    "WHERE id = ?"
                Dim filasAfectadas As Integer
                Using conn As OdbcConnection = ConexionODBC.Open()
                    Using comando As New OdbcCommand(query, conn)
                        comando.Parameters.AddWithValue("?", NormalizarAmbiente(config.Ambiente))
                        comando.Parameters.AddWithValue("?", config.TenantId)
                        comando.Parameters.AddWithValue("?", config.ClientId)
                        comando.Parameters.AddWithValue("?", config.ClientSecret)
                        comando.Parameters.AddWithValue("?", config.SubscriptionKey)
                        comando.Parameters.AddWithValue("?", config.UrlAuthServer)
                        comando.Parameters.AddWithValue("?", config.UrlBaseApi)
                        comando.Parameters.AddWithValue("?", config.CodigoPrestadorReps)
                        comando.Parameters.AddWithValue("?", config.NitPrestador)
                        comando.Parameters.AddWithValue("?", If(config.Scope, ""))
                        comando.Parameters.AddWithValue("?", config.Id)
                        filasAfectadas = comando.ExecuteNonQuery()
                    End Using
                    ' Las credenciales pudieron cambiar: el token guardado de esta configuración ya no sirve.
                    Using comandoToken As New OdbcCommand("DELETE FROM interop_token_cache WHERE config_id = ?", conn)
                        comandoToken.Parameters.AddWithValue("?", config.Id)
                        comandoToken.ExecuteNonQuery()
                    End Using
                End Using

                If filasAfectadas > 0 Then Return True
                MessageBox.Show("⚠️ No se encontró el registro de configuración para actualizar.")
                Return False
            Catch ex As Exception
                MessageBox.Show("Error al actualizar: " & ex.Message)
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Deja ACTIVA la configuración indicada (y desactiva las demás): desde ese momento todos
        ''' los envíos RDA usan ese ambiente. Borra los tokens guardados para que se pida uno
        ''' nuevo con las credenciales del ambiente activo.
        ''' </summary>
        Public Shared Function ActivarAmbiente(configId As Integer) As Boolean
            Using conn As OdbcConnection = ConexionODBC.Open()
                Using comando As New OdbcCommand("UPDATE config_interop_api SET estado = CASE WHEN id = ? THEN 1 ELSE 0 END, fecha_actualizacion = NOW()", conn)
                    comando.Parameters.AddWithValue("?", configId)
                    comando.ExecuteNonQuery()
                End Using
                Using comandoToken As New OdbcCommand("DELETE FROM interop_token_cache", conn)
                    comandoToken.ExecuteNonQuery()
                End Using
            End Using
            Return True
        End Function

        '------------------------------------------------------------------------------------
        ''' <summary>
        ''' Token vigente de la configuración indicada: el guardado si le quedan más de 5 minutos,
        ''' si no, uno nuevo pedido a MinSalud con las credenciales de esa configuración.
        ''' Devuelve "" si no se pudo obtener (el motivo queda en rda_envios por quien llama).
        ''' </summary>
        Public Async Function TraerToken(ByVal configId As Integer) As Task(Of String)
            Try
                ' ── 1. Verificar si hay token vigente (con margen) ───────
                Dim sql As String = "SELECT access_token FROM interop_token_cache " &
                                    "WHERE config_id = ? " &
                                    "AND fecha_expiracion > DATE_ADD(NOW(), INTERVAL " & MARGEN_TOKEN_SEGUNDOS & " SECOND) " &
                                    "ORDER BY fecha_captura DESC LIMIT 1"
                Using conn As OdbcConnection = ConexionODBC.Open()
                    Using comando As New OdbcCommand(sql, conn)
                        comando.Parameters.AddWithValue("?", configId)
                        Dim valor As Object = comando.ExecuteScalar()
                        If valor IsNot Nothing AndAlso Not IsDBNull(valor) AndAlso valor.ToString() <> "" Then
                            Return valor.ToString()
                        End If
                    End Using
                End Using

                ' ── 2. Token vencido o inexistente: configuración de ese id ──
                Dim config As ConfigInteropApi = CargarConFiltro("WHERE id = " & CInt(configId) & " LIMIT 1", Nothing)
                If config Is Nothing Then
                    UltimoError = "No se encontró la configuración de interoperabilidad id=" & configId & "."
                    Return String.Empty
                End If

                ' ── 3. Solicitar nuevo token a la API ────────────────────
                Return Await SolicitarNuevoToken(config, configId)
            Catch ex As Exception
                UltimoError = ex.Message
                Return String.Empty
            End Try
        End Function

        ' ── Solicitar nuevo token y guardarlo en cache ────────────────────
        ' Delega en SIM___GLOBAL.Utilidades.InteropAuthService (OAuth2 de MinSalud: Azure AD,
        ' grant_type=client_credentials + scope de la configuración).
        Private Async Function SolicitarNuevoToken(config As ConfigInteropApi,
                                                   configId As Integer) As Task(Of String)
            Try
                Dim tokenInfo As TokenResponse = Await SIM___GLOBAL.Utilidades.InteropAuthService.SolicitarTokenAsync(config)
                If tokenInfo Is Nothing OrElse String.IsNullOrEmpty(tokenInfo.AccessToken) Then
                    UltimoError = "El servidor de MinSalud no retornó un token de acceso válido."
                    Return String.Empty
                End If

                GuardarTokenCache(configId, tokenInfo.AccessToken, tokenInfo.TokenType, tokenInfo.ExpiresIn)
                Return tokenInfo.AccessToken
            Catch ex As Exception
                UltimoError = ex.Message
                Return String.Empty
            End Try
        End Function
    End Class
End Namespace
