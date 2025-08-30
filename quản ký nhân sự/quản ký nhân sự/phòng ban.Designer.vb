<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class phòng_ban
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
        Me.dgvpb = New System.Windows.Forms.DataGridView()
        Me.lbltenpb = New System.Windows.Forms.Label()
        Me.lblmapb = New System.Windows.Forms.Label()
        Me.txttenpb = New System.Windows.Forms.TextBox()
        Me.txtmapb = New System.Windows.Forms.TextBox()
        Me.btnthem = New System.Windows.Forms.Button()
        Me.btnsua = New System.Windows.Forms.Button()
        Me.btnxoa = New System.Windows.Forms.Button()
        Me.btnthoat = New System.Windows.Forms.Button()
        CType(Me.dgvpb, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvpb
        '
        Me.dgvpb.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvpb.Location = New System.Drawing.Point(109, 12)
        Me.dgvpb.Name = "dgvpb"
        Me.dgvpb.RowHeadersWidth = 51
        Me.dgvpb.RowTemplate.Height = 24
        Me.dgvpb.Size = New System.Drawing.Size(589, 150)
        Me.dgvpb.TabIndex = 0
        '
        'lbltenpb
        '
        Me.lbltenpb.AutoSize = True
        Me.lbltenpb.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltenpb.Location = New System.Drawing.Point(104, 266)
        Me.lbltenpb.Name = "lbltenpb"
        Me.lbltenpb.Size = New System.Drawing.Size(162, 25)
        Me.lbltenpb.TabIndex = 1
        Me.lbltenpb.Text = "Tên Phòng Ban"
        '
        'lblmapb
        '
        Me.lblmapb.AutoSize = True
        Me.lblmapb.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblmapb.Location = New System.Drawing.Point(112, 210)
        Me.lblmapb.Name = "lblmapb"
        Me.lblmapb.Size = New System.Drawing.Size(154, 25)
        Me.lblmapb.TabIndex = 2
        Me.lblmapb.Text = "Mã Phòng Ban"
        '
        'txttenpb
        '
        Me.txttenpb.Location = New System.Drawing.Point(294, 270)
        Me.txttenpb.Name = "txttenpb"
        Me.txttenpb.Size = New System.Drawing.Size(404, 22)
        Me.txttenpb.TabIndex = 3
        '
        'txtmapb
        '
        Me.txtmapb.Location = New System.Drawing.Point(294, 214)
        Me.txtmapb.Name = "txtmapb"
        Me.txtmapb.Size = New System.Drawing.Size(404, 22)
        Me.txtmapb.TabIndex = 4
        '
        'btnthem
        '
        Me.btnthem.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnthem.Location = New System.Drawing.Point(58, 341)
        Me.btnthem.Name = "btnthem"
        Me.btnthem.Size = New System.Drawing.Size(119, 50)
        Me.btnthem.TabIndex = 5
        Me.btnthem.Text = "Thêm"
        Me.btnthem.UseVisualStyleBackColor = True
        '
        'btnsua
        '
        Me.btnsua.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsua.Location = New System.Drawing.Point(246, 341)
        Me.btnsua.Name = "btnsua"
        Me.btnsua.Size = New System.Drawing.Size(119, 50)
        Me.btnsua.TabIndex = 6
        Me.btnsua.Text = "Sửa "
        Me.btnsua.UseVisualStyleBackColor = True
        '
        'btnxoa
        '
        Me.btnxoa.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnxoa.Location = New System.Drawing.Point(422, 341)
        Me.btnxoa.Name = "btnxoa"
        Me.btnxoa.Size = New System.Drawing.Size(119, 50)
        Me.btnxoa.TabIndex = 7
        Me.btnxoa.Text = "Xóa"
        Me.btnxoa.UseVisualStyleBackColor = True
        '
        'btnthoat
        '
        Me.btnthoat.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnthoat.Location = New System.Drawing.Point(600, 341)
        Me.btnthoat.Name = "btnthoat"
        Me.btnthoat.Size = New System.Drawing.Size(119, 50)
        Me.btnthoat.TabIndex = 8
        Me.btnthoat.Text = "Thoát"
        Me.btnthoat.UseVisualStyleBackColor = True
        '
        'phòng_ban
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnthoat)
        Me.Controls.Add(Me.btnxoa)
        Me.Controls.Add(Me.btnsua)
        Me.Controls.Add(Me.btnthem)
        Me.Controls.Add(Me.txtmapb)
        Me.Controls.Add(Me.txttenpb)
        Me.Controls.Add(Me.lblmapb)
        Me.Controls.Add(Me.lbltenpb)
        Me.Controls.Add(Me.dgvpb)
        Me.Name = "phòng_ban"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "phòng_ban"
        CType(Me.dgvpb, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvpb As DataGridView
    Friend WithEvents lbltenpb As Label
    Friend WithEvents lblmapb As Label
    Friend WithEvents txttenpb As TextBox
    Friend WithEvents txtmapb As TextBox
    Friend WithEvents btnthem As Button
    Friend WithEvents btnsua As Button
    Friend WithEvents btnxoa As Button
    Friend WithEvents btnthoat As Button
End Class
