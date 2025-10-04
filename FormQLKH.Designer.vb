<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormQLKH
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
        Me.DataQLKH = New System.Windows.Forms.DataGridView()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Txt_TenKH = New System.Windows.Forms.TextBox()
        Me.Txt_SDT = New System.Windows.Forms.TextBox()
        Me.Txt_DiaChi = New System.Windows.Forms.TextBox()
        Me.Bt_Them = New System.Windows.Forms.Button()
        Me.Bt_Xoa = New System.Windows.Forms.Button()
        Me.Bt_Thoat = New System.Windows.Forms.Button()
        CType(Me.DataQLKH, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataQLKH
        '
        Me.DataQLKH.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataQLKH.Location = New System.Drawing.Point(88, 50)
        Me.DataQLKH.Name = "DataQLKH"
        Me.DataQLKH.RowHeadersWidth = 51
        Me.DataQLKH.RowTemplate.Height = 24
        Me.DataQLKH.Size = New System.Drawing.Size(604, 301)
        Me.DataQLKH.TabIndex = 0
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(710, 50)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(154, 25)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Tên khách hàng"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(710, 185)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(126, 25)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Số điện thoại"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(710, 113)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(71, 25)
        Me.Label4.TabIndex = 1
        Me.Label4.Text = "Địa chỉ"
        '
        'Txt_TenKH
        '
        Me.Txt_TenKH.Location = New System.Drawing.Point(870, 54)
        Me.Txt_TenKH.Name = "Txt_TenKH"
        Me.Txt_TenKH.Size = New System.Drawing.Size(235, 22)
        Me.Txt_TenKH.TabIndex = 2
        '
        'Txt_SDT
        '
        Me.Txt_SDT.Location = New System.Drawing.Point(870, 189)
        Me.Txt_SDT.Name = "Txt_SDT"
        Me.Txt_SDT.Size = New System.Drawing.Size(235, 22)
        Me.Txt_SDT.TabIndex = 2
        '
        'Txt_DiaChi
        '
        Me.Txt_DiaChi.Location = New System.Drawing.Point(870, 116)
        Me.Txt_DiaChi.Name = "Txt_DiaChi"
        Me.Txt_DiaChi.Size = New System.Drawing.Size(235, 22)
        Me.Txt_DiaChi.TabIndex = 2
        '
        'Bt_Them
        '
        Me.Bt_Them.Location = New System.Drawing.Point(715, 238)
        Me.Bt_Them.Name = "Bt_Them"
        Me.Bt_Them.Size = New System.Drawing.Size(104, 40)
        Me.Bt_Them.TabIndex = 3
        Me.Bt_Them.Text = "Thêm"
        Me.Bt_Them.UseVisualStyleBackColor = True
        '
        'Bt_Xoa
        '
        Me.Bt_Xoa.Location = New System.Drawing.Point(715, 311)
        Me.Bt_Xoa.Name = "Bt_Xoa"
        Me.Bt_Xoa.Size = New System.Drawing.Size(104, 40)
        Me.Bt_Xoa.TabIndex = 3
        Me.Bt_Xoa.Text = "Xóa"
        Me.Bt_Xoa.UseVisualStyleBackColor = True
        '
        'Bt_Thoat
        '
        Me.Bt_Thoat.Location = New System.Drawing.Point(870, 238)
        Me.Bt_Thoat.Name = "Bt_Thoat"
        Me.Bt_Thoat.Size = New System.Drawing.Size(104, 40)
        Me.Bt_Thoat.TabIndex = 3
        Me.Bt_Thoat.Text = "Thoát"
        Me.Bt_Thoat.UseVisualStyleBackColor = True
        '
        'FormQLKH
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(1138, 453)
        Me.Controls.Add(Me.Bt_Thoat)
        Me.Controls.Add(Me.Bt_Xoa)
        Me.Controls.Add(Me.Bt_Them)
        Me.Controls.Add(Me.Txt_DiaChi)
        Me.Controls.Add(Me.Txt_SDT)
        Me.Controls.Add(Me.Txt_TenKH)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.DataQLKH)
        Me.Name = "FormQLKH"
        Me.Text = "Quản lí khách hàng"
        CType(Me.DataQLKH, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataQLKH As DataGridView
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Txt_TenKH As TextBox
    Friend WithEvents Txt_SDT As TextBox
    Friend WithEvents Txt_DiaChi As TextBox
    Friend WithEvents Bt_Them As Button
    Friend WithEvents Bt_Xoa As Button
    Friend WithEvents Bt_Thoat As Button
End Class
