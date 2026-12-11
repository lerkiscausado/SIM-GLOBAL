Imports System.Drawing
Imports System.IO
Imports System.Reflection
Imports System.Text
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports System.Data.Odbc
Imports SIM___GLOBAL.Controles
Imports SIM___GLOBAL.Modelo
Imports SIM___GLOBAL.My.Controles

''' <summary>
''' Soporte Técnico: datos de contacto, información del equipo para el reporte, diagnóstico
''' rápido (base de datos, MinSalud, cámara, carpetas) y atajos para escribir a soporte por
''' correo o WhatsApp con esa información ya incluida. No muestra contraseñas ni credenciales.
''' Formulario autocontenido (sin .Designer.vb).
''' </summary>
Public Class frmSoporte
    Inherits System.Windows.Forms.Form

    ' ── Datos de soporte (iguales para todos los clientes del SIM) ─────────────
    Public Const SoporteEmpresa As String = "Ados Software y Diseños S.A.S."
    Public Const SoporteNit As String = "900.803.122-1"
    Public Const SoporteNombre As String = "Lerkis Causado E."
    Public Const SoporteTelefono As String = "318 031 8330"
    Public Const SoporteWhatsApp As String = "573180318330"
    Public Const SoporteCorreo As String = "lerkiscausado@gmail.com"

    ''' <summary>Licencia y usuario en sesión: los asigna la ventana principal al iniciar.</summary>
    Public Shared LicenciaActual As String = ""
    Public Shared UsuarioActual As String = ""

    Private ReadOnly colorAzul As Color = Color.FromArgb(0, 84, 147)
    Private ReadOnly colorFondo As Color = Color.FromArgb(244, 247, 251)
    Private ReadOnly colorVerde As Color = Color.FromArgb(25, 135, 84)
    Private ReadOnly colorRojo As Color = Color.FromArgb(180, 40, 46)
    Private ReadOnly colorGris As Color = Color.FromArgb(107, 122, 144)

    Private txtInfo As New TextBox()
    Private panelDiagnostico As New TableLayoutPanel()
    Private WithEvents btnDiagnostico As New Button()
    Private WithEvents btnCopiar As New Button()
    Private WithEvents btnCorreo As New Button()
    Private WithEvents btnWhatsApp As New Button()
    Private WithEvents btnManual As New Button()
    Private WithEvents btnCerrar As New Button()
    Private ReadOnly resultados As New List(Of String)()

    Public Sub New()
        Me.Text = "Soporte Técnico - SIM"
        Me.Tag = "SinEstiloSIM"   ' tiene su propio encabezado
        Me.Size = New Size(860, 720)
        Me.MinimumSize = New Size(760, 600)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = colorFondo
        Me.Font = New Font("Segoe UI", 9.75!)
        Me.KeyPreview = True

        ' Encabezado
        Dim encabezado As New Panel With {.Dock = DockStyle.Top, .Height = 58, .BackColor = colorAzul}
        encabezado.Controls.Add(New Label With {.Text = "Soporte técnico", .ForeColor = Color.White,
                                                .Font = New Font("Segoe UI", 14.0!, FontStyle.Bold), .AutoSize = True, .Location = New Point(18, 6)})
        encabezado.Controls.Add(New Label With {.Text = "Contacte a soporte y envíe la información de su equipo para que lo atiendan más rápido.",
                                                .ForeColor = Color.FromArgb(214, 228, 245), .AutoSize = True, .Location = New Point(20, 34)})

        Dim contenido As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.TopDown, .WrapContents = False,
                                                   .AutoScroll = True, .Padding = New Padding(18, 14, 18, 14)}

        ' 1. Contacto
        Dim tarjetaContacto As Panel = Tarjeta("Contacto de soporte", 130)
        Dim lblContacto As New Label With {
            .Text = SoporteEmpresa & " · NIT " & SoporteNit & Environment.NewLine &
                    SoporteNombre & Environment.NewLine &
                    "Teléfono y WhatsApp: " & SoporteTelefono & Environment.NewLine &
                    "Correo: " & SoporteCorreo,
            .AutoSize = True, .Location = New Point(14, 36), .Font = New Font("Segoe UI", 10.5!)}
        tarjetaContacto.Controls.Add(lblContacto)
        Dim botonesContacto As New FlowLayoutPanel With {.Location = New Point(430, 40), .Size = New Size(370, 40), .FlowDirection = FlowDirection.LeftToRight}
        For Each b As Button In {btnWhatsApp, btnCorreo}
            Estilizar(b, True)
            botonesContacto.Controls.Add(b)
        Next
        btnWhatsApp.Text = "Escribir por WhatsApp"
        btnCorreo.Text = "Preparar correo"
        tarjetaContacto.Controls.Add(botonesContacto)
        contenido.Controls.Add(tarjetaContacto)

        ' 2. Información del equipo
        Dim tarjetaInfo As Panel = Tarjeta("Información para el reporte", 190)
        txtInfo.Multiline = True
        txtInfo.ReadOnly = True
        txtInfo.ScrollBars = ScrollBars.Vertical
        txtInfo.Font = New Font("Consolas", 9.0!)
        txtInfo.BackColor = Color.White
        txtInfo.Location = New Point(14, 34)
        txtInfo.Size = New Size(620, 142)
        tarjetaInfo.Controls.Add(txtInfo)
        Estilizar(btnCopiar, False)
        btnCopiar.Text = "Copiar"
        btnCopiar.Location = New Point(648, 34)
        tarjetaInfo.Controls.Add(btnCopiar)
        contenido.Controls.Add(tarjetaInfo)

        ' 3. Diagnóstico
        Dim tarjetaDiag As Panel = Tarjeta("Diagnóstico rápido", 220)
        Estilizar(btnDiagnostico, True)
        btnDiagnostico.Text = "Ejecutar diagnóstico"
        btnDiagnostico.Location = New Point(14, 34)
        tarjetaDiag.Controls.Add(btnDiagnostico)
        panelDiagnostico.Location = New Point(14, 76)
        panelDiagnostico.Size = New Size(760, 136)
        panelDiagnostico.ColumnCount = 3
        panelDiagnostico.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 28))
        panelDiagnostico.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 190))
        panelDiagnostico.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        tarjetaDiag.Controls.Add(panelDiagnostico)
        contenido.Controls.Add(tarjetaDiag)

        ' Pie
        Dim pie As New FlowLayoutPanel With {.Dock = DockStyle.Bottom, .Height = 56, .FlowDirection = FlowDirection.RightToLeft,
                                             .Padding = New Padding(0, 10, 18, 0), .BackColor = Color.White}
        Estilizar(btnCerrar, False)
        btnCerrar.Text = "Cerrar"
        Estilizar(btnManual, False)
        btnManual.Text = "Preguntas frecuentes"
        pie.Controls.Add(btnCerrar)
        pie.Controls.Add(btnManual)

        Me.Controls.Add(contenido)
        Me.Controls.Add(pie)
        Me.Controls.Add(encabezado)

        txtInfo.Text = InformacionEquipo()
        MostrarPendiente()
    End Sub

#Region "Construcción"
    Private Function Tarjeta(titulo As String, alto As Integer) As Panel
        Dim p As New Panel With {.Size = New Size(800, alto), .BackColor = Color.White, .Margin = New Padding(0, 0, 0, 12)}
        AddHandler p.Paint, Sub(s, e) e.Graphics.DrawRectangle(New Pen(Color.FromArgb(211, 220, 232)), 0, 0, p.Width - 1, p.Height - 1)
        p.Controls.Add(New Label With {.Text = titulo, .Font = New Font("Segoe UI", 10.5!, FontStyle.Bold), .ForeColor = colorAzul,
                                       .AutoSize = True, .Location = New Point(12, 8)})
        Return p
    End Function

    Private Sub Estilizar(b As Button, principal As Boolean)
        b.FlatStyle = FlatStyle.Flat
        b.Height = 34
        b.AutoSize = True
        b.Padding = New Padding(8, 0, 8, 0)
        b.Cursor = Cursors.Hand
        b.Margin = New Padding(0, 0, 8, 0)
        If principal Then
            b.BackColor = colorAzul
            b.ForeColor = Color.White
            b.FlatAppearance.BorderColor = colorAzul
        Else
            b.BackColor = Color.White
            b.ForeColor = colorAzul
            b.FlatAppearance.BorderColor = Color.FromArgb(201, 211, 224)
        End If
    End Sub

    Private Sub MostrarPendiente()
        panelDiagnostico.Controls.Clear()
        panelDiagnostico.RowStyles.Clear()
        panelDiagnostico.RowCount = 0
        Dim nota As New Label With {.Text = "Pulse ""Ejecutar diagnóstico"" para revisar la conexión a la base de datos, a MinSalud, la cámara y las carpetas de imágenes.",
                                    .ForeColor = colorGris, .AutoSize = True, .MaximumSize = New Size(740, 0)}
        panelDiagnostico.Controls.Add(nota, 0, 0)
        panelDiagnostico.SetColumnSpan(nota, 3)
    End Sub

    Private Sub AgregarResultado(ok As Boolean?, elemento As String, detalle As String)
        Dim fila As Integer = panelDiagnostico.RowCount
        panelDiagnostico.RowCount += 1
        panelDiagnostico.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Dim icono As New Label With {.Text = If(Not ok.HasValue, "…", If(ok.Value, "✔", "✖")), .AutoSize = True,
                                     .ForeColor = If(Not ok.HasValue, colorGris, If(ok.Value, colorVerde, colorRojo)),
                                     .Font = New Font("Segoe UI", 10.5!, FontStyle.Bold)}
        panelDiagnostico.Controls.Add(icono, 0, fila)
        panelDiagnostico.Controls.Add(New Label With {.Text = elemento, .AutoSize = True, .Font = New Font("Segoe UI", 9.75!, FontStyle.Bold), .Margin = New Padding(3, 4, 3, 3)}, 1, fila)
        panelDiagnostico.Controls.Add(New Label With {.Text = detalle, .AutoSize = True, .MaximumSize = New Size(520, 0), .Margin = New Padding(3, 4, 3, 3)}, 2, fila)
        resultados.Add(If(Not ok.HasValue, "[?]", If(ok.Value, "[OK]", "[ERROR]")) & " " & elemento & ": " & detalle)
    End Sub
#End Region

#Region "Información del equipo"
    Private Shared Function VersionSim() As String
        Try
            Dim ens As Assembly = If(Assembly.GetEntryAssembly(), Assembly.GetExecutingAssembly())
            Dim v As Version = ens.GetName().Version
            Dim archivo As String = ""
            Try
                archivo = FileVersionInfo.GetVersionInfo(ens.Location).FileVersion
            Catch
            End Try
            Return v.Major & "." & v.Minor & "." & v.Build & If(archivo = "", "", " (compilación " & archivo & ")")
        Catch
            Return "desconocida"
        End Try
    End Function

    ''' <summary>Nombre del DSN de la cadena de conexión, sin usuario ni contraseña.</summary>
    Private Shared Function NombreDsn() As String
        Dim cadena As String = If(ConexionODBC.Cadena, "")
        For Each parte As String In cadena.Split(";"c)
            Dim kv As String() = parte.Split(New Char() {"="c}, 2)
            If kv.Length = 2 AndAlso kv(0).Trim().ToUpperInvariant() = "DSN" Then Return kv(1).Trim()
        Next
        Return "(sin DSN)"
    End Function

    Private Function InformacionEquipo() As String
        Dim sb As New StringBuilder()
        sb.AppendLine("Programa:      SIM - Sistema Integrado Médico")
        sb.AppendLine("Versión:       " & VersionSim())
        sb.AppendLine("Licencia:      " & If(LicenciaActual = "", "(no disponible)", LicenciaActual))
        sb.AppendLine("Usuario:       " & If(UsuarioActual = "", "(no disponible)", UsuarioActual))
        sb.AppendLine("Equipo:        " & Environment.MachineName & "  (usuario de Windows: " & Environment.UserName & ")")
        sb.AppendLine("Windows:       " & Environment.OSVersion.VersionString & If(Environment.Is64BitOperatingSystem, " (64 bits)", " (32 bits)"))
        sb.AppendLine("Conexión BD:   DSN " & NombreDsn())
        sb.AppendLine("Fecha y hora:  " & DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"))
        If resultados.Count > 0 Then
            sb.AppendLine()
            sb.AppendLine("Diagnóstico:")
            For Each r As String In resultados
                sb.AppendLine("  " & r)
            Next
        End If
        Return sb.ToString()
    End Function
#End Region

#Region "Diagnóstico"
    Private Async Sub btnDiagnostico_Click(sender As Object, e As EventArgs) Handles btnDiagnostico.Click
        btnDiagnostico.Enabled = False
        btnDiagnostico.Text = "Revisando..."
        Cursor = Cursors.WaitCursor
        panelDiagnostico.SuspendLayout()
        panelDiagnostico.Controls.Clear()
        panelDiagnostico.RowStyles.Clear()
        panelDiagnostico.RowCount = 0
        resultados.Clear()
        panelDiagnostico.ResumeLayout()
        Try
            ' 1. Base de datos
            Dim bdOk As Boolean = False
            Dim bdDetalle As String
            Try
                Dim conn As OdbcConnection = Await Task.Run(Function() ConexionODBC.Open())
                If conn Is Nothing Then
                    bdDetalle = "No se pudo conectar (DSN " & NombreDsn() & "). Verifique la red y el servidor de base de datos."
                Else
                    Using conn
                        Using cmd As New OdbcCommand("SELECT DATABASE(), VERSION()", conn)
                            Using lector As OdbcDataReader = cmd.ExecuteReader()
                                lector.Read()
                                bdDetalle = "Conectado a la base '" & lector(0).ToString() & "' (servidor " & conn.DataSource & ", MySQL/MariaDB " & lector(1).ToString() & ")."
                            End Using
                        End Using
                    End Using
                    bdOk = True
                End If
            Catch ex As Exception
                bdDetalle = "Error: " & ex.Message
            End Try
            AgregarResultado(bdOk, "Base de datos", bdDetalle)

            ' 2. MinSalud (RDA)
            If bdOk Then
                Dim config As ConfigInteropApi = DRDA.Cargar()
                If config Is Nothing Then
                    AgregarResultado(Nothing, "MinSalud (RDA)", "No hay configuración de interoperabilidad (no aplica si la institución no envía RDA).")
                Else
                    Dim ambiente As String = If(DRDA.NormalizarAmbiente(config.Ambiente) = DRDA.AMBIENTE_PRODUCCION, "Producción", "Pruebas (sandbox)")
                    Dim servicioRda As New DRDA()
                    Dim token As String = Await servicioRda.TraerToken(config.Id)
                    If token <> "" Then
                        AgregarResultado(True, "MinSalud (RDA)", "Credenciales aceptadas. Ambiente activo: " & ambiente & ".")
                    Else
                        AgregarResultado(False, "MinSalud (RDA)", "No se obtuvo el token en el ambiente " & ambiente & ". " & servicioRda.UltimoError)
                    End If
                End If
            Else
                AgregarResultado(Nothing, "MinSalud (RDA)", "No se revisó: primero debe funcionar la base de datos.")
            End If

            ' 3. Cámara / capturador de video
            Dim camaras As Integer = ContarCamaras()
            If camaras < 0 Then
                AgregarResultado(Nothing, "Cámara", "No se pudo consultar en este equipo.")
            ElseIf camaras = 0 Then
                AgregarResultado(False, "Cámara", "No se detectó ninguna cámara ni capturador de video. Revise el cable y el puerto USB.")
            Else
                AgregarResultado(True, "Cámara", camaras & " dispositivo(s) de video detectado(s).")
            End If

            ' 4. Carpetas de imágenes y video
            For Each carpeta As String In {"C:\estudios", "C:\videos"}
                Dim detalle As String = ""
                Dim ok As Boolean = ProbarCarpeta(carpeta, detalle)
                AgregarResultado(ok, "Carpeta " & carpeta, detalle)
            Next
        Finally
            txtInfo.Text = InformacionEquipo()
            btnDiagnostico.Text = "Ejecutar diagnóstico"
            btnDiagnostico.Enabled = True
            Cursor = Cursors.Default
        End Try
    End Sub

    ''' <summary>Cantidad de dispositivos de video según el control de cámara de DevExpress; -1 si no se puede saber.</summary>
    Private Shared Function ContarCamaras() As Integer
        Try
            Dim metodo As MethodInfo = GetType(DevExpress.XtraEditors.Camera.CameraControl).GetMethod("GetDevices", BindingFlags.Public Or BindingFlags.Static, Nothing, Type.EmptyTypes, Nothing)
            If metodo Is Nothing Then Return -1
            Dim lista As Object = metodo.Invoke(Nothing, Nothing)
            Dim coleccion As ICollection = TryCast(lista, ICollection)
            If coleccion IsNot Nothing Then Return coleccion.Count
            Return -1
        Catch
            Return -1
        End Try
    End Function

    Private Shared Function ProbarCarpeta(carpeta As String, ByRef detalle As String) As Boolean
        Try
            If Not Directory.Exists(carpeta) Then
                detalle = "No existe. Se crea sola al guardar la primera imagen o video; si no, pida permisos de escritura en C:\."
                Return False
            End If
            Dim prueba As String = Path.Combine(carpeta, ".prueba_sim_" & Guid.NewGuid().ToString("N") & ".tmp")
            File.WriteAllText(prueba, "ok")
            File.Delete(prueba)
            Dim libre As String = ""
            Try
                Dim unidad As New DriveInfo(Path.GetPathRoot(carpeta))
                libre = " Espacio libre en " & unidad.Name & ": " & (unidad.AvailableFreeSpace \ (1024L * 1024L * 1024L)) & " GB."
            Catch
            End Try
            detalle = "Existe y se puede escribir." & libre
            Return True
        Catch ex As Exception
            detalle = "No se puede escribir: " & ex.Message
            Return False
        End Try
    End Function
#End Region

#Region "Acciones"
    Private Sub btnCopiar_Click(sender As Object, e As EventArgs) Handles btnCopiar.Click
        Try
            Clipboard.SetText(txtInfo.Text)
            btnCopiar.Text = "Copiado ✔"
        Catch
            txtInfo.SelectAll()
            txtInfo.Focus()
        End Try
    End Sub

    Private Sub btnCorreo_Click(sender As Object, e As EventArgs) Handles btnCorreo.Click
        Dim asunto As String = "Soporte SIM - " & If(LicenciaActual = "", "Cliente", LicenciaActual)
        Dim cuerpo As String = "Describa aquí el problema (pantalla, orden o paciente, qué hizo y qué mensaje apareció):" &
                               Environment.NewLine & Environment.NewLine & Environment.NewLine & "----" & Environment.NewLine & InformacionEquipo()
        Dim url As String = "mailto:" & SoporteCorreo & "?subject=" & Uri.EscapeDataString(asunto) & "&body=" & Uri.EscapeDataString(cuerpo)
        Abrir(url, "No se encontró un programa de correo. Copie la información y escriba a " & SoporteCorreo & ".")
    End Sub

    Private Sub btnWhatsApp_Click(sender As Object, e As EventArgs) Handles btnWhatsApp.Click
        Dim texto As String = "Hola, necesito soporte con el SIM." & Environment.NewLine &
                              "Cliente: " & If(LicenciaActual = "", "-", LicenciaActual) & " · Versión " & VersionSim() & " · Equipo " & Environment.MachineName
        Abrir("https://wa.me/" & SoporteWhatsApp & "?text=" & Uri.EscapeDataString(texto),
              "No se pudo abrir WhatsApp. Escriba al " & SoporteTelefono & ".")
    End Sub

    Private Shared Sub Abrir(url As String, mensajeError As String)
        Try
            Process.Start(url)
        Catch
            MessageBox.Show(mensajeError, "Soporte técnico", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Try
    End Sub

    Private Sub btnManual_Click(sender As Object, e As EventArgs) Handles btnManual.Click
        frmAyuda.AbrirCapitulo("90-preguntas-frecuentes")
    End Sub

    Private Sub btnCerrar_Click(sender As Object, e As EventArgs) Handles btnCerrar.Click
        Me.Close()
    End Sub

    Private Sub frmSoporte_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then Me.Close()
    End Sub
#End Region
End Class
