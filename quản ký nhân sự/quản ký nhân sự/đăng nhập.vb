

Imports System.Data.SqlClient
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class frmdangnhap
    Dim connectionString As String = "Data Source=.\SQLEXPRESS;Initial Catalog=quanly_nhansu;Integrated Security=True"

    Public Function AuthenticateUser(username As String, password As String) As Boolean
        Using conn As New SqlConnection(connectionString)
            Dim query As String = "SELECT  tentk, matkhau FROM taikhoan WHERE tentk = @tentk AND matkhau = @matkhau"
            Dim cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@tentk", username)
            cmd.Parameters.AddWithValue("@matkhau", password)

            Try
                conn.Open()
                Dim reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    reader.Close()
                    Return True
                Else
                    reader.Close()
                    Return False
                End If
            Catch ex As Exception
                Console.WriteLine("Lỗi: " & ex.Message)
                Return False
            End Try
        End Using
    End Function

    Public Class Form1



    End Class

    Private Sub frmdangnhap_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username As String = txtusername.Text
        Dim password As String = txtpassword.Text

        If username = "" OrElse password = "" Then
            MessageBox.Show("Vui lòng nhập thông tin tài khoản hoặc mật khẩu")
            Return
        End If

        Dim isAuthenticated As Boolean = AuthenticateUser(username, password)
        If Not isAuthenticated Then
            MessageBox.Show("Thông tin tài khoản hoặc mật khẩu không chính xác")
            Return
        End If


        Dim f2 As New menu()
        f2.Show()
        Me.Hide()
    End Sub

    Private Sub btnexit_Click(sender As Object, e As EventArgs) Handles btnexit.Click
        Close()
    End Sub
End Class