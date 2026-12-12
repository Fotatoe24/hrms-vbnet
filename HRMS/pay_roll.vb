Imports System.Data.SqlClient
Public Class pay_roll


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

    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        If MsgBox("Do you want to Exit??", MsgBoxStyle.OkCancel, "Closing...") = MsgBoxResult.Ok Then
            loginForm.Show()
            loginForm.txtId.Focus()
            Me.Close()
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        uservb.Show()
        Me.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Employee.Show()
        Me.Close()
    End Sub

    Private Sub pay_roll_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
        LoadEmployeeIDs()
        lock()

    End Sub


    Sub LoadData()
        Try
            con = New SqlClient.SqlConnection(connectionString)

            query = "SELECT * FROM payroll_tb"
            da = New SqlClient.SqlDataAdapter(query, con)
            Dim newDT As New DataTable()

            da.Fill(newDT)
            dgvproll.DataSource = Nothing
            dgvproll.DataSource = newDT
            dt = newDT

        Catch ex As Exception
            MsgBox("Error loading data: " & ex.Message, MsgBoxStyle.Critical, "Load Error")
        End Try
    End Sub

    Private Sub LoadEmployeeIDs()
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()

                Dim query As String = "SELECT employee_id FROM employee_tb ORDER BY employee_id"
                Dim cmd As New SqlCommand(query, conn)
                Dim reader As SqlDataReader = cmd.ExecuteReader()

                cmbEmployeeID.Items.Clear()

                While reader.Read()
                    cmbEmployeeID.Items.Add(reader("employee_id").ToString())
                End While

                reader.Close()
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading Employee IDs: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cmbEmployeeID_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbEmployeeID.SelectedIndexChanged
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()

                Dim query As String = "SELECT name, rate_per_day, rate_per_hour FROM employee_tb WHERE employee_id = @emp_id"
                Dim cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@emp_id", cmbEmployeeID.Text)

                Dim reader As SqlDataReader = cmd.ExecuteReader()

                If reader.Read() Then
                    ' Assuming your textboxes are named like this:
                    txtname.Text = reader("name").ToString()
                    txtRday.Text = reader("rate_per_day").ToString()
                    txtOrR.Text = reader("rate_per_hour").ToString()

                Else
                    ' Clear fields if not found
                    txtname.Clear()
                    txtRday.Clear()
                    txtOrR.Clear()

                End If

                reader.Close()
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading employee data: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub txtNodays_TextChanged(sender As Object, e As EventArgs) Handles txtNodays.TextChanged
        If String.IsNullOrWhiteSpace(txtRday.Text) OrElse String.IsNullOrWhiteSpace(txtNodays.Text) Then
            txtTwage.Text = "0.00"
            Exit Sub
        End If

        Dim ratePday As Double
        Dim noDays As Double

        ' Validate numeric input safely
        If Double.TryParse(txtRday.Text.Trim, ratePday) AndAlso Double.TryParse(txtNodays.Text.Trim, noDays) Then
            Dim totalWage As Double = ratePday * noDays
            txtTwage.Text = totalWage.ToString("N2") ' Format to 2 decimal places
        Else
            txtTwage.Text = "0.00"
        End If

    End Sub

    Private Sub txtOThr_TextChanged(sender As Object, e As EventArgs) Handles txtOThr.TextChanged
        If String.IsNullOrWhiteSpace(txtOThr.Text) OrElse String.IsNullOrWhiteSpace(txtOrR.Text) Then
            txtTot.Text = "0.00"
            Exit Sub
        End If

        Dim OTrate As Double
        Dim OThr As Double

        If Double.TryParse(txtOThr.Text.Trim, OThr) AndAlso Double.TryParse(txtOrR.Text.Trim, OTrate) Then
            Dim totalWage As Double = OTrate * OThr
            txtTot.Text = totalWage.ToString("N2") ' Format to 2 decimal places
        Else
            txtTot.Text = "0.00"
        End If
    End Sub

    Private Sub txtTwage_TextChanged(sender As Object, e As EventArgs) Handles txtTwage.TextChanged, txtTot.TextChanged, txtThpay.TextChanged
        calculateGross()
        calculateDeductions()
        calculateNetIncome()
    End Sub

    Function calculateNetIncome() As Double
        Dim gross As Double = calculateGross()
        Dim deductions As Double = calculateDeductions()

        Dim netIncome As Double = gross - deductions

        txtNetInc.Text = netIncome.ToString("N2")
        Return netIncome
    End Function


    Function calculateGross() As Double
        Dim totalMonthlyPay As Double
        Dim totalOvertimePay As Double
        Dim totalHolidayPay As Double

        ' Safely parse values, even if fields are blank
        Double.TryParse(txtTwage.Text.Trim, totalMonthlyPay)
        Double.TryParse(txtTot.Text.Trim, totalOvertimePay)
        Double.TryParse(txtThpay.Text.Trim, totalHolidayPay)

        ' Compute gross income
        Dim grossIncome As Double = totalMonthlyPay + totalOvertimePay + totalHolidayPay

        ' Display result in textbox
        txtGrossInc.Text = grossIncome.ToString("N2")

        ' Return it in case you need to use it in another function
        Return grossIncome
    End Function

    Function calculateDeductions() As Double
        Dim grossIncome As Double
        Double.TryParse(txtGrossInc.Text.Trim, grossIncome)

        ' --- SSS (4.5% of Gross) ---
        Dim sss As Double = grossIncome * 0.045


        ' --- PhilHealth (3% of Gross ÷ 2 = employee share) ---
        Dim philhealth As Double = (grossIncome * 0.03) / 2

        ' --- Pag-IBIG (fixed 100) ---
        Dim pagibig As Double = 100

        ' --- Total Deductions ---
        Dim totalDeductions As Double = sss + philhealth + pagibig

        ' Display results on textboxes (optional)
        txtSSS.Text = sss.ToString("N2")
        txtPhilhealth.Text = philhealth.ToString("N2")
        txtpagibig.Text = pagibig.ToString("N2")
        txtTotalDeduct.Text = totalDeductions.ToString("N2")

        Return totalDeductions
    End Function



    Private Sub txtHpayD_TextChanged(sender As Object, e As EventArgs) Handles txtHpayD.TextChanged
        Try
            ' Ensure textboxes are not empty
            If String.IsNullOrWhiteSpace(txtRday.Text) OrElse String.IsNullOrWhiteSpace(txtHpayD.Text) Then
                txtThpay.Text = "0.00"
                Exit Sub
            End If

            Dim ratePerDay As Double
            Dim holDays As Double

            ' Validate numeric input
            If Double.TryParse(txtRday.Text.Trim, ratePerDay) AndAlso Double.TryParse(txtHpayD.Text.Trim, holDays) Then

                ' Example: Assume regular holiday (200%)
                Dim holidayPay As Double = ratePerDay * 2 * holDays

                txtThpay.Text = holidayPay.ToString("N2")

            Else
                txtThpay.Text = "0.00"
            End If

        Catch ex As Exception
            MessageBox.Show("Error calculating holiday pay: " & ex.Message)
        End Try
    End Sub
    Function ClearPayrollFields()
        txtNodays.Clear()
        txtOThr.Clear()
        txtHpayD.Clear()
        txtGrossInc.Clear()
        txtSSS.Clear()
        txtPhilhealth.Clear()
        txtpagibig.Clear()
        txtPhilhealth.Clear()
        txtTotalDeduct.Clear()
        txtNetInc.Clear()
    End Function

    Function lock()
        btnsave.Enabled = False
        cmbEmployeeID.Enabled = False
        txtNodays.Enabled = False
        txtOThr.Enabled = False
        txtHpayD.Enabled = False
        txtGrossInc.Enabled = False
        txtSSS.Enabled = False
        txtPhilhealth.Enabled = False
        txtpagibig.Enabled = False
        txtPhilhealth.Enabled = False
        txtTotalDeduct.Enabled = False
        txtNetInc.Enabled = False
    End Function

    Function unlock()
        btnsave.Enabled = True
        cmbEmployeeID.Enabled = True
        txtNodays.Enabled = True
        txtOThr.Enabled = True
        txtHpayD.Enabled = True
        txtGrossInc.Enabled = True
        txtSSS.Enabled = True
        txtPhilhealth.Enabled = True
        txtpagibig.Enabled = True
        txtPhilhealth.Enabled = True
        txtTotalDeduct.Enabled = True
        txtNetInc.Enabled = True
    End Function

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        Try
            If cmbEmployeeID.SelectedItem Is Nothing OrElse txtname.Text = "" Then
                MessageBox.Show("Please select an Employee before saving.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ' Confirm save
            If MessageBox.Show("Do you want to save this payroll record?", "Confirm Save", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
                Exit Sub
            End If

            ' --- Convert all numeric textboxes safely ---
            Dim totalDaysWorked As Double = 0
            Dim overtimeHours As Double = 0
            Dim holidayDays As Double = 0
            Dim grossIncome As Double = 0
            Dim sss As Double = 0
            Dim philhealth As Double = 0
            Dim pagibig As Double = 0
            Dim totalDeductions As Double = 0
            Dim netIncome As Double = 0

            Double.TryParse(txtNodays.Text.Trim, totalDaysWorked)
            Double.TryParse(txtOThr.Text.Trim, overtimeHours)
            Double.TryParse(txtHpayD.Text.Trim, holidayDays)
            Double.TryParse(txtGrossInc.Text.Trim, grossIncome)
            Double.TryParse(txtSSS.Text.Trim, sss)
            Double.TryParse(txtPhilhealth.Text.Trim, philhealth)
            Double.TryParse(txtpagibig.Text.Trim, pagibig)
            Double.TryParse(txtTotalDeduct.Text.Trim, totalDeductions)
            Double.TryParse(txtNetInc.Text.Trim, netIncome)

            Using conn As New SqlConnection(connectionString)
                conn.Open()

                ' --- Insert numeric values directly, no quotes ---
                Dim query As String = "INSERT INTO payroll_tb (employee_id, total_days_worked, overtime_hours, holiday_days, gross_income, sss, philhealth, pagibig, total_deductions, net_income) " &
                                  "VALUES ('" & cmbEmployeeID.Text.Trim & "', " & totalDaysWorked & ", " & overtimeHours & ", " & holidayDays & ", " & grossIncome & ", " & sss & ", " & philhealth & ", " & pagibig & ", " & totalDeductions & ", " & netIncome & ")"

                Dim cmd As New SqlCommand(query, conn)
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Payroll record saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearPayrollFields()
            LoadData()
            dgvproll.DataSource = dt

        Catch ex As Exception
            MessageBox.Show("Error saving payroll record: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        ' Confirm save
        If MessageBox.Show("Do you want to add new payroll record?", "Add New", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            Exit Sub
        End If
        unlock()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        report.Show()
        Me.Close()
    End Sub
End Class