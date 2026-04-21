<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblId = New Label()
        lblNama = New Label()
        lblUmur = New Label()
        lblNegara = New Label()
        lblPosisi = New Label()
        lblRank = New Label()
        lblCari = New Label()
        txtId = New TextBox()
        txtNama = New TextBox()
        txtUmur = New TextBox()
        txtNegara = New TextBox()
        txtRank = New TextBox()
        txtCari = New TextBox()
        cmbPosisi = New ComboBox()
        btnTambah = New Button()
        btnLihat = New Button()
        btnEdit = New Button()
        btnHapus = New Button()
        btnCari = New Button()
        dgvPeserta = New DataGridView()
        CType(dgvPeserta, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblId
        ' 
        lblId.AutoSize = True
        lblId.Location = New Point(12, 14)
        lblId.Name = "lblId"
        lblId.Size = New Size(59, 15)
        lblId.TabIndex = 0
        lblId.Text = "ID Peserta"
        ' 
        ' lblNama
        ' 
        lblNama.AutoSize = True
        lblNama.Location = New Point(12, 46)
        lblNama.Name = "lblNama"
        lblNama.Size = New Size(39, 15)
        lblNama.TabIndex = 1
        lblNama.Text = "Nama"
        ' 
        ' lblUmur
        ' 
        lblUmur.AutoSize = True
        lblUmur.Location = New Point(12, 79)
        lblUmur.Name = "lblUmur"
        lblUmur.Size = New Size(37, 15)
        lblUmur.TabIndex = 2
        lblUmur.Text = "Umur"
        ' 
        ' lblNegara
        ' 
        lblNegara.AutoSize = True
        lblNegara.Location = New Point(390, 14)
        lblNegara.Name = "lblNegara"
        lblNegara.Size = New Size(45, 15)
        lblNegara.TabIndex = 3
        lblNegara.Text = "Negara"
        ' 
        ' lblPosisi
        ' 
        lblPosisi.AutoSize = True
        lblPosisi.Location = New Point(390, 46)
        lblPosisi.Name = "lblPosisi"
        lblPosisi.Size = New Size(37, 15)
        lblPosisi.TabIndex = 4
        lblPosisi.Text = "Posisi"
        ' 
        ' lblRank
        ' 
        lblRank.AutoSize = True
        lblRank.Location = New Point(390, 79)
        lblRank.Name = "lblRank"
        lblRank.Size = New Size(33, 15)
        lblRank.TabIndex = 5
        lblRank.Text = "Rank"
        ' 
        ' lblCari
        ' 
        lblCari.AutoSize = True
        lblCari.Location = New Point(12, 189)
        lblCari.Name = "lblCari"
        lblCari.Size = New Size(63, 15)
        lblCari.TabIndex = 6
        lblCari.Text = "Cari Nama"
        ' 
        ' txtId
        ' 
        txtId.Location = New Point(110, 12)
        txtId.Name = "txtId"
        txtId.Size = New Size(243, 23)
        txtId.TabIndex = 7
        ' 
        ' txtNama
        ' 
        txtNama.Location = New Point(110, 43)
        txtNama.Name = "txtNama"
        txtNama.Size = New Size(243, 23)
        txtNama.TabIndex = 8
        ' 
        ' txtUmur
        ' 
        txtUmur.Location = New Point(110, 76)
        txtUmur.Name = "txtUmur"
        txtUmur.Size = New Size(243, 23)
        txtUmur.TabIndex = 9
        ' 
        ' txtNegara
        ' 
        txtNegara.Location = New Point(480, 11)
        txtNegara.Name = "txtNegara"
        txtNegara.Size = New Size(283, 23)
        txtNegara.TabIndex = 10
        ' 
        ' txtRank
        ' 
        txtRank.Location = New Point(480, 76)
        txtRank.Name = "txtRank"
        txtRank.Size = New Size(283, 23)
        txtRank.TabIndex = 11
        ' 
        ' txtCari
        ' 
        txtCari.Location = New Point(110, 186)
        txtCari.Name = "txtCari"
        txtCari.Size = New Size(243, 23)
        txtCari.TabIndex = 12
        ' 
        ' cmbPosisi
        ' 
        cmbPosisi.FormattingEnabled = True
        cmbPosisi.Location = New Point(480, 43)
        cmbPosisi.Name = "cmbPosisi"
        cmbPosisi.Size = New Size(283, 23)
        cmbPosisi.TabIndex = 13
        ' 
        ' btnTambah
        ' 
        btnTambah.Location = New Point(58, 132)
        btnTambah.Name = "btnTambah"
        btnTambah.Size = New Size(75, 23)
        btnTambah.TabIndex = 14
        btnTambah.Text = "Tambah"
        btnTambah.UseVisualStyleBackColor = True
        ' 
        ' btnLihat
        ' 
        btnLihat.Location = New Point(177, 132)
        btnLihat.Name = "btnLihat"
        btnLihat.Size = New Size(75, 23)
        btnLihat.TabIndex = 15
        btnLihat.Text = "Lihat"
        btnLihat.UseVisualStyleBackColor = True
        ' 
        ' btnEdit
        ' 
        btnEdit.Location = New Point(305, 132)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(75, 23)
        btnEdit.TabIndex = 16
        btnEdit.Text = "Edit"
        btnEdit.UseVisualStyleBackColor = True
        ' 
        ' btnHapus
        ' 
        btnHapus.Location = New Point(430, 132)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(75, 23)
        btnHapus.TabIndex = 17
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = True
        ' 
        ' btnCari
        ' 
        btnCari.Location = New Point(390, 185)
        btnCari.Name = "btnCari"
        btnCari.Size = New Size(75, 23)
        btnCari.TabIndex = 18
        btnCari.Text = "Cari"
        btnCari.UseVisualStyleBackColor = True
        ' 
        ' dgvPeserta
        ' 
        dgvPeserta.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvPeserta.Location = New Point(12, 226)
        dgvPeserta.Name = "dgvPeserta"
        dgvPeserta.Size = New Size(493, 212)
        dgvPeserta.TabIndex = 19
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(dgvPeserta)
        Controls.Add(btnCari)
        Controls.Add(btnHapus)
        Controls.Add(btnEdit)
        Controls.Add(btnLihat)
        Controls.Add(btnTambah)
        Controls.Add(cmbPosisi)
        Controls.Add(txtCari)
        Controls.Add(txtRank)
        Controls.Add(txtNegara)
        Controls.Add(txtUmur)
        Controls.Add(txtNama)
        Controls.Add(txtId)
        Controls.Add(lblCari)
        Controls.Add(lblRank)
        Controls.Add(lblPosisi)
        Controls.Add(lblNegara)
        Controls.Add(lblUmur)
        Controls.Add(lblNama)
        Controls.Add(lblId)
        Name = "Form1"
        Text = "Form1"
        CType(dgvPeserta, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblId As Label
    Friend WithEvents lblNama As Label
    Friend WithEvents lblUmur As Label
    Friend WithEvents lblNegara As Label
    Friend WithEvents lblPosisi As Label
    Friend WithEvents lblRank As Label
    Friend WithEvents lblCari As Label
    Friend WithEvents txtId As TextBox
    Friend WithEvents txtNama As TextBox
    Friend WithEvents txtUmur As TextBox
    Friend WithEvents txtNegara As TextBox
    Friend WithEvents txtRank As TextBox
    Friend WithEvents txtCari As TextBox
    Friend WithEvents cmbPosisi As ComboBox
    Friend WithEvents btnTambah As Button
    Friend WithEvents btnLihat As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents btnCari As Button
    Friend WithEvents dgvPeserta As DataGridView

End Class
