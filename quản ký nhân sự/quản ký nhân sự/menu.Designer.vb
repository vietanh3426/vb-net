<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class menu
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
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.DanhMụcToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ChứcVụToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PhòngBanToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.HợpĐồngToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.QuảnLýHồSưoToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.HồSơNhânViênToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.QuảnLýTàiKhoảnToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TàiKhoảnToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ThoátToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.DanhMụcToolStripMenuItem, Me.QuảnLýHồSưoToolStripMenuItem, Me.QuảnLýTàiKhoảnToolStripMenuItem, Me.ThoátToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(800, 36)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'DanhMụcToolStripMenuItem
        '
        Me.DanhMụcToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ChứcVụToolStripMenuItem, Me.PhòngBanToolStripMenuItem, Me.HợpĐồngToolStripMenuItem})
        Me.DanhMụcToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DanhMụcToolStripMenuItem.Name = "DanhMụcToolStripMenuItem"
        Me.DanhMụcToolStripMenuItem.Size = New System.Drawing.Size(123, 32)
        Me.DanhMụcToolStripMenuItem.Text = "Danh Mục"
        '
        'ChứcVụToolStripMenuItem
        '
        Me.ChứcVụToolStripMenuItem.Name = "ChứcVụToolStripMenuItem"
        Me.ChứcVụToolStripMenuItem.Size = New System.Drawing.Size(224, 32)
        Me.ChứcVụToolStripMenuItem.Text = "Chức Vụ"
        '
        'PhòngBanToolStripMenuItem
        '
        Me.PhòngBanToolStripMenuItem.Name = "PhòngBanToolStripMenuItem"
        Me.PhòngBanToolStripMenuItem.Size = New System.Drawing.Size(224, 32)
        Me.PhòngBanToolStripMenuItem.Text = "Phòng Ban"
        '
        'HợpĐồngToolStripMenuItem
        '
        Me.HợpĐồngToolStripMenuItem.Name = "HợpĐồngToolStripMenuItem"
        Me.HợpĐồngToolStripMenuItem.Size = New System.Drawing.Size(224, 32)
        Me.HợpĐồngToolStripMenuItem.Text = "Hợp Đồng"
        '
        'QuảnLýHồSưoToolStripMenuItem
        '
        Me.QuảnLýHồSưoToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.HồSơNhânViênToolStripMenuItem})
        Me.QuảnLýHồSưoToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.QuảnLýHồSưoToolStripMenuItem.Name = "QuảnLýHồSưoToolStripMenuItem"
        Me.QuảnLýHồSưoToolStripMenuItem.Size = New System.Drawing.Size(165, 32)
        Me.QuảnLýHồSưoToolStripMenuItem.Text = "Quản Lý Hồ Sơ"
        '
        'HồSơNhânViênToolStripMenuItem
        '
        Me.HồSơNhânViênToolStripMenuItem.Name = "HồSơNhânViênToolStripMenuItem"
        Me.HồSơNhânViênToolStripMenuItem.Size = New System.Drawing.Size(260, 32)
        Me.HồSơNhânViênToolStripMenuItem.Text = "Hồ Sơ Nhân Viên"
        '
        'QuảnLýTàiKhoảnToolStripMenuItem
        '
        Me.QuảnLýTàiKhoảnToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.TàiKhoảnToolStripMenuItem})
        Me.QuảnLýTàiKhoảnToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.QuảnLýTàiKhoảnToolStripMenuItem.Name = "QuảnLýTàiKhoảnToolStripMenuItem"
        Me.QuảnLýTàiKhoảnToolStripMenuItem.Size = New System.Drawing.Size(201, 32)
        Me.QuảnLýTàiKhoảnToolStripMenuItem.Text = "Quản Lý Tài Khoản"
        '
        'TàiKhoảnToolStripMenuItem
        '
        Me.TàiKhoảnToolStripMenuItem.Name = "TàiKhoảnToolStripMenuItem"
        Me.TàiKhoảnToolStripMenuItem.Size = New System.Drawing.Size(224, 32)
        Me.TàiKhoảnToolStripMenuItem.Text = "Tài Khoản"
        '
        'ThoátToolStripMenuItem
        '
        Me.ThoátToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ThoátToolStripMenuItem.Name = "ThoátToolStripMenuItem"
        Me.ThoátToolStripMenuItem.Size = New System.Drawing.Size(81, 32)
        Me.ThoátToolStripMenuItem.Text = "Thoát"
        '
        'menu
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "menu"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "menu"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents DanhMụcToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ChứcVụToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PhòngBanToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents HợpĐồngToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents QuảnLýHồSưoToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents HồSơNhânViênToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents QuảnLýTàiKhoảnToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TàiKhoảnToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ThoátToolStripMenuItem As ToolStripMenuItem
End Class
