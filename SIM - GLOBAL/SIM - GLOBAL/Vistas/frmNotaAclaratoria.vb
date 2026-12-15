Imports System.Drawing
Imports System.Windows.Forms
Imports SIM___GLOBAL.Controles

''' <summary>
''' Notas aclaratorias de historias clínicas firmadas (Res. 3100 de 2019 y RDA, Res. 1888 de 2025).
''' La historia firmada no se modifica: la aclaración queda como un registro aparte, con fecha,
''' hora y autor, y se envía a MinSalud asociada al RDA ya aceptado de esa atención.
''' Solo el médico que firmó la historia puede registrar notas sobre ella: la lista de la
''' izquierda muestra únicamente las historias firmadas por el usuario en sesión.
''' Formulario autocontenido (sin .Designer.vb).
''' </summary>
Public Class frmNotaAclaratoria
    Inherits System.Windows.Forms.Form

    Private ReadOnly colorAzul As Color = Color.FromArgb(0, 84, 147)
    Private ReadOnly colorFondo As Color = Color.FromArgb(244, 247, 251)
    Private ReadOnly colorVerde As Color = Color.FromArgb(25, 135, 84)
    Private ReadOnly colorRojo As Color = Color.FromArgb(180, 40, 46)
    Private ReadOnly colorNaranja As Color = Color.FromArgb(196, 112, 0)
    Private ReadOnly colorGris As Color = Color.FromArgb(107, 122, 144)

    Private ReadOnly idEmpleado As String
    Private ReadOnly ordenInicial As Integer
    Private ordenActual As Integer = 0

    Private WithEvents txtBuscar As New TextBox()
    Private WithEvents gridHistorias As New DataGridView()
    Private WithEvents gridNotas As New DataGridView()
    Private WithEvents btnReenviar As New Button()
    Private WithEvents cboMotivo As New ComboBox()
    Private WithEvents txtAclaracion As New TextBox()
    Private WithEvents btnGuardar As New Button()
    Private WithEvents btnCerrar As New Button()
    Private lblHistoria As New Label()
    Private lblContador As New Label()
    Private lblSinHistorias As New Label()
    Private enviando As Boolean = False

    Private Const MAX_TEXTO As Integer = 4000

    ''' <param name="idEmpleadoSesion">Id del especialista en sesión (el que firma).</param>
    ''' <param name="idOrden">Opcional: orden que se abre seleccionada.</param>
    Public Sub New(ByVal idEmpleadoSesion As String, Optional ByVal idOrden As Integer = 0)
        idEmpleado = If(idEmpleadoSesion, "").Trim()
        ordenInicial = idOrden

        Me.Text = "Notas aclaratorias - SIM"
        Me.Tag = "SinEstiloSIM"
        Me.Size = New Size(1100, 720)
        Me.MinimumSize = New Size(940, 600)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = colorFondo
        Me.Font = New Font("Segoe UI", 9.75!)
        Me.KeyPreview = True

        ' ── Encabezado ──
        Dim encabezado As New Panel With {.Dock = DockStyle.Top, .Height = 58, .BackColor = colorAzul}
        encabezado.Controls.Add(New Label With {.Text = "Notas aclaratorias", .ForeColor = Color.White,
                                                .Font = New Font("Segoe UI", 14.0!, FontStyle.Bold), .AutoSize = True, .Location = New Point(18, 6)})
        encabezado.Controls.Add(New Label With {
            .Text = "La historia firmada no se modifica: la aclaración queda aparte, a su nombre, y se envía a MinSalud con el RDA de la atención.",
            .ForeColor = Color.FromArgb(214, 228, 245), .AutoSize = True, .Location = New Point(20, 34)})

        Dim cuerpo As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 1, .Padding = New Padding(14, 12, 14, 8)}
        cuerpo.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 380))
        cuerpo.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))

        ' ── Izquierda: historias firmadas por el usuario ──
        Dim izquierda As New TableLayoutPanel With {.Dock = DockStyle.Fill, .RowCount = 3, .ColumnCount = 1, .Margin = New Padding(0, 0, 12, 0)}
        izquierda.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        izquierda.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        izquierda.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        izquierda.Controls.Add(Titulo("Historias firmadas por usted"), 0, 0)
        txtBuscar.Dock = DockStyle.Fill
        txtBuscar.Margin = New Padding(0, 4, 0, 6)
        SetCueBanner(txtBuscar, "Buscar por orden, documento o nombre del paciente (Enter)")
        izquierda.Controls.Add(txtBuscar, 0, 1)
        ConfigurarGrid(gridHistorias)
        Dim contenedorHistorias As New Panel With {.Dock = DockStyle.Fill}
        lblSinHistorias.Text = "No hay historias firmadas por usted" & Environment.NewLine & "con ese criterio de búsqueda."
        lblSinHistorias.ForeColor = colorGris
        lblSinHistorias.TextAlign = ContentAlignment.MiddleCenter
        lblSinHistorias.Dock = DockStyle.Fill
        lblSinHistorias.Visible = False
        contenedorHistorias.Controls.Add(gridHistorias)
        contenedorHistorias.Controls.Add(lblSinHistorias)
        gridHistorias.Dock = DockStyle.Fill
        izquierda.Controls.Add(contenedorHistorias, 0, 2)

        ' ── Derecha: notas de la historia y nueva nota ──
        Dim derecha As New TableLayoutPanel With {.Dock = DockStyle.Fill, .RowCount = 6, .ColumnCount = 1, .Margin = New Padding(0)}
        derecha.RowStyles.Add(New RowStyle(SizeType.AutoSize))      ' historia seleccionada
        derecha.RowStyles.Add(New RowStyle(SizeType.AutoSize))      ' título notas
        derecha.RowStyles.Add(New RowStyle(SizeType.Percent, 45))   ' grid notas
        derecha.RowStyles.Add(New RowStyle(SizeType.AutoSize))      ' reenviar
        derecha.RowStyles.Add(New RowStyle(SizeType.Percent, 55))   ' nueva nota
        derecha.RowStyles.Add(New RowStyle(SizeType.AutoSize))      ' botones

        lblHistoria.AutoSize = False
        lblHistoria.Dock = DockStyle.Fill
        lblHistoria.Height = 44
        lblHistoria.Font = New Font("Segoe UI", 10.5!, FontStyle.Bold)
        lblHistoria.ForeColor = colorAzul
        lblHistoria.Text = "Seleccione una historia de la lista."
        derecha.Controls.Add(lblHistoria, 0, 0)
        derecha.Controls.Add(Titulo("Notas registradas"), 0, 1)
        ConfigurarGrid(gridNotas)
        gridNotas.Dock = DockStyle.Fill
        derecha.Controls.Add(gridNotas, 0, 2)

        Dim filaReenviar As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .AutoSize = True, .FlowDirection = FlowDirection.LeftToRight, .Margin = New Padding(0, 4, 0, 6)}
        btnReenviar.Text = "Reenviar a MinSalud"
        Estilizar(btnReenviar, False)
        btnReenviar.Enabled = False
        filaReenviar.Controls.Add(btnReenviar)
        filaReenviar.Controls.Add(New Label With {
            .Text = "Las notas PENDIENTES se envían solas cuando MinSalud acepta el RDA de la atención.",
            .ForeColor = colorGris, .AutoSize = True, .Margin = New Padding(8, 9, 0, 0)})
        derecha.Controls.Add(filaReenviar, 0, 3)

        Dim nueva As New GroupBox With {.Text = "Nueva nota aclaratoria", .Dock = DockStyle.Fill, .Padding = New Padding(10, 6, 10, 8)}
        Dim tablaNueva As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 3}
        tablaNueva.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 92))
        tablaNueva.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        tablaNueva.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tablaNueva.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        tablaNueva.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tablaNueva.Controls.Add(New Label With {.Text = "Motivo *", .AutoSize = True, .Margin = New Padding(0, 7, 0, 0)}, 0, 0)
        cboMotivo.DropDownStyle = ComboBoxStyle.DropDown
        cboMotivo.MaxLength = 250
        cboMotivo.Dock = DockStyle.Fill
        cboMotivo.Items.AddRange(New Object() {
            "Corrección de un dato registrado",
            "Información omitida al momento de la atención",
            "Error de transcripción",
            "Aclaración del diagnóstico",
            "Aclaración del plan de manejo o las indicaciones",
            "Resultado recibido después de la atención"})
        tablaNueva.Controls.Add(cboMotivo, 1, 0)
        tablaNueva.Controls.Add(New Label With {.Text = "Aclaración *", .AutoSize = True, .Margin = New Padding(0, 8, 0, 0)}, 0, 1)
        txtAclaracion.Multiline = True
        txtAclaracion.ScrollBars = ScrollBars.Vertical
        txtAclaracion.MaxLength = MAX_TEXTO
        txtAclaracion.Dock = DockStyle.Fill
        txtAclaracion.Margin = New Padding(3, 6, 3, 3)
        tablaNueva.Controls.Add(txtAclaracion, 1, 1)
        lblContador.AutoSize = True
        lblContador.ForeColor = colorGris
        lblContador.Anchor = AnchorStyles.Right
        tablaNueva.Controls.Add(lblContador, 1, 2)
        nueva.Controls.Add(tablaNueva)
        derecha.Controls.Add(nueva, 0, 4)

        Dim botones As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .AutoSize = True, .FlowDirection = FlowDirection.RightToLeft, .Margin = New Padding(0, 8, 0, 0)}
        btnCerrar.Text = "Cerrar"
        Estilizar(btnCerrar, False)
        btnGuardar.Text = "Firmar y guardar nota"
        Estilizar(btnGuardar, True)
        btnGuardar.Width = 190
        botones.Controls.Add(btnCerrar)
        botones.Controls.Add(btnGuardar)
        derecha.Controls.Add(botones, 0, 5)

        cuerpo.Controls.Add(izquierda, 0, 0)
        cuerpo.Controls.Add(derecha, 1, 0)
        Me.Controls.Add(cuerpo)
        Me.Controls.Add(encabezado)
        Me.CancelButton = btnCerrar
        ActualizarContador()
        HabilitarEdicion(False)
    End Sub

    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)
        If idEmpleado = "" OrElse Val(idEmpleado) <= 0 Then
            MessageBox.Show("Solo los especialistas pueden registrar notas aclaratorias, y el usuario en sesión no tiene un especialista asociado.",
                            "Notas aclaratorias", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
        If ordenInicial > 0 Then
            Dim firmante As String = DHistoriaClinica.UsuarioFirma(ordenInicial)
            If firmante = "" Then
                MessageBox.Show("La historia de la orden " & ordenInicial & " no está firmada. Mientras no esté firmada se puede corregir directamente en la historia.",
                                "Notas aclaratorias", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ElseIf firmante <> idEmpleado Then
                MessageBox.Show("Solo el médico que firmó la historia puede registrar notas aclaratorias.",
                                "Notas aclaratorias", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End If
        If ordenInicial > 0 AndAlso DHistoriaClinica.UsuarioFirma(ordenInicial) = idEmpleado Then
            txtBuscar.Text = ordenInicial.ToString()
            CargarHistorias(txtBuscar.Text, ordenInicial)
        Else
            CargarHistorias("")
        End If
    End Sub

#Region "Datos"
    Private Sub CargarHistorias(busqueda As String, Optional ordenPreferida As Integer = 0)
        Dim tabla As DataTable = If(idEmpleado = "", New DataTable(), DHistoriaClinica.ListarHistoriasFirmadas(idEmpleado, busqueda))
        gridHistorias.DataSource = tabla
        For Each nombre As String In {"id_historia", "documento"}
            If gridHistorias.Columns.Contains(nombre) Then gridHistorias.Columns(nombre).Visible = False
        Next
        Encabezados(gridHistorias, {"orden", "Orden"}, {"fecha_firma", "Firmada"}, {"paciente", "Paciente"}, {"notas", "Notas"})
        If gridHistorias.Columns.Contains("fecha_firma") Then gridHistorias.Columns("fecha_firma").DefaultCellStyle.Format = "dd/MM/yyyy HH:mm"
        If gridHistorias.Columns.Contains("paciente") Then gridHistorias.Columns("paciente").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        lblSinHistorias.Visible = tabla.Rows.Count = 0
        gridHistorias.Visible = tabla.Rows.Count > 0
        If tabla.Rows.Count > 0 Then
            Dim filaElegida As Integer = 0
            For i As Integer = 0 To tabla.Rows.Count - 1
                If Convert.ToInt32(tabla.Rows(i)("orden")) = ordenPreferida Then filaElegida = i : Exit For
            Next
            gridHistorias.ClearSelection()
            gridHistorias.CurrentCell = gridHistorias.Rows(filaElegida).Cells(gridHistorias.Columns("orden").Index)
            gridHistorias.Rows(filaElegida).Selected = True
            SeleccionarHistoria()
        Else
            ordenActual = 0
            lblHistoria.Text = "Seleccione una historia de la lista."
            gridNotas.DataSource = Nothing
            HabilitarEdicion(False)
        End If
    End Sub

    Private Sub SeleccionarHistoria()
        If gridHistorias.CurrentRow Is Nothing Then Return
        Dim fila As DataRowView = TryCast(gridHistorias.CurrentRow.DataBoundItem, DataRowView)
        If fila Is Nothing Then Return
        ordenActual = Convert.ToInt32(fila("orden"))
        Dim fecha As String = If(IsDBNull(fila("fecha_firma")), "", Convert.ToDateTime(fila("fecha_firma")).ToString("dd/MM/yyyy HH:mm"))
        lblHistoria.Text = "Orden " & ordenActual & " · " & fila("paciente").ToString() &
                           If(fila("documento").ToString().Trim() <> "", " (" & fila("documento").ToString().Trim() & ")", "") &
                           Environment.NewLine & "Firmada el " & fecha
        CargarNotas()
        HabilitarEdicion(True)
    End Sub

    Private Sub CargarNotas()
        If ordenActual <= 0 Then Return
        Dim tabla As DataTable = DHistoriaClinica.ListarNotas(ordenActual)
        gridNotas.DataSource = tabla
        If gridNotas.Columns.Contains("id") Then gridNotas.Columns("id").Visible = False
        Encabezados(gridNotas, {"fecha_hora", "Fecha"}, {"motivo", "Motivo"}, {"texto", "Aclaración"}, {"rda_estado", "MinSalud"})
        If gridNotas.Columns.Contains("fecha_hora") Then gridNotas.Columns("fecha_hora").DefaultCellStyle.Format = "dd/MM/yyyy HH:mm"
        If gridNotas.Columns.Contains("texto") Then
            gridNotas.Columns("texto").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            gridNotas.Columns("texto").DefaultCellStyle.WrapMode = DataGridViewTriState.True
        End If
        If gridNotas.Columns.Contains("motivo") Then gridNotas.Columns("motivo").Width = 190
        gridNotas.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        ActualizarBotonReenviar()
    End Sub

    Private Function EstadoNotaSeleccionada() As String
        If gridNotas.CurrentRow Is Nothing OrElse Not gridNotas.Columns.Contains("rda_estado") Then Return ""
        Dim v As Object = gridNotas.CurrentRow.Cells("rda_estado").Value
        Return If(v Is Nothing OrElse IsDBNull(v), "", v.ToString().ToUpperInvariant())
    End Function

    Private Sub ActualizarBotonReenviar()
        Dim estado As String = EstadoNotaSeleccionada()
        btnReenviar.Enabled = Not enviando AndAlso (estado = "PENDIENTE" OrElse estado = "ERROR")
    End Sub
#End Region

#Region "Acciones"
    Private Sub txtBuscar_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBuscar.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            CargarHistorias(txtBuscar.Text)
        End If
    End Sub

    Private Sub gridHistorias_SelectionChanged(sender As Object, e As EventArgs) Handles gridHistorias.SelectionChanged
        If gridHistorias.Focused Then SeleccionarHistoria()
    End Sub

    Private Sub gridNotas_SelectionChanged(sender As Object, e As EventArgs) Handles gridNotas.SelectionChanged
        ActualizarBotonReenviar()
    End Sub

    Private Sub gridNotas_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles gridNotas.CellFormatting
        If e.ColumnIndex < 0 OrElse gridNotas.Columns(e.ColumnIndex).Name <> "rda_estado" Then Return
        Dim estado As String = If(e.Value Is Nothing OrElse IsDBNull(e.Value), "", e.Value.ToString().ToUpperInvariant())
        Select Case estado
            Case "ENVIADA" : e.Value = "Enviada" : e.CellStyle.ForeColor = colorVerde
            Case "ERROR" : e.Value = "Con error" : e.CellStyle.ForeColor = colorRojo
            Case "PENDIENTE" : e.Value = "Pendiente" : e.CellStyle.ForeColor = colorNaranja
            Case Else : e.Value = "Sin enviar" : e.CellStyle.ForeColor = colorGris
        End Select
        e.FormattingApplied = True
    End Sub

    Private Sub txtAclaracion_TextChanged(sender As Object, e As EventArgs) Handles txtAclaracion.TextChanged
        ActualizarContador()
    End Sub

    Private Async Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        If ordenActual <= 0 Then Return
        Dim motivo As String = cboMotivo.Text.Trim()
        Dim texto As String = txtAclaracion.Text.Trim()
        If motivo = "" Then
            MessageBox.Show("Indique el motivo de la nota aclaratoria.", "Notas aclaratorias", MessageBoxButtons.OK, MessageBoxIcon.Information)
            cboMotivo.Focus() : Return
        End If
        If texto.Length < 10 Then
            MessageBox.Show("Escriba la aclaración (mínimo 10 caracteres).", "Notas aclaratorias", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtAclaracion.Focus() : Return
        End If
        If DHistoriaClinica.UsuarioFirma(ordenActual) <> idEmpleado Then
            MessageBox.Show("Solo el médico que firmó la historia puede registrar notas aclaratorias.", "Notas aclaratorias", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If MessageBox.Show("La nota quedará firmada a su nombre con la fecha y hora actuales, y no se podrá modificar ni borrar." &
                           Environment.NewLine & Environment.NewLine & "¿Desea guardarla?",
                           "Confirmar nota aclaratoria", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then
            Return
        End If

        Dim idNota As Integer
        Try
            idNota = DHistoriaClinica.GuardarNotaAclaratoria(ordenActual, idEmpleado, motivo, texto)
        Catch ex As Exception
            MessageBox.Show("No se pudo guardar la nota: " & ex.Message, "Notas aclaratorias", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try
        cboMotivo.Text = ""
        txtAclaracion.Clear()
        CargarNotas()
        RefrescarConteoHistoria()
        Await Enviar(idNota)
    End Sub

    Private Async Sub btnReenviar_Click(sender As Object, e As EventArgs) Handles btnReenviar.Click
        If gridNotas.CurrentRow Is Nothing Then Return
        Await Enviar(Convert.ToInt32(gridNotas.CurrentRow.Cells("id").Value))
    End Sub

    Private Async Function Enviar(idNota As Integer) As Task
        enviando = True
        ActualizarBotonReenviar()
        Dim toast As New frmToastRDA("Nota aclaratoria")
        toast.Show()
        Try
            Await DRDANotaAclaratoria.EnviarAsync(idNota, Sub(m) toast.ActualizarEstado(m))
        Catch
            ' El detalle queda en el historial de envíos RDA.
        End Try
        enviando = False
        If Not Me.IsDisposed Then CargarNotas()
    End Function

    Private Sub RefrescarConteoHistoria()
        If gridHistorias.CurrentRow Is Nothing OrElse Not gridHistorias.Columns.Contains("notas") Then Return
        Dim celda As DataGridViewCell = gridHistorias.CurrentRow.Cells("notas")
        celda.Value = CLng(Val(Convert.ToString(celda.Value))) + 1
    End Sub

    Private Sub btnCerrar_Click(sender As Object, e As EventArgs) Handles btnCerrar.Click
        Me.Close()
    End Sub
#End Region

#Region "Apariencia"
    Private Sub HabilitarEdicion(habilitar As Boolean)
        cboMotivo.Enabled = habilitar
        txtAclaracion.Enabled = habilitar
        btnGuardar.Enabled = habilitar
    End Sub

    Private Sub ActualizarContador()
        lblContador.Text = txtAclaracion.Text.Length & " / " & MAX_TEXTO & " caracteres"
    End Sub

    Private Function Titulo(texto As String) As Label
        Return New Label With {.Text = texto, .AutoSize = True, .Font = New Font("Segoe UI", 10.0!, FontStyle.Bold),
                               .ForeColor = Color.FromArgb(40, 52, 70), .Margin = New Padding(0, 2, 0, 2)}
    End Function

    Private Sub ConfigurarGrid(grid As DataGridView)
        grid.ReadOnly = True
        grid.AllowUserToAddRows = False
        grid.AllowUserToDeleteRows = False
        grid.AllowUserToResizeRows = False
        grid.MultiSelect = False
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        grid.RowHeadersVisible = False
        grid.BackgroundColor = Color.White
        grid.BorderStyle = BorderStyle.FixedSingle
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells
        grid.EnableHeadersVisualStyles = False
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(232, 239, 248)
        grid.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0!, FontStyle.Bold)
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(207, 224, 243)
        grid.DefaultCellStyle.SelectionForeColor = Color.Black
    End Sub

    Private Shared Sub Encabezados(grid As DataGridView, ParamArray pares As String()())
        For Each par As String() In pares
            If grid.Columns.Contains(par(0)) Then grid.Columns(par(0)).HeaderText = par(1)
        Next
    End Sub

    Private Sub Estilizar(boton As Button, principal As Boolean)
        boton.FlatStyle = FlatStyle.Flat
        boton.Height = 34
        If boton.Width < 150 Then boton.Width = 170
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

    Private Declare Unicode Function SendMessage Lib "user32" Alias "SendMessageW" (hWnd As IntPtr, msg As Integer, wParam As IntPtr, lParam As String) As IntPtr
    Private Shared Sub SetCueBanner(caja As TextBox, texto As String)
        Try
            SendMessage(caja.Handle, &H1501, New IntPtr(1), texto) ' EM_SETCUEBANNER
        Catch
        End Try
    End Sub
#End Region
End Class
