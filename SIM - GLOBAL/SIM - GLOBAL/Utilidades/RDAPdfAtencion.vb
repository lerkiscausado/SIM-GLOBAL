Imports System.Data.Odbc
Imports System.IO
Imports System.Text
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports SIM___GLOBAL.My.Controles

Namespace Utilidades

    ''' <summary>
    ''' PDF de la atención que va en el RDA (sección "Documentos de soporte", DocumentReference
    ''' EPI). MinSalud lo muestra en su visor como el documento clínico de la atención.
    '''
    '''  - Al firmar la historia se genera el PDF REAL (el mismo reporte que se imprime,
    '''    Reportes\historia_clinica.rpt) y se guarda en rda_documentos. El RDA lo toma de ahí,
    '''    también en los reenvíos.
    '''  - Si una atención no tiene PDF guardado (historias firmadas antes de este cambio), se
    '''    envía un resumen en PDF bien formado con los datos básicos de la atención.
    ''' Tabla: Sql/rda_documentos_pdf.sql. Nunca bloquea la firma ni el envío.
    ''' </summary>
    Public Module RDAPdfAtencion

        Public Const TIPO_HISTORIA As String = "HISTORIA"
        Public UltimoError As String = ""

#Region "PDF real de la historia (Crystal Reports)"
        ''' <summary>
        ''' Genera el PDF del reporte historia_clinica.rpt para un detalle de orden, con el mismo
        ''' procedimiento que la impresión (tablas temporales por empleado). Nothing si falla.
        ''' Debe llamarse desde la pantalla (hilo de la interfaz), no en segundo plano.
        ''' </summary>
        Public Function GenerarPdfHistoriaClinica(idDetalleOrden As String, idEmpleado As String) As Byte()
            UltimoError = ""
            Dim impresion As New SIM___GLOBAL.Controles.DImpresionHistoria()
            Dim impresionDetalle As New SIM___GLOBAL.Controles.DImpresionDetalleHistoria()
            Dim funciones As New Funciones()
            Dim reporte As ReportDocument = Nothing
            Try
                impresion.EliminarHistoria(idEmpleado)
                impresionDetalle.EliminarDetalleHistoria(idEmpleado)
                funciones.ImprimirHistoria(idDetalleOrden, idEmpleado)

                Dim ruta As String = Path.Combine(Application.StartupPath, "Reportes", "historia_clinica.rpt")
                If Not File.Exists(ruta) Then
                    UltimoError = "No se encontró el reporte " & ruta
                    Return Nothing
                End If
                reporte = New ReportDocument()
                reporte.Load(ruta)
                reporte.SetParameterValue("filtro", idDetalleOrden)
                Using flujo As Stream = reporte.ExportToStream(ExportFormatType.PortableDocFormat)
                    Using memoria As New MemoryStream()
                        flujo.CopyTo(memoria)
                        Return memoria.ToArray()
                    End Using
                End Using
            Catch ex As Exception
                UltimoError = ex.Message
                Return Nothing
            Finally
                Try
                    If reporte IsNot Nothing Then reporte.Close() : reporte.Dispose()
                Catch
                End Try
                Try
                    impresion.EliminarHistoria(idEmpleado)
                    impresionDetalle.EliminarDetalleHistoria(idEmpleado)
                Catch
                End Try
            End Try
        End Function

        ''' <summary>Genera y guarda el PDF de la historia firmada. True si quedó guardado.</summary>
        Public Function GenerarYGuardarHistoria(idOrden As Integer, idDetalleOrden As Integer, idEmpleado As String) As Boolean
            Dim pdf As Byte() = GenerarPdfHistoriaClinica(idDetalleOrden.ToString(), idEmpleado)
            If pdf Is Nothing OrElse pdf.Length < 100 Then Return False
            Return GuardarPdf(idOrden, idDetalleOrden, TIPO_HISTORIA, pdf, idEmpleado)
        End Function
#End Region

#Region "Almacenamiento (rda_documentos)"
        Public Function GuardarPdf(idOrden As Integer, idDetalleOrden As Integer, tipo As String, pdf As Byte(), idEmpleado As String) As Boolean
            Try
                Using conn As OdbcConnection = ConexionODBC.Open()
                    Using cmd As New OdbcCommand("INSERT INTO rda_documentos (id_orden, id_detalle_orden, tipo, pdf, tamano, id_empleado, fecha) VALUES (?, ?, ?, ?, ?, ?, NOW())", conn)
                        cmd.Parameters.AddWithValue("?", idOrden)
                        cmd.Parameters.AddWithValue("?", idDetalleOrden)
                        cmd.Parameters.AddWithValue("?", tipo)
                        cmd.Parameters.Add("?", OdbcType.VarBinary, pdf.Length).Value = pdf
                        cmd.Parameters.AddWithValue("?", pdf.Length)
                        cmd.Parameters.AddWithValue("?", CInt(Val(idEmpleado)))
                        cmd.ExecuteNonQuery()
                    End Using
                End Using
                Return True
            Catch ex As Exception
                UltimoError = ex.Message ' p. ej. falta Sql/rda_documentos_pdf.sql
                Return False
            End Try
        End Function

        ''' <summary>Último PDF guardado de la orden (del detalle indicado si se da), en base64; "" si no hay.</summary>
        Public Function CargarPdfBase64(idOrden As Integer, Optional idDetalleOrden As Integer = 0) As String
            Try
                Using conn As OdbcConnection = ConexionODBC.Open()
                    Dim sql As String = "SELECT pdf FROM rda_documentos WHERE id_orden = ?" &
                                        If(idDetalleOrden > 0, " AND (id_detalle_orden = ? OR id_detalle_orden IS NULL OR id_detalle_orden = 0)", "") &
                                        If(idDetalleOrden > 0, " ORDER BY (id_detalle_orden = ?) DESC, id DESC", " ORDER BY id DESC") & " LIMIT 1"
                    Using cmd As New OdbcCommand(sql, conn)
                        cmd.Parameters.AddWithValue("?", idOrden)
                        If idDetalleOrden > 0 Then
                            cmd.Parameters.AddWithValue("?", idDetalleOrden)
                            cmd.Parameters.AddWithValue("?", idDetalleOrden)
                        End If
                        Dim v As Object = cmd.ExecuteScalar()
                        If v Is Nothing OrElse IsDBNull(v) Then Return ""
                        Dim bytes As Byte() = TryCast(v, Byte())
                        Return If(bytes Is Nothing OrElse bytes.Length = 0, "", Convert.ToBase64String(bytes))
                    End Using
                End Using
            Catch
                Return "" ' Sin la tabla: se usa el resumen.
            End Try
        End Function
