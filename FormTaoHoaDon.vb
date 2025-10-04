Imports System.Data.SqlClient
Public Class FormTaoHoaDon
    Dim conn As SqlConnection
    Dim adapter As SqlDataAdapter
    Dim dt As DataTable
    Private Sub FormTaoHoaDon_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        conn = New SqlConnection("Data Source=LAPTOP-4PCFMDN1;Initial Catalog=QLBanHang;Integrated Security=True;TrustServerCertificate=True")
        LoadKhachHang()
        LoadSanPham()
    End Sub
    Private Sub HienThiGiaSanPham()
        If cboSanPham.SelectedIndex >= 0 Then
            Dim drv As DataRowView = CType(cboSanPham.SelectedItem, DataRowView)
            Dim gia As Decimal = Convert.ToDecimal(drv("Gia"))
            lblGia.Text = gia.ToString("N0") & " VNĐ"
        Else
            lblGia.Text = ""
        End If
    End Sub
    Private Sub LoadKhachHang()
        Dim cmd As New SqlCommand("SELECT MaKH, TenKH FROM QuanLiKhachHang", conn)
        Dim adapter As New SqlDataAdapter(cmd)
        Dim dt As New DataTable()
        adapter.Fill(dt)
        cboKhachHang.DataSource = dt
        cboKhachHang.DisplayMember = "TenKH"
        cboKhachHang.ValueMember = "MaKH"
    End Sub

    Private Sub LoadSanPham()
        Dim cmd As New SqlCommand("SELECT MaSP, TenSP, Gia FROM QuanLiSanPham", conn)
        Dim adapter As New SqlDataAdapter(cmd)
        Dim dt As New DataTable()
        adapter.Fill(dt)
        cboSanPham.DataSource = dt
        cboSanPham.DisplayMember = "TenSP"
        cboSanPham.ValueMember = "MaSP"
    End Sub
    Private Sub TinhTongTien()
        If cboSanPham.SelectedIndex >= 0 AndAlso Txt_SoLuong.Text <> "" Then
            Dim drv As DataRowView = CType(cboSanPham.SelectedItem, DataRowView)
            Dim gia As Decimal = Convert.ToDecimal(drv("Gia"))
            Dim sl As Integer = Val(Txt_SoLuong.Text)
            lblTongTien.Text = (gia * sl).ToString("N0") & " VNĐ"
        End If
    End Sub

    Private Sub Bt_Them_Click(sender As Object, e As EventArgs) Handles Bt_Them.Click
        Try
            Dim maKH As Integer = cboKhachHang.SelectedValue
            Dim maSP As Integer = cboSanPham.SelectedValue
            Dim tenSP As String = cboSanPham.Text
            Dim sl As Integer = Val(Txt_SoLuong.Text)

            If sl <= 0 Then
                MessageBox.Show("Số lượng phải lớn hơn 0!")
                Return
            End If

            ' Lấy giá
            Dim gia As Decimal = 0
            Dim cmdGia As New SqlCommand("SELECT Gia FROM QuanLiSanPham WHERE MaSP=@MaSP", conn)
            cmdGia.Parameters.AddWithValue("@MaSP", maSP)
            conn.Open()
            gia = Convert.ToDecimal(cmdGia.ExecuteScalar())
            conn.Close()

            Dim tongTien As Decimal = gia * sl

            ' Thêm hóa đơn
            Dim query As String = "INSERT INTO QuanLiHoaDon (MaKH, MaSP, TenSP, SoLuong, TongTien, NgayLap)
                                   VALUES (@MaKH, @MaSP, @TenSP, @SoLuong, @TongTien, GETDATE())"
            Dim cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@MaKH", maKH)
            cmd.Parameters.AddWithValue("@MaSP", maSP)
            cmd.Parameters.AddWithValue("@TenSP", tenSP)
            cmd.Parameters.AddWithValue("@SoLuong", sl)
            cmd.Parameters.AddWithValue("@TongTien", tongTien)

            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()

            MessageBox.Show("Thêm hóa đơn thành công!")

            ' Sau khi thêm → giảm tồn kho
            Dim cmdUpdate As New SqlCommand("UPDATE QuanLiSanPham SET SoLuong = SoLuong - @SL WHERE MaSP=@MaSP", conn)
            cmdUpdate.Parameters.AddWithValue("@SL", sl)
            cmdUpdate.Parameters.AddWithValue("@MaSP", maSP)
            conn.Open()
            cmdUpdate.ExecuteNonQuery()
            conn.Close()

            Me.Close() ' đóng form sau khi thêm
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
            conn.Close()
        End Try
    End Sub

    Private Sub cboSanPham_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSanPham.SelectedIndexChanged
        HienThiGiaSanPham()
        TinhTongTien()
    End Sub

    Private Sub Txt_SoLuong_TextChanged(sender As Object, e As EventArgs) Handles Txt_SoLuong.TextChanged
        TinhTongTien()
    End Sub
End Class
