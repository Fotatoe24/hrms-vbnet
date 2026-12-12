Imports System.Data.SqlClient
Public Class Employee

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

    Sub LoadData()
        Try
            con = New SqlClient.SqlConnection(connectionString)

            query = "SELECT * FROM employee_tb"
            da = New SqlClient.SqlDataAdapter(query, con)
            Dim newDT As New DataTable()

            da.Fill(newDT)
            dgvEmp.DataSource = Nothing
            dgvEmp.DataSource = newDT
            dt = newDT

        Catch ex As Exception
            MsgBox("Error loading data: " & ex.Message, MsgBoxStyle.Critical, "Load Error")
        End Try
    End Sub

    Private Sub Employee_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
        dgvEmp.DataSource = dt
        lock()
        display()
        dtphired.Visible = False
        btnSave.Enabled = False
        btnCancel.Enabled = False
    End Sub


    Function GenerateEmployeeID() As String
        Dim prefix As String = "EmpHr-"
        Dim currentCount As Integer = 0
        Dim newID As String = ""

        Try
            Using con As New SqlClient.SqlConnection(connectionString)
                con.Open()

                ' Get total row count
                Dim query As String = "SELECT COUNT(*) FROM employee_tb"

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



    Sub display()
        Try
            If dt.Rows.Count > 0 AndAlso recpointer >= 0 AndAlso recpointer < dt.Rows.Count Then
                txteID.Text = dt.Rows(recpointer)("employee_id").ToString()
                txtname.Text = dt.Rows(recpointer)("name").ToString()
                txtadrs.Text = dt.Rows(recpointer)("address").ToString()
                txtsex.Text = dt.Rows(recpointer)("sex").ToString()
                cmbCity.Text = dt.Rows(recpointer)("city").ToString()
                txtAge.Text = dt.Rows(recpointer)("age").ToString()
                txtHiredate.Text = dt.Rows(recpointer)("date_hired").ToString()
                txtJob.Text = dt.Rows(recpointer)("job_title").ToString()
                txtdept.Text = dt.Rows(recpointer)("department").ToString()
                txtRday.Text = dt.Rows(recpointer)("rate_per_day").ToString()
                txtRhour.Text = dt.Rows(recpointer)("rate_per_hour").ToString()
            End If
        Catch ex As Exception
            MsgBox("Error displaying data: " & ex.Message)
        End Try
    End Sub


    Sub txtclear()
        txtRday.Text = ""
        txtRhour.Text = ""
        txteID.Text = ""
        txtname.Text = ""
        txtadrs.Text = ""
        txtAge.Text = ""
        cmbCity.Text = ""
        txtHiredate.Text = ""
        txtJob.Text = ""
        txtdept.Text = ""
        txtRday.Text = ""
        txtRhour.Text = ""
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
        txteID.ReadOnly = True
        txtname.ReadOnly = True
        txtadrs.ReadOnly = True
        txtAge.ReadOnly = True
        txtsex.ReadOnly = True
        txtRday.ReadOnly = True
        txtRhour.ReadOnly = True
        txtJob.ReadOnly = True
        txtdept.ReadOnly = True

        rbMale.Enabled = False
        rbFemale.Enabled = False

        Panel2.Visible = False
        dgvEmp.Enabled = True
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
        txtRday.ReadOnly = False
        txtRhour.ReadOnly = False
        txtJob.ReadOnly = False
        txtdept.ReadOnly = False

        rbMale.Enabled = True
        rbFemale.Enabled = True


        Panel2.Visible = True
        dgvEmp.Enabled = False
    End Sub

    Private Sub btnadd_Click(sender As Object, e As EventArgs) Handles btnadd.Click
        If MsgBox("Do you want to add new user?", MsgBoxStyle.YesNo, "Adding...") = MsgBoxResult.Yes Then
            dtphired.Visible = True
            unlock()
            txtclear()
            txteID.Text = GenerateEmployeeID()
            btnedit.Enabled = False

            btnDel.Enabled = False
            btnadd.Enabled = False
            switch = True

        Else
            btnedit.Enabled = True

            btnDel.Enabled = True
            btnSave.Enabled = False
            btnCancel.Enabled = False
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        txtclear()
        lock()
        LoadData()
        dtphired.Visible = False
        dgvEmp.DataSource = dt
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If switch = True Then
            If MsgBox("The data(s) are now being stored in the database...", MsgBoxStyle.DefaultButton1 + vbYesNo, "saving...") = MsgBoxResult.Yes Then

                Try
                    If rbMale.Checked Then
                        sex = rbMale.Text
                    Else
                        sex = rbFemale.Text
                    End If

                    Dim hiredDate As String = dtphired.Value.ToString("MM/dd/yy")


                    If con.State = ConnectionState.Closed Then
                        con.Open()
                    End If

                    query = "INSERT INTO employee_tb (employee_id, name, address, city, age, sex, date_hired, job_title, department, rate_per_day, rate_per_hour) " &
                                  "VALUES ('" & txteID.Text.Trim & "', '" & txtname.Text.Trim & "', '" & txtadrs.Text.Trim & "', '" & cmbCity.Text.Trim & "', '" & txtAge.Text.Trim & "', '" & sex & "', '" & hiredDate & "', '" & txtJob.Text & "','" & txtdept.Text & "','" & txtRday.Text & "','" & txtRhour.Text & "')"

                    cmd = New SqlClient.SqlCommand(query, con)
                    cmd.ExecuteNonQuery()
                    LoadData()
                    dgvEmp.DataSource = dt

                    MsgBox("Record saved successfully!", MsgBoxStyle.Information, "Success")
                    txtRday.Clear()
                    txtRhour.Clear()

                    lock()
                Catch ex As Exception
                    MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical, "Database Error")
                End Try
            End If
        End If

        If switch = False Then
            If MsgBox("Do you want to save the changes you made to its database?", MsgBoxStyle.DefaultButton1 + vbYesNo, "updating...") = MsgBoxResult.Yes Then

                Dim hiredDate As String = dtphired.Value.ToString("MM/dd/yy")

                If con.State = ConnectionState.Closed Then
                    con.Open()
                End If
                query = "UPDATE employee_tb SET [name] = '" & txtname.Text & "', [address] = '" & txtadrs.Text & "' ,[city] = '" & cmbCity.Text & "' ,[age] = '" & txtAge.Text & "', [date_hired] = '" & hiredDate & "', [job_title] = '" & txtJob.Text.Trim & "', [department] = '" & txtdept.Text.Trim & "', [rate_per_day] = '" & txtRday.Text.Trim & "', [rate_per_hour] = '" & txtRhour.Text.Trim & "' WHERE [employee_id] like '" & txteID.Text & "'"
                cmd = New SqlClient.SqlCommand(query, con)
                cmd.ExecuteNonQuery()
                LoadData()
                dgvEmp.DataSource = dt
                lock()
            End If

        End If
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        If recpointer < dt.Rows.Count - 1 Then
            dgvEmp.Rows(recpointer).Selected = False
            recpointer = recpointer + 1
            dgvEmp.Rows(recpointer).Selected = True
            display()
        End If
    End Sub

    Private Sub btnPrev_Click(sender As Object, e As EventArgs) Handles btnPrev.Click
        If recpointer > 0 Then
            dgvEmp.Rows(recpointer).Selected = False
            recpointer = recpointer - 1
            dgvEmp.Rows(recpointer).Selected = True
            display()
        End If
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
            query = "DELETE FROM employee_tb WHERE [employee_Id] like '" & txteID.Text & "'"
            cmd = New SqlClient.SqlCommand(query, con)
            cmd.ExecuteNonQuery()
            LoadData()
            dgvEmp.DataSource = dt
            lock()
        Else
            txtname.Focus()

        End If
    End Sub


    Private Sub dgvEmp_RowEnter(sender As Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvEmp.RowEnter
        recpointer = e.RowIndex
        display()
    End Sub

    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        If MsgBox("Do you want to Exit??", MsgBoxStyle.OkCancel, "Closing...") = MsgBoxResult.Ok Then
            loginForm.Show()
            loginForm.txtId.Focus()
            Me.Close()
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        uservb.Show()
        Me.Hide()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        pay_roll.Show()
        Me.Hide()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        report.Show()
        Me.Close()
    End Sub
End Class