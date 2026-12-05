Imports SIM___GLOBAL.Modelo
Imports SIM___GLOBAL.Utilidades
Imports SIM___GLOBAL.Controles

Public Class frmRDA

    ' Los campos del prestador (txtCodigoPrestadorReps, txtNitPrestador) y los botones de
    ' prueba (spEnviarRDAPrueba, spEnviarRDAConsultaPrueba) están en el Designer: pestaña
    ' "Configuración" y pestaña "Pruebas (sandbox)" respectivamente.
    '
    ' Ambientes: la tabla config_interop_api guarda una fila por ambiente (Sandbox y
    ' Producción). Los botones de radio eligen QUÉ ambiente se está viendo/editando; el que
    ' usan los envíos es el ACTIVO, que se cambia con el botón "Usar este ambiente para los
    ' envíos". Los controles del scope y de activación se crean por código (no en el Designer).

    Private WithEvents txtScope As New DevExpress.XtraEditors.TextEdit()
    Private lblScope As New DevExpress.XtraEditors.LabelControl()
    Private lblActivo As New DevExpress.XtraEditors.LabelControl()
    Private WithEvents spActivar As New DevExpress.XtraEditors.SimpleButton()

    Private _cargando As Boolean = False
    ''' <summary>Ambiente que usan hoy los envíos (SANDBOX / PRODUCCION) o "" si no hay configuración.</summary>
    Private _ambienteActivo As String = ""

    Private ReadOnly Property AmbienteSeleccionado As String
        Get
            Return If(rbSandbox.Checked, DRDA.AMBIENTE_SANDBOX, DRDA.AMBIENTE_PRODUCCION)
        End Get
    End Property

    ''' <summary>Muestra el estado de la conexión en la barra inferior.</summary>
    Private Sub MostrarEstado(texto As String, colorTexto As Color)
        lblEstadoServicio.Text = texto
        lblEstadoServicio.Appearance.ForeColor = colorTexto
    End Sub

    ''' <summary>Los envíos de prueba solo se permiten viendo Sandbox y con Sandbox como ambiente activo.</summary>
    Private Sub ActualizarPestanaPruebas()
        xtPruebas.PageEnabled = rbSandbox.Checked AndAlso _ambienteActivo <> DRDA.AMBIENTE_PRODUCCION
    End Sub

#Region "Controles creados por código"
    Private Sub CrearControlesAdicionales()
        ' Scope OAuth2, debajo de "URL base de la API" en el grupo "Direcciones del servicio".
        GroupControl2.Height += 27
        Me.Height += 27
        lblScope.Text = "Scope (alcance):"
        lblScope.Location = New Point(16, 88)
        txtScope.Location = New Point(150, 85)
        txtScope.Size = New Size(446, 20)
        txtScope.Properties.NullValuePrompt = "api://<id de la API de MinSalud>/.default  (lo entrega MinSalud)"
        txtScope.Properties.NullValuePromptShowForEmptyValue = True
        GroupControl2.Controls.Add(lblScope)
        GroupControl2.Controls.Add(txtScope)

        ' Indicador de ambiente activo / botón para activarlo, a la derecha de los radios.
        lblActivo.Location = New Point(390, 88)
        lblActivo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal
        lblActivo.Appearance.Font = New Font("Segoe UI", 8.25!, FontStyle.Bold)
        spActivar.Location = New Point(390, 82)
        spActivar.Size = New Size(210, 26)
        spActivar.Text = "Usar este ambiente para los envíos"
        GroupControl3.Controls.Add(lblActivo)
        GroupControl3.Controls.Add(spActivar)
    End Sub

    ''' <summary>Muestra si el ambiente que se está viendo es el que usan los envíos.</summary>
    Private Sub ActualizarIndicadorActivo()
        Dim esActivo As Boolean = (txtID.Text <> "" AndAlso AmbienteSeleccionado = _ambienteActivo)
        lblActivo.Visible = esActivo
        spActivar.Visible = Not esActivo
        If esActivo Then
            lblActivo.Text = If(_ambienteActivo = DRDA.AMBIENTE_PRODUCCION,
                                "● En uso: los RDA se envían a PRODUCCIÓN",
                                "● En uso: los RDA se envían a PRUEBAS")
            lblActivo.Appearance.ForeColor = If(_ambienteActivo = DRDA.AMBIENTE_PRODUCCION, Color.FromArgb(25, 135, 84), Color.FromArgb(214, 137, 16))
        End If
        spActivar.Enabled = txtID.Text <> ""
        ActualizarPestanaPruebas()
    End Sub
