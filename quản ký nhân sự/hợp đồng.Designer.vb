<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class hợp_đồng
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
        Me.dgvhd = New System.Windows.Forms.DataGridView()
        Me.lblmahd = New System.Windows.Forms.Label()
        Me.lblloaihd = New System.Windows.Forms.Label()
        Me.lbltennv = New System.Windows.Forms.Label()
        Me.lbllluong = New System.Windows.Forms.Label()
        Me.lblngaybd = New System.Windows.Forms.Label()
        Me.lblngaykt = New System.Windows.Forms.Label()
        Me.txtmahd = New System.Windows.Forms.TextBox()
        Me.txtloaihd = New System.Windows.Forms.TextBox()
        Me.txttennv = New System.Windows.Forms.TextBox()
        Me.txtluong = New System.Windows.Forms.TextBox()
        Me.txtngaybd = New System.Windows.Forms.TextBox()
        Me.txtngaykt = New System.Windows.Forms.TextBox()
        Me.cbopb = New System.Windows.Forms.ComboBox()
        Me.cbocv = New System.Windows.Forms.ComboBox()
        Me.lblpb = New System.Windows.Forms.Label()
        Me.lblcv = New System.Windows.Forms.Label()
        Me.btnthem = New System.Windows.Forms.Button()
        Me.btnsua = New System.Windows.Forms.Button()
        Me.btnxoa = New System.Windows.Forms.Button()
        Me.btntimkiem = New System.Windows.Forms.Button()
        Me.btnthoat = New System.Windows.Forms.Button()
        CType(Me.dgvhd, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvhd
        '
        Me.dgvhd.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvhd.Location = New System.Drawing.Point(18, 12)
        Me.dgvhd.Name = "dgvhd"
        Me.dgvhd.RowHeadersWidth = 51
        Me.dgvhd.RowTemplate.Height = 24
        Me.dgvhd.Size = New System.Drawing.Size(1063, 229)
        Me.dgvhd.TabIndex = 0
        '
        'lblmahd
        '
        Me.lblmahd.AutoSize = True
        Me.lblmahd.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblmahd.Location = New System.Drawing.Point(14, 259)
        Me.lblmahd.Name = "lblmahd"
        Me.lblmahd.Size = New System.Drawing.Size(123, 20)
        Me.lblmahd.TabIndex = 1
        Me.lblmahd.Text = "Mã Hợp Đồng"
        '
        'lblloaihd
        '
        Me.lblloaihd.AutoSize = True
        Me.lblloaihd.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblloaihd.Location = New System.Drawing.Point(14, 308)
        Me.lblloaihd.Name = "lblloaihd"
        Me.lblloaihd.Size = New System.Drawing.Size(134, 20)
        Me.lblloaihd.TabIndex = 2
        Me.lblloaihd.Text = "Loại Hợp Đồng"
        '
        'lbltennv
        '
        Me.lbltennv.AutoSize = True
        Me.lbltennv.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltennv.Location = New System.Drawing.Point(349, 259)
        Me.lbltennv.Name = "lbltennv"
        Me.lbltennv.Size = New System.Drawing.Size(132, 20)
        Me.lbltennv.TabIndex = 3
        Me.lbltennv.Text = "Tên Nhân Viên"
        '
        'lbllluong
        '
        Me.lbllluong.AutoSize = True
        Me.lbllluong.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbllluong.Location = New System.Drawing.Point(349, 308)
        Me.lbllluong.Name = "lbllluong"
        Me.lbllluong.Size = New System.Drawing.Size(60, 20)
        Me.lbllluong.TabIndex = 5
        Me.lbllluong.Text = "Lương"
        '
        'lblngaybd
        '
        Me.lblngaybd.AutoSize = True
        Me.lblngaybd.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblngaybd.Location = New System.Drawing.Point(767, 259)
        Me.lblngaybd.Name = "lblngaybd"
        Me.lblngaybd.Size = New System.Drawing.Size(125, 20)
        Me.lblngaybd.TabIndex = 6
        Me.lblngaybd.Text = "Ngày Bắt Đầu"
        '
        'lblngaykt
        '
        Me.lblngaykt.AutoSize = True
        Me.lblngaykt.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblngaykt.Location = New System.Drawing.Point(767, 308)
        Me.lblngaykt.Name = "lblngaykt"
        Me.lblngaykt.Size = New System.Drawing.Size(132, 20)
        Me.lblngaykt.TabIndex = 7
        Me.lblngaykt.Text = "Ngày Kết Thúc"
        '
        'txtmahd
        '
        Me.txtmahd.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtmahd.Location = New System.Drawing.Point(172, 259)
        Me.txtmahd.Name = "txtmahd"
        Me.txtmahd.Size = New System.Drawing.Size(140, 24)
        Me.txtmahd.TabIndex = 8
        '
        'txtloaihd
        '
        Me.txtloaihd.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtloaihd.Location = New System.Drawing.Point(172, 306)
        Me.txtloaihd.Name = "txtloaihd"
        Me.txtloaihd.Size = New System.Drawing.Size(140, 24)
        Me.txtloaihd.TabIndex = 9
        '
        'txttennv
        '
        Me.txttennv.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txttennv.Location = New System.Drawing.Point(500, 259)
        Me.txttennv.Name = "txttennv"
        Me.txttennv.Size = New System.Drawing.Size(245, 24)
        Me.txttennv.TabIndex = 10
        '
        'txtluong
        '
        Me.txtluong.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtluong.Location = New System.Drawing.Point(500, 306)
        Me.txtluong.Name = "txtluong"
        Me.txtluong.Size = New System.Drawing.Size(245, 24)
        Me.txtluong.TabIndex = 11
        '
        'txtngaybd
        '
        Me.txtngaybd.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtngaybd.Location = New System.Drawing.Point(919, 259)
        Me.txtngaybd.Name = "txtngaybd"
        Me.txtngaybd.Size = New System.Drawing.Size(162, 24)
        Me.txtngaybd.TabIndex = 12
        '
        'txtngaykt
        '
        Me.txtngaykt.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtngaykt.Location = New System.Drawing.Point(919, 304)
        Me.txtngaykt.Name = "txtngaykt"
        Me.txtngaykt.Size = New System.Drawing.Size(162, 24)
        Me.txtngaykt.TabIndex = 13
        '
        'cbopb
        '
        Me.cbopb.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbopb.FormattingEnabled = True
        Me.cbopb.Location = New System.Drawing.Point(500, 359)
        Me.cbopb.Name = "cbopb"
        Me.cbopb.Size = New System.Drawing.Size(162, 24)
        Me.cbopb.TabIndex = 14
        '
        'cbocv
        '
        Me.cbocv.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbocv.FormattingEnabled = True
        Me.cbocv.Location = New System.Drawing.Point(919, 359)
        Me.cbocv.Name = "cbocv"
        Me.cbocv.Size = New System.Drawing.Size(162, 24)
        Me.cbocv.TabIndex = 15
        '
        'lblpb
        '
        Me.lblpb.AutoSize = True
        Me.lblpb.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblpb.Location = New System.Drawing.Point(349, 359)
        Me.lblpb.Name = "lblpb"
        Me.lblpb.Size = New System.Drawing.Size(100, 20)
        Me.lblpb.TabIndex = 16
        Me.lblpb.Text = "Phòng Ban"
        '
        'lblcv
        '
        Me.lblcv.AutoSize = True
        Me.lblcv.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblcv.Location = New System.Drawing.Point(767, 359)
        Me.lblcv.Name = "lblcv"
        Me.lblcv.Size = New System.Drawing.Size(80, 20)
        Me.lblcv.TabIndex = 17
        Me.lblcv.Text = "Chức Vụ"
        '
        'btnthem
        '
        Me.btnthem.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnthem.Location = New System.Drawing.Point(29, 457)
        Me.btnthem.Name = "btnthem"
        Me.btnthem.Size = New System.Drawing.Size(119, 47)
        Me.btnthem.TabIndex = 18
        Me.btnthem.Text = "Thêm"
        Me.btnthem.UseVisualStyleBackColor = True
        '
        'btnsua
        '
        Me.btnsua.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsua.Location = New System.Drawing.Point(236, 457)
        Me.btnsua.Name = "btnsua"
        Me.btnsua.Size = New System.Drawing.Size(119, 47)
        Me.btnsua.TabIndex = 19
        Me.btnsua.Text = "Sửa"
        Me.btnsua.UseVisualStyleBackColor = True
        '
        'btnxoa
        '
        Me.btnxoa.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnxoa.Location = New System.Drawing.Point(470, 457)
        Me.btnxoa.Name = "btnxoa"
        Me.btnxoa.Size = New System.Drawing.Size(119, 47)
        Me.btnxoa.TabIndex = 20
        Me.btnxoa.Text = "Xóa"
        Me.btnxoa.UseVisualStyleBackColor = True
        '
        'btntimkiem
        '
        Me.btntimkiem.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btntimkiem.Location = New System.Drawing.Point(696, 457)
        Me.btntimkiem.Name = "btntimkiem"
        Me.btntimkiem.Size = New System.Drawing.Size(119, 47)
        Me.btntimkiem.TabIndex = 21
        Me.btntimkiem.Text = "Tìm Kiếm"
        Me.btntimkiem.UseVisualStyleBackColor = True
        '
        'btnthoat
        '
        Me.btnthoat.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnthoat.Location = New System.Drawing.Point(905, 457)
        Me.btnthoat.Name = "btnthoat"
        Me.btnthoat.Size = New System.Drawing.Size(119, 47)
        Me.btnthoat.TabIndex = 22
        Me.btnthoat.Text = "Thoát"
        Me.btnthoat.UseVisualStyleBackColor = True
        '
        'hợp_đồng
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1093, 563)
        Me.Controls.Add(Me.btnthoat)
        Me.Controls.Add(Me.btntimkiem)
        Me.Controls.Add(Me.btnxoa)
        Me.Controls.Add(Me.btnsua)
        Me.Controls.Add(Me.btnthem)
        Me.Controls.Add(Me.lblcv)
        Me.Controls.Add(Me.lblpb)
        Me.Controls.Add(Me.cbocv)
        Me.Controls.Add(Me.cbopb)
        Me.Controls.Add(Me.txtngaykt)
        Me.Controls.Add(Me.txtngaybd)
        Me.Controls.Add(Me.txtluong)
        Me.Controls.Add(Me.txttennv)
        Me.Controls.Add(Me.txtloaihd)
        Me.Controls.Add(Me.txtmahd)
        Me.Controls.Add(Me.lblngaykt)
        Me.Controls.Add(Me.lblngaybd)
        Me.Controls.Add(Me.lbllluong)
        Me.Controls.Add(Me.lbltennv)
        Me.Controls.Add(Me.lblloaihd)
        Me.Controls.Add(Me.lblmahd)
        Me.Controls.Add(Me.dgvhd)
        Me.Name = "hợp_đồng"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "hợp_đồng"
        CType(Me.dgvhd, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvhd As DataGridView
    Friend WithEvents lblmahd As Label
    Friend WithEvents lblloaihd As Label
    Friend WithEvents lbltennv As Label
    Friend WithEvents lbllluong As Label
    Friend WithEvents lblngaybd As Label
    Friend WithEvents lblngaykt As Label
    Friend WithEvents txtmahd As TextBox
    Friend WithEvents txtloaihd As TextBox
    Friend WithEvents txttennv As TextBox
    Friend WithEvents txtluong As TextBox
    Friend WithEvents txtngaybd As TextBox
    Friend WithEvents txtngaykt As TextBox
    Friend WithEvents cbopb As ComboBox
    Friend WithEvents cbocv As ComboBox
    Friend WithEvents lblpb As Label
    Friend WithEvents lblcv As Label
    Friend WithEvents btnthem As Button
    Friend WithEvents btnsua As Button
    Friend WithEvents btnxoa As Button
    Friend WithEvents btntimkiem As Button
    Friend WithEvents btnthoat As Button
End Class
