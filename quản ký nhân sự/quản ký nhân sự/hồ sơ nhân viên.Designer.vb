<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class hồ_sơ_nhân_viên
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
        Me.dgvnv = New System.Windows.Forms.DataGridView()
        Me.lblmanv = New System.Windows.Forms.Label()
        Me.lbltennv = New System.Windows.Forms.Label()
        Me.lblsdt = New System.Windows.Forms.Label()
        Me.lbldc = New System.Windows.Forms.Label()
        Me.lblemail = New System.Windows.Forms.Label()
        Me.cbocv = New System.Windows.Forms.ComboBox()
        Me.cbopb = New System.Windows.Forms.ComboBox()
        Me.lblcv = New System.Windows.Forms.Label()
        Me.lblpb = New System.Windows.Forms.Label()
        Me.txtmanv = New System.Windows.Forms.TextBox()
        Me.txttennv = New System.Windows.Forms.TextBox()
        Me.txtsdt = New System.Windows.Forms.TextBox()
        Me.txtdc = New System.Windows.Forms.TextBox()
        Me.txtemail = New System.Windows.Forms.TextBox()
        Me.btnthem = New System.Windows.Forms.Button()
        Me.btnsua = New System.Windows.Forms.Button()
        Me.btnxoa = New System.Windows.Forms.Button()
        Me.btntimkiem = New System.Windows.Forms.Button()
        Me.btnthoat = New System.Windows.Forms.Button()
        CType(Me.dgvnv, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvnv
        '
        Me.dgvnv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvnv.Location = New System.Drawing.Point(16, 15)
        Me.dgvnv.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvnv.Name = "dgvnv"
        Me.dgvnv.RowHeadersWidth = 51
        Me.dgvnv.RowTemplate.Height = 24
        Me.dgvnv.Size = New System.Drawing.Size(1125, 250)
        Me.dgvnv.TabIndex = 0
        '
        'lblmanv
        '
        Me.lblmanv.AutoSize = True
        Me.lblmanv.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblmanv.Location = New System.Drawing.Point(12, 298)
        Me.lblmanv.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblmanv.Name = "lblmanv"
        Me.lblmanv.Size = New System.Drawing.Size(126, 20)
        Me.lblmanv.TabIndex = 1
        Me.lblmanv.Text = "Mã Nhân Viên"
        '
        'lbltennv
        '
        Me.lbltennv.AutoSize = True
        Me.lbltennv.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltennv.Location = New System.Drawing.Point(12, 347)
        Me.lbltennv.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbltennv.Name = "lbltennv"
        Me.lbltennv.Size = New System.Drawing.Size(132, 20)
        Me.lbltennv.TabIndex = 2
        Me.lbltennv.Text = "Tên Nhân Viên"
        '
        'lblsdt
        '
        Me.lblsdt.AutoSize = True
        Me.lblsdt.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblsdt.Location = New System.Drawing.Point(12, 391)
        Me.lblsdt.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblsdt.Name = "lblsdt"
        Me.lblsdt.Size = New System.Drawing.Size(127, 20)
        Me.lblsdt.TabIndex = 3
        Me.lblsdt.Text = "Số Điện Thoại"
        '
        'lbldc
        '
        Me.lbldc.AutoSize = True
        Me.lbldc.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbldc.Location = New System.Drawing.Point(478, 298)
        Me.lbldc.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbldc.Name = "lbldc"
        Me.lbldc.Size = New System.Drawing.Size(71, 20)
        Me.lbldc.TabIndex = 4
        Me.lbldc.Text = "Địa Chỉ"
        '
        'lblemail
        '
        Me.lblemail.AutoSize = True
        Me.lblemail.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblemail.Location = New System.Drawing.Point(478, 347)
        Me.lblemail.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblemail.Name = "lblemail"
        Me.lblemail.Size = New System.Drawing.Size(56, 20)
        Me.lblemail.TabIndex = 5
        Me.lblemail.Text = "Email"
        '
        'cbocv
        '
        Me.cbocv.FormattingEnabled = True
        Me.cbocv.Location = New System.Drawing.Point(978, 290)
        Me.cbocv.Name = "cbocv"
        Me.cbocv.Size = New System.Drawing.Size(163, 28)
        Me.cbocv.TabIndex = 6
        '
        'cbopb
        '
        Me.cbopb.FormattingEnabled = True
        Me.cbopb.Location = New System.Drawing.Point(978, 339)
        Me.cbopb.Name = "cbopb"
        Me.cbopb.Size = New System.Drawing.Size(163, 28)
        Me.cbopb.TabIndex = 7
        '
        'lblcv
        '
        Me.lblcv.AutoSize = True
        Me.lblcv.Location = New System.Drawing.Point(847, 298)
        Me.lblcv.Name = "lblcv"
        Me.lblcv.Size = New System.Drawing.Size(80, 20)
        Me.lblcv.TabIndex = 8
        Me.lblcv.Text = "Chức Vụ"
        '
        'lblpb
        '
        Me.lblpb.AutoSize = True
        Me.lblpb.Location = New System.Drawing.Point(847, 347)
        Me.lblpb.Name = "lblpb"
        Me.lblpb.Size = New System.Drawing.Size(100, 20)
        Me.lblpb.TabIndex = 9
        Me.lblpb.Text = "Phòng Ban"
        '
        'txtmanv
        '
        Me.txtmanv.Location = New System.Drawing.Point(160, 295)
        Me.txtmanv.Name = "txtmanv"
        Me.txtmanv.Size = New System.Drawing.Size(185, 27)
        Me.txtmanv.TabIndex = 10
        '
        'txttennv
        '
        Me.txttennv.Location = New System.Drawing.Point(160, 340)
        Me.txttennv.Name = "txttennv"
        Me.txttennv.Size = New System.Drawing.Size(292, 27)
        Me.txttennv.TabIndex = 11
        '
        'txtsdt
        '
        Me.txtsdt.Location = New System.Drawing.Point(160, 388)
        Me.txtsdt.Name = "txtsdt"
        Me.txtsdt.Size = New System.Drawing.Size(185, 27)
        Me.txtsdt.TabIndex = 12
        '
        'txtdc
        '
        Me.txtdc.Location = New System.Drawing.Point(575, 295)
        Me.txtdc.Name = "txtdc"
        Me.txtdc.Size = New System.Drawing.Size(239, 27)
        Me.txtdc.TabIndex = 13
        '
        'txtemail
        '
        Me.txtemail.Location = New System.Drawing.Point(575, 340)
        Me.txtemail.Name = "txtemail"
        Me.txtemail.Size = New System.Drawing.Size(239, 27)
        Me.txtemail.TabIndex = 14
        '
        'btnthem
        '
        Me.btnthem.Location = New System.Drawing.Point(30, 469)
        Me.btnthem.Name = "btnthem"
        Me.btnthem.Size = New System.Drawing.Size(147, 51)
        Me.btnthem.TabIndex = 15
        Me.btnthem.Text = "Thêm"
        Me.btnthem.UseVisualStyleBackColor = True
        '
        'btnsua
        '
        Me.btnsua.Location = New System.Drawing.Point(261, 469)
        Me.btnsua.Name = "btnsua"
        Me.btnsua.Size = New System.Drawing.Size(147, 51)
        Me.btnsua.TabIndex = 16
        Me.btnsua.Text = "Sửa"
        Me.btnsua.UseVisualStyleBackColor = True
        '
        'btnxoa
        '
        Me.btnxoa.Location = New System.Drawing.Point(506, 469)
        Me.btnxoa.Name = "btnxoa"
        Me.btnxoa.Size = New System.Drawing.Size(147, 51)
        Me.btnxoa.TabIndex = 17
        Me.btnxoa.Text = "Xóa"
        Me.btnxoa.UseVisualStyleBackColor = True
        '
        'btntimkiem
        '
        Me.btntimkiem.Location = New System.Drawing.Point(750, 469)
        Me.btntimkiem.Name = "btntimkiem"
        Me.btntimkiem.Size = New System.Drawing.Size(147, 51)
        Me.btntimkiem.TabIndex = 18
        Me.btntimkiem.Text = "Tìm Kiếm"
        Me.btntimkiem.UseVisualStyleBackColor = True
        '
        'btnthoat
        '
        Me.btnthoat.Location = New System.Drawing.Point(978, 469)
        Me.btnthoat.Name = "btnthoat"
        Me.btnthoat.Size = New System.Drawing.Size(147, 51)
        Me.btnthoat.TabIndex = 19
        Me.btnthoat.Text = "Thoát"
        Me.btnthoat.UseVisualStyleBackColor = True
        '
        'hồ_sơ_nhân_viên
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(11.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1158, 563)
        Me.Controls.Add(Me.btnthoat)
        Me.Controls.Add(Me.btntimkiem)
        Me.Controls.Add(Me.btnxoa)
        Me.Controls.Add(Me.btnsua)
        Me.Controls.Add(Me.btnthem)
        Me.Controls.Add(Me.txtemail)
        Me.Controls.Add(Me.txtdc)
        Me.Controls.Add(Me.txtsdt)
        Me.Controls.Add(Me.txttennv)
        Me.Controls.Add(Me.txtmanv)
        Me.Controls.Add(Me.lblpb)
        Me.Controls.Add(Me.lblcv)
        Me.Controls.Add(Me.cbopb)
        Me.Controls.Add(Me.cbocv)
        Me.Controls.Add(Me.lblemail)
        Me.Controls.Add(Me.lbldc)
        Me.Controls.Add(Me.lblsdt)
        Me.Controls.Add(Me.lbltennv)
        Me.Controls.Add(Me.lblmanv)
        Me.Controls.Add(Me.dgvnv)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "hồ_sơ_nhân_viên"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "hồ_sơ_nhân_viên"
        CType(Me.dgvnv, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvnv As DataGridView
    Friend WithEvents lblmanv As Label
    Friend WithEvents lbltennv As Label
    Friend WithEvents lblsdt As Label
    Friend WithEvents lbldc As Label
    Friend WithEvents lblemail As Label
    Friend WithEvents cbocv As ComboBox
    Friend WithEvents cbopb As ComboBox
    Friend WithEvents lblcv As Label
    Friend WithEvents lblpb As Label
    Friend WithEvents txtmanv As TextBox
    Friend WithEvents txttennv As TextBox
    Friend WithEvents txtsdt As TextBox
    Friend WithEvents txtdc As TextBox
    Friend WithEvents txtemail As TextBox
    Friend WithEvents btnthem As Button
    Friend WithEvents btnsua As Button
    Friend WithEvents btnxoa As Button
    Friend WithEvents btntimkiem As Button
    Friend WithEvents btnthoat As Button
End Class
