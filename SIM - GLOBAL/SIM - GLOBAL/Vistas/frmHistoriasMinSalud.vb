Imports System.Drawing
Imports System.IO
Imports System.Windows.Forms
Imports SIM___GLOBAL.Controles
Imports SIM___GLOBAL.Modelo

''' <summary>
''' Visor de atenciones del paciente en MinSalud (requisito habilitante de la IHCE).
''' Muestra las últimas atenciones (RDA) que cualquier institución del país registró para el
''' paciente que el médico tiene abierto. El tipo y número de documento se toman del paciente
''' de la historia y NO se pueden cambiar: el médico solo puede consultar a ese paciente.
''' MinSalud registra cada consulta a nombre del profesional (parámetro humanuser).
''' Solo lectura: no guarda en la base los datos clínicos consultados.
''' Formulario autocontenido (sin .Designer.vb).
''' </summary>
Public Class frmHistoriasMinSalud
    Inherits System.Windows.Forms.Form

    ''' <summary>Cuántas atenciones se muestran (las más recientes), como los demás proveedores.</summary>
    Public Const MAXIMO_ATENCIONES As Integer = 30
    Private Const MAXIMO_PAGINAS As Integer = 10

    Private ReadOnly colorAzul As Color = Color.FromArgb(0, 84, 147)
    Private ReadOnly colorFondo As Color = Color.FromArgb(244, 247, 251)
    Private ReadOnly colorGris As Color = Color.FromArgb(107, 122, 144)
    Private ReadOnly colorRojo As Color = Color.FromArgb(180, 40, 46)

    Private ReadOnly idEmpleado As String
    Private ReadOnly idPaciente As Integer
    Private ReadOnly idOrden As Integer
    Private paciente As Usuarios
    Private especialista As Especialista
    Private config As ConfigInteropApi
    Private servicio As DRDAConsultaHistorial

    Private ReadOnly cache As New Dictionary(Of String, DRDAConsultaHistorial.VistaRda)()
    Private ReadOnly respuestas As New Dictionary(Of String, String)()
    Private adjuntosActuales As New List(Of DRDAConsultaHistorial.Adjunto)()
    Private respuestaLista As String = ""
    Private idSeleccionado As String = ""
    Private solicitud As Integer = 0
    Private consultando As Boolean = False

    Private lblPaciente As New Label()
    Private lblAmbiente As New Label()
    Private lblEstado As New Label()
    Private lblPie As New Label()
    Private WithEvents btnConsultar As New Button()
    Private WithEvents btnTecnico As New Button()
    Private WithEvents btnCerrar As New Button()
    Private WithEvents gridAtenciones As New DataGridView()
    Private WithEvents navegador As New WebBrowser()
    Private tabla As New DataTable()

    ''' <param name="idEmpleadoSesion">Especialista en sesión (el que consulta).</param>
    ''' <param name="idUsuarioPaciente">Paciente de la historia abierta (usuarios.id).</param>
    ''' <param name="idOrdenActual">Opcional: orden abierta, para la trazabilidad.</param>
    Public Sub New(ByVal idEmpleadoSesion As String, ByVal idUsuarioPaciente As Integer, Optional ByVal idOrdenActual As Integer = 0)
        idEmpleado = If(idEmpleadoSesion, "").Trim()
        idPaciente = idUsuarioPaciente
        idOrden = idOrdenActual

        Me.Text = "Atenciones del paciente en MinSalud - SIM"
        Me.Tag = "SinEstiloSIM"
        Me.Size = New Size(1200, 760)
        Me.MinimumSize = New Size(960, 600)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = colorFondo
        Me.Font = New Font("Segoe UI", 9.75!)
        Me.KeyPreview = True

        ' ── Encabezado ──
        Dim encabezado As New Panel With {.Dock = DockStyle.Top, .Height = 64, .BackColor = colorAzul}
        encabezado.Controls.Add(New Label With {.Text = "Atenciones del paciente en MinSalud", .ForeColor = Color.White,
                                                .Font = New Font("Segoe UI", 14.0!, FontStyle.Bold), .AutoSize = True, .Location = New Point(18, 6)})
        lblPaciente.ForeColor = Color.FromArgb(214, 228, 245)
        lblPaciente.AutoSize = True
        lblPaciente.Location = New Point(20, 36)
        lblPaciente.Font = New Font("Segoe UI", 10.0!)
        encabezado.Controls.Add(lblPaciente)
        lblAmbiente.AutoSize = True
        lblAmbiente.BackColor = Color.White
        lblAmbiente.Padding = New Padding(10, 5, 10, 5)
        lblAmbiente.Font = New Font("Segoe UI", 9.0!, FontStyle.Bold)
        lblAmbiente.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        encabezado.Controls.Add(lblAmbiente)
        AddHandler encabezado.Resize, Sub() lblAmbiente.Location = New Point(encabezado.ClientSize.Width - lblAmbiente.Width - 16, 18)
        AddHandler lblAmbiente.SizeChanged, Sub() lblAmbiente.Location = New Point(encabezado.ClientSize.Width - lblAmbiente.Width - 16, 18)

        ' ── Barra de acciones ──
        Dim barra As New FlowLayoutPanel With {.Dock = DockStyle.Top, .Height = 50, .Padding = New Padding(14, 8, 14, 4), .FlowDirection = FlowDirection.LeftToRight}
        btnConsultar.Text = "↻  Consultar de nuevo"
        Estilizar(btnConsultar, True)
        btnConsultar.Width = 190
        btnTecnico.Text = "Ver respuesta técnica"
        Estilizar(btnTecnico, False)
        btnTecnico.Width = 180
        btnTecnico.Enabled = False
        lblEstado.AutoSize = True
        lblEstado.ForeColor = colorGris
        lblEstado.Margin = New Padding(12, 9, 0, 0)
        barra.Controls.AddRange(New Control() {btnConsultar, btnTecnico, lblEstado})

        ' ── Cuerpo: lista a la izquierda, documento a la derecha ──
        Dim division As New SplitContainer With {.Dock = DockStyle.Fill, .Orientation = Orientation.Vertical, .SplitterWidth = 6,
                                                 .FixedPanel = FixedPanel.Panel1, .BackColor = colorFondo}
        division.Panel1.Padding = New Padding(14, 4, 0, 8)
        division.Panel2.Padding = New Padding(0, 4, 14, 8)

        ConfigurarGrid()
        division.Panel1.Controls.Add(gridAtenciones)
        Dim tituloLista As New Label With {.Text = "Últimas " & MAXIMO_ATENCIONES & " atenciones (todas las instituciones)", .Dock = DockStyle.Top, .Height = 24,
                                          .Font = New Font("Segoe UI", 10.0!, FontStyle.Bold), .ForeColor = Color.FromArgb(40, 52, 70)}
        division.Panel1.Controls.Add(tituloLista)

        Dim marco As New Panel With {.Dock = DockStyle.Fill, .BorderStyle = BorderStyle.FixedSingle, .BackColor = Color.White}
        navegador.Dock = DockStyle.Fill
        navegador.ScriptErrorsSuppressed = True
        navegador.IsWebBrowserContextMenuEnabled = False
        navegador.WebBrowserShortcutsEnabled = True
        navegador.AllowWebBrowserDrop = False
        marco.Controls.Add(navegador)
        division.Panel2.Controls.Add(marco)

        ' ── Pie ──
        Dim pie As New Panel With {.Dock = DockStyle.Bottom, .Height = 44, .Padding = New Padding(14, 6, 14, 8)}
        btnCerrar.Text = "Cerrar"
        Estilizar(btnCerrar, False)
        btnCerrar.Width = 120
        btnCerrar.Dock = DockStyle.Right
        lblPie.Dock = DockStyle.Fill
        lblPie.ForeColor = colorGris
        lblPie.TextAlign = ContentAlignment.MiddleLeft
        pie.Controls.Add(lblPie)
        pie.Controls.Add(btnCerrar)

        Me.Controls.Add(division)
        Me.Controls.Add(barra)
        Me.Controls.Add(pie)
        Me.Controls.Add(encabezado)
        Me.CancelButton = btnCerrar
        AddHandler Me.Shown, Sub() division.SplitterDistance = 470

        tabla.Columns.Add("id", GetType(String))
        tabla.Columns.Add("fecha", GetType(DateTime))
        tabla.Columns.Add("tipo", GetType(String))
        tabla.Columns.Add("institucion", GetType(String))
        tabla.Columns.Add("profesional", GetType(String))
        gridAtenciones.DataSource = tabla
    End Sub

    Protected Overrides Async Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        MostrarMensaje("Preparando la consulta…", "")
        If Not CargarDatosBasicos() Then Return
        Await Consultar()
    End Sub

#Region "Consulta"
    ''' <summary>Paciente, especialista y configuración. False (con mensaje en pantalla) si falta algo.</summary>
    Private Function CargarDatosBasicos() As Boolean
        Try
            paciente = DUsuarios.Cargar(idPaciente.ToString())
        Catch
            paciente = Nothing
        End Try
        If paciente Is Nothing OrElse String.IsNullOrWhiteSpace(paciente.Identificacion) Then
            lblPaciente.Text = "Paciente sin documento"
            MostrarMensaje("No hay un paciente seleccionado", "Abra la historia del paciente y vuelva a pulsar el botón.", True)
            btnConsultar.Enabled = False
            Return False
        End If
        Dim nombre As String = String.Join(" ", {paciente.PrimerNombre, paciente.SegundoNombre, paciente.PrimerApellido, paciente.SegundoApellido}.
                                           Where(Function(p) Not String.IsNullOrWhiteSpace(p))).Trim()
        lblPaciente.Text = nombre & "   ·   " & TipoDocumentoPaciente() & " " & paciente.Identificacion.Trim()

        especialista = If(Val(idEmpleado) > 0, DRDAPaciente.CargarEspecialista(CInt(Val(idEmpleado))), Nothing)
        If especialista Is Nothing OrElse String.IsNullOrWhiteSpace(especialista.Identificacion) Then
            MostrarMensaje("Solo los profesionales de la salud pueden consultar",
                           "MinSalud registra cada consulta a nombre del profesional que la hace, y el usuario en sesión no tiene un especialista con número de documento." & vbLf &
                           "Complete el documento del especialista en Talento Humano.", True)
            btnConsultar.Enabled = False
            Return False
        End If

        config = DRDA.Cargar()
        If config Is Nothing OrElse String.IsNullOrWhiteSpace(config.UrlBaseApi) Then
            MostrarMensaje("Falta la configuración de interoperabilidad", "Avise al administrador (Configuración › Sistema › Interoperabilidad).", True)
            btnConsultar.Enabled = False
            Return False
        End If
        servicio = New DRDAConsultaHistorial(config)
        Dim sandbox As Boolean = servicio.Ambiente = DRDA.AMBIENTE_SANDBOX
        lblAmbiente.Text = If(sandbox, "●  PRUEBAS (SANDBOX)", "●  PRODUCCIÓN")
        lblAmbiente.ForeColor = If(sandbox, Color.FromArgb(196, 112, 0), Color.FromArgb(25, 135, 84))
        lblPie.Text = "MinSalud registra esta consulta a nombre de " & NombreEspecialista() & ". Solo se puede consultar al paciente de la historia abierta."
        Return True
    End Function

    Private Function TipoDocumentoPaciente() As String
        Dim tipo As String = If(paciente.CodigotipoIdentificacion, "").Trim()
        Return If(tipo = "", "CC", tipo)
    End Function

    Private Function HumanUser() As String
        Dim tipo As String = If(String.IsNullOrWhiteSpace(especialista.IdTipoIdentificacion), "CC", especialista.IdTipoIdentificacion.Trim())
        Return tipo & "-" & especialista.Identificacion.Trim()
    End Function

    Private Function NombreEspecialista() As String
        Dim nombre As String = String.Join(" ", {especialista.PrimerNombre, especialista.SegundoNombre, especialista.PrimerApellido, especialista.SegundoApellido}.
                                           Where(Function(p) Not String.IsNullOrWhiteSpace(p))).Trim()
        If nombre = "" Then nombre = If(especialista.Nombre, "").Trim()
        Return If(nombre = "", "el profesional en sesión", nombre)
    End Function

    Private Async Function Consultar() As Task
        If consultando OrElse servicio Is Nothing Then Return
        consultando = True
        btnConsultar.Enabled = False
        btnTecnico.Enabled = False
        Cursor = Cursors.WaitCursor
        tabla.Rows.Clear()
        cache.Clear()
        respuestas.Clear()
        idSeleccionado = ""
        lblEstado.ForeColor = colorGris
        lblEstado.Text = "Consultando MinSalud…"
        MostrarMensaje("Consultando MinSalud…", "Buscando las atenciones del paciente en todas las instituciones del país.")
        Try
            Dim resultado = Await servicio.ConsultarRdasPacienteAsync(TipoDocumentoPaciente(), paciente.Identificacion.Trim(), HumanUser())
            respuestaLista = resultado.Respuesta
            RegistrarTrazabilidad(resultado.Exitoso)
            If Not resultado.Exitoso Then
                lblEstado.ForeColor = colorRojo
                lblEstado.Text = "No se pudo consultar"
                MostrarMensaje("No se pudo consultar a MinSalud", resultado.Mensaje, True)
                btnTecnico.Enabled = respuestaLista <> ""
                Return
            End If

            ' Se reúnen varias páginas (MinSalud pagina) y se dejan las más recientes.
            Dim todos As New List(Of DRDAConsultaHistorial.ResumenRda)(resultado.Rdas)
            Dim siguiente As String = resultado.SiguientePagina
            Dim paginas As Integer = 1
            While siguiente <> "" AndAlso paginas < MAXIMO_PAGINAS
                lblEstado.Text = "Consultando MinSalud… (" & todos.Count & " atenciones)"
                Dim pagina = Await servicio.SiguientePaginaAsync(siguiente)
                If Not pagina.Exitoso Then Exit While
                todos.AddRange(pagina.Rdas)
                siguiente = pagina.SiguientePagina
                paginas += 1
            End While
            Dim recientes = todos.GroupBy(Function(x) x.Id).Select(Function(g) g.First()).
                                  OrderByDescending(Function(x) If(x.Fecha, DateTime.MinValue)).Take(MAXIMO_ATENCIONES).ToList()

            For Each rda In recientes
                tabla.Rows.Add(rda.Id, If(rda.Fecha.HasValue, CType(rda.Fecha.Value, Object), DBNull.Value), rda.Tipo, rda.Institucion, rda.Profesional)
            Next
            btnTecnico.Enabled = True
            If recientes.Count = 0 Then
                lblEstado.Text = "Sin atenciones registradas en MinSalud"
                MostrarMensaje("MinSalud no tiene atenciones registradas para este paciente",
                               "Ninguna institución ha reportado todavía un Resumen Digital de Atención (RDA) de este paciente.")
                Return
            End If
            lblEstado.Text = recientes.Count & If(recientes.Count = 1, " atención", " atenciones") &
                             If(todos.Count > recientes.Count, " (las " & MAXIMO_ATENCIONES & " más recientes)", "") & " · consultado " & DateTime.Now.ToString("HH:mm")
            MostrarMensaje("Seleccione una atención", "Pulse una atención de la lista para ver su contenido.")
            gridAtenciones.ClearSelection()
            gridAtenciones.CurrentCell = gridAtenciones.Rows(0).Cells("fecha")
            gridAtenciones.Rows(0).Selected = True
            Await AbrirSeleccionada()
        Finally
            consultando = False
            btnConsultar.Enabled = True
            Cursor = Cursors.Default
        End Try
    End Function

    ''' <summary>Deja constancia en la trazabilidad de la historia (Res. 3100), si hay una orden abierta.</summary>
    Private Sub RegistrarTrazabilidad(exitoso As Boolean)
        If idOrden <= 0 Then Return
        Try
            DHistoriaClinica.RegistrarTrazabilidad(idOrden, idEmpleado, "CONSULTA-RDA-MINSALUD",
                "Consulta de atenciones del paciente en MinSalud (" & TipoDocumentoPaciente() & " " & paciente.Identificacion.Trim() & ")" &
                If(exitoso, "", ": sin respuesta válida"))
        Catch
            ' La trazabilidad no debe impedir la consulta.
        End Try
    End Sub

    Private Async Function AbrirSeleccionada() As Task
        If gridAtenciones.CurrentRow Is Nothing Then Return
        Dim id As String = Convert.ToString(gridAtenciones.CurrentRow.Cells("id").Value)
        If id = "" OrElse id = idSeleccionado Then Return
        idSeleccionado = id
        solicitud += 1
        Dim estaSolicitud As Integer = solicitud
        Dim filaActual As DataGridViewRow = gridAtenciones.CurrentRow

        Dim vista As DRDAConsultaHistorial.VistaRda = Nothing
        If Not cache.TryGetValue(id, vista) Then
            MostrarMensaje("Abriendo la atención…", "Descargando el documento desde MinSalud.")
            Dim doc = Await servicio.DocumentoAsync(id)
            If estaSolicitud <> solicitud Then Return ' el usuario ya eligió otra
            respuestas(id) = doc.Respuesta
            If Not doc.Exitoso Then
                MostrarMensaje("No se pudo abrir la atención", doc.Mensaje, True)
                Return
            End If
            vista = DRDAConsultaHistorial.ArmarVista(doc.Documento, servicio.Ambiente)
            cache(id) = vista
            ' La lista a veces no trae institución y profesional: se completan con el documento.
            If filaActual IsNot Nothing AndAlso Not filaActual.IsNewRow Then
                If Convert.ToString(filaActual.Cells("institucion").Value) = "" Then filaActual.Cells("institucion").Value = vista.Institucion
                If Convert.ToString(filaActual.Cells("profesional").Value) = "" Then filaActual.Cells("profesional").Value = vista.Profesional
            End If
        End If
        adjuntosActuales = vista.Adjuntos
        navegador.DocumentText = vista.Html
    End Function
#End Region

#Region "Eventos"
    Private Async Sub btnConsultar_Click(sender As Object, e As EventArgs) Handles btnConsultar.Click
        Await Consultar()
    End Sub

    Private Async Sub gridAtenciones_SelectionChanged(sender As Object, e As EventArgs) Handles gridAtenciones.SelectionChanged
        If consultando OrElse Not gridAtenciones.Focused Then Return
        Await AbrirSeleccionada()
    End Sub

    Private Async Sub gridAtenciones_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridAtenciones.CellClick
        If consultando OrElse e.RowIndex < 0 Then Return
        Await AbrirSeleccionada()
    End Sub

    ''' <summary>Solo se permite el documento armado por el SIM: los adjuntos se abren aparte y no se navega a otros sitios.</summary>
    Private Sub navegador_Navigating(sender As Object, e As WebBrowserNavigatingEventArgs) Handles navegador.Navigating
        If e.Url Is Nothing OrElse e.Url.ToString().StartsWith("about:", StringComparison.OrdinalIgnoreCase) Then Return
        e.Cancel = True
        If e.Url.Host.Equals("sim.local", StringComparison.OrdinalIgnoreCase) AndAlso e.Url.AbsolutePath.StartsWith("/adjunto/") Then
            Dim indice As Integer
            If Integer.TryParse(e.Url.AbsolutePath.Substring("/adjunto/".Length), indice) AndAlso indice >= 0 AndAlso indice < adjuntosActuales.Count Then
                AbrirAdjunto(adjuntosActuales(indice))
            End If
        End If
    End Sub

    Private Sub navegador_NewWindow(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles navegador.NewWindow
        e.Cancel = True
    End Sub

    Private Sub AbrirAdjunto(adjunto As DRDAConsultaHistorial.Adjunto)
        Try
            Dim extension As String = If(adjunto.TipoContenido.ToLowerInvariant().Contains("pdf"), ".pdf",
                                      If(adjunto.TipoContenido.ToLowerInvariant().Contains("png"), ".png",
                                      If(adjunto.TipoContenido.ToLowerInvariant().Contains("jp"), ".jpg", ".bin")))
            Dim carpeta As String = Path.Combine(Path.GetTempPath(), "SIM-MinSalud")
            Directory.CreateDirectory(carpeta)
            Dim archivo As String = Path.Combine(carpeta, "RDA_" & DateTime.Now.ToString("yyyyMMdd_HHmmss") & extension)
            File.WriteAllBytes(archivo, Convert.FromBase64String(adjunto.DatosBase64))
            Process.Start(New ProcessStartInfo(archivo) With {.UseShellExecute = True})
        Catch ex As Exception
            MessageBox.Show("No se pudo abrir el documento adjunto: " & ex.Message, "Atenciones en MinSalud", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub btnTecnico_Click(sender As Object, e As EventArgs) Handles btnTecnico.Click
        Dim texto As String = ""
        If idSeleccionado <> "" AndAlso respuestas.ContainsKey(idSeleccionado) Then texto = respuestas(idSeleccionado) Else texto = respuestaLista
        Try
            If texto.TrimStart().StartsWith("{") Then texto = Newtonsoft.Json.Linq.JToken.Parse(texto).ToString(Newtonsoft.Json.Formatting.Indented)
        Catch
        End Try
        texto = texto.Replace(vbCrLf, vbLf).Replace(vbLf, vbCrLf)
        Using ventana As New Form With {.Text = "Respuesta técnica de MinSalud", .Size = New Size(860, 620), .StartPosition = FormStartPosition.CenterParent,
                                        .MinimizeBox = False, .ShowInTaskbar = False}
            ventana.Controls.Add(New TextBox With {.Multiline = True, .ReadOnly = True, .ScrollBars = ScrollBars.Both, .WordWrap = False,
                                                   .Dock = DockStyle.Fill, .Font = New Font("Consolas", 9.0!), .Text = texto, .BackColor = Color.White})
            ventana.ShowDialog(Me)
        End Using
    End Sub

    Private Sub btnCerrar_Click(sender As Object, e As EventArgs) Handles btnCerrar.Click
        Me.Close()
    End Sub
#End Region

#Region "Apariencia"
    Private Sub MostrarMensaje(titulo As String, texto As String, Optional esError As Boolean = False)
        adjuntosActuales = New List(Of DRDAConsultaHistorial.Adjunto)()
        navegador.DocumentText = DRDAConsultaHistorial.HtmlMensaje(titulo, texto, esError)
    End Sub

    Private Sub ConfigurarGrid()
        With gridAtenciones
            .Dock = DockStyle.Fill
            .ReadOnly = True
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .AllowUserToResizeRows = False
            .MultiSelect = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .RowHeadersVisible = False
            .BackgroundColor = Color.White
            .BorderStyle = BorderStyle.FixedSingle
            .AutoGenerateColumns = False
            .EnableHeadersVisualStyles = False
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(232, 239, 248)
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0!, FontStyle.Bold)
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(207, 224, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .DefaultCellStyle.WrapMode = DataGridViewTriState.True
            .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        End With
        gridAtenciones.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "id", .DataPropertyName = "id", .Visible = False})
        gridAtenciones.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "fecha", .DataPropertyName = "fecha", .HeaderText = "Fecha", .Width = 112,
                                                                        .DefaultCellStyle = New DataGridViewCellStyle With {.Format = "dd/MM/yyyy HH:mm"}})
        gridAtenciones.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "tipo", .DataPropertyName = "tipo", .HeaderText = "Tipo", .Width = 110})
        gridAtenciones.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "institucion", .DataPropertyName = "institucion", .HeaderText = "Institución",
                                                                        .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill})
        gridAtenciones.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "profesional", .DataPropertyName = "profesional", .HeaderText = "Profesional", .Width = 120})
    End Sub

    Private Sub Estilizar(boton As Button, principal As Boolean)
        boton.FlatStyle = FlatStyle.Flat
        boton.Height = 34
        boton.Cursor = Cursors.Hand
        If principal Then
            boton.BackColor = colorAzul
            boton.ForeColor = Color.White
            boton.FlatAppearance.BorderSize = 0
        Else
            boton.BackColor = Color.White
            boton.ForeColor = colorAzul
            boton.FlatAppearance.BorderColor = colorAzul
        End If
    End Sub
#End Region
End Class
