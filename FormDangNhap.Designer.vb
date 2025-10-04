<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormDangNhap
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
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Txt_TaiKhoan = New System.Windows.Forms.TextBox()
        Me.Txt_MatKhau = New System.Windows.Forms.TextBox()
        Me.Bt_DangNhap = New System.Windows.Forms.Button()
        Me.Bt_Thoat = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label1.Font = New System.Drawing.Font("Times New Roman", 25.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(165, 51)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(280, 49)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "ĐĂNG NHẬP"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(63, 143)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(136, 32)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Tài khoản"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(63, 197)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(131, 32)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Mật khẩu"
        '
        'Txt_TaiKhoan
        '
        Me.Txt_TaiKhoan.Location = New System.Drawing.Point(233, 152)
        Me.Txt_TaiKhoan.Name = "Txt_TaiKhoan"
        Me.Txt_TaiKhoan.Size = New System.Drawing.Size(271, 22)
        Me.Txt_TaiKhoan.TabIndex = 4
        '
        'Txt_MatKhau
        '
        Me.Txt_MatKhau.Location = New System.Drawing.Point(233, 207)
        Me.Txt_MatKhau.Name = "Txt_MatKhau"
        Me.Txt_MatKhau.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.Txt_MatKhau.Size = New System.Drawing.Size(271, 22)
        Me.Txt_MatKhau.TabIndex = 4
        '
        'Bt_DangNhap
        '
        Me.Bt_DangNhap.Location = New System.Drawing.Point(233, 274)
        Me.Bt_DangNhap.Name = "Bt_DangNhap"
        Me.Bt_DangNhap.Size = New System.Drawing.Size(109, 41)
        Me.Bt_DangNhap.TabIndex = 5
        Me.Bt_DangNhap.Text = "Đăng nhập"
        Me.Bt_DangNhap.UseVisualStyleBackColor = True
        '
        'Bt_Thoat
        '
        Me.Bt_Thoat.Location = New System.Drawing.Point(395, 274)
        Me.Bt_Thoat.Name = "Bt_Thoat"
        Me.Bt_Thoat.Size = New System.Drawing.Size(109, 41)
        Me.Bt_Thoat.TabIndex = 5
        Me.Bt_Thoat.Text = "Thoát"
        Me.Bt_Thoat.UseVisualStyleBackColor = True
        '
        'FormDangNhap
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(632, 450)
        Me.Controls.Add(Me.Bt_Thoat)
        Me.Controls.Add(Me.Bt_DangNhap)
        Me.Controls.Add(Me.Txt_MatKhau)
        Me.Controls.Add(Me.Txt_TaiKhoan)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "FormDangNhap"
        Me.Text = "Trang đăng nhập"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Txt_TaiKhoan As TextBox
    Friend WithEvents Txt_MatKhau As TextBox
    Friend WithEvents Bt_DangNhap As Button
    Friend WithEvents Bt_Thoat As Button
End Class