#End Region

#Region "Carga y presentación de datos"
    Private Sub frmRDA_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CrearControlesAdicionales()
        lblNombrePrestador.Text = DRDA.NombrePrestador()

        Dim activa As ConfigInteropApi = DRDA.Cargar()
        _ambienteActivo = If(activa IsNot Nothing AndAlso activa.Estado, DRDA.NormalizarAmbiente(activa.Ambiente), "")

        _cargando = True
        If activa Is Nothing OrElse DRDA.NormalizarAmbiente(activa.Ambiente) = DRDA.AMBIENTE_SANDBOX Then
            rbSandbox.Checked = True
        Else
            rbProduction.Checked = True
        End If
        _cargando = False

        MostrarConfiguracion(activa, Nothing)
    End Sub

    ''' <summary>
    ''' Pasa la configuración a los campos. Si el ambiente elegido aún no tiene configuración,
    ''' deja las credenciales vacías y conserva los datos que no cambian entre ambientes
    ''' (REPS, NIT y plantilla de la URL de autorización) tomados de "referencia".
    ''' </summary>
    Private Sub MostrarConfiguracion(config As ConfigInteropApi, referencia As ConfigInteropApi)
        If config IsNot Nothing Then
            txtID.Text = config.Id.ToString()
            txtTenantID.Text = config.TenantId
            txtClientID.Text = config.ClientId
            txtClientSecret.Text = config.ClientSecret
            txtSubscriptionKey.Text = config.SubscriptionKey
            txtURLAuth.Text = config.UrlAuthServer
            txtURLBaseApi.Text = config.UrlBaseApi
            txtCodigoPrestadorReps.Text = config.CodigoPrestadorReps
            txtNitPrestador.Text = config.NitPrestador
            txtScope.Text = config.Scope
            MostrarEstado("", Color.Black)
        Else
            txtID.Text = ""
            txtTenantID.Text = ""
            txtClientID.Text = ""
            txtClientSecret.Text = ""
            txtSubscriptionKey.Text = ""
            txtURLBaseApi.Text = ""
            txtScope.Text = ""
            If referencia IsNot Nothing Then
                txtURLAuth.Text = referencia.UrlAuthServer
                txtCodigoPrestadorReps.Text = referencia.CodigoPrestadorReps
                txtNitPrestador.Text = referencia.NitPrestador
            End If
            MostrarEstado(If(AmbienteSeleccionado = DRDA.AMBIENTE_PRODUCCION,
                             "Sin configuración de Producción: ingrese los datos que entregó MinSalud y guarde.",
                             "Sin configuración de Sandbox."), Color.DarkOrange)
        End If
        ActualizarIndicadorActivo()
    End Sub

    Private Sub rbAmbiente_CheckedChanged(sender As Object, e As EventArgs) Handles rbSandbox.CheckedChanged, rbProduction.CheckedChanged
        If _cargando OrElse Not CType(sender, RadioButton).Checked Then Return
        ' Se muestra la configuración guardada del ambiente elegido (no se mezclan credenciales).
        Dim config As ConfigInteropApi = DRDA.CargarPorAmbiente(AmbienteSeleccionado)
        Dim otro As ConfigInteropApi = DRDA.CargarPorAmbiente(If(AmbienteSeleccionado = DRDA.AMBIENTE_SANDBOX, DRDA.AMBIENTE_PRODUCCION, DRDA.AMBIENTE_SANDBOX))
        MostrarConfiguracion(config, otro)
    End Sub

    Private Function ConfigDesdePantalla() As ConfigInteropApi
        Return New ConfigInteropApi With {
            .Id = If(txtID.Text <> "", CInt(txtID.Text), 0),
            .Ambiente = AmbienteSeleccionado,
            .TenantId = txtTenantID.Text.Trim(),
            .ClientId = txtClientID.Text.Trim(),
            .ClientSecret = txtClientSecret.Text.Trim(),
            .SubscriptionKey = txtSubscriptionKey.Text.Trim(),
            .UrlAuthServer = txtURLAuth.Text.Trim(),
            .UrlBaseApi = txtURLBaseApi.Text.Trim(),
            .CodigoPrestadorReps = txtCodigoPrestadorReps.Text.Trim(),
            .NitPrestador = txtNitPrestador.Text.Trim(),
            .Scope = txtScope.Text.Trim(),
            .FechaRegistro = DateTime.Now,
            .FechaActualizacion = DateTime.Now
        }
    End Function

    ''' <summary>Campos obligatorios para poder enviar RDA con este ambiente. Devuelve "" si está completo.</summary>
    Private Function CamposFaltantes(config As ConfigInteropApi) As String
        Dim faltan As New List(Of String)
        If config.TenantId = "" Then faltan.Add("Tenant ID")
        If config.ClientId = "" Then faltan.Add("Client ID")
        If config.ClientSecret = "" Then faltan.Add("Client Secret")
        If config.UrlAuthServer = "" Then faltan.Add("URL de autorización")
        If config.UrlBaseApi = "" Then faltan.Add("URL base de la API")
        If config.CodigoPrestadorReps = "" Then faltan.Add("Código de habilitación (REPS)")
        If config.NitPrestador = "" Then faltan.Add("NIT")
        If config.Ambiente = DRDA.AMBIENTE_PRODUCCION AndAlso config.Scope = "" Then faltan.Add("Scope (alcance)")
        Return String.Join(", ", faltan)
    End Function
