Imports Microsoft.Office.Interop
Imports System.Data.SqlClient
Public Class report
    Private Sub report_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadPayrollReport()
    End Sub

    Private Sub LoadPayrollReport()

        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()

                Dim query As String =
                    "SELECT p.payroll_id,
                            p.employee_id,
                            e.name AS employee_name,
                            p.total_days_worked,
                            p.overtime_hours,
                            p.holiday_days,
                            p.gross_income,
                            p.total_deductions,
                            p.net_income,
                            p.date_generated
                     FROM payroll_tb p
                     LEFT JOIN employee_tb e
                       ON p.employee_id = e.employee_id
                     WHERE p.date_generated BETWEEN @start AND @end
                     ORDER BY p.date_generated DESC"

                Dim cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@start", dtStart.Value.Date)
                cmd.Parameters.AddWithValue("@end", dtEnd.Value.Date.AddDays(1).AddSeconds(-1))

                Dim da As New SqlDataAdapter(cmd)
                Dim dt As New DataTable()

                da.Fill(dt)
                dgvReport.DataSource = dt

            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading report: " & ex.Message,
                            "Database Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Dim excel As Excel.Application = Nothing
        Dim workbook As Excel.Workbook = Nothing
        Dim sheet As Excel.Worksheet = Nothing

        Try
            If dgvReport.Rows.Count = 0 Then
                MessageBox.Show("No data to export.")
                Exit Sub
            End If

            excel = New Excel.Application
            workbook = excel.Workbooks.Add()
            sheet = workbook.Sheets(1)

            ' === HEADERS ===
            For col As Integer = 0 To dgvReport.Columns.Count - 1
                sheet.Cells(1, col + 1).Value = dgvReport.Columns(col).HeaderText
            Next

            ' === DATA ===
            For row As Integer = 0 To dgvReport.Rows.Count - 1
                For col As Integer = 0 To dgvReport.Columns.Count - 1
                    sheet.Cells(row + 2, col + 1).Value =
                dgvReport.Rows(row).Cells(col).Value
                Next
            Next



            MessageBox.Show("Exported to Excel Successfully!", "Success")
            excel.Visible = True

        Catch ex As Exception
            MessageBox.Show("Error exporting: " & ex.Message)

        Finally
            ' === Release COM objects to prevent crash ===
            If sheet IsNot Nothing Then Runtime.InteropServices.Marshal.ReleaseComObject(sheet)
            If workbook IsNot Nothing Then Runtime.InteropServices.Marshal.ReleaseComObject(workbook)
            If excel IsNot Nothing Then Runtime.InteropServices.Marshal.ReleaseComObject(excel)

            sheet = Nothing
            workbook = Nothing
            excel = Nothing
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        LoadPayrollReport()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        pay_roll.Show()
        Me.Hide()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Employee.Show()
        Me.Hide()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        uservb.Show()
        Me.Hide()
    End Sub

    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        If MsgBox("Do you want to Exit??", MsgBoxStyle.OkCancel, "Closing...") = MsgBoxResult.Ok Then
            loginForm.Show()
            loginForm.txtId.Focus()
            Me.Close()
        End If
    End Sub
End Class