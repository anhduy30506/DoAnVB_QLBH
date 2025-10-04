Imports System.Data.SqlClient

Public Class FormQLSP
    Dim conn As New SqlConnection("Data Source=LAPTOP-4PCFMDN1;Initial Catalog=QLBanHang;Integrated Security=True;TrustServerCertificate=True")

    Private Sub LoadData()
        Dim adapter As New SqlDataAdapter("SELECT * FROM QuanLiSanPham", conn)
        Dim dt As New DataTable()
        adapter.Fill(dt)
        Data_QLSP.DataSource = dt
    End Sub
    Private Sub FormQLSP_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Private Sub Data_QLSP_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles Data_QLSP.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = Data_QLSP.Rows(e.RowIndex)
            Txt_TenSP.Text = row.Cells("TenSP").Value.ToString()
            Txt_Gia.Text = row.Cells("Gia").Value.ToString()
            Txt_SoLuong.Text = row.Cells("SoLuong").Value.ToString()
        End If
    End Sub

    Private Sub Bt_Them_Click(sender As Object, e As EventArgs) Handles Bt_Them.Click
        Try
            Dim cmd As New SqlCommand("INSERT INTO QuanLiSanPham (TenSP, Gia, SoLuong) VALUES (@tensp, @gia, @sl)", conn)
            cmd.Parameters.AddWithValue("@tensp", Txt_TenSP.Text)
            cmd.Parameters.AddWithValue("@gia", Txt_Gia.Text)
            cmd.Parameters.AddWithValue("@sl", Txt_SoLuong.Text)
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()
            MessageBox.Show("Thêm sản phẩm thành công!")
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
            conn.Close()
        End Try
    End Sub

    Private Sub Bt_Xoa_Click(sender As Object, e As EventArgs) Handles Bt_Xoa.Click
        Try
            Dim maSP As Integer = Data_QLSP.CurrentRow.Cells("MaSP").Value
            Dim cmd As New SqlCommand("DELETE FROM QuanLiSanPham WHERE MaSP=@masp", conn)
            cmd.Parameters.AddWithValue("@masp", maSP)
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()
            MessageBox.Show("Xóa thành công!")
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
            conn.Close()
        End Try
    End Sub

    Private Sub Bt_Thoat_Click(sender As Object, e As EventArgs) Handles Bt_Thoat.Click
        Close()
    End Sub

    Private Sub Txt_Gia_TextChanged(sender As Object, e As EventArgs) Handles Txt_Gia.TextChanged

    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click

    End Sub
End Class