#End Region

#Region "Resumen en PDF (cuando no hay PDF guardado)"
        ''' <summary>
        ''' PDF de una página, bien formado (tabla xref con posiciones exactas), con un título y
        ''' líneas de texto. Acepta tildes y eñes (WinAnsiEncoding). Devuelve base64.
        ''' </summary>
        Public Function ResumenPdfBase64(titulo As String, lineas As IEnumerable(Of String)) As String
            Dim cp1252 As Encoding = Encoding.GetEncoding(1252)
            Dim contenido As New StringBuilder()
            contenido.Append("BT /F2 14 Tf 50 750 Td (").Append(EscaparPdf(titulo)).Append(") Tj ET").Append(vbLf)
            Dim y As Integer = 722
            For Each linea As String In lineas
                For Each parte As String In Partir(If(linea, ""), 95)
                    If y < 60 Then Exit For
                    contenido.Append("BT /F1 10 Tf 50 ").Append(y).Append(" Td (").Append(EscaparPdf(parte)).Append(") Tj ET").Append(vbLf)
                    y -= 15
                Next
            Next
            Dim flujo As Byte() = cp1252.GetBytes(contenido.ToString())

            Dim objetos As New List(Of Byte())()
            objetos.Add(cp1252.GetBytes("<</Type/Catalog/Pages 2 0 R>>"))
            objetos.Add(cp1252.GetBytes("<</Type/Pages/Kids[3 0 R]/Count 1>>"))
            objetos.Add(cp1252.GetBytes("<</Type/Page/Parent 2 0 R/MediaBox[0 0 612 792]/Resources<</Font<</F1 4 0 R/F2 5 0 R>>>>/Contents 6 0 R>>"))
            objetos.Add(cp1252.GetBytes("<</Type/Font/Subtype/Type1/BaseFont/Helvetica/Encoding/WinAnsiEncoding>>"))
            objetos.Add(cp1252.GetBytes("<</Type/Font/Subtype/Type1/BaseFont/Helvetica-Bold/Encoding/WinAnsiEncoding>>"))
            Dim streamObj As New List(Of Byte)()
            streamObj.AddRange(cp1252.GetBytes("<</Length " & flujo.Length & ">>" & vbLf & "stream" & vbLf))
            streamObj.AddRange(flujo)
            streamObj.AddRange(cp1252.GetBytes(vbLf & "endstream"))
            objetos.Add(streamObj.ToArray())

            Using salida As New MemoryStream()
                Dim escribir = Sub(t As String)
                                   Dim b As Byte() = cp1252.GetBytes(t)
                                   salida.Write(b, 0, b.Length)
                               End Sub
                escribir("%PDF-1.4" & vbLf)
                Dim posiciones As New List(Of Long)()
                For i As Integer = 0 To objetos.Count - 1
                    posiciones.Add(salida.Position)
                    escribir((i + 1) & " 0 obj" & vbLf)
                    salida.Write(objetos(i), 0, objetos(i).Length)
                    escribir(vbLf & "endobj" & vbLf)
                Next
                Dim inicioXref As Long = salida.Position
                escribir("xref" & vbLf & "0 " & (objetos.Count + 1) & vbLf & "0000000000 65535 f " & vbLf)
                For Each p As Long In posiciones
                    escribir(p.ToString("0000000000") & " 00000 n " & vbLf)
                Next
                escribir("trailer" & vbLf & "<</Size " & (objetos.Count + 1) & "/Root 1 0 R>>" & vbLf & "startxref" & vbLf & inicioXref & vbLf & "%%EOF")
                Return Convert.ToBase64String(salida.ToArray())
            End Using
        End Function

        Private Function EscaparPdf(texto As String) As String
            Return texto.Replace("\", "\\").Replace("(", "\(").Replace(")", "\)").Replace(vbCr, " ").Replace(vbLf, " ")
        End Function

        Private Iterator Function Partir(texto As String, ancho As Integer) As IEnumerable(Of String)
            Dim resto As String = texto.Trim()
            If resto = "" Then
                Yield ""
                Return
            End If
            While resto.Length > ancho
                Dim corte As Integer = resto.LastIndexOf(" "c, ancho)
                If corte <= 0 Then corte = ancho
                Yield resto.Substring(0, corte).TrimEnd()
                resto = resto.Substring(corte).TrimStart()
            End While
            Yield resto
        End Function
#End Region
    End Module
End Namespace
