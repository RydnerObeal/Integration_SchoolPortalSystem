Imports MySql.Data.MySqlClient
Imports System.IO
Imports System.Drawing.Printing

Public Class RegistrarReportsFRM
    Private connectionString As String = "Server=127.0.0.1;Port=3306;Database=school_db;Uid=root;Pwd=;SslMode=None;"
    Private printDocument As New PrintDocument()

    Public Sub New()
        InitializeComponent()
    End Sub

    ' ===============================
    ' FORM LOAD
    ' ===============================
    Private Sub RegistrarReportsFRM_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' Initialize DataGridView
            dgvReports.ReadOnly = True
            dgvReports.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvReports.AllowUserToAddRows = False
            dgvReports.AllowUserToDeleteRows = False
            dgvReports.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue

            ' Populate ComboBoxes
            PopulateReportTypes()
            PopulateSemesters()
            PopulateCourses()
            PopulateSubjects()

            ' Set default selections
            cboReportType.SelectedIndex = 0
            cboSemester.SelectedIndex = 0
            cboCourse.SelectedIndex = 0
            cboSubject.SelectedIndex = 0

            ' Initialize summary labels
            lblTotalRecords.Text = ""
            lblGeneratedBy.Text = ""
            lblGeneratedDate.Text = ""

            ' Disable export and print buttons initially
            btnExport.Enabled = False
            btnPrint.Enabled = False

            ' Setup print document
            AddHandler printDocument.PrintPage, AddressOf PrintDocument_PrintPage

        Catch ex As Exception
            MessageBox.Show($"Error loading form: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===============================
    ' POPULATE CONTROLS
    ' ===============================
    Private Sub PopulateReportTypes()
        cboReportType.Items.Clear()
        cboReportType.Items.Add("Official Enrollment List")
        cboReportType.Items.Add("Subject Enrollment Summary")
    End Sub

    Private Sub PopulateSemesters()
        cboSemester.Items.Clear()
        cboSemester.Items.Add("")
        cboSemester.Items.Add("1st Semester")
        cboSemester.Items.Add("2nd Semester")
        cboSemester.Items.Add("Summer")
    End Sub

    Private Sub PopulateCourses()
        Try
            cboCourse.Items.Clear()
            cboCourse.Items.Add("-- All Courses --")

            Using connection As New MySqlConnection(connectionString)
                connection.Open()
                Dim query As String = "SELECT course_code FROM courses ORDER BY course_code"
                Using cmd As New MySqlCommand(query, connection)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            cboCourse.Items.Add(reader("course_code").ToString())
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show($"Error loading courses: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub PopulateSubjects()
        Try
            cboSubject.Items.Clear()
            cboSubject.Items.Add("-- All Subjects --")

            Using connection As New MySqlConnection(connectionString)
                connection.Open()
                Dim query As String = "SELECT subject_code FROM subjects ORDER BY subject_code"
                Using cmd As New MySqlCommand(query, connection)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            cboSubject.Items.Add(reader("subject_code").ToString())
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show($"Error loading subjects: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
            If cboReportType.SelectedItem?.ToString() = "Official Enrollment List" Then
                cboCourse.Enabled = True
                cboSemester.Enabled = True
                cboSubject.Enabled = False
                cboSubject.SelectedIndex = 0
            ElseIf cboReportType.SelectedItem?.ToString() = "Subject Enrollment Summary" Then
                cboCourse.Enabled = True
                cboSemester.Enabled = True
                cboSubject.Enabled = True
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

            ' Get filter values
            Dim course As String = If(cboCourse.SelectedItem?.ToString() = "-- All Courses --", "", cboCourse.SelectedItem?.ToString())
            Dim semester As String = If(cboSemester.SelectedItem?.ToString() = "", "", cboSemester.SelectedItem?.ToString())
            Dim subject As String = If(cboSubject.SelectedItem?.ToString() = "-- All Subjects --", "", cboSubject.SelectedItem?.ToString())

            ' Generate report based on type
            Dim reportType As String = cboReportType.SelectedItem.ToString()
            Dim dataTable As New DataTable()

            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                If reportType = "Official Enrollment List" Then
                    Dim query As String = "SELECT s.student_number AS 'Student No.', " &
                                      "CONCAT(s.first_name, ' ', s.last_name) AS 'Full Name', " &
                                      "c.course_code AS 'Course', " &
                                      "s.year_level AS 'Year Level', " &
                                      "e.semester AS 'Semester', " &
                                      "e.school_year AS 'School Year', " &
                                      "e.approval_status AS 'Status', " &
                                      "e.total_units AS 'Total Units', " &
                                      "e.date_enrolled AS 'Date Enrolled' " &
                                      "FROM enrollments e " &
                                      "JOIN students s ON s.student_id = e.student_id " &
                                      "JOIN courses c ON c.course_id = s.course_id " &
                                      "WHERE (@course = '' OR c.course_code = @course) " &
                                      "AND (@semester = '' OR e.semester = @semester) " &
                                      "ORDER BY s.student_number ASC"

                    Using cmd As New MySqlCommand(query, connection)
                        cmd.Parameters.AddWithValue("@course", course)
                        cmd.Parameters.AddWithValue("@semester", semester)
                        Using adapter As New MySqlDataAdapter(cmd)
                            adapter.Fill(dataTable)
                        End Using
                    End Using

                ElseIf reportType = "Subject Enrollment Summary" Then
                    Dim query As String = "SELECT sub.subject_code AS 'Subject Code', " &
                                      "sub.subject_name AS 'Subject Name', " &
                                      "c.course_code AS 'Course', " &
                                      "sub.year_level AS 'Year Level', " &
                                      "sub.semester AS 'Semester', " &
                                      "COUNT(ed.detail_id) AS 'Enrolled Count' " &
                                      "FROM subjects sub " &
                                      "JOIN courses c ON c.course_id = sub.course_id " &
                                      "LEFT JOIN enrollment_details ed ON ed.subject_id = sub.subject_id " &
                                      "LEFT JOIN enrollments e ON e.enrollment_id = ed.enrollment_id " &
                                      "AND (@semester = '' OR e.semester = @semester) " &
                                      "WHERE (@course = '' OR c.course_code = @course) " &
                                      "AND (@subject = '' OR sub.subject_code = @subject) " &
                                      "GROUP BY sub.subject_id " &
                                      "ORDER BY sub.subject_code ASC"

                    Using cmd As New MySqlCommand(query, connection)
                        cmd.Parameters.AddWithValue("@course", course)
                        cmd.Parameters.AddWithValue("@semester", semester)
                        cmd.Parameters.AddWithValue("@subject", subject)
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

            ' Check if records found
            If dataTable.Rows.Count = 0 Then
                MessageBox.Show("No records found for the selected filters.", "No Records", MessageBoxButtons.OK, MessageBoxIcon.Information)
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

                    MessageBox.Show($"Report exported successfully to: {saveDialog.FileName}", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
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

            ' Show print preview
            Using printPreview As New PrintPreviewDialog()
                printPreview.Document = printDocument
                printPreview.ShowDialog()
            End Using

        Catch ex As Exception
            MessageBox.Show($"Error printing report: {ex.Message}", "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub PrintDocument_PrintPage(sender As Object, e As PrintPageEventArgs)
        Try
            Dim graphics As Graphics = e.Graphics
            Dim font As New Font("Arial", 10)
            Dim headerFont As New Font("Arial", 12, FontStyle.Bold)
            Dim yPosition As Single = 50
            Dim lineHeight As Single = 20

            ' Print report title
            Dim reportTitle As String = cboReportType.SelectedItem?.ToString()
            graphics.DrawString(reportTitle, headerFont, Brushes.Black, 50, yPosition)
            yPosition += lineHeight * 2

            ' Print generated info
            graphics.DrawString($"Generated By: {UserSession.LoggedInFullName}", font, Brushes.Black, 50, yPosition)
            yPosition += lineHeight
            graphics.DrawString($"Generated: {DateTime.Now.ToString("MMMM dd, yyyy hh:mm tt")}", font, Brushes.Black, 50, yPosition)
            yPosition += lineHeight * 2

            ' Print column headers
            Dim xPosition As Single = 50
            For Each col As DataGridViewColumn In dgvReports.Columns
                graphics.DrawString(col.HeaderText, font, Brushes.Black, xPosition, yPosition)
                xPosition += 150
            Next
            yPosition += lineHeight

            ' Print data rows
            For Each row As DataGridViewRow In dgvReports.Rows
                xPosition = 50
                For Each cell As DataGridViewCell In row.Cells
                    graphics.DrawString(If(cell.Value?.ToString(), ""), font, Brushes.Black, xPosition, yPosition)
                    xPosition += 150
                Next
                yPosition += lineHeight

                ' Check if we need a new page
                If yPosition > e.PageBounds.Height - 100 Then
                    e.HasMorePages = True
                    Return
                End If
            Next

            e.HasMorePages = False

        Catch ex As Exception
            MessageBox.Show($"Error during printing: {ex.Message}", "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===============================
    ' CLEAR CONTROLS
    ' ===============================
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        Try
            ' Reset ComboBoxes
            cboReportType.SelectedIndex = 0
            cboCourse.SelectedIndex = 0
            cboSemester.SelectedIndex = 0
            cboSubject.SelectedIndex = 0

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
    ' HELPER METHODS
    ' ===============================
    Private Sub ResetSummaryLabels()
        lblTotalRecords.Text = ""
        lblGeneratedBy.Text = ""
        lblGeneratedDate.Text = ""
    End Sub

End Class