Public Class FormMenu
    Private Sub Button_Thoat_Click(sender As Object, e As EventArgs) Handles Button_Thoat.Click
        Close()
    End Sub

    Private Sub Bt_QLSP_Click(sender As Object, e As EventArgs) Handles Bt_QLSP.Click
        FormQLSP.Show()
    End Sub

    Private Sub Bt_QLKH_Click(sender As Object, e As EventArgs) Handles Bt_QLKH.Click
        FormQLKH.Show()
    End Sub

    Private Sub Bt_TaoHD_Click(sender As Object, e As EventArgs) Handles Bt_TaoHD.Click
        FormTaoHoaDon.Show()
    End Sub

    Private Sub Bt_HD_Click(sender As Object, e As EventArgs) Handles Bt_HD.Click
        FormQLHD.Show()
    End Sub
End Class