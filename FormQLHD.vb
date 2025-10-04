Imports System.Data.SqlClient

Public Class FormQLHD
    Dim conn As New SqlConnection("Data Source=LAPTOP-4PCFMDN1;Initial Catalog=QLBanHang;Integrated Security=True;TrustServerCertificate=True")

    ' 📌 Hàm tải dữ liệu Hóa đơn
    Private Sub LoadData()
        Try
            Dim query As String = "SELECT hd.MaHD, kh.TenKH, sp.TenSP, hd.SoLuong, hd.TongTien, hd.NgayLap
                                   FROM QuanLiHoaDon hd
                                   JOIN QuanLiKhachHang kh ON hd.MaKH = kh.MaKH
                                   JOIN QuanLiSanPham sp ON hd.MaSP = sp.MaSP"
            Dim da As New SqlDataAdapter(query, conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvHoaDon.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Lỗi tải dữ liệu: " & ex.Message)
        End Try
    End Sub
    Private Sub FormQLHD_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Private Sub btnThemMoi_Click(sender As Object, e As EventArgs) Handles btnThemMoi.Click
        Dim f As New FormTaoHoaDon()
        f.ShowDialog()
        LoadData()
    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        If dgvHoaDon.CurrentRow Is Nothing Then
            MessageBox.Show("Vui lòng chọn hóa đơn cần xóa!")
            Return
        End If

        Dim maHD As Integer = dgvHoaDon.CurrentRow.Cells("MaHD").Value
        Dim result = MessageBox.Show("Bạn có chắc muốn xóa hóa đơn này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            Try
                Dim cmd As New SqlCommand("DELETE FROM QuanLiHoaDon WHERE MaHD = @MaHD", conn)
                cmd.Parameters.AddWithValue("@MaHD", maHD)
                conn.Open()
                cmd.ExecuteNonQuery()
                conn.Close()
                MessageBox.Show("Xóa thành công!")
                LoadData()
            Catch ex As Exception
                MessageBox.Show("Lỗi khi xóa: " & ex.Message)
                conn.Close()
            End Try
        End If
    End Sub

    Private Sub btnTim_Click(sender As Object, e As EventArgs) Handles btnTim.Click
        Dim tuKhoa As String = txtTimKiem.Text.Trim()
        If tuKhoa = "" Then
            MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!")
            Return
        End If

        Try
            Dim query As String = "SELECT hd.MaHD, kh.TenKH, sp.TenSP, hd.SoLuong, hd.TongTien, hd.NgayLap
                                   FROM QuanLiHoaDon hd
                                   JOIN QuanLiKhachHang kh ON hd.MaKH = kh.MaKH
                                   JOIN QuanLiSanPham sp ON hd.MaSP = sp.MaSP
                                   WHERE kh.TenKH LIKE @TuKhoa OR sp.TenSP LIKE @TuKhoa"
            Dim da As New SqlDataAdapter(query, conn)
            da.SelectCommand.Parameters.AddWithValue("@TuKhoa", "%" & tuKhoa & "%")
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvHoaDon.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Lỗi tìm kiếm: " & ex.Message)
        End Try
    End Sub

    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Close()
    End Sub
End Class