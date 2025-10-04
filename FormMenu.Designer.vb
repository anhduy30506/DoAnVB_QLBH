<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormMenu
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
        Me.Bt_QLSP = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Bt_QLKH = New System.Windows.Forms.Button()
        Me.Bt_TaoHD = New System.Windows.Forms.Button()
        Me.Bt_HD = New System.Windows.Forms.Button()
        Me.Button_Thoat = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Bt_QLSP
        '
        Me.Bt_QLSP.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Bt_QLSP.Location = New System.Drawing.Point(75, 141)
        Me.Bt_QLSP.Name = "Bt_QLSP"
        Me.Bt_QLSP.Size = New System.Drawing.Size(245, 61)
        Me.Bt_QLSP.TabIndex = 0
        Me.Bt_QLSP.Text = "Quản lí sản phẩm"
        Me.Bt_QLSP.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label1.Font = New System.Drawing.Font("Times New Roman", 25.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(295, 48)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(154, 49)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "MENU"
        '
        'Bt_QLKH
        '
        Me.Bt_QLKH.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Bt_QLKH.Location = New System.Drawing.Point(75, 245)
        Me.Bt_QLKH.Name = "Bt_QLKH"
        Me.Bt_QLKH.Size = New System.Drawing.Size(245, 61)
        Me.Bt_QLKH.TabIndex = 0
        Me.Bt_QLKH.Text = "Quản lí khách hàng"
        Me.Bt_QLKH.UseVisualStyleBackColor = True
        '
        'Bt_TaoHD
        '
        Me.Bt_TaoHD.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Bt_TaoHD.Location = New System.Drawing.Point(378, 141)
        Me.Bt_TaoHD.Name = "Bt_TaoHD"
        Me.Bt_TaoHD.Size = New System.Drawing.Size(221, 61)
        Me.Bt_TaoHD.TabIndex = 0
        Me.Bt_TaoHD.Text = "Tạo hóa đơn"
        Me.Bt_TaoHD.UseVisualStyleBackColor = True
        '
        'Bt_HD
        '
        Me.Bt_HD.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Bt_HD.Location = New System.Drawing.Point(378, 245)
        Me.Bt_HD.Name = "Bt_HD"
        Me.Bt_HD.Size = New System.Drawing.Size(221, 61)
        Me.Bt_HD.TabIndex = 0
        Me.Bt_HD.Text = "Quản lí hóa đơn"
        Me.Bt_HD.UseVisualStyleBackColor = True
        '
        'Button_Thoat
        '
        Me.Button_Thoat.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button_Thoat.Location = New System.Drawing.Point(508, 348)
        Me.Button_Thoat.Name = "Button_Thoat"
        Me.Button_Thoat.Size = New System.Drawing.Size(91, 46)
        Me.Button_Thoat.TabIndex = 2
        Me.Button_Thoat.Text = "Thoát"
        Me.Button_Thoat.UseVisualStyleBackColor = True
        '
        'FormMenu
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(737, 514)
        Me.Controls.Add(Me.Button_Thoat)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Bt_HD)
        Me.Controls.Add(Me.Bt_TaoHD)
        Me.Controls.Add(Me.Bt_QLKH)
        Me.Controls.Add(Me.Bt_QLSP)
        Me.Name = "FormMenu"
        Me.Text = "Menu"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Bt_QLSP As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Bt_QLKH As Button
    Friend WithEvents Bt_TaoHD As Button
    Friend WithEvents Bt_HD As Button
    Friend WithEvents Button_Thoat As Button
End Class