#End Region

#Region "Acciones"
    Private Sub lnkHistorial_HyperlinkClick(sender As Object, e As DevExpress.Utils.HyperlinkClickEventArgs) Handles lnkHistorial.HyperlinkClick
        Dim historial As New frmHistorialRDA()
        historial.Show(Me)
    End Sub

    Private Async Sub spEnviarRDAPrueba_Click(sender As Object, e As EventArgs) Handles spEnviarRDAPrueba.Click
        spEnviarRDAPrueba.Enabled = False
        Cursor = Cursors.WaitCursor
        Try
            Dim resultado As String = Await DRDAPaciente.EnviarRDAPruebaAsync()
            If resultado Is Nothing Then resultado = "❌ El envío de prueba de RDA-Paciente no está disponible."
            MessageBox.Show(resultado, "Resultado envío RDA de Prueba", MessageBoxButtons.OK,
                             If(resultado.StartsWith("✅"), MessageBoxIcon.Information, MessageBoxIcon.Error))
        Finally
            Cursor = Cursors.Default
            spEnviarRDAPrueba.Enabled = True
        End Try
    End Sub

    Private Async Sub spEnviarRDAConsultaPrueba_Click(sender As Object, e As EventArgs) Handles spEnviarRDAConsultaPrueba.Click
        spEnviarRDAConsultaPrueba.Enabled = False
        Cursor = Cursors.WaitCursor
        Try
            Dim resultado As String = Await DRDAConsultaExterna.EnviarRDAConsultaPruebaAsync()
            MessageBox.Show(resultado, "Resultado envío RDA Consulta Externa de Prueba", MessageBoxButtons.OK,
                             If(resultado.StartsWith("✅"), MessageBoxIcon.Information, MessageBoxIcon.Error))
        Finally
            Cursor = Cursors.Default
            spEnviarRDAConsultaPrueba.Enabled = True
        End Try
    End Sub

    ''' <summary>Pide un token con los datos de la pantalla. Devuelve "" si funcionó o el mensaje de error.</summary>
    Private Async Function ProbarCredenciales(config As ConfigInteropApi) As Task(Of String)
        Try
            Dim tokenResponse As TokenResponse = Await InteropAuthService.SolicitarTokenAsync(config)
            If tokenResponse IsNot Nothing AndAlso Not String.IsNullOrEmpty(tokenResponse.AccessToken) Then Return ""
            Return "El servidor no retornó un token de acceso válido."
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    Private Async Sub spConectar_Click(sender As Object, e As EventArgs) Handles spConectar.Click
        spConectar.Enabled = False
        MostrarEstado("⏳ Validando credenciales con MinSalud...", Color.DarkOrange)
        Try
            Dim errorConexion As String = Await ProbarCredenciales(ConfigDesdePantalla())
            If errorConexion = "" Then
                MostrarEstado(If(rbSandbox.Checked, "🟢 Conectado al Sandbox de MinSalud", "🟢 Conectado a Producción de MinSalud"), Color.Green)
                MessageBox.Show("✅ Conexión exitosa. El servidor de MinSalud autorizó el acceso con estas credenciales.",
                                "Interoperabilidad RDA", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MostrarEstado("🔴 Error de autenticación / sin conexión", Color.Red)
                MessageBox.Show($"Fallo en la conexión: {errorConexion}", "Error de Interoperabilidad",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Finally
            spConectar.Enabled = True
        End Try
    End Sub

    Private Sub spGuardar_Click(sender As Object, e As EventArgs) Handles spGuardar.Click
        Dim _dRDA As New DRDA
        Try
            If String.IsNullOrWhiteSpace(txtTenantID.Text) OrElse String.IsNullOrWhiteSpace(txtClientID.Text) Then
                MessageBox.Show("Por favor complete los campos obligatorios de identificación.",
                                "Validación de Datos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Dim configAGuardar As ConfigInteropApi = ConfigDesdePantalla()
            Dim ok As Boolean
            If configAGuardar.Id > 0 Then
                ok = DRDA.Actualizar(configAGuardar)
            Else
                ok = _dRDA.Guardar(configAGuardar)
            End If
            If Not ok Then Throw New Exception("No se pudo guardar el registro en la base de datos.")

            ' Se recarga para tener el id (si era nuevo) y el estado actualizado.
            Dim activa As ConfigInteropApi = DRDA.Cargar()
            _ambienteActivo = If(activa IsNot Nothing AndAlso activa.Estado, DRDA.NormalizarAmbiente(activa.Ambiente), "")
            MostrarConfiguracion(DRDA.CargarPorAmbiente(AmbienteSeleccionado), Nothing)

            Dim nota As String = If(AmbienteSeleccionado = _ambienteActivo, "",
                Environment.NewLine & Environment.NewLine &
                "Este ambiente todavía NO se usa para los envíos. Cuando esté listo, pulse ""Usar este ambiente para los envíos"".")
            MessageBox.Show("La configuración de " & If(AmbienteSeleccionado = DRDA.AMBIENTE_PRODUCCION, "Producción", "Sandbox") &
                            " quedó guardada." & nota, "Configuración guardada", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show($"Error al guardar los datos: {ex.Message}", "Error de Base de Datos",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Deja el ambiente que se está viendo como el que usan los envíos. Antes verifica que la
    ''' configuración esté guardada y completa, y que MinSalud acepte las credenciales.
    ''' </summary>
    Private Async Sub spActivar_Click(sender As Object, e As EventArgs) Handles spActivar.Click
        If txtID.Text = "" Then
            MessageBox.Show("Primero guarde la configuración de este ambiente.", "Interoperabilidad RDA", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Dim enPantalla As ConfigInteropApi = ConfigDesdePantalla()
        Dim guardada As ConfigInteropApi = DRDA.CargarPorAmbiente(AmbienteSeleccionado)
        If guardada Is Nothing OrElse guardada.ClientId <> enPantalla.ClientId OrElse guardada.ClientSecret <> enPantalla.ClientSecret OrElse
           guardada.TenantId <> enPantalla.TenantId OrElse guardada.UrlBaseApi <> enPantalla.UrlBaseApi OrElse
           If(guardada.Scope, "") <> enPantalla.Scope OrElse If(guardada.SubscriptionKey, "") <> enPantalla.SubscriptionKey Then
            MessageBox.Show("Hay cambios sin guardar. Pulse Guardar antes de activar este ambiente.", "Interoperabilidad RDA", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Dim faltan As String = CamposFaltantes(guardada)
        If faltan <> "" Then
            MessageBox.Show("No se puede activar: faltan " & faltan & ".", "Interoperabilidad RDA", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        spActivar.Enabled = False
        MostrarEstado("⏳ Verificando credenciales con MinSalud antes de activar...", Color.DarkOrange)
        Dim errorConexion As String = Await ProbarCredenciales(guardada)
        If errorConexion <> "" Then
            MostrarEstado("🔴 Credenciales rechazadas: no se activó el ambiente", Color.Red)
            MessageBox.Show("MinSalud no aceptó las credenciales, el ambiente NO se activó:" & Environment.NewLine & errorConexion,
                            "Interoperabilidad RDA", MessageBoxButtons.OK, MessageBoxIcon.Error)
            spActivar.Enabled = True
            Return
        End If

        Dim esProduccion As Boolean = AmbienteSeleccionado = DRDA.AMBIENTE_PRODUCCION
        Dim mensaje As String = If(esProduccion,
            "Desde este momento TODAS las historias y estudios que se firmen se enviarán a PRODUCCIÓN de MinSalud (envío oficial)." & Environment.NewLine & Environment.NewLine &
            "Lo enviado antes a Pruebas se conserva en el historial solo como soporte y no se reenvía." & Environment.NewLine & Environment.NewLine &
            "¿Activar PRODUCCIÓN?",
            "Desde este momento los RDA se enviarán al ambiente de PRUEBAS (sandbox) de MinSalud y NO quedarán reportados oficialmente." & Environment.NewLine & Environment.NewLine &
            "¿Activar PRUEBAS?")
        If MessageBox.Show(mensaje, "Cambiar ambiente de envío", MessageBoxButtons.YesNo,
                           If(esProduccion, MessageBoxIcon.Question, MessageBoxIcon.Warning), MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then
            MostrarEstado("", Color.Black)
            spActivar.Enabled = True
            Return
        End If

        Try
            DRDA.ActivarAmbiente(guardada.Id)
            _ambienteActivo = AmbienteSeleccionado
            ActualizarIndicadorActivo()
            MostrarEstado(If(esProduccion, "🟢 Producción activa", "🟠 Pruebas (sandbox) activo"), If(esProduccion, Color.Green, Color.DarkOrange))
            MessageBox.Show(If(esProduccion, "✅ Producción activada.", "Ambiente de pruebas activado."), "Interoperabilidad RDA",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("No se pudo cambiar el ambiente: " & ex.Message, "Interoperabilidad RDA", MessageBoxButtons.OK, MessageBoxIcon.Error)
            spActivar.Enabled = True
        End Try
    End Sub

    Private Sub spVerClientSecret_Click(sender As Object, e As EventArgs) Handles spVerClientSecret.Click
        txtClientSecret.Properties.PasswordChar = If(txtClientSecret.Properties.PasswordChar = Chr(0), "*"c, Chr(0))
    End Sub

    Private Sub spVerSuscription_Click(sender As Object, e As EventArgs) Handles spVerSuscription.Click
        txtSubscriptionKey.Properties.PasswordChar = If(txtSubscriptionKey.Properties.PasswordChar = Chr(0), "*"c, Chr(0))
    End Sub

    Private Sub spCancelar_Click(sender As Object, e As EventArgs) Handles spCancelar.Click
        Me.Close()
    End Sub
#End Region
End Class
