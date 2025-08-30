Imports System.Data.SqlClient
Public Class phòng_ban
    Dim connectionString As String = "Data Source=.\SQLEXPRESS;Initial Catalog=quanly_nhansu;Integrated Security=True"
    Private Sub loadpb()
        Dim query As String = "SELECT * FROM phongban "
        Using conn As New SqlConnection(connectionString)
            Using adapter As New SqlDataAdapter(query, conn)
                Dim dt As New DataTable()
                Try
                    conn.Open()
                    adapter.Fill(dt)
                    dgvpb.DataSource = dt
                Catch ex As Exception
                    MessageBox.Show("❌ Lỗi khi load dữ liệu: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lbltenpb.Click
    End Sub
    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvpb.CellContentClick
    End Sub
    Private Sub phòng_ban_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadpb()
    End Sub
    Public Function thempb(mapb As String, tenpb As String) As Boolean
        Using conn As New SqlConnection(connectionString)
            Dim query As String = "INSERT INTO phongban(mapb,tenphongban) VALUES(@mapb,@tenpb)"
            Dim cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@mapb", mapb)
            cmd.Parameters.AddWithValue("@tenpb", tenpb)
            Try
                conn.Open()
                Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                If rowsAffected > 0 Then
                    MessageBox.Show("Thêm phòng ban thành công")
                Else
                    MessageBox.Show("Không thể thêm phòng ban")
                End If
            Catch ex As Exception
                MessageBox.Show("❌ Lỗi: " & ex.Message)
            End Try
        End Using
    End Function
    Private Sub btnthem_Click(sender As Object, e As EventArgs) Handles btnthem.Click
        Dim mapb As String = txtmapb.Text
        Dim tenpb As String = txttenpb.Text
        If mapb = "" OrElse tenpb = "" Then
            MessageBox.Show("vui lòng điền đầy đủ thông tin")
        End If
        thempb(mapb, tenpb)
        loadpb()
    End Sub
    Private Sub suapb(mapb As String, tenpb As String)
        Dim query As String = "UPDATE phongban SET tenphongban = @tenpb, mapb = @mapb WHERE mapb = @mapb"
        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@mapb", mapb)
                cmd.Parameters.AddWithValue("@tenpb", tenpb)
                Try
                    conn.Open()
                    Dim rows As Integer = cmd.ExecuteNonQuery()
                    If rows > 0 Then
                        MessageBox.Show("✅ Sửa phòng ban thành công!")
                        loadpb()
                    Else
                        MessageBox.Show("❌ Không tìm thấy phòng ban để sửa!")
                    End If
                Catch ex As Exception
                    MessageBox.Show("❌ Lỗi: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub
    Private Sub btnsua_Click(sender As Object, e As EventArgs) Handles btnsua.Click
        Dim mapb As String = txtmapb.Text
        Dim tenpb As String = txttenpb.Text
        If mapb = "" OrElse tenpb = "" Then
            MessageBox.Show("vui lòng điền đầy đủ thông tin")
        End If
        suapb(mapb, tenpb)
        loadpb()
    End Sub
    Private Sub xoapb(mapb As String)
        Dim query As String = "DELETE FROM phongban WHERE mapb = @mapb"
        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@mapb", mapb)
                Try
                    conn.Open()
                    Dim rows As Integer = cmd.ExecuteNonQuery()
                    If rows > 0 Then
                        MessageBox.Show("Xóa phòng ban thành công")
                        loadpb()
                    Else
                        MessageBox.Show("❌ Không tìm thấy phòng ban để xóa")
                    End If
                Catch ex As Exception
                    MessageBox.Show("❌ Lỗi: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub
    Private Sub btnxoa_Click(sender As Object, e As EventArgs) Handles btnxoa.Click
        Dim mapb As String = txtmapb.Text
        If mapb = "" Then
            MessageBox.Show("vui lòng điền đầy đủ thông tin")
        End If
        xoapb(mapb)
        loadpb()
    End Sub
    Private Sub btnthoat_Click(sender As Object, e As EventArgs) Handles btnthoat.Click
        Close()
    End Sub
End Class