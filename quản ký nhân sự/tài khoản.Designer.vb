<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class tài_khoản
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
        Me.dgvtk = New System.Windows.Forms.DataGridView()
        Me.lblmatk = New System.Windows.Forms.Label()
        Me.lbltentk = New System.Windows.Forms.Label()
        Me.lblmk = New System.Windows.Forms.Label()
        Me.lblquyen = New System.Windows.Forms.Label()
        Me.txtmatk = New System.Windows.Forms.TextBox()
        Me.txttentk = New System.Windows.Forms.TextBox()
        Me.txtmk = New System.Windows.Forms.TextBox()
        Me.txtquyen = New System.Windows.Forms.TextBox()
        Me.btnthem = New System.Windows.Forms.Button()
        Me.btnsua = New System.Windows.Forms.Button()
        Me.btnxoa = New System.Windows.Forms.Button()
        Me.btnthoat = New System.Windows.Forms.Button()
        CType(Me.dgvtk, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvtk
        '
        Me.dgvtk.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvtk.Location = New System.Drawing.Point(69, 12)
        Me.dgvtk.Name = "dgvtk"
        Me.dgvtk.RowHeadersWidth = 51
        Me.dgvtk.RowTemplate.Height = 24
        Me.dgvtk.Size = New System.Drawing.Size(658, 165)
        Me.dgvtk.TabIndex = 0
        '
        'lblmatk
        '
        Me.lblmatk.AutoSize = True
        Me.lblmatk.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblmatk.Location = New System.Drawing.Point(64, 204)
        Me.lblmatk.Name = "lblmatk"
        Me.lblmatk.Size = New System.Drawing.Size(148, 25)
        Me.lblmatk.TabIndex = 1
        Me.lblmatk.Text = "Mã Tài Khoản"
        '
        'lbltentk
        '
        Me.lbltentk.AutoSize = True
        Me.lbltentk.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltentk.Location = New System.Drawing.Point(64, 275)
        Me.lbltentk.Name = "lbltentk"
        Me.lbltentk.Size = New System.Drawing.Size(110, 25)
        Me.lbltentk.TabIndex = 2
        Me.lbltentk.Text = "Username"
        '
        'lblmk
        '
        Me.lblmk.AutoSize = True
        Me.lblmk.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblmk.Location = New System.Drawing.Point(427, 204)
        Me.lblmk.Name = "lblmk"
        Me.lblmk.Size = New System.Drawing.Size(106, 25)
        Me.lblmk.TabIndex = 3
        Me.lblmk.Text = "Password"
        '
        'lblquyen
        '
        Me.lblquyen.AutoSize = True
        Me.lblquyen.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblquyen.Location = New System.Drawing.Point(427, 275)
        Me.lblquyen.Name = "lblquyen"
        Me.lblquyen.Size = New System.Drawing.Size(76, 25)
        Me.lblquyen.TabIndex = 4
        Me.lblquyen.Text = "Quyền"
        '
        'txtmatk
        '
        Me.txtmatk.Location = New System.Drawing.Point(218, 207)
        Me.txtmatk.Name = "txtmatk"
        Me.txtmatk.Size = New System.Drawing.Size(203, 22)
        Me.txtmatk.TabIndex = 5
        '
        'txttentk
        '
        Me.txttentk.Location = New System.Drawing.Point(218, 275)
        Me.txttentk.Name = "txttentk"
        Me.txttentk.Size = New System.Drawing.Size(203, 22)
        Me.txttentk.TabIndex = 6
        '
        'txtmk
        '
        Me.txtmk.Location = New System.Drawing.Point(560, 204)
        Me.txtmk.Name = "txtmk"
        Me.txtmk.Size = New System.Drawing.Size(167, 22)
        Me.txtmk.TabIndex = 7
        '
        'txtquyen
        '
        Me.txtquyen.Location = New System.Drawing.Point(560, 278)
        Me.txtquyen.Name = "txtquyen"
        Me.txtquyen.Size = New System.Drawing.Size(167, 22)
        Me.txtquyen.TabIndex = 8
        '
        'btnthem
        '
        Me.btnthem.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnthem.Location = New System.Drawing.Point(37, 380)
        Me.btnthem.Name = "btnthem"
        Me.btnthem.Size = New System.Drawing.Size(125, 44)
        Me.btnthem.TabIndex = 9
        Me.btnthem.Text = "Thêm"
        Me.btnthem.UseVisualStyleBackColor = True
        '
        'btnsua
        '
        Me.btnsua.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsua.Location = New System.Drawing.Point(230, 380)
        Me.btnsua.Name = "btnsua"
        Me.btnsua.Size = New System.Drawing.Size(125, 44)
        Me.btnsua.TabIndex = 10
        Me.btnsua.Text = "Sửa"
        Me.btnsua.UseVisualStyleBackColor = True
        '
        'btnxoa
        '
        Me.btnxoa.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnxoa.Location = New System.Drawing.Point(422, 380)
        Me.btnxoa.Name = "btnxoa"
        Me.btnxoa.Size = New System.Drawing.Size(125, 44)
        Me.btnxoa.TabIndex = 11
        Me.btnxoa.Text = "Xóa"
        Me.btnxoa.UseVisualStyleBackColor = True
        '
        'btnthoat
        '
        Me.btnthoat.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnthoat.Location = New System.Drawing.Point(619, 380)
        Me.btnthoat.Name = "btnthoat"
        Me.btnthoat.Size = New System.Drawing.Size(125, 44)
        Me.btnthoat.TabIndex = 12
        Me.btnthoat.Text = "Thoát"
        Me.btnthoat.UseVisualStyleBackColor = True
        '
        'tài_khoản
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnthoat)
        Me.Controls.Add(Me.btnxoa)
        Me.Controls.Add(Me.btnsua)
        Me.Controls.Add(Me.btnthem)
        Me.Controls.Add(Me.txtquyen)
        Me.Controls.Add(Me.txtmk)
        Me.Controls.Add(Me.txttentk)
        Me.Controls.Add(Me.txtmatk)
        Me.Controls.Add(Me.lblquyen)
        Me.Controls.Add(Me.lblmk)
        Me.Controls.Add(Me.lbltentk)
        Me.Controls.Add(Me.lblmatk)
        Me.Controls.Add(Me.dgvtk)
        Me.Name = "tài_khoản"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "tài_khoản"
        CType(Me.dgvtk, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvtk As DataGridView
    Friend WithEvents lblmatk As Label
    Friend WithEvents lbltentk As Label
    Friend WithEvents lblmk As Label
    Friend WithEvents lblquyen As Label
    Friend WithEvents txtmatk As TextBox
    Friend WithEvents txttentk As TextBox
    Friend WithEvents txtmk As TextBox
    Friend WithEvents txtquyen As TextBox
    Friend WithEvents btnthem As Button
    Friend WithEvents btnsua As Button
    Friend WithEvents btnxoa As Button
    Friend WithEvents btnthoat As Button
End Class
