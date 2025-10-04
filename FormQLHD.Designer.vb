<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormQLHD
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
        Me.dgvHoaDon = New System.Windows.Forms.DataGridView()
        Me.btnThemMoi = New System.Windows.Forms.Button()
        Me.btnXoa = New System.Windows.Forms.Button()
        Me.btnTim = New System.Windows.Forms.Button()
        Me.txtTimKiem = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnThoat = New System.Windows.Forms.Button()
        CType(Me.dgvHoaDon, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvHoaDon
        '
        Me.dgvHoaDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvHoaDon.Location = New System.Drawing.Point(70, 61)
        Me.dgvHoaDon.Name = "dgvHoaDon"
        Me.dgvHoaDon.RowHeadersWidth = 51
        Me.dgvHoaDon.RowTemplate.Height = 24
        Me.dgvHoaDon.Size = New System.Drawing.Size(846, 256)
        Me.dgvHoaDon.TabIndex = 0
        '
        'btnThemMoi
        '
        Me.btnThemMoi.Location = New System.Drawing.Point(70, 368)
        Me.btnThemMoi.Name = "btnThemMoi"
        Me.btnThemMoi.Size = New System.Drawing.Size(125, 49)
        Me.btnThemMoi.TabIndex = 1
        Me.btnThemMoi.Text = "Thêm"
        Me.btnThemMoi.UseVisualStyleBackColor = True
        '
        'btnXoa
        '
        Me.btnXoa.Location = New System.Drawing.Point(268, 368)
        Me.btnXoa.Name = "btnXoa"
        Me.btnXoa.Size = New System.Drawing.Size(125, 49)
        Me.btnXoa.TabIndex = 1
        Me.btnXoa.Text = "Xóa"
        Me.btnXoa.UseVisualStyleBackColor = True
        '
        'btnTim
        '
        Me.btnTim.Location = New System.Drawing.Point(470, 368)
        Me.btnTim.Name = "btnTim"
        Me.btnTim.Size = New System.Drawing.Size(125, 49)
        Me.btnTim.TabIndex = 1
        Me.btnTim.Text = "Tìm"
        Me.btnTim.UseVisualStyleBackColor = True
        '
        'txtTimKiem
        '
        Me.txtTimKiem.Location = New System.Drawing.Point(645, 395)
        Me.txtTimKiem.Name = "txtTimKiem"
        Me.txtTimKiem.Size = New System.Drawing.Size(271, 22)
        Me.txtTimKiem.TabIndex = 2
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(656, 368)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(249, 16)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Nhập tên khách hàng hoặc tên sản phẩm"
        '
        'btnThoat
        '
        Me.btnThoat.Location = New System.Drawing.Point(791, 448)
        Me.btnThoat.Name = "btnThoat"
        Me.btnThoat.Size = New System.Drawing.Size(125, 49)
        Me.btnThoat.TabIndex = 1
        Me.btnThoat.Text = "Thoát"
        Me.btnThoat.UseVisualStyleBackColor = True
        '
        'FormQLHD
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(977, 538)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtTimKiem)
        Me.Controls.Add(Me.btnTim)
        Me.Controls.Add(Me.btnXoa)
        Me.Controls.Add(Me.btnThoat)
        Me.Controls.Add(Me.btnThemMoi)
        Me.Controls.Add(Me.dgvHoaDon)
        Me.Name = "FormQLHD"
        Me.Text = "FormQLHD"
        CType(Me.dgvHoaDon, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvHoaDon As DataGridView
    Friend WithEvents btnThemMoi As Button
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnTim As Button
    Friend WithEvents txtTimKiem As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnThoat As Button
End Class
