<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormQLSP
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
        Me.Data_QLSP = New System.Windows.Forms.DataGridView()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Txt_TenSP = New System.Windows.Forms.TextBox()
        Me.Txt_Gia = New System.Windows.Forms.TextBox()
        Me.Txt_SoLuong = New System.Windows.Forms.TextBox()
        Me.Bt_Them = New System.Windows.Forms.Button()
        Me.Bt_Xoa = New System.Windows.Forms.Button()
        Me.Bt_Thoat = New System.Windows.Forms.Button()
        CType(Me.Data_QLSP, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Data_QLSP
        '
        Me.Data_QLSP.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Data_QLSP.Location = New System.Drawing.Point(42, 42)
        Me.Data_QLSP.Name = "Data_QLSP"
        Me.Data_QLSP.RowHeadersWidth = 51
        Me.Data_QLSP.RowTemplate.Height = 24
        Me.Data_QLSP.Size = New System.Drawing.Size(605, 263)
        Me.Data_QLSP.TabIndex = 0
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(672, 44)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(138, 25)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Tên sản phẩm"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(672, 127)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(42, 25)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Giá"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(672, 89)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(90, 25)
        Me.Label4.TabIndex = 1
        Me.Label4.Text = "Số lượng"
        '
        'Txt_TenSP
        '
        Me.Txt_TenSP.Location = New System.Drawing.Point(823, 44)
        Me.Txt_TenSP.Name = "Txt_TenSP"
        Me.Txt_TenSP.Size = New System.Drawing.Size(253, 22)
        Me.Txt_TenSP.TabIndex = 2
        '
        'Txt_Gia
        '
        Me.Txt_Gia.Location = New System.Drawing.Point(823, 131)
        Me.Txt_Gia.Name = "Txt_Gia"
        Me.Txt_Gia.Size = New System.Drawing.Size(193, 22)
        Me.Txt_Gia.TabIndex = 2
        '
        'Txt_SoLuong
        '
        Me.Txt_SoLuong.Location = New System.Drawing.Point(823, 89)
        Me.Txt_SoLuong.Name = "Txt_SoLuong"
        Me.Txt_SoLuong.Size = New System.Drawing.Size(253, 22)
        Me.Txt_SoLuong.TabIndex = 2
        '
        'Bt_Them
        '
        Me.Bt_Them.Location = New System.Drawing.Point(676, 201)
        Me.Bt_Them.Name = "Bt_Them"
        Me.Bt_Them.Size = New System.Drawing.Size(133, 42)
        Me.Bt_Them.TabIndex = 3
        Me.Bt_Them.Text = "Thêm"
        Me.Bt_Them.UseVisualStyleBackColor = True
        '
        'Bt_Xoa
        '
        Me.Bt_Xoa.Location = New System.Drawing.Point(677, 264)
        Me.Bt_Xoa.Name = "Bt_Xoa"
        Me.Bt_Xoa.Size = New System.Drawing.Size(133, 42)
        Me.Bt_Xoa.TabIndex = 3
        Me.Bt_Xoa.Text = "Xóa"
        Me.Bt_Xoa.UseVisualStyleBackColor = True
        '
        'Bt_Thoat
        '
        Me.Bt_Thoat.Location = New System.Drawing.Point(853, 202)
        Me.Bt_Thoat.Name = "Bt_Thoat"
        Me.Bt_Thoat.Size = New System.Drawing.Size(77, 41)
        Me.Bt_Thoat.TabIndex = 4
        Me.Bt_Thoat.Text = "Thoát"
        Me.Bt_Thoat.UseVisualStyleBackColor = True
        '
        'FormQLSP
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(1114, 407)
        Me.Controls.Add(Me.Bt_Thoat)
        Me.Controls.Add(Me.Bt_Xoa)
        Me.Controls.Add(Me.Bt_Them)
        Me.Controls.Add(Me.Txt_TenSP)
        Me.Controls.Add(Me.Txt_SoLuong)
        Me.Controls.Add(Me.Txt_Gia)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Data_QLSP)
        Me.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Name = "FormQLSP"
        Me.Text = "Quản lí sản phẩm"
        CType(Me.Data_QLSP, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Data_QLSP As DataGridView
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Txt_TenSP As TextBox
    Friend WithEvents Txt_Gia As TextBox
    Friend WithEvents Txt_SoLuong As TextBox
    Friend WithEvents Bt_Them As Button
    Friend WithEvents Bt_Xoa As Button
    Friend WithEvents Bt_Thoat As Button
End Class
