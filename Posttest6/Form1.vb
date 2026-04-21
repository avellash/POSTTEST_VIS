Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cmbPosisi.Items.Add("Vocal")
        cmbPosisi.Items.Add("Dance")
        cmbPosisi.Items.Add("Rap")
        cmbPosisi.Items.Add("Leader")
        cmbPosisi.Items.Add("All Rounder")

        TampilData(dgvPeserta)

    End Sub

    Private Sub btnLihat_Click(sender As Object, e As EventArgs) Handles btnLihat.Click
        TampilData(dgvPeserta)
    End Sub

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click

        If IsEmpty(txtId, "ID Peserta") Then Exit Sub
        If IsEmpty(txtNama, "Nama") Then Exit Sub
        If IsEmpty(txtUmur, "Umur") Then Exit Sub
        If IsEmpty(txtNegara, "Negara") Then Exit Sub
        If IsEmpty(txtRank, "Rank") Then Exit Sub

        If Not IsNumberOnly(txtUmur, "Umur") Then Exit Sub
        If Not IsNumberOnly(txtRank, "Rank") Then Exit Sub

        TambahData(
            txtId.Text,
            txtNama.Text,
            txtUmur.Text,
            txtNegara.Text,
            cmbPosisi.Text,
            txtRank.Text)

        TampilData(dgvPeserta)
        ClearForm(Me)

    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click

        EditData(
            txtId.Text,
            txtNama.Text,
            txtUmur.Text,
            txtNegara.Text,
            cmbPosisi.Text,
            txtRank.Text)

        TampilData(dgvPeserta)
        ClearForm(Me)

    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click

        HapusData(txtId.Text)

        TampilData(dgvPeserta)
        ClearForm(Me)

    End Sub

    Private Sub btnCari_Click(sender As Object, e As EventArgs) Handles btnCari.Click
        CariData(txtCari.Text, dgvPeserta)
    End Sub

    Private Sub dgvPeserta_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPeserta.CellClick

        If e.RowIndex >= 0 Then

            Dim row As DataGridViewRow = dgvPeserta.Rows(e.RowIndex)

            txtId.Text = row.Cells(0).Value.ToString
            txtNama.Text = row.Cells(1).Value.ToString
            txtUmur.Text = row.Cells(2).Value.ToString
            txtNegara.Text = row.Cells(3).Value.ToString
            cmbPosisi.Text = row.Cells(4).Value.ToString
            txtRank.Text = row.Cells(5).Value.ToString

        End If

    End Sub

End Class