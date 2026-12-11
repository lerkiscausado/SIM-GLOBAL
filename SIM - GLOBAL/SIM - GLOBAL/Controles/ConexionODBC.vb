Imports System.Data
Imports System.Data.Odbc
Namespace My.Controles
    Public Class ConexionODBC
        Public Shared Cadena As String
        Public Shared BdAdos As OdbcConnection

        Public Shared Function Open() As OdbcConnection
            ' Se usa una variable LOCAL: con la variable compartida BdAdos, dos aperturas al mismo
            ' tiempo (p. ej. los envíos RDA en segundo plano) podían abrir/devolver la conexión del
            ' otro hilo. BdAdos se sigue asignando por compatibilidad con el código que la lee.
            Dim conexion As OdbcConnection = Nothing
            Try
                conexion = New OdbcConnection(Cadena)
                conexion.Open()
                BdAdos = conexion
                Return conexion
            Catch ex As Exception
                If conexion IsNot Nothing Then Close(conexion)
                MessageBox.Show(ex.Message)
                Return Nothing
            End Try
        End Function

        Public Shared Sub Close(ByVal BdAdos As OdbcConnection)
            Try
                If BdAdos.State = ConnectionState.Open Then
                    BdAdos.Close()
                End If
            Catch ex As Exception
                MessageBox.Show("Error al cerrar la conexión: " & ex.Message)
            End Try
        End Sub
    End Class
End Namespace

