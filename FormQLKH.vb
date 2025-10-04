
Imports System.Data.SqlClient
Public Class FormQLKH
    Dim conn As New SqlConnection("Data Source=.;Initial Catalog=QLBanHang;Integrated Security=True")

    Private Sub LoadData()
        Dim adapter As New SqlDataAdapter("SELECT * FROM QuanLiKhachHang", conn)
        Dim dt As New DataTable()
        adapter.Fill(dt)
        DataQLKH.DataSource = dt
    End Sub

    Private Sub FormQLKH_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Private Sub DataQLKH_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataQLKH.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataQLKH.Rows(e.RowIndex)
            Txt_TenKH.Text = row.Cells("TenKH").Value.ToString()
            Txt_SDT.Text = row.Cells("SDT").Value.ToString()
            Txt_DiaChi.Text = row.Cells("DiaChi").Value.ToString()
        End If

    End Sub

    Private Sub Bt_Them_Click(sender As Object, e As EventArgs) Handles Bt_Them.Click
        Try
            Dim cmd As New SqlCommand("INSERT INTO QuanLiKhachHang (TenKH, SDT, DiaChi) VALUES (@tenkh, @sdt, @dc)", conn)
            cmd.Parameters.AddWithValue("@tenkh", Txt_TenKH.Text)
            cmd.Parameters.AddWithValue("@sdt", Txt_SDT.Text)
            cmd.Parameters.AddWithValue("@dc", Txt_DiaChi.Text)
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()
            MessageBox.Show("Thêm khách hàng thành công!")
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
            conn.Close()
        End Try
    End Sub

    Private Sub Bt_Xoa_Click(sender As Object, e As EventArgs) Handles Bt_Xoa.Click
        Try
            Dim maKH As Integer = DataQLKH.CurrentRow.Cells("MaKH").Value
            Dim cmd As New SqlCommand("DELETE FROM QuanLiKhachHang WHERE MaKH=@makh", conn)
            cmd.Parameters.AddWithValue("@makh", maKH)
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
End Class