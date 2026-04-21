Imports MySqlConnector
Imports System.Data

Module DataModule

    Public da As MySqlDataAdapter
    Public ds As DataSet
    Public cmd As MySqlCommand

    '==============================
    ' TAMPIL DATA
    '==============================
    Public Sub TampilData(dgv As DataGridView)
        Try
            OpenConnection()

            da = New MySqlDataAdapter("SELECT * FROM tbPesertaIland2", conn)
            ds = New DataSet
            da.Fill(ds)

            dgv.DataSource = ds.Tables(0)

        Catch ex As Exception
            MessageBox.Show("Gagal tampil data : " & ex.Message)
        End Try
    End Sub

    '==============================
    ' TAMBAH DATA
    '==============================
    Public Sub TambahData(id As String, nama As String, umur As String, negara As String, posisi As String, rank As String)

        Try
            OpenConnection()

            Dim sql As String =
                "INSERT INTO tbPesertaIland2 VALUES ('" &
                id & "','" &
                nama & "','" &
                umur & "','" &
                negara & "','" &
                posisi & "','" &
                rank & "')"

            cmd = New MySqlCommand(sql, conn)
            cmd.ExecuteNonQuery()

            MessageBox.Show("Data berhasil ditambahkan")

        Catch ex As Exception
            MessageBox.Show("Gagal tambah data : " & ex.Message)
        End Try
    End Sub

    '==============================
    ' EDIT DATA
    '==============================
    Public Sub EditData(id As String, nama As String, umur As String, negara As String, posisi As String, rank As String)

        Try
            OpenConnection()

            Dim sql As String =
                "UPDATE tbPesertaIland2 SET " &
                "nama='" & nama & "'," &
                "umur='" & umur & "'," &
                "negara='" & negara & "'," &
                "posisi='" & posisi & "'," &
                "rank='" & rank & "' " &
                "WHERE idpeserta='" & id & "'"

            cmd = New MySqlCommand(sql, conn)
            cmd.ExecuteNonQuery()

            MessageBox.Show("Data berhasil diubah")

        Catch ex As Exception
            MessageBox.Show("Gagal edit data : " & ex.Message)
        End Try
    End Sub

    '==============================
    ' HAPUS DATA
    '==============================
    Public Sub HapusData(id As String)

        Try
            OpenConnection()

            Dim sql As String =
                "DELETE FROM tbPesertaIland2 WHERE idpeserta='" & id & "'"

            cmd = New MySqlCommand(sql, conn)
            cmd.ExecuteNonQuery()

            MessageBox.Show("Data berhasil dihapus")

        Catch ex As Exception
            MessageBox.Show("Gagal hapus data : " & ex.Message)
        End Try
    End Sub

    '==============================
    ' CARI DATA
    '==============================
    Public Sub CariData(keyword As String, dgv As DataGridView)

        Try
            OpenConnection()

            da = New MySqlDataAdapter(
                "SELECT * FROM tbPesertaIland2 WHERE nama LIKE '%" & keyword & "%'", conn)

            ds = New DataSet
            da.Fill(ds)

            dgv.DataSource = ds.Tables(0)

        Catch ex As Exception
            MessageBox.Show("Gagal cari data : " & ex.Message)
        End Try
    End Sub

End Module