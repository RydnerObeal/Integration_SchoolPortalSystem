Imports MySql.Data.MySqlClient
Imports System.Text
Imports System.IO
Imports System.Linq

Public Class GradesAnnouncementsFRM
    Private connectionString As String = "Server=127.0.0.1;Port=3306;Database=school_db;Uid=root;Pwd=;SslMode=None;"
    Private currentStudentID As Integer = 0
    Private currentSubjectID As Integer = 0

    Private Sub GradesAnnouncementsFRM_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Initialize form controls
        InitializeControls()

        ' Wire Reports button
        AddHandler btnReports.Click, AddressOf BtnReports_Click

        ' Load announcements
        LoadAnnouncements()
    End Sub

    Private Sub BtnReports_Click(sender As Object, e As EventArgs)
        Try
            Dim existing = Application.OpenForms.OfType(Of FacultyReportsFRM)().FirstOrDefault()
            If existing IsNot Nothing Then
                existing.BringToFront()
                Return
            End If

            Dim frm As New FacultyReportsFRM()
            frm.ShowDialog()
        Catch ex As Exception
            MessageBox.Show($"Unable to open Faculty Reports: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub InitializeControls()
        ' Populate semester dropdown
        cmbSemester.Items.Clear()
        cmbSemester.Items.Add("1st Semester")
        cmbSemester.Items.Add("2nd Semester")
        cmbSemester.Items.Add("Summer")
        cmbSemester.SelectedIndex = 0

        ' Populate school year dropdown
        cmbSchoolYear.Items.Clear()
        cmbSchoolYear.Items.Add("2024-2025")
        cmbSchoolYear.Items.Add("2025-2026")
        cmbSchoolYear.Items.Add("2026-2027")
        cmbSchoolYear.SelectedIndex = 1

        ' Populate grade dropdown
        cmbGrade.Items.Clear()
        cmbGrade.Items.Add("1.00")
        cmbGrade.Items.Add("1.25")
        cmbGrade.Items.Add("1.50")
        cmbGrade.Items.Add("1.75")
        cmbGrade.Items.Add("2.00")
        cmbGrade.Items.Add("2.25")
        cmbGrade.Items.Add("2.50")
        cmbGrade.Items.Add("2.75")
        cmbGrade.Items.Add("3.00")
        cmbGrade.Items.Add("5.00")
        cmbGrade.Items.Add("INC")
        cmbGrade.Items.Add("DROP")

        ' Set DateTimePicker to today
        DateTimePicker1.Value = DateTime.Now

        ' Set read-only properties
        txtStudentName.ReadOnly = True
        txtSubjectName.ReadOnly = True

        ' Configure DataGridViews
        ConfigureDataGridViews()
    End Sub

    Private Sub ConfigureDataGridViews()
        ' Configure dgvAvailableSubjects
        dgvAvailableSubjects.ReadOnly = True
        dgvAvailableSubjects.AllowUserToAddRows = False
        dgvAvailableSubjects.AllowUserToDeleteRows = False
        dgvAvailableSubjects.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvAvailableSubjects.MultiSelect = False

        ' Configure dgvAnnounce (for announcements)
        dgvAnnounce.ReadOnly = True
        dgvAnnounce.AllowUserToAddRows = False
        dgvAnnounce.AllowUserToDeleteRows = False
        dgvAnnounce.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvAnnounce.MultiSelect = False
    End Sub

    Private Sub btnSearchStudent_Click(sender As Object, e As EventArgs) Handles btnSearchStudent.Click
        If String.IsNullOrWhiteSpace(txtStudentID.Text) Then
            MessageBox.Show("Please enter a student ID", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtStudentID.Focus()
            Return
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                ' Search for student
                Dim studentQuery As String = "SELECT student_id, first_name, last_name FROM students WHERE student_id = @student_id"
                Using studentCommand As New MySqlCommand(studentQuery, connection)
                    studentCommand.Parameters.AddWithValue("@student_id", Convert.ToInt32(txtStudentID.Text.Trim()))

                    Using reader As MySqlDataReader = studentCommand.ExecuteReader()
                        If reader.Read() Then
                            currentStudentID = Convert.ToInt32(reader("student_id"))
                            txtStudentName.Text = $"{reader("first_name")} {reader("last_name")}"

                            reader.Close()

                            ' Load student's enrolled subjects
                            LoadStudentSubjects()

                            ' Load student's grades
                            LoadStudentGrades()
                        Else
                            MessageBox.Show("Student not found", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            ClearGradeFields()
                        End If
                    End Using
                End Using
            End Using

        Catch ex As MySqlException
            MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadStudentSubjects()
        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim query As String = "SELECT DISTINCT s.subject_id, s.subject_code, s.subject_name " &
                                     "FROM subjects s " &
                                     "INNER JOIN enrollment_details ed ON s.subject_id = ed.subject_id " &
                                     "INNER JOIN enrollments e ON ed.enrollment_id = e.enrollment_id " &
                                     "WHERE e.student_id = @student_id AND e.semester = @semester AND e.school_year = @school_year"

                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@student_id", currentStudentID)
                    command.Parameters.AddWithValue("@semester", cmbSemester.SelectedItem.ToString())
                    command.Parameters.AddWithValue("@school_year", cmbSchoolYear.SelectedItem.ToString())

                    Using reader As MySqlDataReader = command.ExecuteReader()
                        cmbSubjectCode.Items.Clear()
                        While reader.Read()
                            cmbSubjectCode.Items.Add(reader("subject_code").ToString())
                        End While
                    End Using
                End Using
            End Using

        Catch ex As MySqlException
            MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadStudentGrades()
        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim query As String = "SELECT * FROM vw_student_grades WHERE student_id = @student_id"
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@student_id", currentStudentID)

                    Using adapter As New MySqlDataAdapter(command)
                        Dim dataTable As New DataTable()
                        adapter.Fill(dataTable)
                        dgvAvailableSubjects.DataSource = dataTable
                    End Using
                End Using
            End Using

        Catch ex As MySqlException
            MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cmbSubjectCode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbSubjectCode.SelectedIndexChanged
        If cmbSubjectCode.SelectedIndex <> -1 AndAlso Not String.IsNullOrWhiteSpace(cmbSubjectCode.SelectedItem.ToString()) Then
            Try
                Using connection As New MySqlConnection(connectionString)
                    connection.Open()

                    Dim query As String = "SELECT subject_id, subject_name FROM subjects WHERE subject_code = @subject_code"
                    Using command As New MySqlCommand(query, connection)
                        command.Parameters.AddWithValue("@subject_code", cmbSubjectCode.SelectedItem.ToString())

                        Using reader As MySqlDataReader = command.ExecuteReader()
                            If reader.Read() Then
                                currentSubjectID = Convert.ToInt32(reader("subject_id"))
                                txtSubjectName.Text = reader("subject_name").ToString()
                            End If
                        End Using
                    End Using
                End Using

            Catch ex As MySqlException
                MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Catch ex As Exception
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnSaveGrade_Click(sender As Object, e As EventArgs) Handles btnSaveGrade.Click
        If Not ValidateGradeFields() Then Return

        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                ' Check if grade already exists
                Dim checkQuery As String = "SELECT COUNT(*) FROM grades WHERE student_id = @student_id AND subject_id = @subject_id AND school_year = @school_year AND semester = @semester"
                Using checkCommand As New MySqlCommand(checkQuery, connection)
                    checkCommand.Parameters.AddWithValue("@student_id", currentStudentID)
                    checkCommand.Parameters.AddWithValue("@subject_id", currentSubjectID)
                    checkCommand.Parameters.AddWithValue("@school_year", cmbSchoolYear.SelectedItem.ToString())
                    checkCommand.Parameters.AddWithValue("@semester", cmbSemester.SelectedItem.ToString())

                    Dim count As Integer = Convert.ToInt32(checkCommand.ExecuteScalar())
                    If count > 0 Then
                        MessageBox.Show("Grade already exists. Use Update instead.", "Duplicate Record", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End Using

                ' Insert new grade
                Dim insertQuery As String = "INSERT INTO grades (student_id, subject_id, school_year, semester, grade_value) VALUES (@student_id, @subject_id, @school_year, @semester, @grade_value)"
                Using insertCommand As New MySqlCommand(insertQuery, connection)
                    insertCommand.Parameters.AddWithValue("@student_id", currentStudentID)
                    insertCommand.Parameters.AddWithValue("@subject_id", currentSubjectID)
                    insertCommand.Parameters.AddWithValue("@school_year", cmbSchoolYear.SelectedItem.ToString())
                    insertCommand.Parameters.AddWithValue("@semester", cmbSemester.SelectedItem.ToString())
                    insertCommand.Parameters.AddWithValue("@grade_value", cmbGrade.SelectedItem.ToString())

                    insertCommand.ExecuteNonQuery()
                End Using

                MessageBox.Show("Grade saved successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadStudentGrades()
                ClearGradeFields()

            End Using

        Catch ex As MySqlException
            MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnUpdateGrade_Click(sender As Object, e As EventArgs) Handles btnUpdateGrade.Click
        If Not ValidateGradeFields() Then Return

        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim updateQuery As String = "UPDATE grades SET grade_value = @grade_value WHERE student_id = @student_id AND subject_id = @subject_id AND school_year = @school_year AND semester = @semester"
                Using command As New MySqlCommand(updateQuery, connection)
                    command.Parameters.AddWithValue("@grade_value", cmbGrade.SelectedItem.ToString())
                    command.Parameters.AddWithValue("@student_id", currentStudentID)
                    command.Parameters.AddWithValue("@subject_id", currentSubjectID)
                    command.Parameters.AddWithValue("@school_year", cmbSchoolYear.SelectedItem.ToString())
                    command.Parameters.AddWithValue("@semester", cmbSemester.SelectedItem.ToString())

                    Dim rowsAffected As Integer = command.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        MessageBox.Show("Grade updated successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        LoadStudentGrades()
                        ClearGradeFields()
                    Else
                        MessageBox.Show("No grade record found to update", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End Using
            End Using

        Catch ex As MySqlException
            MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearGradeFields()
    End Sub

    Private Sub ClearGradeFields()
        txtStudentID.Clear()
        txtStudentName.Clear()
        txtSubjectName.Clear()
        cmbSubjectCode.Items.Clear()
        cmbSubjectCode.SelectedIndex = -1
        cmbGrade.SelectedIndex = -1
        currentStudentID = 0
        currentSubjectID = 0

        If dgvAvailableSubjects.DataSource IsNot Nothing Then
            dgvAvailableSubjects.DataSource = Nothing
        End If
    End Sub

    Private Function ValidateGradeFields() As Boolean
        If currentStudentID = 0 Then
            MessageBox.Show("Please search for a student first", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtStudentID.Focus()
            Return False
        End If

        If cmbSubjectCode.SelectedIndex = -1 Then
            MessageBox.Show("Please select a subject", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbSubjectCode.Focus()
            Return False
        End If

        If cmbGrade.SelectedIndex = -1 Then
            MessageBox.Show("Please select a grade", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbGrade.Focus()
            Return False
        End If

        Return True
    End Function

    ' ANNOUNCEMENTS SECTION

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If String.IsNullOrWhiteSpace(txtAnnouncementTitle.Text) Then
            MessageBox.Show("Please enter announcement title", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtAnnouncementTitle.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(rtbAnnouncementMessage.Text) Then
            MessageBox.Show("Please enter announcement message", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            rtbAnnouncementMessage.Focus()
            Return
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim query As String = "INSERT INTO announcements (title, message, date_posted, posted_by) VALUES (@title, @message, @date_posted, @posted_by)"
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@title", txtAnnouncementTitle.Text.Trim())
                    command.Parameters.AddWithValue("@message", rtbAnnouncementMessage.Text.Trim())
                    command.Parameters.AddWithValue("@date_posted", DateTimePicker1.Value)
                    command.Parameters.AddWithValue("@posted_by", UserSession.LoggedInFullName)

                    command.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Announcement posted successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearAnnouncementFields()
            LoadAnnouncements()

        Catch ex As MySqlException
            MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnClearAnnounce_Click(sender As Object, e As EventArgs) Handles btnClearAnnounce.Click
        ClearAnnouncementFields()
    End Sub

    Private Sub ClearAnnouncementFields()
        txtAnnouncementTitle.Clear()
        rtbAnnouncementMessage.Clear()
        DateTimePicker1.Value = DateTime.Now
    End Sub

    Private Sub LoadAnnouncements()
        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim query As String = "SELECT title, message, date_posted FROM announcements ORDER BY date_posted DESC"
                Using command As New MySqlCommand(query, connection)
                    Using adapter As New MySqlDataAdapter(command)
                        Dim dataTable As New DataTable()
                        adapter.Fill(dataTable)

                        ' Map columns to DataGridView
                        dgvAnnounce.DataSource = dataTable
                        dgvAnnounce.Columns("title").HeaderText = "Title"
                        dgvAnnounce.Columns("message").HeaderText = "Message"
                        dgvAnnounce.Columns("date_posted").HeaderText = "Date Posted"
                    End Using
                End Using
            End Using

        Catch ex As MySqlException
            MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub GradesAnnouncemementsFRMform_(sender As Object, e As EventArgs)

    End Sub

    Private Sub GradesAnnouncemementsFRMform_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnSchedRemove_Click(sender As Object, e As EventArgs) Handles btnUpdateGrade.Click

    End Sub

    Private Sub cmbSemester_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbSemester.SelectedIndexChanged

    End Sub
End Class