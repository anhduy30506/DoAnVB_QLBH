<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormTaoHoaDon
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cboKhachHang = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cboSanPham = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Txt_SoLuong = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.lblGia = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.lblTongTien = New System.Windows.Forms.Label()
        Me.Bt_Them = New System.Windows.Forms.Button()
        Me.Bt_Thoat = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label1.Font = New System.Drawing.Font("Times New Roman", 25.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(282, 50)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(327, 49)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "TẠO HÓA ĐƠN"
        '
        'cboKhachHang
        '
        Me.cboKhachHang.FormattingEnabled = True
        Me.cboKhachHang.Location = New System.Drawing.Point(91, 187)
        Me.cboKhachHang.Name = "cboKhachHang"
        Me.cboKhachHang.Size = New System.Drawing.Size(224, 24)
        Me.cboKhachHang.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(87, 149)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(138, 20)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Chọn khách hàng"
        '
        'cboSanPham
        '
        Me.cboSanPham.FormattingEnabled = True
        Me.cboSanPham.Location = New System.Drawing.Point(398, 187)
        Me.cboSanPham.Name = "cboSanPham"
        Me.cboSanPham.Size = New System.Drawing.Size(224, 24)
        Me.cboSanPham.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(394, 149)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(126, 20)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Chọn sản phẩm"
        '
        'Txt_SoLuong
        '
        Me.Txt_SoLuong.Location = New System.Drawing.Point(91, 287)
        Me.Txt_SoLuong.Name = "Txt_SoLuong"
        Me.Txt_SoLuong.Size = New System.Drawing.Size(224, 22)
        Me.Txt_SoLuong.TabIndex = 5
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(87, 254)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(116, 20)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Nhập số lượng"
        '
        'lblGia
        '
        Me.lblGia.AutoSize = True
        Me.lblGia.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGia.Location = New System.Drawing.Point(721, 191)
        Me.lblGia.Name = "lblGia"
        Me.lblGia.Size = New System.Drawing.Size(18, 20)
        Me.lblGia.TabIndex = 4
        Me.lblGia.Text = "0"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(659, 191)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(40, 20)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "Giá:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(409, 287)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(83, 20)
        Me.Label6.TabIndex = 4
        Me.Label6.Text = "Tổng tiền:"
        '
        'lblTongTien
        '
        Me.lblTongTien.AutoSize = True
        Me.lblTongTien.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTongTien.Location = New System.Drawing.Point(522, 289)
        Me.lblTongTien.Name = "lblTongTien"
        Me.lblTongTien.Size = New System.Drawing.Size(18, 20)
        Me.lblTongTien.TabIndex = 4
        Me.lblTongTien.Text = "0"
        '
        'Bt_Them
        '
        Me.Bt_Them.Location = New System.Drawing.Point(91, 376)
        Me.Bt_Them.Name = "Bt_Them"
        Me.Bt_Them.Size = New System.Drawing.Size(112, 42)
        Me.Bt_Them.TabIndex = 6
        Me.Bt_Them.Text = "Thêm"
        Me.Bt_Them.UseVisualStyleBackColor = True
        '
        'Bt_Thoat
        '
        Me.Bt_Thoat.Location = New System.Drawing.Point(307, 376)
        Me.Bt_Thoat.Name = "Bt_Thoat"
        Me.Bt_Thoat.Size = New System.Drawing.Size(112, 42)
        Me.Bt_Thoat.TabIndex = 6
        Me.Bt_Thoat.Text = "Thoát"
        Me.Bt_Thoat.UseVisualStyleBackColor = True
        '
        'FormTaoHoaDon
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(888, 519)
        Me.Controls.Add(Me.Bt_Thoat)
        Me.Controls.Add(Me.Bt_Them)
        Me.Controls.Add(Me.Txt_SoLuong)
        Me.Controls.Add(Me.lblGia)
        Me.Controls.Add(Me.lblTongTien)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.cboSanPham)
        Me.Controls.Add(Me.cboKhachHang)
        Me.Controls.Add(Me.Label1)
        Me.Name = "FormTaoHoaDon"
        Me.Text = "Tạo hóa đơn"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents cboKhachHang As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents cboSanPham As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Txt_SoLuong As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents lblGia As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents lblTongTien As Label
    Friend WithEvents Bt_Them As Button
    Friend WithEvents Bt_Thoat As Button
End Class
