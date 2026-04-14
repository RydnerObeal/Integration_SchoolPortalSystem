Imports MySql.Data.MySqlClient
Imports System.IO

Public Class AdminReportsFRM
    Private connectionString As String = "Server=127.0.0.1;Port=3306;Database=school_db;Uid=root;Pwd=;SslMode=None;"

    Public Sub New()
        InitializeComponent()
    End Sub

    ' ===============================
    ' FORM LOAD
    ' ===============================
    Private Sub AdminReportsFRM_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' Populate cboSemester with blank first item
            cboSemester.Items.Clear()
            cboSemester.Items.Add("-- All --")
            cboSemester.Items.Add("1st Semester")
            cboSemester.Items.Add("2nd Semester")
            cboSemester.Items.Add("Summer")
            cboSemester.SelectedIndex = 0

            ' Auto-fill txtSchoolYear with current school year format
            Dim currentYear As Integer = DateTime.Now.Year
            Dim currentMonth As Integer = DateTime.Now.Month
            If currentMonth >= 6 Then
                txtSchoolYear.Text = currentYear & "-" & (currentYear + 1)
            Else
                txtSchoolYear.Text = (currentYear - 1) & "-" & currentYear
            End If

            ' Set date pickers to today
            dtpFrom.Value = DateTime.Today
            dtpTo.Value = DateTime.Today

            ' Configure DataGridView
            dgvReports.ReadOnly = True
            dgvReports.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvReports.AllowUserToAddRows = False
            dgvReports.AllowUserToDeleteRows = False
            dgvReports.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue

            ' Reset all summary labels to empty
            ResetSummaryLabels()

            ' Disable export button initially
            btnExport.Enabled = False

        Catch ex As Exception
            MessageBox.Show($"Error loading form: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===============================
    ' REPORT TYPE SELECTION CHANGE
    ' ===============================
    Private Sub cboReportType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboReportType.SelectedIndexChanged
        Try
            ' Clear grid and reset summary
            dgvReports.DataSource = Nothing
            dgvReports.Rows.Clear()
            dgvReports.Columns.Clear()
            ResetSummaryLabels()

            ' Enable/disable controls based on report type
            If cboReportType.SelectedItem?.ToString() = "Enrollment Statistics Report" Then
                cboSemester.Enabled = True
                txtSchoolYear.Enabled = True
                dtpFrom.Enabled = False
                dtpTo.Enabled = False
                ' Visually grey out date pickers
                dtpFrom.BackColor = SystemColors.ControlLight
                dtpTo.BackColor = SystemColors.ControlLight
            ElseIf cboReportType.SelectedItem?.ToString() = "Financial Summary Report" Then
                cboSemester.Enabled = True
                txtSchoolYear.Enabled = True
                dtpFrom.Enabled = True
                dtpTo.Enabled = True
                ' Restore normal color for date pickers
                dtpFrom.BackColor = SystemColors.Window
                dtpTo.BackColor = SystemColors.Window
            End If

            ' Disable export button
            btnExport.Enabled = False

        Catch ex As Exception
            MessageBox.Show($"Error changing report type: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===============================
    ' GENERATE REPORT
    ' ===============================
    Private Sub btnGenerate_Click(sender As Object, e As EventArgs) Handles btnGenerate.Click
        Try
            ' Validate report type selection
            If cboReportType.SelectedIndex = -1 OrElse String.IsNullOrWhiteSpace(cboReportType.SelectedItem?.ToString()) Then
                MessageBox.Show("Please select a report type.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' For Financial Summary Report, validate date range
            If cboReportType.SelectedItem?.ToString() = "Financial Summary Report" Then
                If dtpFrom.Value > dtpTo.Value Then
                    MessageBox.Show("Date From cannot be later than Date To", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            End If

            ' Get filter values
            Dim semester As String = If(cboSemester.SelectedItem?.ToString() = "-- All --", "", cboSemester.SelectedItem?.ToString())
            Dim schoolYear As String = txtSchoolYear.Text.Trim()
            Dim dateFrom As String = dtpFrom.Value.ToString("yyyy-MM-dd")
            Dim dateTo As String = dtpTo.Value.ToString("yyyy-MM-dd")

            ' Generate report based on type
            Dim reportType As String = cboReportType.SelectedItem.ToString()
            Dim dataTable As New DataTable()

            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                If reportType = "Enrollment Statistics Report" Then
                    Dim query As String = "SELECT c.course_code AS 'Course', " &
                                          "s.year_level AS 'Year Level', " &
                                          "e.semester AS 'Semester', " &
                                          "e.school_year AS 'School Year', " &
                                          "COUNT(e.enrollment_id) AS 'Total Enrolled', " &
                                          "SUM(CASE WHEN e.approval_status = 'Approved' THEN 1 ELSE 0 END) AS 'Approved', " &
                                          "SUM(CASE WHEN e.approval_status = 'Pending' THEN 1 ELSE 0 END) AS 'Pending', " &
                                          "SUM(CASE WHEN e.approval_status = 'Rejected' THEN 1 ELSE 0 END) AS 'Rejected' " &
                                          "FROM enrollments e " &
                                          "JOIN students s ON s.student_id = e.student_id " &
                                          "JOIN courses c ON c.course_id = s.course_id " &
                                          "WHERE (@semester = '' OR e.semester = @semester) " &
                                          "AND (@schoolYear = '' OR e.school_year = @schoolYear) " &
                                          "GROUP BY c.course_code, s.year_level, e.semester, e.school_year " &
                                          "ORDER BY e.school_year DESC, c.course_code ASC"

                    Using cmd As New MySqlCommand(query, connection)
                        cmd.Parameters.AddWithValue("@semester", semester)
                        cmd.Parameters.AddWithValue("@schoolYear", schoolYear)
                        Using adapter As New MySqlDataAdapter(cmd)
                            adapter.Fill(dataTable)
                        End Using
                    End Using

                ElseIf reportType = "Financial Summary Report" Then
                    Dim query As String = "SELECT s.student_number AS 'Student No.', " &
                                          "CONCAT(s.first_name, ' ', s.last_name) AS 'Student Name', " &
                                          "e.school_year AS 'School Year', " &
                                          "e.semester AS 'Semester', " &
                                          "b.total_amount AS 'Total Billed', " &
                                          "IFNULL(SUM(p.amount_paid), 0) AS 'Total Paid', " &
                                          "b.total_balance AS 'Remaining Balance' " &
                                          "FROM billing b " &
                                          "JOIN enrollments e ON e.enrollment_id = b.enrollment_id " &
                                          "JOIN students s ON s.student_id = e.student_id " &
                                          "LEFT JOIN payments p ON p.billing_id = b.billing_id " &
                                          "AND p.payment_date BETWEEN @dateFrom AND @dateTo " &
                                          "WHERE (@semester = '' OR e.semester = @semester) " &
                                          "AND (@schoolYear = '' OR e.school_year = @schoolYear) " &
                                          "GROUP BY b.billing_id " &
                                          "ORDER BY s.student_number ASC"

                    Using cmd As New MySqlCommand(query, connection)
                        cmd.Parameters.AddWithValue("@semester", semester)
                        cmd.Parameters.AddWithValue("@schoolYear", schoolYear)
                        cmd.Parameters.AddWithValue("@dateFrom", dateFrom)
                        cmd.Parameters.AddWithValue("@dateTo", dateTo)
                        Using adapter As New MySqlDataAdapter(cmd)
                            adapter.Fill(dataTable)
                        End Using
                    End Using
                End If
            End Using

            ' Bind data to DataGridView
            dgvReports.DataSource = dataTable

            ' Update summary labels
            lblTotalRecords.Text = "Total Records: " & dgvReports.Rows.Count
            lblGeneratedBy.Text = "Generated By: " & UserSession.LoggedInFullName
            lblGeneratedDate.Text = "Generated: " & DateTime.Now.ToString("MMMM dd, yyyy hh:mm tt")

            ' Calculate totals based on report type
            If reportType = "Enrollment Statistics Report" AndAlso dgvReports.Columns.Contains("Total Enrolled") Then
                Dim totalEnrolled As Integer = 0
                For Each row As DataGridViewRow In dgvReports.Rows
                    If row.Cells("Total Enrolled").Value IsNot Nothing Then
                        totalEnrolled += Convert.ToInt32(row.Cells("Total Enrolled").Value)
                    End If
                Next
                lblTotalEnrolled.Text = "Total Enrolled: " & totalEnrolled
                lblTotalBilling.Text = ""
                lblTotalPayments.Text = ""
            ElseIf reportType = "Financial Summary Report" Then
                Dim totalBilled As Decimal = 0
                Dim totalPaid As Decimal = 0
                For Each row As DataGridViewRow In dgvReports.Rows
                    If row.Cells("Total Billed").Value IsNot Nothing Then
                        totalBilled += Convert.ToDecimal(row.Cells("Total Billed").Value)
                    End If
                    If row.Cells("Total Paid").Value IsNot Nothing Then
                        totalPaid += Convert.ToDecimal(row.Cells("Total Paid").Value)
                    End If
                Next
                lblTotalEnrolled.Text = ""
                lblTotalBilling.Text = "Total Billed: ₱" & totalBilled.ToString("N2")
                lblTotalPayments.Text = "Total Paid: ₱" & totalPaid.ToString("N2")
            End If

            ' Check if records found
            If dataTable.Rows.Count = 0 Then
                MessageBox.Show("No records found for the selected filters.", "No Records", MessageBoxButtons.OK, MessageBoxIcon.Information)
                dgvReports.DataSource = Nothing
                ResetSummaryLabels()
                btnExport.Enabled = False
            Else
                ' Enable export button
                btnExport.Enabled = True
            End If

        Catch ex As Exception
            MessageBox.Show($"Error generating report: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ResetSummaryLabels()
            btnExport.Enabled = False
        End Try
    End Sub

    ' ===============================
    ' EXPORT TO CSV
    ' ===============================
    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        Try
            ' Validate data
            If dgvReports.Rows.Count = 0 Then
                MessageBox.Show("No report data to export.", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Setup SaveFileDialog
            Using saveDialog As New SaveFileDialog()
                saveDialog.Filter = "CSV Files (*.csv)|*.csv"
                saveDialog.Title = "Export Report to CSV"
                
                ' Generate default filename
                Dim reportType As String = cboReportType.SelectedItem?.ToString().Replace(" ", "")
                Dim dateStr As String = DateTime.Now.ToString("yyyy-MM-dd")
                saveDialog.FileName = $"{reportType}_{dateStr}.csv"

                If saveDialog.ShowDialog() = DialogResult.OK Then
                    ' Export to CSV
                    Using writer As New StreamWriter(saveDialog.FileName)
                        ' Write headers
                        Dim headers As New List(Of String)
                        For Each col As DataGridViewColumn In dgvReports.Columns
                            headers.Add("""" & col.HeaderText & """")
                        Next
                        writer.WriteLine(String.Join(",", headers))

                        ' Write rows
                        For Each row As DataGridViewRow In dgvReports.Rows
                            Dim fields As New List(Of String)
                            For Each cell As DataGridViewCell In row.Cells
                                fields.Add("""" & If(cell.Value IsNot Nothing, cell.Value.ToString(), "") & """")
                            Next
                            writer.WriteLine(String.Join(",", fields))
                        Next
                    End Using

                    MessageBox.Show($"Report exported successfully to: {saveDialog.FileName}", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show($"Error exporting report: {ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===============================
    ' CLEAR CONTROLS
    ' ===============================
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        Try
            ' Reset cboReportType to no selection
            cboReportType.SelectedIndex = -1

            ' Reset cboSemester to first item
            cboSemester.SelectedIndex = 0

            ' Clear txtSchoolYear
            txtSchoolYear.Clear()

            ' Reset date pickers to today
            dtpFrom.Value = DateTime.Today
            dtpTo.Value = DateTime.Today

            ' Clear DataGridView
            dgvReports.DataSource = Nothing
            dgvReports.Rows.Clear()
            dgvReports.Columns.Clear()

            ' Reset all summary labels to empty
            ResetSummaryLabels()

            ' Disable export button
            btnExport.Enabled = False

        Catch ex As Exception
            MessageBox.Show($"Error clearing controls: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===============================
    ' HELPER METHODS
    ' ===============================
    Private Sub ResetSummaryLabels()
        lblTotalRecords.Text = ""
        lblTotalEnrolled.Text = ""
        lblTotalBilling.Text = ""
        lblTotalPayments.Text = ""
        lblGeneratedBy.Text = ""
        lblGeneratedDate.Text = ""
    End Sub

    ' ===============================
    ' BACK BUTTON
    ' ===============================
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Try
            ' Close current form and return to Account Management
            Me.Close()
            
            ' Check if AccountManagementFRM is already open
            Dim existingAccountManagement = Application.OpenForms.OfType(Of AccountManagementFRM)().FirstOrDefault()
            If existingAccountManagement IsNot Nothing Then
                existingAccountManagement.BringToFront()
            Else
                ' Open AccountManagementFRM if not already open
                Dim accountFrm As New AccountManagementFRM()
                accountFrm.Show()
            End If
        Catch ex As Exception
            MessageBox.Show($"Error returning to Account Management: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
