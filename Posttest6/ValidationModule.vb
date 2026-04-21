Module ValidationModule

    Public Function IsEmpty(txt As TextBox, namaField As String) As Boolean
        If txt.Text.Trim = "" Then
            MessageBox.Show(namaField & " tidak boleh kosong!", "Validasi")
            txt.Focus()
            Return True
        End If
        Return False
    End Function

    Public Function IsNumberOnly(txt As TextBox, namaField As String) As Boolean
        If Not IsNumeric(txt.Text) Then
            MessageBox.Show(namaField & " harus berupa angka!", "Validasi")
            txt.Focus()
            Return False
        End If
        Return True
    End Function

    Public Sub ClearForm(frm As Form)
        For Each ctrl As Control In frm.Controls
            If TypeOf ctrl Is TextBox Then
                ctrl.Text = ""
            End If
        Next
    End Sub

End Module