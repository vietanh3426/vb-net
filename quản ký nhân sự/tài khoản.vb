Imports System.Data.SqlClient
Imports System.Net.Mime.MediaTypeNames
Public Class tài_khoản
    Dim connectionString As String = "Data Source=.\SQLEXPRESS;Initial Catalog=quanly_nhansu;Integrated Security=True"
    Private Sub loadtk()
        Dim query As String = "SELECT * FROM taikhoan "
        Using conn As New SqlConnection(connectionString)
            Using adapter As New SqlDataAdapter(query, conn)
                Dim dt As New DataTable()
                Try
                    conn.Open()
                    adapter.Fill(dt)
                    dgvtk.DataSource = dt
                Catch ex As Exception
                    MessageBox.Show("❌ Lỗi khi load dữ liệu: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub
    Private Sub tài_khoản_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadtk()
    End Sub
    Public Function themtk(matk As String, tentk As String, matkhau As String, quyen As String) As Boolean
        Using conn As New SqlConnection(connectionString)
            Dim query As String = "INSERT INTO taikhoan(matk,tentk,matkhau,quyen) VALUES(@matk,@tentk,@matkhau,@quyen)"
            Dim cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@matk", matk)
            cmd.Parameters.AddWithValue("@tentk", tentk)
            cmd.Parameters.AddWithValue("@matkhau", matkhau)
            cmd.Parameters.AddWithValue("@quyen", quyen)
            Try
                conn.Open()
                Dim rowsAffected As Integer = cmd.ExecuteNonQuery()

                If rowsAffected > 0 Then
                    MessageBox.Show("Thêm tài khoản thành công")
                Else
                    MessageBox.Show("Không thể thêm tài khoản")
                End If
            Catch ex As Exception
                MessageBox.Show("❌ Lỗi: " & ex.Message)
            End Try
        End Using
    End Function
    Private Sub btnthem_Click(sender As Object, e As EventArgs) Handles btnthem.Click
        Dim matk As String = txtmatk.Text
        Dim tentk As String = txttentk.Text
        Dim matkhau As String = txtmk.Text
        Dim quyen As String = txtquyen.Text
        If matk = "" OrElse tentk = "" OrElse matkhau = "" OrElse quyen = "" Then
            MessageBox.Show(" vui lòng điền đầy đủ thông tin!")
        End If
        themtk(matk, tentk, matkhau, quyen)
        loadtk()
    End Sub
    Public Function suatk(matk As String, tentk As String, matkhau As String, quyen As String) As Boolean
        Using conn As New SqlConnection(connectionString)
            Dim query As String = "UPDATE taikhoan SET matk=@matk , tentk=@tentk, matkhau =@matkhau, quyen = @quyen"
            Dim cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@matk", matk)
            cmd.Parameters.AddWithValue("@tentk", tentk)
            cmd.Parameters.AddWithValue("@matkhau", matkhau)
            cmd.Parameters.AddWithValue("@quyen", quyen)
            Try
                conn.Open()
                Dim rows As Integer = cmd.ExecuteNonQuery()
                If rows > 0 Then
                    MessageBox.Show("✅ Sửa tài khoản thành công!")
                    loadtk()
                Else
                    MessageBox.Show("❌ Không tìm thấy tài khoản để sửa!")
                End If
            Catch ex As Exception
                MessageBox.Show("❌ Lỗi: " & ex.Message)
            End Try
        End Using
    End Function
    Private Sub btnsua_Click(sender As Object, e As EventArgs) Handles btnsua.Click
        Dim matk As String = txtmatk.Text
        Dim tentk As String = txttentk.Text
        Dim matkhau As String = txtmk.Text
        Dim quyen As String = txtquyen.Text
        If matk = "" OrElse tentk = "" OrElse matkhau = "" OrElse quyen = "" Then
            MessageBox.Show(" vui lòng điền đầy đủ thông tin!")
        End If
        suatk(matk, tentk, matkhau, quyen)
        loadtk()
    End Sub
    Public Function xoapb(matk As String)
        Dim query As String = "DELETE FROM taikhoan WHERE matk = @matk"
        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@matk", matk)
                Try
                    conn.Open()
                    Dim rows As Integer = cmd.ExecuteNonQuery()
                    If rows > 0 Then
                        MessageBox.Show("Xóa tài khoản thành công")
                        loadtk()
                    Else
                        MessageBox.Show("❌ Không tìm thấy tài khoản để xóa")
                    End If
                Catch ex As Exception
                    MessageBox.Show("❌ Lỗi: " & ex.Message)
                End Try
            End Using
        End Using
    End Function
    Private Sub btnxoa_Click(sender As Object, e As EventArgs) Handles btnxoa.Click
        Dim matk As String = txtmatk.Text
        If matk = "" Then
            MessageBox.Show(" vui lòng điền đầy đủ thông tin!")
        End If
        xoapb(matk)
        loadtk()
    End Sub
    Private Sub btnthoat_Click(sender As Object, e As EventArgs) Handles btnthoat.Click
        Close()
    End Sub
End Class