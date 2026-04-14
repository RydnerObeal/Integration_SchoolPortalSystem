Imports MySql.Data.MySqlClient
Imports System.IO

Public Class CashierReportsFRM
    Private connectionString As String = "Server=127.0.0.1;Port=3306;Database=school_db;Uid=root;Pwd=;SslMode=None;"

    Public Sub New()
        InitializeComponent()
    End Sub

    ' ===============================
    ' FORM LOAD
    ' ===============================
    Private Sub CashierReportsFRM_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' Initialize DataGridView
            dgvReports.ReadOnly = True
            dgvReports.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvReports.AllowUserToAddRows = False
            dgvReports.AllowUserToDeleteRows = False
            dgvReports.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue

            ' Populate students
            PopulateStudents()

            ' Set date pickers to today
            dtpFrom.Value = DateTime.Today
            dtpTo.Value = DateTime.Today

            ' Initialize summary labels
            ResetSummaryLabels()

            ' Disable export and print buttons initially
            btnExport.Enabled = False
            btnPrint.Enabled = False

        Catch ex As Exception
            MessageBox.Show($"Error loading form: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===============================
    ' POPULATE STUDENTS
    ' ===============================
    Private Sub PopulateStudents()
        Try
            cboStudent.Items.Clear()
            cboStudent.Items.Add("-- All Students --")

            Using connection As New MySqlConnection(connectionString)
                connection.Open()
                Dim query As String = "SELECT CONCAT(first_name, ' ', last_name) AS full_name FROM students ORDER BY first_name ASC"
                Using cmd As New MySqlCommand(query, connection)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            cboStudent.Items.Add(reader("full_name").ToString())
                        End While
                    End Using
                End Using
            End Using

            ' Set default selection
            cboStudent.SelectedIndex = 0

        Catch ex As Exception
            MessageBox.Show($"Error loading students: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
            If cboReportType.SelectedItem?.ToString() = "Student Billing Statement" Then
                cboStudent.Enabled = True
                dtpFrom.Enabled = False
                dtpTo.Enabled = False
            ElseIf cboReportType.SelectedItem?.ToString() = "Daily Payment Collection" Then
                cboStudent.Enabled = False
                cboStudent.SelectedIndex = 0 ' Reset to "-- All Students --"
                dtpFrom.Enabled = True
                dtpTo.Enabled = True
            End If

            ' Disable export and print buttons
            btnExport.Enabled = False
            btnPrint.Enabled = False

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

            ' For Daily Payment Collection, validate date range
            If cboReportType.SelectedItem?.ToString() = "Daily Payment Collection" Then
                If dtpFrom.Value > dtpTo.Value Then
                    MessageBox.Show("Date From cannot be later than Date To", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            End If

            ' Generate report based on type
            Dim reportType As String = cboReportType.SelectedItem.ToString()
            Dim dataTable As New DataTable()

            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                If reportType = "Student Billing Statement" Then
                    Dim query As String = "SELECT s.student_number AS 'Student No.', " & _
                                      "CONCAT(s.first_name, ' ', s.last_name) AS 'Student Name', " & _
                                      "e.school_year AS 'School Year', " & _
                                      "e.semester AS 'Semester', " & _
                                      "b.tuition_fee AS 'Tuition Fee', " & _
                                      "b.miscellaneous_fee AS 'Misc. Fee', " & _
                                      "b.other_fee_lab_fee AS 'Lab Fee', " & _
                                      "b.total_amount AS 'Total Amount', " & _
                                      "b.total_balance AS 'Balance' " & _
                                      "FROM billing b " & _
                                      "JOIN enrollments e ON e.enrollment_id = b.enrollment_id " & _
                                      "JOIN students s ON s.student_id = e.student_id " & _
                                      "WHERE (@student = '' OR CONCAT(s.first_name, ' ', s.last_name) = @student) " & _
                                      "ORDER BY s.student_number ASC"

                    Dim student As String = If(cboStudent.SelectedItem?.ToString() = "-- All Students --", "", cboStudent.SelectedItem?.ToString())

                    Using cmd As New MySqlCommand(query, connection)
                        cmd.Parameters.AddWithValue("@student", student)
                        Using adapter As New MySqlDataAdapter(cmd)
                            adapter.Fill(dataTable)
                        End Using
                    End Using

                ElseIf reportType = "Daily Payment Collection" Then
                    Dim query As String = "SELECT p.official_receipt_no AS 'OR No.', " & _
                                      "CONCAT(s.first_name, ' ', s.last_name) AS 'Student Name', " & _
                                      "p.amount_paid AS 'Amount Paid', " & _
                                      "p.payment_method AS 'Method', " & _
                                      "p.payment_date AS 'Date', " & _
                                      "p.new_balance AS 'Remaining Balance' " & _
                                      "FROM payments p " & _
                                      "JOIN billing b ON b.billing_id = p.billing_id " & _
                                      "JOIN enrollments e ON e.enrollment_id = b.enrollment_id " & _
                                      "JOIN students s ON s.student_id = e.student_id " & _
                                      "WHERE p.payment_date BETWEEN @dateFrom AND @dateTo " & _
                                      "ORDER BY p.payment_date ASC"

                    Using cmd As New MySqlCommand(query, connection)
                        cmd.Parameters.AddWithValue("@dateFrom", dtpFrom.Value)
                        cmd.Parameters.AddWithValue("@dateTo", dtpTo.Value)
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

            ' Calculate total amount based on report type
            Dim total As Decimal = 0
            If reportType = "Student Billing Statement" AndAlso dgvReports.Columns.Contains("Total Amount") Then
                For Each row As DataGridViewRow In dgvReports.Rows
                    If row.Cells("Total Amount").Value IsNot Nothing Then
                        total += Convert.ToDecimal(row.Cells("Total Amount").Value)
                    End If
                Next
                lblTotalAmount.Text = "Total Amount: ₱" & total.ToString("N2")
            ElseIf reportType = "Daily Payment Collection" AndAlso dgvReports.Columns.Contains("Amount Paid") Then
                For Each row As DataGridViewRow In dgvReports.Rows
                    If row.Cells("Amount Paid").Value IsNot Nothing Then
                        total += Convert.ToDecimal(row.Cells("Amount Paid").Value)
                    End If
                Next
                lblTotalAmount.Text = "Total Amount: ₱" & total.ToString("N2")
            End If

            ' Check if records found
            If dataTable.Rows.Count = 0 Then
                MessageBox.Show("No records found.", "No Records", MessageBoxButtons.OK, MessageBoxIcon.Information)
                dgvReports.DataSource = Nothing
                ResetSummaryLabels()
                btnExport.Enabled = False
                btnPrint.Enabled = False
            Else
                ' Enable export and print buttons
                btnExport.Enabled = True
                btnPrint.Enabled = True
            End If

        Catch ex As Exception
            MessageBox.Show($"Error generating report: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ResetSummaryLabels()
            btnExport.Enabled = False
            btnPrint.Enabled = False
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

                    MessageBox.Show("Report exported successfully", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show($"Error exporting report: {ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===============================
    ' PRINT REPORT
    ' ===============================
    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        Try
            ' Validate data
            If dgvReports.Rows.Count = 0 Then
                MessageBox.Show("No report data to print.", "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' For now, show message - can be implemented later
            MessageBox.Show("Print functionality will be implemented in a future version.", "Print", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show($"Error printing report: {ex.Message}", "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===============================
    ' CLEAR CONTROLS
    ' ===============================
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        Try
            ' Reset ComboBoxes
            cboReportType.SelectedIndex = 0
            cboStudent.SelectedIndex = 0

            ' Reset date pickers to today
            dtpFrom.Value = DateTime.Today
            dtpTo.Value = DateTime.Today

            ' Clear DataGridView
            dgvReports.DataSource = Nothing
            dgvReports.Rows.Clear()
            dgvReports.Columns.Clear()

            ' Reset summary labels
            ResetSummaryLabels()

            ' Disable export and print buttons
            btnExport.Enabled = False
            btnPrint.Enabled = False

        Catch ex As Exception
            MessageBox.Show($"Error clearing controls: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===============================
    ' BACK BUTTON
    ' ===============================
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Try
            Me.Close()
        Catch ex As Exception
            MessageBox.Show($"Error closing form: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===============================
    ' HELPER METHODS
    ' ===============================
    Private Sub ResetSummaryLabels()
        lblTotalRecords.Text = ""
        lblTotalAmount.Text = ""
        lblGeneratedBy.Text = ""
        lblGeneratedDate.Text = ""
    End Sub

End Class