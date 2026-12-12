Imports System.Data.SqlClient

Public Class loginForm
    Dim con As New SqlConnection
    Dim cmd As New SqlCommand
    Dim dt As New DataTable
    Dim da As SqlDataAdapter

    ' Adjust this connection string to your setup
    Dim connectionString As String = "Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=" & Application.StartupPath & "\database\projectDB.mdf;Integrated Security=True"

    Private Sub loginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        con = New SqlConnection(connectionString)
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        If MsgBox("Do you want to Exit??", MsgBoxStyle.OkCancel, "Closing...") = MsgBoxResult.Ok Then
            Me.Close()
        Else
            txtId.Focus()
        End If
    End Sub

    Private Sub btnLogIn_Click(sender As Object, e As EventArgs) Handles btnLogIn.Click
        Try
            If con.State = ConnectionState.Closed Then
                con.Open()
            End If

            ' Use parameterized query to avoid SQL injection
            Dim query As String = "SELECT COUNT(1) FROM userinfo_tb WHERE Id=@userID AND password=@password"
            cmd = New SqlCommand(query, con)
            cmd.Parameters.AddWithValue("@userID", txtId.Text.Trim())
            cmd.Parameters.AddWithValue("@password", txtpass.Text.Trim())

            Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())

            If count = 1 Then
                ' Optional: Get user details
                Dim queryUser As String = "SELECT name, address, city, age, sex FROM userinfo_tb WHERE Id=@userID"
                Dim cmdUser As New SqlCommand(queryUser, con)
                cmdUser.Parameters.AddWithValue("@userID", txtId.Text.Trim())

                da = New SqlDataAdapter(cmdUser)
                dt = New DataTable()
                da.Fill(dt)

                If dt.Rows.Count > 0 Then
                    Dim Uname As String = dt.Rows(0)("name").ToString()
                    Dim Ucity As String = dt.Rows(0)("city").ToString()
                    Dim Uage As String = dt.Rows(0)("age").ToString()

                    MsgBox("Welcome " & Uname & "!", MsgBoxStyle.Information, "Login Successful")
                End If

                ' Show main form/panel
                uservb.Show()
                Me.Hide()
                txtpass.Clear()
                txtId.Clear()
            Else
                MsgBox("Invalid User ID or Password", MsgBoxStyle.Exclamation, "Failed")
                txtpass.Clear()
                txtId.Clear()
                txtId.Focus()
            End If

        Catch ex As Exception
            MsgBox("Login error: " & ex.Message, MsgBoxStyle.Critical, "Error")
        Finally
            con.Close()
        End Try
    End Sub
End Class
