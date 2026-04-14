Imports MySql.Data.MySqlClient
Imports System.IO

Public Class FacultyReportsFRM
    Private connectionString As String = "Server=127.0.0.1;Port=3306;Database=school_db;Uid=root;Pwd=;SslMode=None;"

    ' ComboBox helper class for storing subject_id
    Private Class SubjectComboBoxItem
        Public Property Text As String
        Public Property SubjectId As Integer

        Public Sub New(text As String, subjectId As Integer)
            Me.Text = text
            Me.SubjectId = subjectId
        End Sub

        Public Overrides Function ToString() As String
            Return Text
        End Function
    End Class

    Public Sub New()
        InitializeComponent()
    End Sub

    ' ===============================
    ' FORM LOAD
    ' ===============================
    Private Sub FacultyReportsFRM_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' Populate cboSemester with blank first item
            cboSemester.Items.Clear()
            cboSemester.Items.Add("-- All --")
            cboSemester.Items.Add("1st Semester")
            cboSemester.Items.Add("2nd Semester")
            cboSemester.Items.Add("Summer")
            cboSemester.SelectedIndex = 0

            ' Populate cboSubjectCode from subjects table
            PopulateSubjectCodes()

            ' Auto-fill txtSchoolYear using current school year logic
            Dim currentYear As Integer = DateTime.Now.Year
            Dim currentMonth As Integer = DateTime.Now.Month
            If currentMonth >= 6 Then
                txtSchoolYear.Text = currentYear & "-" & (currentYear + 1)
            Else
                txtSchoolYear.Text = (currentYear - 1) & "-" & currentYear
            End If

            ' Make txtSubjectName read-only
            txtSubjectName.ReadOnly = True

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
    ' POPULATE SUBJECT CODES
    ' ===============================
    Private Sub PopulateSubjectCodes()
        Try
            cboSubjectCode.Items.Clear()
            cboSubjectCode.Items.Add("-- All Subjects --")

            Using connection As New MySqlConnection(connectionString)
                connection.Open()
                Dim query As String = "SELECT subject_id, subject_code FROM subjects WHERE status = 'Active' ORDER BY subject_code ASC"
                Using cmd As New MySqlCommand(query, connection)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            cboSubjectCode.Items.Add(New SubjectComboBoxItem(
                                reader("subject_code").ToString(),
                                Convert.ToInt32(reader("subject_id"))
                            ))
                        End While
                    End Using
                End Using
            End Using

            ' Set default selection
            cboSubjectCode.SelectedIndex = 0

        Catch ex As Exception
            MessageBox.Show($"Error loading subjects: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===============================
    ' SUBJECT CODE SELECTION CHANGE
    ' ===============================
    Private Sub cboSubjectCode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSubjectCode.SelectedIndexChanged
        Try
            If cboSubjectCode.SelectedIndex > 0 Then ' Not "-- All Subjects --"
                Dim selectedItem = TryCast(cboSubjectCode.SelectedItem, SubjectComboBoxItem)
                If selectedItem IsNot Nothing Then
                    Using connection As New MySqlConnection(connectionString)
                        connection.Open()
                        Dim query As String = "SELECT subject_name FROM subjects WHERE subject_code = @subjectCode"
                        Using cmd As New MySqlCommand(query, connection)
                            cmd.Parameters.AddWithValue("@subjectCode", selectedItem.Text)
                            Dim subjectName = cmd.ExecuteScalar()
                            If subjectName IsNot Nothing Then
                                txtSubjectName.Text = subjectName.ToString()
                            End If
                        End Using
                    End Using
                End If
            Else
                ' "-- All Subjects --" selected
                txtSubjectName.Clear()
            End If

        Catch ex As Exception
            MessageBox.Show($"Error loading subject name: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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

            ' Both report types use same filters - no need to disable any controls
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

            ' Get filter values
            Dim subjectCode As String = If(cboSubjectCode.SelectedItem?.ToString() = "-- All Subjects --", "", cboSubjectCode.SelectedItem?.ToString())
            Dim semester As String = If(cboSemester.SelectedItem?.ToString() = "-- All --", "", cboSemester.SelectedItem?.ToString())
            Dim schoolYear As String = txtSchoolYear.Text.Trim()

            ' Generate report based on type
            Dim reportType As String = cboReportType.SelectedItem.ToString()
            Dim dataTable As New DataTable()

            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                If reportType = "Class List per Subject" Then
                    Dim query As String = "SELECT " &
                                          "s.student_number AS 'Student No.', " &
                                          "CONCAT(s.first_name, ' ', s.last_name) AS 'Student Name', " &
                                          "c.course_code AS 'Course', " &
                                          "s.year_level AS 'Year Level', " &
                                          "sub.subject_code AS 'Subject Code', " &
                                          "sub.subject_name AS 'Subject Name', " &
                                          "CONCAT(sch.day, ' ', sch.time_start, '-', sch.time_end) AS 'Schedule', " &
                                          "sch.room AS 'Room', " &
                                          "sch.faculty_name AS 'Faculty', " &
                                          "e.semester AS 'Semester', " &
                                          "e.school_year AS 'School Year' " &
                                          "FROM enrollment_details ed " &
                                          "JOIN enrollments e ON e.enrollment_id = ed.enrollment_id " &
                                          "JOIN students s ON s.student_id = e.student_id " &
                                          "JOIN courses c ON c.course_id = s.course_id " &
                                          "JOIN subjects sub ON sub.subject_id = ed.subject_id " &
                                          "LEFT JOIN schedules sch ON sch.schedule_id = ed.schedule_id " &
                                          "WHERE (@subjectCode = '' OR sub.subject_code = @subjectCode) " &
                                          "AND (@semester = '' OR e.semester = @semester) " &
                                          "AND (@schoolYear = '' OR e.school_year = @schoolYear) " &
                                          "AND e.approval_status = 'Approved' " &
                                          "ORDER BY s.student_number ASC"

                    Using cmd As New MySqlCommand(query, connection)
                        cmd.Parameters.AddWithValue("@subjectCode", subjectCode)
                        cmd.Parameters.AddWithValue("@semester", semester)
                        cmd.Parameters.AddWithValue("@schoolYear", schoolYear)
                        Using adapter As New MySqlDataAdapter(cmd)
                            adapter.Fill(dataTable)
                        End Using
                    End Using

                ElseIf reportType = "Grade Submission Summary" Then
                    Dim query As String = "SELECT " &
                                          "s.student_number AS 'Student No.', " &
                                          "CONCAT(s.first_name, ' ', s.last_name) AS 'Student Name', " &
                                          "sub.subject_code AS 'Subject Code', " &
                                          "sub.subject_name AS 'Subject Name', " &
                                          "e.semester AS 'Semester', " &
                                          "e.school_year AS 'School Year', " &
                                          "CASE " &
                                          "WHEN g.grade_value IS NOT NULL THEN g.grade_value " &
                                          "ELSE 'NOT YET SUBMITTED' " &
                                          "END AS 'Grade', " &
                                          "CASE " &
                                          "WHEN g.grade_value IS NOT NULL THEN 'Submitted' " &
                                          "ELSE 'Pending' " &
                                          "END AS 'Status' " &
                                          "FROM enrollment_details ed " &
                                          "JOIN enrollments e ON e.enrollment_id = ed.enrollment_id " &
                                          "JOIN students s ON s.student_id = e.student_id " &
                                          "JOIN subjects sub ON sub.subject_id = ed.subject_id " &
                                          "LEFT JOIN grades g ON g.student_id = s.student_id " &
                                          "AND g.subject_id = sub.subject_id " &
                                          "AND g.school_year = e.school_year " &
                                          "AND g.semester = e.semester " &
                                          "WHERE (@subjectCode = '' OR sub.subject_code = @subjectCode) " &
                                          "AND (@semester = '' OR e.semester = @semester) " &
                                          "AND (@schoolYear = '' OR e.school_year = @schoolYear) " &
                                          "AND e.approval_status = 'Approved' " &
                                          "ORDER BY sub.subject_code ASC, s.student_number ASC"

                    Using cmd As New MySqlCommand(query, connection)
                        cmd.Parameters.AddWithValue("@subjectCode", subjectCode)
                        cmd.Parameters.AddWithValue("@semester", semester)
                        cmd.Parameters.AddWithValue("@schoolYear", schoolYear)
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
            lblTotalStudents.Text = "Total Students: " & dgvReports.Rows.Count
            lblGeneratedBy.Text = "Generated By: " & UserSession.LoggedInFullName
            lblGeneratedDate.Text = "Generated: " & DateTime.Now.ToString("MMMM dd, yyyy hh:mm tt")

            ' Calculate grade submission status for Grade Submission Summary only
            If reportType = "Grade Submission Summary" AndAlso dgvReports.Columns.Contains("Status") Then
                Dim submitted As Integer = 0
                Dim pending As Integer = 0
                For Each row As DataGridViewRow In dgvReports.Rows
                    If row.Cells("Status").Value IsNot Nothing Then
                        If row.Cells("Status").Value.ToString() = "Submitted" Then
                            submitted += 1
                        Else
                            pending += 1
                        End If
                    End If
                Next
                lblSubmittedGrades.Text = "Submitted: " & submitted
                lblPendingGrades.Text = "Pending: " & pending
            ElseIf reportType = "Class List per Subject" Then
                lblSubmittedGrades.Text = ""
                lblPendingGrades.Text = ""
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

            ' Reset cboSubjectCode to first item
            cboSubjectCode.SelectedIndex = 0

            ' Clear txtSubjectName
            txtSubjectName.Clear()

            ' Reset cboSemester to first item
            cboSemester.SelectedIndex = 0

            ' Clear txtSchoolYear then re-run school year auto-fill logic
            Dim currentYear As Integer = DateTime.Now.Year
            Dim currentMonth As Integer = DateTime.Now.Month
            If currentMonth >= 6 Then
                txtSchoolYear.Text = currentYear & "-" & (currentYear + 1)
            Else
                txtSchoolYear.Text = (currentYear - 1) & "-" & currentYear
            End If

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
        lblTotalStudents.Text = ""
        lblSubmittedGrades.Text = ""
        lblPendingGrades.Text = ""
        lblGeneratedBy.Text = ""
        lblGeneratedDate.Text = ""
    End Sub

End Class
