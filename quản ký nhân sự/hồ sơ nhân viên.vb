Imports System.Data.SqlClient
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Public Class hồ_sơ_nhân_viên
    Dim connectionString As String = "Data Source=.\SQLEXPRESS;Initial Catalog=quanly_nhansu;Integrated Security=True"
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
    Private Sub loadnhanvien()
        Dim query As String = "SELECT nv.manv, nv.hoten, nv.sdt, nv.diachi,nv.email, pb.tenphongban, cv.tenchucvu " &
                          "FROM nhanvien AS nv " &
                          "INNER JOIN chucvu AS cv ON cv.macv = nv.macv " &
                          "INNER JOIN nvpb ON nvpb.manv = nv.manv " &
                          "INNER JOIN phongban AS pb ON pb.mapb = nvpb.mapb " &
                          "ORDER BY nv.manv ASC"
        Using conn As New SqlConnection(connectionString)
            Using adapter As New SqlDataAdapter(query, conn)
                Dim dt As New DataTable()
                Try
                    conn.Open()
                    adapter.Fill(dt)
                    dgvnv.DataSource = dt
                Catch ex As Exception
                    MessageBox.Show("❌ Lỗi khi load dữ liệu: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub
    Private Sub hồ_sơ_nhân_viên_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadpb()
        loadcv()
        loadnhanvien()
    End Sub
    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles lbltennv.Click
    End Sub
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lblmanv.Click
    End Sub
    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles lblsdt.Click
    End Sub
    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles lbldc.Click
    End Sub
    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles lblemail.Click
    End Sub
    Private Sub cbopb_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbopb.SelectedIndexChanged
    End Sub
    Private Sub TextBox5_TextChanged(sender As Object, e As EventArgs) Handles txtemail.TextChanged
    End Sub
    Private Function themnv(manv As String, tennv As String, sdt As String, diachi As String, email As String, chucvu As String) As Boolean
        Dim query As String = "INSERT INTO nhanvien (manv, hoten, sdt, diachi, email, macv) " &
                          "VALUES (@manv, @hoten, @sdt, @diachi, @email, @macv)"
        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@manv", manv)
                cmd.Parameters.AddWithValue("@hoten", tennv)
                cmd.Parameters.AddWithValue("@sdt", sdt)
                cmd.Parameters.AddWithValue("@diachi", diachi)
                cmd.Parameters.AddWithValue("@email", email)
                cmd.Parameters.AddWithValue("@macv", chucvu)
                Try
                    conn.Open()
                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        Return True
                    Else
                        Return False
                    End If
                Catch ex As Exception
                    MessageBox.Show("❌ Lỗi: " & ex.Message)
                    Return False
                End Try
            End Using
        End Using
    End Function
    Private Function GenerateRandomNumber() As Integer
        Dim rand As New Random()
        Return rand.Next(1, 1000)
    End Function
    Private Function themnvpb(manv As String, mapb As String) As Boolean
        Dim query As String = "INSERT INTO nvpb (manvpb, manv, mapb) " &
                          "VALUES (@manvpb, @manv, @mapb)"
        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@manvpb", GenerateRandomNumber())
                cmd.Parameters.AddWithValue("@manv", manv)
                cmd.Parameters.AddWithValue("@mapb", mapb)
                Try
                    conn.Open()
                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        Return True
                    Else
                        Return False
                    End If
                Catch ex As Exception
                    MessageBox.Show("❌ Lỗi: " & ex.Message)
                    Return False
                End Try
            End Using
        End Using
    End Function
    Private Sub btnthem_Click(sender As Object, e As EventArgs) Handles btnthem.Click

        Dim manv As String = txtmanv.Text
        Dim tennv As String = txttennv.Text
        Dim chucvu As String = cbocv.SelectedValue.ToString()
        Dim sdt As String = txtsdt.Text
        Dim diachi As String = txtdc.Text
        Dim email As String = txtemail.Text
        Dim phongban As String = cbopb.SelectedValue.ToString()

        Dim isNvInserted As Boolean = themnv(manv, tennv, sdt, diachi, email, chucvu)
        Dim isNvPBInserted As Boolean = themnvpb(manv, phongban)
        If Not isNvInserted OrElse Not isNvPBInserted Then
            MessageBox.Show("không thể thêm nhân viên")
            Return
        End If
        MessageBox.Show("Thêm nhân viên thành công")
        loadcv()
        loadnhanvien()
        loadpb()
        themnv(manv, tennv, sdt, diachi, email, chucvu)
    End Sub
    Private Sub suanv(manv As String, tennv As String, sdt As String, diachi As String, email As String, macv As String)
        Dim query As String = "UPDATE nhanvien SET hoten = @hoten, sdt = @sdt, diachi = @diachi,email = @email, macv = @macv WHERE manv = @manv"

        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@manv", manv)
                cmd.Parameters.AddWithValue("@hoten", tennv)
                cmd.Parameters.AddWithValue("@sdt", sdt)
                cmd.Parameters.AddWithValue("@diachi", diachi)
                cmd.Parameters.AddWithValue("@email", email)
                cmd.Parameters.AddWithValue("@macv", macv)
                Try
                    conn.Open()
                    Dim rows As Integer = cmd.ExecuteNonQuery()
                    If rows > 0 Then
                        MessageBox.Show("✅ Sửa thông tin nhân viên thành công!")
                        loadnhanvien()
                    Else
                        MessageBox.Show("❌ Không tìm thấy thông tin nhân viên để sửa!")
                    End If
                Catch ex As Exception
                    MessageBox.Show("❌ Lỗi: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub
    Private Sub btnsua_Click(sender As Object, e As EventArgs) Handles btnsua.Click
        Dim manv As String = txtmanv.Text
        Dim tennv As String = txttennv.Text
        Dim chucvu As String = cbocv.SelectedValue.ToString()
        Dim sdt As String = txtsdt.Text
        Dim diachi As String = txtdc.Text
        Dim email As String = txtemail.Text
        Dim phongban As String = cbopb.SelectedValue.ToString()
        If manv = "" OrElse tennv = "" OrElse sdt = "" OrElse diachi = "" OrElse email = "" Then
            MessageBox.Show(" vui lòng điền đầy đủ thông tin")
        End If
        loadnhanvien()
        loadcv()
        loadpb()
        suanv(manv, tennv, chucvu, sdt, diachi, email)
    End Sub
    Private Sub xoanvpb(manv As String, tennv As String, sdt As String, diachi As String, email As String)
        Dim query As String = "DELETE FROM nvpb WHERE manv = @manv"
        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@manv", manv)
                cmd.Parameters.AddWithValue("@hoten", tennv)
                cmd.Parameters.AddWithValue("@sdt", sdt)
                cmd.Parameters.AddWithValue("@diachi", diachi)
                Try
                    conn.Open()
                    Dim rows As Integer = cmd.ExecuteNonQuery()
                    If rows > 0 Then
                        MessageBox.Show("Xóa thông tin nhân viên thành công")
                        loadnhanvien()
                    Else
                        MessageBox.Show("❌ Không tìm thấy thông tin nhân viên để xóa")
                    End If
                Catch ex As Exception
                    MessageBox.Show("❌ Lỗi: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub
    Private Sub btnxoa_Click(sender As Object, e As EventArgs) Handles btnxoa.Click
        Dim manv As String = txtmanv.Text
        Dim tennv As String = txttennv.Text
        Dim chucvu As String = cbocv.SelectedValue.ToString()
        Dim sdt As String = txtsdt.Text
        Dim diachi As String = txtdc.Text
        Dim email As String = txtemail.Text
        Dim phongban As String = cbopb.SelectedValue.ToString()
        If manv = "" Then
            MessageBox.Show("Vui lòng nhập thông tin")
            Return
        End If
        loadnhanvien()
        loadpb()
        loadcv()
        xoanvpb(manv, tennv, sdt, diachi, email)
    End Sub
    Private Sub btntimkiem_Click(sender As Object, e As EventArgs) Handles btntimkiem.Click
        Dim maCanTim As String = txtmanv.Text.Trim().ToLower()
        Dim daTimThay As Boolean = False
        For Each row As DataGridViewRow In dgvnv.Rows
            If Not row.IsNewRow Then
                Dim macv As String = row.Cells(0).Value.ToString().ToLower()
                If macv = maCanTim Then
                    row.Selected = True
                    dgvnv.FirstDisplayedScrollingRowIndex = row.Index
                    daTimThay = True
                    Exit For
                End If
            End If
        Next
        If Not daTimThay Then
            MessageBox.Show("Không tìm thấy thông tin nhân viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub
End Class