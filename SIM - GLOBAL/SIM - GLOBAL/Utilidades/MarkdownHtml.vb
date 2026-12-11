Imports System.Collections.Generic
Imports System.Net
Imports System.Text
Imports System.Text.RegularExpressions

Namespace Utilidades
    ''' <summary>
    ''' Convertidor pequeño de Markdown a HTML para el manual de usuario (frmAyuda).
    ''' Soporta solo lo que usa el manual: títulos (#..####), párrafos, negrilla, cursiva,
    ''' código, enlaces, listas (con viñetas y numeradas, con sangría), tablas, citas (&gt;),
    ''' bloques de código (```) y líneas horizontales (---). Los comentarios HTML se omiten.
    ''' No usa librerías externas.
    ''' </summary>
    Public Module MarkdownHtml

        Private Class NivelLista
            Public Sangria As Integer
            Public Etiqueta As String
        End Class

        ''' <summary>Convierte el texto Markdown en el CUERPO html (sin &lt;html&gt; ni estilos).</summary>
        Public Function Convertir(markdown As String) As String
            Dim lineas As String() = (If(markdown, "")).Replace(vbCrLf, vbLf).Replace(vbCr, vbLf).Split(ChrW(10))
            Dim html As New StringBuilder()
            Dim parrafo As New List(Of String)()
            Dim listas As New List(Of NivelLista)()
            Dim i As Integer = 0

            Dim cerrarParrafo = Sub()
                                    If parrafo.Count > 0 Then
                                        html.Append("<p>").Append(Inline(String.Join(" ", parrafo))).Append("</p>").Append(vbLf)
                                        parrafo.Clear()
                                    End If
                                End Sub
            Dim cerrarListas = Sub(hastaSangria As Integer)
                                   While listas.Count > 0 AndAlso listas(listas.Count - 1).Sangria >= hastaSangria
                                       html.Append("</li></").Append(listas(listas.Count - 1).Etiqueta).Append(">").Append(vbLf)
                                       listas.RemoveAt(listas.Count - 1)
                                   End While
                               End Sub

            While i < lineas.Length
                Dim linea As String = lineas(i)
                Dim recortada As String = linea.Trim()

                ' Comentarios HTML (pueden ocupar varias líneas)
                If recortada.StartsWith("<!--") Then
                    While i < lineas.Length AndAlso Not lineas(i).Contains("-->")
                        i += 1
                    End While
                    i += 1
                    Continue While
                End If

                ' Bloque de código
                If recortada.StartsWith("```") Then
                    cerrarParrafo() : cerrarListas(0)
                    i += 1
                    html.Append("<pre><code>")
                    While i < lineas.Length AndAlso Not lineas(i).Trim().StartsWith("```")
                        html.Append(WebUtility.HtmlEncode(lineas(i))).Append(vbLf)
                        i += 1
                    End While
                    html.Append("</code></pre>").Append(vbLf)
                    i += 1
                    Continue While
                End If

                ' Línea vacía
                If recortada = "" Then
                    cerrarParrafo()
                    ' Una lista sigue si la próxima línea no vacía es otro elemento o está sangrada
                    Dim j As Integer = i + 1
                    While j < lineas.Length AndAlso lineas(j).Trim() = ""
                        j += 1
                    End While
                    If listas.Count > 0 AndAlso (j >= lineas.Length OrElse Not (EsElementoLista(lineas(j)) OrElse lineas(j).StartsWith("  "))) Then
                        cerrarListas(0)
                    End If
                    i += 1
                    Continue While
                End If

                ' Título
                Dim mTitulo As Match = Regex.Match(linea, "^(#{1,4})\s+(.*)$")
                If mTitulo.Success Then
                    cerrarParrafo() : cerrarListas(0)
                    Dim nivel As Integer = mTitulo.Groups(1).Value.Length
                    Dim texto As String = mTitulo.Groups(2).Value.Trim()
                    html.Append("<h").Append(nivel).Append(" id=""").Append(Slug(texto)).Append(""">").Append(Inline(texto)).Append("</h").Append(nivel).Append(">").Append(vbLf)
                    i += 1
                    Continue While
                End If

                ' Línea horizontal
                If Regex.IsMatch(recortada, "^-{3,}$") Then
                    cerrarParrafo() : cerrarListas(0)
                    html.Append("<hr>").Append(vbLf)
                    i += 1
                    Continue While
                End If

                ' Tabla: fila con | y la siguiente es el separador |---|
                If recortada.StartsWith("|") AndAlso i + 1 < lineas.Length AndAlso Regex.IsMatch(lineas(i + 1).Trim(), "^\|?\s*:?-{2,}") Then
                    cerrarParrafo() : cerrarListas(0)
                    html.Append("<table><thead><tr>")
                    For Each celda As String In Celdas(recortada)
                        html.Append("<th>").Append(Inline(celda)).Append("</th>")
                    Next
                    html.Append("</tr></thead><tbody>").Append(vbLf)
                    i += 2
                    While i < lineas.Length AndAlso lineas(i).Trim().StartsWith("|")
                        html.Append("<tr>")
                        For Each celda As String In Celdas(lineas(i).Trim())
                            html.Append("<td>").Append(Inline(celda)).Append("</td>")
                        Next
                        html.Append("</tr>").Append(vbLf)
                        i += 1
                    End While
                    html.Append("</tbody></table>").Append(vbLf)
                    Continue While
                End If

                ' Cita / nota
                If recortada.StartsWith(">") Then
                    cerrarParrafo() : cerrarListas(0)
                    Dim partes As New List(Of String)()
                    While i < lineas.Length AndAlso lineas(i).Trim().StartsWith(">")
                        partes.Add(Inline(lineas(i).Trim().Substring(1).Trim()))
                        i += 1
                    End While
                    html.Append("<blockquote>").Append(String.Join("<br>", partes)).Append("</blockquote>").Append(vbLf)
                    Continue While
                End If

                ' Elemento de lista
                Dim mLista As Match = Regex.Match(linea, "^(\s*)([-*]|\d+\.)\s+(.*)$")
                If mLista.Success Then
                    cerrarParrafo()
                    Dim sangria As Integer = mLista.Groups(1).Value.Replace(vbTab, "    ").Length
                    Dim etiqueta As String = If(mLista.Groups(2).Value.EndsWith("."), "ol", "ul")
                    Dim texto As String = Inline(mLista.Groups(3).Value)
                    If listas.Count = 0 OrElse sangria > listas(listas.Count - 1).Sangria Then
                        listas.Add(New NivelLista With {.Sangria = sangria, .Etiqueta = etiqueta})
                        html.Append("<").Append(etiqueta).Append("><li>").Append(texto)
                    Else
                        cerrarListas(sangria + 1)
                        If listas.Count > 0 AndAlso listas(listas.Count - 1).Etiqueta = etiqueta Then
                            html.Append("</li><li>").Append(texto)
                        Else
                            cerrarListas(0)
                            listas.Add(New NivelLista With {.Sangria = sangria, .Etiqueta = etiqueta})
                            html.Append("<").Append(etiqueta).Append("><li>").Append(texto)
                        End If
                    End If
                    i += 1
                    Continue While
                End If

                ' Continuación de un elemento de lista (línea sangrada)
                If listas.Count > 0 AndAlso linea.StartsWith("  ") Then
                    html.Append("<br>").Append(Inline(recortada))
                    i += 1
                    Continue While
                End If

                ' Texto normal
                cerrarListas(0)
                parrafo.Add(recortada)
                i += 1
            End While
            cerrarParrafo()
            cerrarListas(0)
            Return html.ToString()
        End Function

        Private Function EsElementoLista(linea As String) As Boolean
            Return Regex.IsMatch(linea, "^\s*([-*]|\d+\.)\s+")
        End Function

        Private Function Celdas(fila As String) As List(Of String)
            Dim texto As String = fila.Trim()
            If texto.StartsWith("|") Then texto = texto.Substring(1)
            If texto.EndsWith("|") Then texto = texto.Substring(0, texto.Length - 1)
            Dim resultado As New List(Of String)()
            For Each c As String In texto.Split("|"c)
                resultado.Add(c.Trim())
            Next
            Return resultado
        End Function

        ''' <summary>Formato dentro de una línea: código, negrilla, cursiva y enlaces.</summary>
        Public Function Inline(texto As String) As String
            Dim codigos As New List(Of String)()
            Dim t As String = Regex.Replace(texto, "`([^`]+)`",
                Function(m As Match)
                    codigos.Add("<code>" & WebUtility.HtmlEncode(m.Groups(1).Value) & "</code>")
                    Return ChrW(1) & (codigos.Count - 1).ToString() & ChrW(2)
                End Function)
            t = WebUtility.HtmlEncode(t)
            t = Regex.Replace(t, "\*\*(.+?)\*\*", "<strong>$1</strong>")
            t = Regex.Replace(t, "(?<![\w*])\*(?!\s)(.+?)(?<!\s)\*(?![\w*])", "<em>$1</em>")
            t = Regex.Replace(t, "\[([^\]]+)\]\(([^)\s]+)\)",
                Function(m As Match)
                    Return "<a href=""" & m.Groups(2).Value.Replace("""", "") & """>" & m.Groups(1).Value & "</a>"
                End Function)
            t = Regex.Replace(t, ChrW(1) & "(\d+)" & ChrW(2), Function(m As Match) codigos(CInt(m.Groups(1).Value)))
            Return t
        End Function

        ''' <summary>Identificador para anclas: minúsculas, sin tildes, guiones.</summary>
        Public Function Slug(texto As String) As String
            Dim normal As String = texto.ToLowerInvariant().Normalize(NormalizationForm.FormD)
            Dim sb As New StringBuilder()
            For Each c As Char In normal
                Dim cat = Globalization.CharUnicodeInfo.GetUnicodeCategory(c)
                If cat = Globalization.UnicodeCategory.NonSpacingMark Then Continue For
                If Char.IsLetterOrDigit(c) Then
                    sb.Append(c)
                ElseIf sb.Length > 0 AndAlso sb(sb.Length - 1) <> "-"c Then
                    sb.Append("-"c)
                End If
            Next
            Return sb.ToString().Trim("-"c)
        End Function

        ''' <summary>Documento HTML completo con el estilo del SIM, listo para el WebBrowser.</summary>
        Public Function Documento(titulo As String, cuerpoHtml As String) As String
            Return "<!DOCTYPE html><html><head><meta charset=""utf-8""><meta http-equiv=""X-UA-Compatible"" content=""IE=edge"">" &
                   "<title>" & WebUtility.HtmlEncode(titulo) & "</title><style>" &
                   "body{font-family:'Segoe UI',Tahoma,sans-serif;font-size:14px;color:#1b2533;margin:0;padding:24px 32px 48px;line-height:1.55;background:#ffffff}" &
                   "h1{font-size:24px;color:#00548f;margin:0 0 12px;padding-bottom:8px;border-bottom:2px solid #dce8f5}" &
                   "h2{font-size:18px;color:#00548f;margin:28px 0 8px}h3{font-size:15px;margin:20px 0 6px}h4{font-size:14px;margin:16px 0 4px}" &
                   "p{margin:0 0 10px;max-width:900px}ul,ol{margin:0 0 12px;padding-left:24px}li{margin:3px 0}" &
                   "table{border-collapse:collapse;margin:8px 0 16px;width:100%;max-width:1000px}" &
                   "th{background:#e8f0fa;color:#00548f;text-align:left;font-weight:600}th,td{border:1px solid #d3dce8;padding:6px 10px;vertical-align:top}" &
                   "tr:nth-child(even) td{background:#f7f9fc}" &
                   "blockquote{margin:12px 0 16px;padding:10px 14px;background:#fff7e8;border:1px solid #f1dfbd;border-radius:4px;max-width:900px}" &
                   "code{font-family:Consolas,monospace;background:#f1f4f8;padding:1px 4px;border-radius:3px}" &
                   "pre{background:#f1f4f8;padding:10px 12px;border-radius:4px;overflow:auto}pre code{background:none;padding:0}" &
                   "hr{border:0;border-top:1px solid #d3dce8;margin:20px 0}a{color:#00548f}" &
                   "</style></head><body>" & cuerpoHtml & "</body></html>"
        End Function
    End Module
End Namespace
