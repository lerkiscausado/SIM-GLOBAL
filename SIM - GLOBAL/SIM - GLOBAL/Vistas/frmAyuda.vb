Imports System.Drawing
Imports System.IO
Imports System.Linq
Imports System.Reflection
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Windows.Forms
Imports SIM___GLOBAL.Utilidades

''' <summary>
''' Ayuda de Producto: manual de usuario del SIM dentro del programa.
'''
''' El manual son archivos Markdown en Documentacion/manual/ (raíz de la solución), que van
''' DENTRO de esta DLL como recursos incrustados (nombre lógico "SIM.Manual.&lt;archivo&gt;.md",
''' ver SIM - GLOBAL.vbproj). Cada capítulo empieza con un comentario de metadatos:
'''
'''   &lt;!-- seccion: ARCHIVO | orden: 20 | pantallas: frmHistoria, frmHistoriaGL --&gt;
'''
''' "pantallas" permite abrir el capítulo de la pantalla activa (F1 en cualquier formulario,
''' ver EstiloSIM) con frmAyuda.Mostrar(nombreFormulario).
''' Formulario autocontenido (sin .Designer.vb).
''' </summary>
Public Class frmAyuda
    Inherits System.Windows.Forms.Form

    Private Class Capitulo
        Public Archivo As String
        Public Titulo As String
        Public Seccion As String
        Public Orden As Integer
        Public Pantallas As New List(Of String)()
        Public Markdown As String
        Public TextoPlano As String
        Public ReadOnly Property Clave As String
            Get
                Return Path.GetFileNameWithoutExtension(Archivo).ToLowerInvariant()
            End Get
        End Property
    End Class

    Private Shared ReadOnly OrdenSecciones As String() = {"INICIO", "ARCHIVO", "ADMINISTRACIÓN", "CONTABLE", "CONFIGURACIÓN", "AYUDA"}
    Private Shared _capitulos As List(Of Capitulo)
    Private Shared _instancia As frmAyuda

    Private ReadOnly colorAzul As Color = Color.FromArgb(0, 84, 147)
    Private ReadOnly colorFondo As Color = Color.FromArgb(244, 247, 251)

    Private WithEvents txtBuscar As New TextBox()
    Private WithEvents arbol As New TreeView()
    Private WithEvents visor As New WebBrowser()
    Private WithEvents btnInicio As New Button()
    Private WithEvents btnImprimir As New Button()
    Private WithEvents btnSoporte As New Button()
    Private lblResultados As New Label()
    Private terminoBusqueda As String = ""
    Private cambiandoSeleccion As Boolean = False

    ''' <summary>Abre la ayuda (una sola ventana) en el capítulo de la pantalla indicada, o en el inicio.</summary>
    Public Shared Sub Mostrar(Optional nombrePantalla As String = Nothing)
        If _instancia Is Nothing OrElse _instancia.IsDisposed Then
            _instancia = New frmAyuda()
            _instancia.Show()
        Else
            If _instancia.WindowState = FormWindowState.Minimized Then _instancia.WindowState = FormWindowState.Normal
            _instancia.Activate()
        End If
        Dim cap As Capitulo = Nothing
        If Not String.IsNullOrWhiteSpace(nombrePantalla) Then
            cap = Capitulos().FirstOrDefault(Function(c) c.Pantallas.Any(Function(p) String.Equals(p, nombrePantalla, StringComparison.OrdinalIgnoreCase)))
        End If
        If cap IsNot Nothing Then _instancia.MostrarCapitulo(cap) Else _instancia.MostrarInicio()
    End Sub

    ''' <summary>Abre la ayuda en un capítulo por su archivo (sin extensión), p. ej. "90-preguntas-frecuentes".</summary>
    Public Shared Sub AbrirCapitulo(clave As String)
        Mostrar()
        Dim cap As Capitulo = Capitulos().FirstOrDefault(Function(c) c.Clave = clave.ToLowerInvariant())
        If cap IsNot Nothing Then _instancia.MostrarCapitulo(cap)
    End Sub

    Public Sub New()
        Me.Text = "Ayuda de Producto - SIM"
        Me.Tag = "SinEstiloSIM"   ' tiene su propio encabezado
        Me.Size = New Size(1200, 780)
        Me.MinimumSize = New Size(860, 560)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = colorFondo
        Me.Font = New Font("Segoe UI", 9.75!)
        Me.KeyPreview = True

        ' Encabezado
        Dim encabezado As New Panel With {.Dock = DockStyle.Top, .Height = 58, .BackColor = colorAzul}
        encabezado.Controls.Add(New Label With {.Text = "Manual de usuario del SIM", .ForeColor = Color.White,
                                                .Font = New Font("Segoe UI", 14.0!, FontStyle.Bold), .AutoSize = True, .Location = New Point(18, 6)})
        encabezado.Controls.Add(New Label With {.Text = VersionTexto() & "  ·  Busque un tema a la izquierda o pulse F1 en cualquier pantalla para ver su ayuda.",
                                                .ForeColor = Color.FromArgb(214, 228, 245), .AutoSize = True, .Location = New Point(20, 34)})

        ' Barra de botones (derecha del encabezado)
        Dim barra As New FlowLayoutPanel With {.Dock = DockStyle.Right, .Width = 380, .FlowDirection = FlowDirection.RightToLeft,
                                               .Padding = New Padding(0, 12, 12, 0), .BackColor = colorAzul}
        For Each b As Button In {btnSoporte, btnImprimir, btnInicio}
            b.FlatStyle = FlatStyle.Flat
            b.FlatAppearance.BorderColor = Color.White
            b.ForeColor = Color.White
            b.BackColor = colorAzul
            b.Height = 32
            b.AutoSize = True
            b.Margin = New Padding(6, 0, 0, 0)
            b.Cursor = Cursors.Hand
            barra.Controls.Add(b)
        Next
        btnInicio.Text = "Inicio"
        btnImprimir.Text = "Imprimir / PDF"
        btnSoporte.Text = "Soporte técnico"
        encabezado.Controls.Add(barra)

        ' Panel izquierdo: búsqueda + índice
        Dim izquierdo As New Panel With {.Dock = DockStyle.Left, .Width = 320, .Padding = New Padding(12), .BackColor = Color.White}
        Dim lblBuscar As New Label With {.Text = "Buscar en el manual", .Dock = DockStyle.Top, .Height = 22, .ForeColor = Color.FromArgb(74, 90, 112)}
        txtBuscar.Dock = DockStyle.Top
        txtBuscar.Font = New Font("Segoe UI", 11.0!)
        lblResultados.Dock = DockStyle.Top
        lblResultados.Height = 26
        lblResultados.ForeColor = Color.FromArgb(107, 122, 144)
        lblResultados.TextAlign = ContentAlignment.MiddleLeft
        arbol.Dock = DockStyle.Fill
        arbol.BorderStyle = BorderStyle.None
        arbol.HideSelection = False
        arbol.FullRowSelect = True
        arbol.ShowLines = False
        arbol.ItemHeight = 26
        arbol.Font = New Font("Segoe UI", 10.0!)
        izquierdo.Controls.Add(arbol)
        izquierdo.Controls.Add(lblResultados)
        izquierdo.Controls.Add(txtBuscar)
        izquierdo.Controls.Add(lblBuscar)

        Dim separador As New Panel With {.Dock = DockStyle.Left, .Width = 1, .BackColor = Color.FromArgb(211, 220, 232)}

        visor.Dock = DockStyle.Fill
        visor.IsWebBrowserContextMenuEnabled = False
        visor.AllowWebBrowserDrop = False
        visor.ScriptErrorsSuppressed = True
        visor.WebBrowserShortcutsEnabled = True

        Me.Controls.Add(visor)
        Me.Controls.Add(separador)
        Me.Controls.Add(izquierdo)
        Me.Controls.Add(encabezado)

        LlenarArbol()
        MostrarInicio()
    End Sub

#Region "Carga del manual"
    Private Shared Function Capitulos() As List(Of Capitulo)
        If _capitulos IsNot Nothing Then Return _capitulos
        Dim lista As New List(Of Capitulo)()
        Dim ensamblado As Assembly = GetType(frmAyuda).Assembly
        For Each nombre As String In ensamblado.GetManifestResourceNames()
            If Not nombre.StartsWith("SIM.Manual.", StringComparison.OrdinalIgnoreCase) OrElse
               Not nombre.EndsWith(".md", StringComparison.OrdinalIgnoreCase) Then Continue For
            Dim texto As String
            Using flujo As Stream = ensamblado.GetManifestResourceStream(nombre)
                Using lector As New StreamReader(flujo, Encoding.UTF8, True)
                    texto = lector.ReadToEnd()
                End Using
            End Using
            Dim cap As New Capitulo With {.Archivo = nombre.Substring("SIM.Manual.".Length), .Markdown = texto, .Seccion = "INICIO", .Orden = 999}
            Dim meta As Match = Regex.Match(texto, "<!--(.*?)-->", RegexOptions.Singleline)
            If meta.Success Then
                For Each parte As String In meta.Groups(1).Value.Split("|"c)
                    Dim kv As String() = parte.Split(New Char() {":"c}, 2)
                    If kv.Length < 2 Then Continue For
                    Dim valor As String = kv(1).Trim()
                    Select Case kv(0).Trim().ToLowerInvariant()
                        Case "seccion" : cap.Seccion = valor.ToUpperInvariant()
                        Case "orden" : Integer.TryParse(valor, cap.Orden)
                        Case "pantallas" : cap.Pantallas.AddRange(valor.Split(","c).Select(Function(p) p.Trim()).Where(Function(p) p <> ""))
                    End Select
                Next
            End If
            Dim titulo As Match = Regex.Match(texto, "^#\s+(.+)$", RegexOptions.Multiline)
            cap.Titulo = If(titulo.Success, titulo.Groups(1).Value.Trim(), Path.GetFileNameWithoutExtension(cap.Archivo))
            cap.TextoPlano = SinTildes(Regex.Replace(texto, "<!--.*?-->|[#*`|>\[\]()]", " ", RegexOptions.Singleline)).ToLowerInvariant()
            lista.Add(cap)
        Next
        _capitulos = lista.OrderBy(Function(c) PosicionSeccion(c.Seccion)).ThenBy(Function(c) c.Orden).ThenBy(Function(c) c.Titulo).ToList()
        Return _capitulos
    End Function

    Private Shared Function PosicionSeccion(seccion As String) As Integer
        Dim i As Integer = Array.IndexOf(OrdenSecciones, seccion)
        Return If(i < 0, OrdenSecciones.Length, i)
    End Function

    Private Shared Function SinTildes(texto As String) As String
        Dim normal As String = texto.Normalize(NormalizationForm.FormD)
        Dim sb As New StringBuilder(normal.Length)
        For Each c As Char In normal
            If Globalization.CharUnicodeInfo.GetUnicodeCategory(c) <> Globalization.UnicodeCategory.NonSpacingMark Then sb.Append(c)
        Next
        Return sb.ToString().Normalize(NormalizationForm.FormC)
    End Function

    Private Shared Function VersionTexto() As String
        Try
            Dim ens As Assembly = If(Assembly.GetEntryAssembly(), Assembly.GetExecutingAssembly())
            Dim v As Version = ens.GetName().Version
            Return "Versión " & v.Major & "." & v.Minor & "." & v.Build
        Catch
            Return "SIM"
        End Try
    End Function
#End Region

#Region "Índice y búsqueda"
    Private Sub LlenarArbol()
        arbol.BeginUpdate()
        arbol.Nodes.Clear()
        Dim termino As String = SinTildes(terminoBusqueda.Trim()).ToLowerInvariant()
        Dim total As Integer = 0
        For Each grupo In Capitulos().GroupBy(Function(c) c.Seccion)
            Dim nodoSeccion As TreeNode = Nothing
            For Each cap As Capitulo In grupo
                Dim coincidencias As Integer = 0
                If termino <> "" Then
                    coincidencias = Regex.Matches(cap.TextoPlano, Regex.Escape(termino)).Count
                    If coincidencias = 0 Then Continue For
                End If
                If nodoSeccion Is Nothing Then
                    nodoSeccion = arbol.Nodes.Add(NombreSeccion(grupo.Key))
                    nodoSeccion.NodeFont = New Font("Segoe UI", 9.0!, FontStyle.Bold)
                    nodoSeccion.ForeColor = colorAzul
                End If
                Dim nodo As TreeNode = nodoSeccion.Nodes.Add(cap.Titulo & If(termino <> "", "  (" & coincidencias & ")", ""))
                nodo.Tag = cap
                total += 1
            Next
        Next
        arbol.ExpandAll()
        arbol.EndUpdate()
        If arbol.Nodes.Count > 0 Then arbol.Nodes(0).EnsureVisible()
        lblResultados.Text = If(termino = "", Capitulos().Count & " temas", If(total = 0, "Sin resultados para """ & terminoBusqueda.Trim() & """", total & " temas con """ & terminoBusqueda.Trim() & """"))
    End Sub

    Private Shared Function NombreSeccion(seccion As String) As String
        Select Case seccion
            Case "INICIO" : Return "Primeros pasos"
            Case "ARCHIVO" : Return "Archivo"
            Case "ADMINISTRACIÓN" : Return "Administración"
            Case "CONTABLE" : Return "Contable"
            Case "CONFIGURACIÓN" : Return "Configuración"
            Case "AYUDA" : Return "Ayuda y soporte"
            Case Else : Return seccion
        End Select
    End Function

    Private Sub txtBuscar_TextChanged(sender As Object, e As EventArgs) Handles txtBuscar.TextChanged
        terminoBusqueda = txtBuscar.Text
        LlenarArbol()
    End Sub

    Private Sub txtBuscar_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBuscar.KeyDown
        ' Enter: abre el primer resultado
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            For Each seccion As TreeNode In arbol.Nodes
                If seccion.Nodes.Count > 0 Then
                    arbol.SelectedNode = seccion.Nodes(0)
                    Exit For
                End If
            Next
        End If
    End Sub

    Private Sub arbol_AfterSelect(sender As Object, e As TreeViewEventArgs) Handles arbol.AfterSelect
        If cambiandoSeleccion Then Return
        Dim cap As Capitulo = TryCast(e.Node.Tag, Capitulo)
        If cap IsNot Nothing Then MostrarCapitulo(cap)
    End Sub
#End Region

#Region "Visor"
    Private Sub MostrarCapitulo(cap As Capitulo)
        Dim cuerpo As String = MarkdownHtml.Convertir(cap.Markdown)
        If terminoBusqueda.Trim() <> "" Then cuerpo = Resaltar(cuerpo, terminoBusqueda.Trim())
        visor.DocumentText = MarkdownHtml.Documento(cap.Titulo, cuerpo)
        Me.Text = cap.Titulo & " - Ayuda de Producto - SIM"
        ' Seleccionar el nodo del capítulo sin volver a disparar la carga
        For Each seccion As TreeNode In arbol.Nodes
            For Each nodo As TreeNode In seccion.Nodes
                If nodo.Tag Is cap AndAlso arbol.SelectedNode IsNot nodo Then
                    cambiandoSeleccion = True
                    arbol.SelectedNode = nodo
                    cambiandoSeleccion = False
                End If
            Next
        Next
    End Sub

    ''' <summary>Página de inicio: índice de todos los capítulos agrupados por sección.</summary>
    Private Sub MostrarInicio()
        Dim md As New StringBuilder()
        md.AppendLine("# Manual de usuario del SIM")
        md.AppendLine()
        md.AppendLine("Bienvenido a la ayuda del **SIM – Sistema Integrado Médico** (" & VersionTexto() & "). Elija un tema o escriba en **Buscar en el manual**. Desde cualquier pantalla del SIM puede pulsar **F1** para abrir directamente su ayuda.")
        md.AppendLine()
        For Each grupo In Capitulos().GroupBy(Function(c) c.Seccion)
            md.AppendLine("## " & NombreSeccion(grupo.Key))
            md.AppendLine()
            For Each cap As Capitulo In grupo
                md.AppendLine("- [" & cap.Titulo & "](cap:" & cap.Clave & ")")
            Next
            md.AppendLine()
        Next
        If Capitulos().Count = 0 Then
            md.AppendLine("> No se encontraron capítulos del manual en esta versión del programa. Comuníquese con soporte técnico.")
        End If
        visor.DocumentText = MarkdownHtml.Documento("Inicio", MarkdownHtml.Convertir(md.ToString()))
        Me.Text = "Ayuda de Producto - SIM"
        arbol.SelectedNode = Nothing
    End Sub

    ''' <summary>Resalta el término buscado en el texto (no dentro de las etiquetas html).</summary>
    Private Shared Function Resaltar(html As String, termino As String) As String
        Dim patron As String = "(?<=>[^<]*)(" & Regex.Escape(Net.WebUtility.HtmlEncode(termino)) & ")(?=[^>]*(<|$))"
        Return Regex.Replace(html, patron, "<mark>$1</mark>", RegexOptions.IgnoreCase)
    End Function

    ''' <summary>Enlaces: "cap:clave" abre otro capítulo; web y correo se abren fuera del SIM.</summary>
    Private Sub visor_Navigating(sender As Object, e As WebBrowserNavigatingEventArgs) Handles visor.Navigating
        Dim url As String = e.Url.ToString()
        If url.StartsWith("about:blank", StringComparison.OrdinalIgnoreCase) AndAlso Not url.Contains("#") Then Return
        If url.StartsWith("about:", StringComparison.OrdinalIgnoreCase) AndAlso url.Contains("#") Then Return   ' ancla interna
        e.Cancel = True
        If url.StartsWith("cap:", StringComparison.OrdinalIgnoreCase) Then
            Dim clave As String = url.Substring(4).Trim("/"c).ToLowerInvariant()
            If clave.EndsWith(".md") Then clave = clave.Substring(0, clave.Length - 3)
            Dim cap As Capitulo = Capitulos().FirstOrDefault(Function(c) c.Clave = clave)
            If cap IsNot Nothing Then MostrarCapitulo(cap)
        ElseIf url.StartsWith("http", StringComparison.OrdinalIgnoreCase) OrElse url.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase) Then
            Try
                Process.Start(url)
            Catch
            End Try
        End If
    End Sub

    Private Sub btnInicio_Click(sender As Object, e As EventArgs) Handles btnInicio.Click
        txtBuscar.Text = ""
        MostrarInicio()
    End Sub

    Private Sub btnImprimir_Click(sender As Object, e As EventArgs) Handles btnImprimir.Click
        Try
            visor.ShowPrintPreviewDialog()
        Catch ex As Exception
            MessageBox.Show("No se pudo abrir la vista de impresión: " & ex.Message, "Ayuda", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub btnSoporte_Click(sender As Object, e As EventArgs) Handles btnSoporte.Click
        Dim soporte As New frmSoporte()
        soporte.Show(Me)
    End Sub

    Private Sub frmAyuda_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then Me.Close()
        If e.Control AndAlso e.KeyCode = Keys.F Then
            txtBuscar.Focus()
            txtBuscar.SelectAll()
            e.SuppressKeyPress = True
        End If
    End Sub
#End Region
End Class
