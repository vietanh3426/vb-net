<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class chức_vụ
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.dgvcv = New System.Windows.Forms.DataGridView()
        Me.lblmacv = New System.Windows.Forms.Label()
        Me.lbltencv = New System.Windows.Forms.Label()
        Me.txttencv = New System.Windows.Forms.TextBox()
        Me.txtmacv = New System.Windows.Forms.TextBox()
        Me.btnthem = New System.Windows.Forms.Button()
        Me.btnsua = New System.Windows.Forms.Button()
        Me.btnxoa = New System.Windows.Forms.Button()
        Me.btnthoat = New System.Windows.Forms.Button()
        CType(Me.dgvcv, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvcv
        '
        Me.dgvcv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvcv.Location = New System.Drawing.Point(117, 12)
        Me.dgvcv.Name = "dgvcv"
        Me.dgvcv.RowHeadersWidth = 51
        Me.dgvcv.RowTemplate.Height = 24
        Me.dgvcv.Size = New System.Drawing.Size(568, 150)
        Me.dgvcv.TabIndex = 0
        '
        'lblmacv
        '
        Me.lblmacv.AutoSize = True
        Me.lblmacv.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblmacv.Location = New System.Drawing.Point(112, 209)
        Me.lblmacv.Name = "lblmacv"
        Me.lblmacv.Size = New System.Drawing.Size(132, 25)
        Me.lblmacv.TabIndex = 1
        Me.lblmacv.Text = "Mã Chức Vụ"
        '
        'lbltencv
        '
        Me.lbltencv.AutoSize = True
        Me.lbltencv.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltencv.Location = New System.Drawing.Point(112, 269)
        Me.lbltencv.Name = "lbltencv"
        Me.lbltencv.Size = New System.Drawing.Size(140, 25)
        Me.lbltencv.TabIndex = 2
        Me.lbltencv.Text = "Tên Chức Vụ"
        '
        'txttencv
        '
        Me.txttencv.Location = New System.Drawing.Point(276, 269)
        Me.txttencv.Name = "txttencv"
        Me.txttencv.Size = New System.Drawing.Size(409, 22)
        Me.txttencv.TabIndex = 3
        '
        'txtmacv
        '
        Me.txtmacv.Location = New System.Drawing.Point(276, 213)
        Me.txtmacv.Name = "txtmacv"
        Me.txtmacv.Size = New System.Drawing.Size(409, 22)
        Me.txtmacv.TabIndex = 4
        '
        'btnthem
        '
        Me.btnthem.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnthem.Location = New System.Drawing.Point(28, 340)
        Me.btnthem.Name = "btnthem"
        Me.btnthem.Size = New System.Drawing.Size(125, 46)
        Me.btnthem.TabIndex = 5
        Me.btnthem.Text = "Thêm"
        Me.btnthem.UseVisualStyleBackColor = True
        '
        'btnsua
        '
        Me.btnsua.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsua.Location = New System.Drawing.Point(221, 340)
        Me.btnsua.Name = "btnsua"
        Me.btnsua.Size = New System.Drawing.Size(125, 46)
        Me.btnsua.TabIndex = 6
        Me.btnsua.Text = "Sửa"
        Me.btnsua.UseVisualStyleBackColor = True
        '
        'btnxoa
        '
        Me.btnxoa.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnxoa.Location = New System.Drawing.Point(410, 340)
        Me.btnxoa.Name = "btnxoa"
        Me.btnxoa.Size = New System.Drawing.Size(125, 46)
        Me.btnxoa.TabIndex = 7
        Me.btnxoa.Text = "Xóa"
        Me.btnxoa.UseVisualStyleBackColor = True
        '
        'btnthoat
        '
        Me.btnthoat.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnthoat.Location = New System.Drawing.Point(595, 340)
        Me.btnthoat.Name = "btnthoat"
        Me.btnthoat.Size = New System.Drawing.Size(125, 46)
        Me.btnthoat.TabIndex = 8
        Me.btnthoat.Text = "Thoát"
        Me.btnthoat.UseVisualStyleBackColor = True
        '
        'chức_vụ
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnthoat)
        Me.Controls.Add(Me.btnxoa)
        Me.Controls.Add(Me.btnsua)
        Me.Controls.Add(Me.btnthem)
        Me.Controls.Add(Me.txtmacv)
        Me.Controls.Add(Me.txttencv)
        Me.Controls.Add(Me.lbltencv)
        Me.Controls.Add(Me.lblmacv)
        Me.Controls.Add(Me.dgvcv)
        Me.Name = "chức_vụ"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "chức_vụ"
        CType(Me.dgvcv, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvcv As DataGridView
    Friend WithEvents lblmacv As Label
    Friend WithEvents lbltencv As Label
    Friend WithEvents txttencv As TextBox
    Friend WithEvents txtmacv As TextBox
    Friend WithEvents btnthem As Button
    Friend WithEvents btnsua As Button
    Friend WithEvents btnxoa As Button
    Friend WithEvents btnthoat As Button
End Class
