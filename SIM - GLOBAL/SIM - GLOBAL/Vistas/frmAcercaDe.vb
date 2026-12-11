Public Class frmAcercaDe
    Public Licencia As String
    Public IdEmpleado As String
    Private Sub SimpleButton4_Click(sender As Object, e As EventArgs) Handles SimpleButton4.Click
        Me.Close()
    End Sub

    Private Sub btnInformacionSistema_Click(sender As Object, e As EventArgs) Handles btnInformacionSistema.Click
        Shell("C:\Windows\system32\msinfo32.exe", vbApplicationModal)

    End Sub

    Private Sub frmAcercaDe_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim _Licencia As New SIM___GLOBAL.Modelo.Licencias
        Dim _DLicencia = New SIM___GLOBAL.Controles.DLicencias
        'MsgBox(IDLicencia)
        _Licencia = _DLicencia.Cargar(Licencia)
        lcNombreCliente.Text = _Licencia.NombreCliente
        lcSerial.Text = _Licencia.Serial
        lcIDOrigen.Text = _Licencia.IdOrigen

        ' Versión tomada del ejecutable (My Project/AssemblyInfo.vb): antes estaba escrita a mano en el Designer.
        Dim ensamblado As System.Reflection.Assembly = If(System.Reflection.Assembly.GetEntryAssembly(), System.Reflection.Assembly.GetExecutingAssembly())
        Dim ver As System.Version = ensamblado.GetName().Version
        Dim archivo As String = ""
        Try
            archivo = System.Diagnostics.FileVersionInfo.GetVersionInfo(ensamblado.Location).FileVersion
        Catch
        End Try
        LabelControl1.Text = "Versión " & ver.Major & "." & ver.Minor & "." & ver.Build &
                             If(String.IsNullOrEmpty(archivo), "", "  ·  compilación " & archivo)
        LabelControl2.Text = "Copyright © Todos los Derechos Reservados 2018 - " & Date.Today.Year
        LabelControl1.Left = Math.Max(0, (Me.ClientSize.Width - LabelControl1.Width) \ 2)
        LabelControl2.Left = Math.Max(0, (Me.ClientSize.Width - LabelControl2.Width) \ 2)

    End Sub


End Class