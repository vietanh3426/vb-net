Public Class menu
    Private Sub menu_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub ChứcVụToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ChứcVụToolStripMenuItem.Click
        Dim f3 As New chức_vụ()
        chức_vụ.Show()
        Me.Hide()
    End Sub

    Private Sub PhòngBanToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PhòngBanToolStripMenuItem.Click
        Dim f4 As New phòng_ban()
        phòng_ban.Show()
        Me.Hide()
    End Sub

    Private Sub HợpĐồngToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HợpĐồngToolStripMenuItem.Click
        Dim f5 As New hợp_đồng()
        hợp_đồng.Show()
        Me.Hide()
    End Sub

    Private Sub HồSơNhânViênToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HồSơNhânViênToolStripMenuItem.Click
        Dim f5 As New hồ_sơ_nhân_viên()
        hồ_sơ_nhân_viên.Show()
        Me.Hide()
    End Sub

    Private Sub TàiKhoảnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TàiKhoảnToolStripMenuItem.Click
        Dim f4 As New tài_khoản()
        tài_khoản.Show()
        Me.Hide()
    End Sub

    Private Sub ThoátToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ThoátToolStripMenuItem.Click
        Close()
    End Sub
End Class