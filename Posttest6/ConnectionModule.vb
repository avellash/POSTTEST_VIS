Imports MySqlConnector
Imports System.Data

Module ConnectionModule

    Public conn As MySqlConnection

    Public Sub OpenConnection()
        Try
            If conn Is Nothing Then
                conn = New MySqlConnection("server=localhost;user id=root;password=;database=dbiland2")
            End If

            If conn.State = ConnectionState.Closed Then
                conn.Open()
            End If

        Catch ex As Exception
            MessageBox.Show("Koneksi gagal : " & ex.Message)
        End Try
    End Sub

    Public Sub CloseConnection()
        If conn IsNot Nothing Then
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
        End If
    End Sub

End Module