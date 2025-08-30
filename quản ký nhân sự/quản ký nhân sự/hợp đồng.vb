Imports System.Data.SqlClient
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class hợp_đồng
    Dim connectionString As String = "Data Source=.\SQLEXPRESS;Initial Catalog=quanly_nhansu;Integrated Security=True"
    Private Sub loadhd()
        Dim query As String = "SELECT 
    mahd,
    loaihd,
    ngaybd,
    ngaykt,
    luong,
    tennv,
    tencv,
    tenpb
FROM hopdong;
;
 "
        Using conn As New SqlConnection(connectionString)
            Using adapter As New SqlDataAdapter(query, conn)
                Dim dt As New DataTable()
                Try
                    conn.Open()
                    adapter.Fill(dt)
                    dgvhd.DataSource = dt
                Catch ex As Exception
                    MessageBox.Show("❌ Lỗi khi load dữ liệu: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub
    Private Sub loadpb()
        Dim query As String = "SELECT * FROM phongban"

        Using conn As New SqlConnection(connectionString)
            Using adapter As New SqlDataAdapter(query, conn)
                Dim dt As New DataTable()
                Try
                    conn.Open()
                    adapter.Fill(dt)

                    cbopb.DataSource = dt
                    cbopb.DisplayMember = "tenphongban"
                    cbopb.ValueMember = "mapb"
                Catch ex As Exception
                    MessageBox.Show("❌ Lỗi khi load dữ liệu: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub
    Private Sub loadcv()
        Dim query As String = "SELECT * FROM chucvu"

        Using conn As New SqlConnection(connectionString)
            Using adapter As New SqlDataAdapter(query, conn)
                Dim dt As New DataTable()
                Try
                    conn.Open()
                    adapter.Fill(dt)

                    cbocv.DataSource = dt
                    cbocv.DisplayMember = "tenchucvu"
                    cbocv.ValueMember = "macv"
                Catch ex As Exception
                    MessageBox.Show("❌ Lỗi khi load dữ liệu: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtmahd.TextChanged

    End Sub

    Private Sub TextBox5_TextChanged(sender As Object, e As EventArgs) Handles txtngaybd.TextChanged

    End Sub

    Private Sub hợp_đồng_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadhd()
        loadcv()
        loadpb()
    End Sub
    Private Sub themhd(mahd As String, loaihd As String, ngaybd As String, ngaykt As String, luong As String, tennv As String, tencv As String, tenpb As String)
        Dim query As String = "INSERT INTO hopdong (mahd, loaihd, ngaybd, ngaykt, luong, tennv, tencv, tenpb) " &
                          "VALUES (@mahd, @loaihd, @ngaybd, @ngaykt, @luong, @tennv, @tencv, @tenpb)"

        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@mahd", mahd)
                cmd.Parameters.AddWithValue("@loaihd", loaihd)
                cmd.Parameters.AddWithValue("@ngaybd", ngaybd)
                cmd.Parameters.AddWithValue("@ngaykt", ngaykt)
                cmd.Parameters.AddWithValue("@luong", luong)
                cmd.Parameters.AddWithValue("@tennv", tennv)
                cmd.Parameters.AddWithValue("@tencv", tencv)
                cmd.Parameters.AddWithValue("@tenpb", tenpb)

                Try
                    conn.Open()
                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()

                    If rowsAffected > 0 Then
                        MessageBox.Show("Thêm hợp đồng thành công")
                    Else
                        MessageBox.Show("Không thể thêm hợp đồng")
                    End If
                Catch ex As Exception
                    MessageBox.Show("❌ Lỗi: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

    Private Sub btnthem_Click(sender As Object, e As EventArgs) Handles btnthem.Click

        Dim mahd As String = txtmahd.Text
        Dim loaihd As String = txtloaihd.Text
        Dim ngaybd As String = txtngaybd.Text
        Dim ngaykt As String = txtngaykt.Text
        Dim luong As String = txtluong.Text
        Dim tennv As String = txttennv.Text
        Dim tencv As String = cbocv.SelectedValue.ToString()
        Dim tenpb As String = cbopb.SelectedValue.ToString()

        If mahd = "" OrElse loaihd = "" OrElse ngaybd = "" OrElse ngaykt = "" OrElse luong = "" OrElse tennv = "" OrElse tencv = "" OrElse tenpb = "" Then
            MessageBox.Show("Vui lòng điền đầy đủ thông tin")
            Return
        End If

        themhd(mahd, loaihd, ngaybd, ngaykt, luong, tennv, tencv, tenpb)
        loadpb()
        loadcv()
        loadhd()
    End Sub
    Private Sub suahd(mahd As String, loaihd As String, ngaybd As String, ngaykt As String, luong As String, tennv As String, tencv As String, tenpb As String)
        Dim query As String = "UPDATE hopdong " &
                          "SET mahd = @mahd, loaihd = @loaihd, ngaybd = @ngaybd, ngaykt = @ngaykt, luong = @luong, tennv = @tennv, tencv = @tencv, tenpb = @tenpb " &
                          "WHERE mahd = @mahd"

        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@mahd", mahd)
                cmd.Parameters.AddWithValue("@loaihd", loaihd)
                cmd.Parameters.AddWithValue("@ngaybd", ngaybd)
                cmd.Parameters.AddWithValue("@ngaykt", ngaykt)
                cmd.Parameters.AddWithValue("@luong", luong)
                cmd.Parameters.AddWithValue("@tennv", tennv)
                cmd.Parameters.AddWithValue("@tencv", tencv)
                cmd.Parameters.AddWithValue("@tenpb", tenpb)

                Try
                    conn.Open()
                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()

                    If rowsAffected > 0 Then
                        MessageBox.Show("Sửa hợp đồng thành công")
                    Else
                        MessageBox.Show("Không thể sửa hợp đồng")
                    End If
                Catch ex As Exception
                    MessageBox.Show("❌ Lỗi: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

    Private Sub btnsua_Click(sender As Object, e As EventArgs) Handles btnsua.Click
        Dim mahd As String = txtmahd.Text
        Dim loaihd As String = txtloaihd.Text
        Dim ngaybd As String = txtngaybd.Text
        Dim ngaykt As String = txtngaykt.Text
        Dim luong As String = txtluong.Text
        Dim tennv As String = txttennv.Text
        Dim tencv As String = cbocv.SelectedValue.ToString()
        Dim tenpb As String = cbopb.SelectedValue.ToString()

        If mahd = "" OrElse loaihd = "" OrElse ngaybd = "" OrElse ngaykt = "" OrElse luong = "" OrElse tennv = "" OrElse tencv = "" OrElse tenpb = "" Then
            MessageBox.Show("Vui lòng điền đầy đủ thông tin")
            Return
        End If

        suahd(mahd, loaihd, ngaybd, ngaykt, luong, tennv, tencv, tenpb)
        loadpb()
        loadcv()
        loadhd()
    End Sub
    Private Sub xoahd(mahd As String)
        Dim query As String = "DELETE FROM hopdong WHERE mahd = @mahd"

        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@mahd", mahd)

                Try
                    conn.Open()
                    Dim rows As Integer = cmd.ExecuteNonQuery()

                    If rows > 0 Then
                        MessageBox.Show("Xóa thành công")
                        loadhd()
                    Else
                        MessageBox.Show("❌ Không tìm thấy hợp đồng để xóa")
                    End If
                Catch ex As Exception
                    MessageBox.Show("❌ Lỗi: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub
    Private Sub btnxoa_Click(sender As Object, e As EventArgs) Handles btnxoa.Click
        Dim mahd As String = txtmahd.Text
        If mahd = "" Then
            MessageBox.Show("Vui lòng điền đầy đủ thông tin")
            Return
        End If
        loadhd()
        loadcv()
        loadpb()
        xoahd(mahd)
    End Sub

    Private Sub btntimkiem_Click(sender As Object, e As EventArgs) Handles btntimkiem.Click
        Dim maCanTim As String = txtmahd.Text.Trim().ToLower()
        Dim daTimThay As Boolean = False

        For Each row As DataGridViewRow In dgvhd.Rows
            If Not row.IsNewRow Then
                Dim macv As String = row.Cells(0).Value.ToString().ToLower()

                If macv = maCanTim Then
                    row.Selected = True
                    dgvhd.FirstDisplayedScrollingRowIndex = row.Index
                    daTimThay = True
                    Exit For
                End If
            End If
        Next

        If Not daTimThay Then
            MessageBox.Show("Không tìm thấy hợp đồng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnthoat_Click(sender As Object, e As EventArgs) Handles btnthoat.Click
        Close()
    End Sub
End Class