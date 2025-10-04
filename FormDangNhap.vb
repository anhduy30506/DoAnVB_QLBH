Imports System.Data.SqlClient
Public Class FormDangNhap

    Dim conn As New SqlConnection("Data Source=LAPTOP-4PCFMDN1;Initial Catalog=QLBanHang;Integrated Security=True;TrustServerCertificate=True")
    Dim adapter As SqlDataAdapter
    Dim dt As DataTable

    Private Sub Bt_DangNhap_Click(sender As Object, e As EventArgs) Handles Bt_DangNhap.Click
        Try
            Dim query As String = "SELECT COUNT(*) FROM TaiKhoan WHERE TaiKhoan=@tk AND MatKhau=@mk"
            Dim cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@tk", Txt_TaiKhoan.Text)
            cmd.Parameters.AddWithValue("@mk", Txt_MatKhau.Text)
            conn.Open()
            Dim count As Integer = cmd.ExecuteScalar()
            conn.Close()

            If count > 0 Then
                MessageBox.Show("Đăng nhập thành công!")
                FormMenu.Show()
            Else
                MessageBox.Show("Sai tài khoản hoặc mật khẩu!")
            End If
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
            conn.Close()
        End Try

    End Sub

    Private Sub Bt_Thoat_Click(sender As Object, e As EventArgs) Handles Bt_Thoat.Click
        Close()
    End Sub
End Class
