Imports System.Data.SqlClient

Public Class uservb
    Public Uname As String = ""
    Public ID As String = ""
    Public Address As String = ""
    Public City As String = ""
    Public Age As String = ""
    Public sex As String = ""
    Public switch As Boolean = True
    Public recpointer As Integer

    Public cmd As New SqlClient.SqlCommand
    Public da As New SqlClient.SqlDataAdapter
    Public dt As New DataTable()
    Public query As String
    Public con As New SqlClient.SqlConnection

    ' Public connectionString As String = "Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename= " & Application.StartupPath & "\database\projectDB.mdf;Integrated Security=True"

    Sub LoadData()
        Try
            con = New SqlClient.SqlConnection(connectionString)
            query = "SELECT * FROM userinfo_tb"
            da = New SqlClient.SqlDataAdapter(query, con)
            Dim newDT As New DataTable()

            da.Fill(newDT)
            dgvuser.DataSource = Nothing
            dgvuser.DataSource = newDT
            dt = newDT

            If dgvuser.Columns.Contains("password") Then
                dgvuser.Columns("password").Visible = False
            End If
        Catch ex As Exception
            MsgBox("Error loading data: " & ex.Message, MsgBoxStyle.Critical, "Load Error")
        End Try
    End Sub

    Private Sub uservb_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
        dgvuser.DataSource = dt
        lock()
        display()
        btnSave.Enabled = False
        btnCancel.Enabled = False
    End Sub

    Private Sub btnadd_Click(sender As Object, e As EventArgs) Handles btnadd.Click
        If MsgBox("Do you want to add new user?", MsgBoxStyle.YesNo, "Adding...") = MsgBoxResult.Yes Then
            unlock()
            txtclear()
            txtID.Text = GenerateUserID()
            btnedit.Enabled = False

            btnDel.Enabled = False
            btnadd.Enabled = False

        Else
            btnedit.Enabled = True

            btnDel.Enabled = True
            btnSave.Enabled = False
            btnCancel.Enabled = False
        End If
    End Sub


    Sub display()
        Try
            If dt.Rows.Count > 0 AndAlso recpointer >= 0 AndAlso recpointer < dt.Rows.Count Then
                txtID.Text = dt.Rows(recpointer)("Id").ToString()
                txtname.Text = dt.Rows(recpointer)("name").ToString()
                txtadrs.Text = dt.Rows(recpointer)("address").ToString()
                txtsex.Text = dt.Rows(recpointer)("sex").ToString()
                cmbCity.Text = dt.Rows(recpointer)("city").ToString()
                txtAge.Text = dt.Rows(recpointer)("age").ToString()
            End If
        Catch ex As Exception
            MsgBox("Error displaying data: " & ex.Message)
        End Try
    End Sub


    Sub txtclear()
        txtpass.Text = ""
        txtconpass.Text = ""
        txtID.Text = ""
        txtname.Text = ""
        txtadrs.Text = ""
        txtAge.Text = ""
        cmbCity.Text = ""

    End Sub
    Sub lock()

        btnadd.Enabled = True
        btnNext.Enabled = True
        btnPrev.Enabled = True
        btnedit.Enabled = True

        btnDel.Enabled = True

        btnSave.Enabled = False
        btnCancel.Enabled = False

        cmbCity.Enabled = False
        txtID.ReadOnly = True
        txtname.ReadOnly = True
        txtadrs.ReadOnly = True
        txtAge.ReadOnly = True
        txtsex.ReadOnly = True
        txtpass.ReadOnly = True
        txtconpass.ReadOnly = True

        rbMale.Enabled = False
        rbFemale.Enabled = False

        Panel2.Visible = False
        dgvuser.Enabled = True
    End Sub
    Sub unlock()

        btnSave.Enabled = True
        btnCancel.Enabled = True

        btnadd.Enabled = False
        btnNext.Enabled = False
        btnPrev.Enabled = False
        btnedit.Enabled = False

        btnDel.Enabled = False

        cmbCity.Enabled = True
        txtname.ReadOnly = False
        txtadrs.ReadOnly = False
        txtAge.ReadOnly = False
        txtsex.ReadOnly = False
        txtpass.ReadOnly = False
        txtconpass.ReadOnly = False

        rbMale.Enabled = True
        rbFemale.Enabled = True


        Panel2.Visible = True
        dgvuser.Enabled = False
    End Sub

    Function GenerateUserID() As String
        Dim prefix As String = "HRMS-"
        Dim currentCount As Integer = 0
        Dim newID As String = ""

        Try
            Using con As New SqlClient.SqlConnection(connectionString)
                con.Open()

                ' Get total row count
                Dim query As String = "SELECT COUNT(*) FROM userinfo_tb"

                Using cmd As New SqlClient.SqlCommand(query, con)
                    currentCount = Convert.ToInt32(cmd.ExecuteScalar()) + 1
                End Using
            End Using

            ' Format like LPF-00001, LPF-00002, etc.
            newID = prefix & currentCount.ToString("D5")

        Catch ex As Exception
            MessageBox.Show("Error generating User ID: " & ex.Message)
        End Try

        Return newID
    End Function



    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        txtclear()
        lock()
        LoadData()
        dgvuser.DataSource = dt
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtpass.Text.Trim = txtconpass.Text.Trim Then

            If switch = True Then
                If MsgBox("The data(s) are now being stored in the database...", MsgBoxStyle.DefaultButton1 + vbYesNo, "saving...") = MsgBoxResult.Yes Then

                    Try
                        If rbMale.Checked Then
                            sex = rbMale.Text
                        Else
                            sex = rbFemale.Text
                        End If

                        If con.State = ConnectionState.Closed Then
                            con.Open()
                        End If

                        query = "INSERT INTO userinfo_tb (Id, name, address, city, age, sex, password) " &
                                      "VALUES ('" & txtID.Text.Trim & "', '" & txtname.Text.Trim & "', '" & txtadrs.Text.Trim & "', '" & cmbCity.Text.Trim & "', '" & txtAge.Text.Trim & "', '" & sex & "', '" & txtpass.Text.Trim & "')"

                        cmd = New SqlClient.SqlCommand(query, con)
                        cmd.ExecuteNonQuery()
                        LoadData()
                        dgvuser.DataSource = dt

                        MsgBox("Record saved successfully!", MsgBoxStyle.Information, "Success")
                        txtpass.Clear()
                        txtconpass.Clear()

                        lock()
                    Catch ex As Exception
                        MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Database Error")
                    End Try
                End If
            End If

            If switch = False Then
                If MsgBox("Do you want to save the changes you made to its database?", MsgBoxStyle.DefaultButton1 + vbYesNo, "updating...") = MsgBoxResult.Yes Then
                    If con.State = ConnectionState.Closed Then
                        con.Open()
                    End If
                    query = "UPDATE userinfo_tb SET [name] = '" & txtname.Text & "', [address] = '" & txtadrs.Text & "' ,[city] = '" & cmbCity.Text & "' ,[age] = '" & txtAge.Text & "' WHERE [Id] like '" & txtID.Text & "'"
                    cmd = New SqlClient.SqlCommand(query, con)
                    cmd.ExecuteNonQuery()
                    LoadData()
                    dgvuser.DataSource = dt
                    lock()
                End If

            End If
        Else
            MsgBox("Kindly re-type the password properly!!", , "reminder!!!")
            txtpass.Focus()
            txtpass.Clear()
            txtconpass.Clear()
        End If


    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        If recpointer < dt.Rows.Count - 1 Then
            dgvuser.Rows(recpointer).Selected = False
            recpointer = recpointer + 1
            dgvuser.Rows(recpointer).Selected = True
            display()
        End If
    End Sub

    Private Sub btnPrev_Click(sender As Object, e As EventArgs) Handles btnPrev.Click
        If recpointer > 0 Then
            dgvuser.Rows(recpointer).Selected = False
            recpointer = recpointer - 1
            dgvuser.Rows(recpointer).Selected = True
            display()
        End If
    End Sub

    Private Sub dgvuser_RowEnter(sender As Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvuser.RowEnter
        recpointer = e.RowIndex
        display()
    End Sub

    Private Sub btnedit_Click(sender As Object, e As EventArgs) Handles btnedit.Click
        unlock()
        switch = False
    End Sub

    Private Sub btnDel_Click(sender As Object, e As EventArgs) Handles btnDel.Click
        If MsgBox("Do you want to delete this data?", MsgBoxStyle.DefaultButton1 + vbYesNo, "Deleting...") = MsgBoxResult.Yes Then
            If con.State = ConnectionState.Closed Then
                con.Open()
            End If
            query = "DELETE FROM userinfo_tb WHERE [Id] like '" & txtID.Text & "'"
            cmd = New SqlClient.SqlCommand(query, con)
            cmd.ExecuteNonQuery()
            LoadData()
            dgvuser.DataSource = dt
            lock()
        Else
            txtname.Focus()

        End If

    End Sub

    Private Sub Button3_Click_1(sender As Object, e As EventArgs) Handles Button3.Click
        pay_roll.Show()
        Me.Hide()
    End Sub

    Private Sub btnclose_Click_1(sender As Object, e As EventArgs) Handles btnclose.Click
        If MsgBox("Do you want to Exit??", MsgBoxStyle.OkCancel, "Closing...") = MsgBoxResult.Ok Then
            loginForm.Show()
            loginForm.txtId.Focus()
            Me.Close()
        End If
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Employee.Show()
        Me.Close()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        report.Show()
        Me.Close()
    End Sub
End Class