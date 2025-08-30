Imports System.Data.SqlClient

Public Class chức_vụ
    Dim connectionString As String = "Data Source=.\SQLEXPRESS;Initial Catalog=quanly_nhansu;Integrated Security=True"

    Public Function themcv(macv As String, tencv As String) As Boolean
        Using conn As New SqlConnection(connectionString)
            Dim query As String = "INSERT INTO chucvu(macv,tenchucvu) VALUES(@macv,@tencv)"
            Dim cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@tencv", tencv)
            cmd.Parameters.AddWithValue("@macv", macv)

            Try
                conn.Open()
                Dim rowsAffected As Integer = cmd.ExecuteNonQuery()

                If rowsAffected > 0 Then
                    MessageBox.Show("Thêm chức vụ thành công")
                Else
                    MessageBox.Show("Không thể thêm chức vụ")
                End If
            Catch ex As Exception
                MessageBox.Show("❌ Lỗi: " & ex.Message)
            End Try
        End Using

    End Function
    Private Sub loadcv()
        Dim query As String = "SELECT * FROM chucvu "
        Using conn As New SqlConnection(connectionString)
            Using adapter As New SqlDataAdapter(query, conn)
                Dim dt As New DataTable()
                Try
                    conn.Open()
                    adapter.Fill(dt)
                    dgvcv.DataSource = dt
                Catch ex As Exception
                    MessageBox.Show("❌ Lỗi khi load dữ liệu: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub
    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles lbltencv.Click

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txttencv.TextChanged

    End Sub

    Private Sub lbltencv_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadcv()
    End Sub

    Private Sub btnthoat_Click(sender As Object, e As EventArgs) Handles btnthoat.Click
        Close()
    End Sub

    Private Sub btnthem_Click(sender As Object, e As EventArgs) Handles btnthem.Click
        Dim macv As String = txtmacv.Text
        Dim tencv As String = txttencv.Text

        If macv = "" OrElse tencv = "" Then
            MessageBox.Show("Vui lòng điền đầy đủ thông tin")
            Return
        End If

        themcv(macv, tencv)
        loadcv()
    End Sub
    Private Sub suacv(macv As String, tencv As String)
        Dim query As String = "UPDATE chucvu SET tenchucvu = @tencv, macv = @macv WHERE macv = @macv"

        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@macv", macv)
                cmd.Parameters.AddWithValue("@tencv", tencv)

                Try
                    conn.Open()
                    Dim rows As Integer = cmd.ExecuteNonQuery()

                    If rows > 0 Then
                        MessageBox.Show("✅ Sửa thành công!")
                        loadcv()
                    Else
                        MessageBox.Show("❌ Không tìm thấy chức vụ để sửa!")
                    End If
                Catch ex As Exception
                    MessageBox.Show("❌ Lỗi: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

    Private Sub btnsua_Click(sender As Object, e As EventArgs) Handles btnsua.Click
        Dim macv As String = txtmacv.Text
        Dim tencv As String = txttencv.Text

        If macv = "" OrElse tencv = "" Then
            MessageBox.Show("Vui lòng nhập thông tin")
            Return
        End If
        suacv(macv, tencv)
        loadcv()
    End Sub
    Private Sub xoacv(macv As String)
        Dim query As String = "DELETE FROM chucvu WHERE macv = @macv"

        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@macv", macv)


                Try
                    conn.Open()
                    Dim rows As Integer = cmd.ExecuteNonQuery()

                    If rows > 0 Then
                        MessageBox.Show("Xóa thành công")
                        loadcv()
                    Else
                        MessageBox.Show("❌ Không tìm thấy chức vụ để xóa")
                    End If
                Catch ex As Exception
                    MessageBox.Show("❌ Lỗi: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

    Private Sub btnxoa_Click(sender As Object, e As EventArgs) Handles btnxoa.Click
        Dim macv As String = txtmacv.Text


        If macv = "" Then
            MessageBox.Show("Vui lòng nhập thông tin")
            Return
        End If
        xoacv(macv)
        loadcv()
    End Sub
End Class