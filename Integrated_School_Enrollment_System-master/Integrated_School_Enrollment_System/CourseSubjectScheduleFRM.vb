Imports MySql.Data.MySqlClient
Imports System.Data

Public Class CourseSubjectScheduleFRM
    Private connectionString As String = "Server=127.0.0.1;Port=3306;Database=school_db;Uid=root;Pwd=;SslMode=None;"
    Private selectedSubjectID As Integer = 0
    Private selectedCourseID As Integer = 0
    Private selectedScheduleID As Integer = 0

    ' DataGridView controls - removed as user already has needed UI elements

    Private Sub CourseSubjectScheduleFRM_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitializeControls()
        LoadSubjects()
        LoadCourses()
        LoadSchedules()

        ' Populate combo boxes for selection
        LoadSubjectComboBox()
        LoadCourseComboBox()
    End Sub

    Private Sub InitializeControls()
        ' SECTION 1 - Subject Management
        ' Populate course status dropdown (shared control in designer; ensure items exist once)
        cmbStatus.Items.Clear()
        cmbStatus.Items.Add("Active")
        cmbStatus.Items.Add("Inactive")

        ' SECTION 3 - Schedule Management
        ' Populate day dropdown
        cmbDay.Items.Clear()
        cmbDay.Items.Add("Monday")
        cmbDay.Items.Add("Tuesday")
        cmbDay.Items.Add("Wednesday")
        cmbDay.Items.Add("Thursday")
        cmbDay.Items.Add("Friday")
        cmbDay.Items.Add("Saturday")

        ' Populate semester dropdown
        cmbSemester.Items.Clear()
        cmbSemester.Items.Add("1st Semester")
        cmbSemester.Items.Add("2nd Semester")
        cmbSemester.Items.Add("Summer")

        ' Populate schedule status dropdown
        cmbSchedStatus.Items.Clear()
        cmbSchedStatus.Items.Add("Active")
        cmbSchedStatus.Items.Add("Inactive")

        ' Set DateTimePicker format to time only
        dtpStart.Format = DateTimePickerFormat.Custom
        dtpStart.CustomFormat = "hh:mm tt"
        dtpEnd.Format = DateTimePickerFormat.Custom
        dtpEnd.CustomFormat = "hh:mm tt"

        ' Set default values
        dtpStart.Value = DateTime.Today.AddHours(8) ' 8:00 AM
        dtpEnd.Value = DateTime.Today.AddHours(9) ' 9:00 AM
    End Sub

    ' DataGridView creation removed - user already has needed UI elements

    ' SECTION 1 - SUBJECT MANAGEMENT

    Private Sub LoadSubjects()
        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim query As String = "SELECT sub.subject_code, sub.subject_name, sub.units, c.course_code, " &
                                    "sub.semester, sub.year_level, sub.section, sub.status, sub.subject_id " &
                                    "FROM subjects sub " &
                                    "LEFT JOIN courses c ON c.course_id = sub.course_id " &
                                    "ORDER BY sub.subject_code ASC"

                Using command As New MySqlCommand(query, connection)
                    Using adapter As New MySqlDataAdapter(command)
                        Dim dataTable As New DataTable()
                        adapter.Fill(dataTable)
                        ' DataGridView removed - data loaded but not displayed in grid
                    End Using
                End Using
            End Using

        Catch ex As MySqlException
            MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        ClearSubjectFields()
    End Sub

    Private Sub ClearSubjectFields()
        txtSubject.Clear()
        txtSubjectName.Clear()
        txtUnits.Clear()
        txtCourse.Clear()
        txtSemester.Clear()
        txtYearLevel.Clear()
        txtSection.Clear()
        selectedSubjectID = 0
        txtSubject.Focus()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If Not ValidateSubjectFields() Then Return

        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                ' Check if subject code already exists
                Dim checkQuery As String = "SELECT COUNT(*) FROM subjects WHERE subject_code = @subject_code"
                Using checkCommand As New MySqlCommand(checkQuery, connection)
                    checkCommand.Parameters.AddWithValue("@subject_code", txtSubject.Text.Trim())

                    Dim count As Integer = Convert.ToInt32(checkCommand.ExecuteScalar())
                    If count > 0 Then
                        MessageBox.Show("Subject code already exists", "Duplicate Code", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End Using

                ' Get course_id
                Dim courseID As Integer = GetCourseID(txtCourse.Text.Trim())
                If courseID = 0 Then
                    MessageBox.Show("Course code not found. Please check Course Information.", "Invalid Course", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                ' Insert subject
                Dim insertQuery As String = "INSERT INTO subjects (subject_code, subject_name, units, course_id, semester, year_level, section, status) " &
                                           "VALUES (@subject_code, @subject_name, @units, @course_id, @semester, @year_level, @section, @status)"

                Using insertCommand As New MySqlCommand(insertQuery, connection)
                    insertCommand.Parameters.AddWithValue("@subject_code", txtSubject.Text.Trim())
                    insertCommand.Parameters.AddWithValue("@subject_name", txtSubjectName.Text.Trim())
                    insertCommand.Parameters.AddWithValue("@units", Convert.ToInt32(txtUnits.Text))
                    insertCommand.Parameters.AddWithValue("@course_id", courseID)
                    insertCommand.Parameters.AddWithValue("@semester", txtSemester.Text.Trim())
                    insertCommand.Parameters.AddWithValue("@year_level", txtYearLevel.Text.Trim())
                    insertCommand.Parameters.AddWithValue("@section", txtSection.Text.Trim())
                    insertCommand.Parameters.AddWithValue("@status", "Active") ' Default to Active

                    insertCommand.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Subject saved successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadSubjects()
            LoadSubjectComboBox()
            ClearSubjectFields()

        Catch ex As MySqlException
            MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If selectedSubjectID = 0 Then
            MessageBox.Show("Please select a subject to update", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not ValidateSubjectFields() Then Return

        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                ' Get course_id
                Dim courseID As Integer = GetCourseID(txtCourse.Text.Trim())
                If courseID = 0 Then
                    MessageBox.Show("Course code not found. Please check Course Information.", "Invalid Course", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                ' Update subject
                Dim updateQuery As String = "UPDATE subjects SET subject_code = @subject_code, subject_name = @subject_name, " &
                                           "units = @units, course_id = @course_id, semester = @semester, year_level = @year_level, " &
                                           "section = @section WHERE subject_id = @subject_id"

                Using updateCommand As New MySqlCommand(updateQuery, connection)
                    updateCommand.Parameters.AddWithValue("@subject_code", txtSubject.Text.Trim())
                    updateCommand.Parameters.AddWithValue("@subject_name", txtSubjectName.Text.Trim())
                    updateCommand.Parameters.AddWithValue("@units", Convert.ToInt32(txtUnits.Text))
                    updateCommand.Parameters.AddWithValue("@course_id", courseID)
                    updateCommand.Parameters.AddWithValue("@semester", txtSemester.Text.Trim())
                    updateCommand.Parameters.AddWithValue("@year_level", txtYearLevel.Text.Trim())
                    updateCommand.Parameters.AddWithValue("@section", txtSection.Text.Trim())
                    updateCommand.Parameters.AddWithValue("@subject_id", selectedSubjectID)

                    updateCommand.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Subject updated successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadSubjects()
            LoadSubjectComboBox()

        Catch ex As MySqlException
            MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If selectedSubjectID = 0 Then
            MessageBox.Show("Please select a subject to delete", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim result As DialogResult = MessageBox.Show("Are you sure you want to delete this subject? All related schedules and enrollment details will also be deleted.",
                                                   "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If result = DialogResult.Yes Then
            Try
                Using connection As New MySqlConnection(connectionString)
                    connection.Open()

                    Dim deleteQuery As String = "DELETE FROM subjects WHERE subject_id = @subject_id"
                    Using deleteCommand As New MySqlCommand(deleteQuery, connection)
                        deleteCommand.Parameters.AddWithValue("@subject_id", selectedSubjectID)
                        deleteCommand.ExecuteNonQuery()
                    End Using
                End Using

                MessageBox.Show("Subject deleted successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadSubjects()
                LoadSubjectComboBox()
                ClearSubjectFields()

            Catch ex As MySqlException
                MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Catch ex As Exception
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Function ValidateSubjectFields() As Boolean
        If String.IsNullOrWhiteSpace(txtSubject.Text) Then
            MessageBox.Show("Please enter subject code", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtSubject.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtSubjectName.Text) Then
            MessageBox.Show("Please enter subject name", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtSubjectName.Focus()
            Return False
        End If

        Dim unitsInt As Integer = 0
        If String.IsNullOrWhiteSpace(txtUnits.Text) OrElse Not Integer.TryParse(txtUnits.Text, unitsInt) Then
            MessageBox.Show("Please enter valid units", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtUnits.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtCourse.Text) Then
            MessageBox.Show("Please enter course code", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCourse.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtSemester.Text) Then
            MessageBox.Show("Please enter semester", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtSemester.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtYearLevel.Text) Then
            MessageBox.Show("Please enter year level", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtYearLevel.Focus()
            Return False
        End If

        Return True
    End Function

    ' SECTION 2 - COURSE INFORMATION

    Private Sub LoadCourses()
        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim query As String = "SELECT course_code, course_name, department, status, course_id FROM courses ORDER BY course_code ASC"
                Using command As New MySqlCommand(query, connection)
                    Using adapter As New MySqlDataAdapter(command)
                        Dim dataTable As New DataTable()
                        adapter.Fill(dataTable)
                        ' DataGridView removed - data loaded but not displayed in grid
                    End Using
                End Using
            End Using

        Catch ex As MySqlException
            MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCourseSave_Click(sender As Object, e As EventArgs) Handles btnCourseSave.Click
        If Not ValidateCourseFields() Then Return

        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                ' Check if course code already exists
                Dim checkQuery As String = "SELECT COUNT(*) FROM courses WHERE course_code = @course_code"
                Using checkCommand As New MySqlCommand(checkQuery, connection)
                    checkCommand.Parameters.AddWithValue("@course_code", txtCourseCode.Text.Trim())

                    Dim count As Integer = Convert.ToInt32(checkCommand.ExecuteScalar())
                    If count > 0 Then
                        MessageBox.Show("Course code already exists", "Duplicate Code", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End Using

                ' Insert course
                Dim insertQuery As String = "INSERT INTO courses (course_code, course_name, department, status) " &
                                           "VALUES (@course_code, @course_name, @department, @status)"

                Using insertCommand As New MySqlCommand(insertQuery, connection)
                    insertCommand.Parameters.AddWithValue("@course_code", txtCourseCode.Text.Trim())
                    insertCommand.Parameters.AddWithValue("@course_name", txtCourseName.Text.Trim())
                    insertCommand.Parameters.AddWithValue("@department", txtDepartment.Text.Trim())
                    insertCommand.Parameters.AddWithValue("@status", cmbStatus.SelectedItem.ToString())

                    insertCommand.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Course saved successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadCourses()
            LoadCourseComboBox()
            ClearCourseFields()

        Catch ex As MySqlException
            MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCourseUpdate_Click(sender As Object, e As EventArgs) Handles btnCourseUpdate.Click
        If selectedCourseID = 0 Then
            MessageBox.Show("Please select a course to update", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not ValidateCourseFields() Then Return

        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                ' Update course
                Dim updateQuery As String = "UPDATE courses SET course_code = @course_code, course_name = @course_name, " &
                                           "department = @department, status = @status WHERE course_id = @course_id"

                Using updateCommand As New MySqlCommand(updateQuery, connection)
                    updateCommand.Parameters.AddWithValue("@course_code", txtCourseCode.Text.Trim())
                    updateCommand.Parameters.AddWithValue("@course_name", txtCourseName.Text.Trim())
                    updateCommand.Parameters.AddWithValue("@department", txtDepartment.Text.Trim())
                    updateCommand.Parameters.AddWithValue("@status", cmbStatus.SelectedItem.ToString())
                    updateCommand.Parameters.AddWithValue("@course_id", selectedCourseID)

                    updateCommand.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Course updated successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadCourses()
            LoadCourseComboBox()

        Catch ex As MySqlException
            MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCourseDelete_Click(sender As Object, e As EventArgs) Handles btnCourseDelete.Click
        If selectedCourseID = 0 Then
            MessageBox.Show("Please select a course to delete", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim result As DialogResult = MessageBox.Show("Are you sure you want to delete this course? All related subjects and schedules will also be affected.",
                                                   "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If result = DialogResult.Yes Then
            Try
                Using connection As New MySqlConnection(connectionString)
                    connection.Open()

                    Dim deleteQuery As String = "DELETE FROM courses WHERE course_id = @course_id"
                    Using deleteCommand As New MySqlCommand(deleteQuery, connection)
                        deleteCommand.Parameters.AddWithValue("@course_id", selectedCourseID)
                        deleteCommand.ExecuteNonQuery()
                    End Using
                End Using

                MessageBox.Show("Course deleted successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadCourses()
                LoadCourseComboBox()
                ClearCourseFields()

            Catch ex As MySqlException
                MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Catch ex As Exception
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Function ValidateCourseFields() As Boolean
        If String.IsNullOrWhiteSpace(txtCourseCode.Text) Then
            MessageBox.Show("Please enter course code", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCourseCode.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtCourseName.Text) Then
            MessageBox.Show("Please enter course name", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCourseName.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtDepartment.Text) Then
            MessageBox.Show("Please enter department", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtDepartment.Focus()
            Return False
        End If

        If cmbStatus.SelectedIndex = -1 Then
            MessageBox.Show("Please select status", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbStatus.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub ClearCourseFields()
        txtCourseCode.Clear()
        txtCourseName.Clear()
        txtDepartment.Clear()
        cmbStatus.SelectedIndex = -1
        selectedCourseID = 0
    End Sub

    ' SECTION 3 - SCHEDULE MANAGEMENT

    Private Sub LoadSchedules()
        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim query As String = "SELECT sch.schedule_id, sub.subject_code, c.course_code, sch.section, sch.day, " &
                                    "sch.time_start, sch.time_end, sch.room, sch.faculty_name, sch.school_year, " &
                                    "sch.semester, sch.sched_status " &
                                    "FROM schedules sch " &
                                    "JOIN subjects sub ON sub.subject_id = sch.subject_id " &
                                    "JOIN courses c ON c.course_id = sch.course_id " &
                                    "ORDER BY sch.school_year DESC, sch.semester ASC"

                Using command As New MySqlCommand(query, connection)
                    Using adapter As New MySqlDataAdapter(command)
                        Dim dataTable As New DataTable()
                        adapter.Fill(dataTable)
                        ' DataGridView removed - data loaded but not displayed in grid
                    End Using
                End Using
            End Using

        Catch ex As MySqlException
            MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadSubjectComboBox()
        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim query As String = "SELECT subject_id, subject_code FROM subjects ORDER BY subject_code ASC"
                Using command As New MySqlCommand(query, connection)
                    Using reader As MySqlDataReader = command.ExecuteReader()
                        cmbSubject.Items.Clear()
                        While reader.Read()
                            cmbSubject.Items.Add(New ScheduleSubjectItem(reader("subject_code").ToString(), Convert.ToInt32(reader("subject_id"))))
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

    Private Sub LoadCourseComboBox()
        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim query As String = "SELECT course_id, course_code FROM courses ORDER BY course_code ASC"
                Using command As New MySqlCommand(query, connection)
                    Using reader As MySqlDataReader = command.ExecuteReader()
                        cmbCourse.Items.Clear()
                        While reader.Read()
                            cmbCourse.Items.Add(New ScheduleCourseItem(reader("course_code").ToString(), Convert.ToInt32(reader("course_id"))))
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

    Private Sub btnAssign_Click(sender As Object, e As EventArgs) Handles btnAssign.Click
        If Not ValidateScheduleFields() Then Return

        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                ' Check for schedule conflict
                Dim conflictQuery As String = "SELECT COUNT(*) FROM schedules WHERE subject_id = @subject_id AND day = @day " &
                                           "AND time_start = @time_start AND school_year = @school_year AND semester = @semester"

                Using conflictCommand As New MySqlCommand(conflictQuery, connection)
                    Dim selectedSubject As ScheduleSubjectItem = TryCast(cmbSubject.SelectedItem, ScheduleSubjectItem)
                    conflictCommand.Parameters.AddWithValue("@subject_id", selectedSubject.SubjectId)
                    conflictCommand.Parameters.AddWithValue("@day", cmbDay.SelectedItem.ToString())
                    conflictCommand.Parameters.AddWithValue("@time_start", dtpStart.Value.TimeOfDay)
                    conflictCommand.Parameters.AddWithValue("@school_year", txtSchoolYear.Text.Trim())
                    conflictCommand.Parameters.AddWithValue("@semester", cmbSemester.SelectedItem.ToString())

                    Dim count As Integer = Convert.ToInt32(conflictCommand.ExecuteScalar())
                    If count > 0 Then
                        MessageBox.Show("A schedule conflict exists for this subject on the same day and time", "Schedule Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End Using

                ' Insert schedule
                Dim insertQuery As String = "INSERT INTO schedules (subject_id, course_id, section, day, time_start, time_end, " &
                                           "room, faculty_name, school_year, semester, sched_status) " &
                                           "VALUES (@subject_id, @course_id, @section, @day, @time_start, @time_end, " &
                                           "@room, @faculty_name, @school_year, @semester, @sched_status)"

                Using insertCommand As New MySqlCommand(insertQuery, connection)
                    Dim selectedSubject As ScheduleSubjectItem = TryCast(cmbSubject.SelectedItem, ScheduleSubjectItem)
                    Dim selectedCourse As ScheduleCourseItem = TryCast(cmbCourse.SelectedItem, ScheduleCourseItem)

                    insertCommand.Parameters.AddWithValue("@subject_id", selectedSubject.SubjectId)
                    insertCommand.Parameters.AddWithValue("@course_id", selectedCourse.CourseId)
                    insertCommand.Parameters.AddWithValue("@section", txtSchedSection.Text.Trim())
                    insertCommand.Parameters.AddWithValue("@day", cmbDay.SelectedItem.ToString())
                    insertCommand.Parameters.AddWithValue("@time_start", dtpStart.Value.TimeOfDay)
                    insertCommand.Parameters.AddWithValue("@time_end", dtpEnd.Value.TimeOfDay)
                    insertCommand.Parameters.AddWithValue("@room", txtRoom.Text.Trim())
                    insertCommand.Parameters.AddWithValue("@faculty_name", txtFaculty.Text.Trim())
                    insertCommand.Parameters.AddWithValue("@school_year", txtSchoolYear.Text.Trim())
                    insertCommand.Parameters.AddWithValue("@semester", cmbSemester.SelectedItem.ToString())
                    insertCommand.Parameters.AddWithValue("@sched_status", cmbSchedStatus.SelectedItem.ToString())

                    insertCommand.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Schedule assigned successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadSchedules()
            btnSchedClear.PerformClick()

        Catch ex As MySqlException
            MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSchedUpdate_Click(sender As Object, e As EventArgs) Handles btnSchedUpdate.Click
        If selectedScheduleID = 0 Then
            MessageBox.Show("Please select a schedule to update", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not ValidateScheduleFields() Then Return

        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                ' Update schedule
                Dim updateQuery As String = "UPDATE schedules SET subject_id = @subject_id, course_id = @course_id, section = @section, " &
                                           "day = @day, time_start = @time_start, time_end = @time_end, room = @room, " &
                                           "faculty_name = @faculty_name, school_year = @school_year, semester = @semester, " &
                                           "sched_status = @sched_status WHERE schedule_id = @schedule_id"

                Using updateCommand As New MySqlCommand(updateQuery, connection)
                    Dim selectedSubject As ScheduleSubjectItem = TryCast(cmbSubject.SelectedItem, ScheduleSubjectItem)
                    Dim selectedCourse As ScheduleCourseItem = TryCast(cmbCourse.SelectedItem, ScheduleCourseItem)

                    updateCommand.Parameters.AddWithValue("@subject_id", selectedSubject.SubjectId)
                    updateCommand.Parameters.AddWithValue("@course_id", selectedCourse.CourseId)
                    updateCommand.Parameters.AddWithValue("@section", txtSchedSection.Text.Trim())
                    updateCommand.Parameters.AddWithValue("@day", cmbDay.SelectedItem.ToString())
                    updateCommand.Parameters.AddWithValue("@time_start", dtpStart.Value.TimeOfDay)
                    updateCommand.Parameters.AddWithValue("@time_end", dtpEnd.Value.TimeOfDay)
                    updateCommand.Parameters.AddWithValue("@room", txtRoom.Text.Trim())
                    updateCommand.Parameters.AddWithValue("@faculty_name", txtFaculty.Text.Trim())
                    updateCommand.Parameters.AddWithValue("@school_year", txtSchoolYear.Text.Trim())
                    updateCommand.Parameters.AddWithValue("@semester", cmbSemester.SelectedItem.ToString())
                    updateCommand.Parameters.AddWithValue("@sched_status", cmbSchedStatus.SelectedItem.ToString())
                    updateCommand.Parameters.AddWithValue("@schedule_id", selectedScheduleID)

                    updateCommand.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Schedule updated successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadSchedules()

        Catch ex As MySqlException
            MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSchedRemove_Click(sender As Object, e As EventArgs) Handles btnSchedRemove.Click
        If selectedScheduleID = 0 Then
            MessageBox.Show("Please select a schedule to remove", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim result As DialogResult = MessageBox.Show("Are you sure you want to remove this schedule?",
                                                   "Confirm Remove", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If result = DialogResult.Yes Then
            Try
                Using connection As New MySqlConnection(connectionString)
                    connection.Open()

                    Dim deleteQuery As String = "DELETE FROM schedules WHERE schedule_id = @schedule_id"
                    Using deleteCommand As New MySqlCommand(deleteQuery, connection)
                        deleteCommand.Parameters.AddWithValue("@schedule_id", selectedScheduleID)
                        deleteCommand.ExecuteNonQuery()
                    End Using
                End Using

                MessageBox.Show("Schedule removed successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadSchedules()
                btnSchedClear.PerformClick()

            Catch ex As MySqlException
                MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Catch ex As Exception
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnSchedClear_Click(sender As Object, e As EventArgs) Handles btnSchedClear.Click
        cmbSubject.SelectedIndex = -1
        cmbCourse.SelectedIndex = -1
        cmbDay.SelectedIndex = -1
        cmbSemester.SelectedIndex = -1
        cmbSchedStatus.SelectedIndex = -1
        txtSchedSection.Clear()
        txtRoom.Clear()
        txtFaculty.Clear()
        txtSchoolYear.Clear()

        dtpStart.Value = DateTime.Today.AddHours(8)
        dtpEnd.Value = DateTime.Today.AddHours(9)
        selectedScheduleID = 0
    End Sub

    Private Function ValidateScheduleFields() As Boolean
        If cmbSubject.SelectedIndex = -1 Then
            MessageBox.Show("Please select a subject", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbSubject.Focus()
            Return False
        End If

        If cmbCourse.SelectedIndex = -1 Then
            MessageBox.Show("Please select a course", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbCourse.Focus()
            Return False
        End If

        If cmbDay.SelectedIndex = -1 Then
            MessageBox.Show("Please select a day", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbDay.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtRoom.Text) Then
            MessageBox.Show("Please enter a room", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtRoom.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtFaculty.Text) Then
            MessageBox.Show("Please enter faculty name", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtFaculty.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtSchoolYear.Text) Then
            MessageBox.Show("Please enter school year", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtSchoolYear.Focus()
            Return False
        End If

        If cmbSemester.SelectedIndex = -1 Then
            MessageBox.Show("Please select a semester", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbSemester.Focus()
            Return False
        End If

        If cmbSchedStatus.SelectedIndex = -1 Then
            MessageBox.Show("Please select schedule status", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbSchedStatus.Focus()
            Return False
        End If

        If dtpEnd.Value.TimeOfDay <= dtpStart.Value.TimeOfDay Then
            MessageBox.Show("End time must be after start time", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            dtpEnd.Focus()
            Return False
        End If

        Return True
    End Function

    Private Function GetCourseID(courseCode As String) As Integer
        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim query As String = "SELECT course_id FROM courses WHERE course_code = @course_code"
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@course_code", courseCode)

                    Dim result As Object = command.ExecuteScalar()
                    If result IsNot Nothing AndAlso result IsNot DBNull.Value Then
                        Return Convert.ToInt32(result)
                    End If
                End Using
            End Using

        Catch ex As Exception
            ' Log error if needed
        End Try

        Return 0
    End Function

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lblTitle.Click

    End Sub

    Private Sub pnlSched_Paint(sender As Object, e As PaintEventArgs) Handles pnlSched.Paint

    End Sub
End Class

' Helper classes for ComboBox items
Public Class ScheduleSubjectItem
    Public Property SubjectCode As String
    Public Property SubjectId As Integer

    Public Sub New(code As String, id As Integer)
        SubjectCode = code
        SubjectId = id
    End Sub

    Public Overrides Function ToString() As String
        Return SubjectCode
    End Function
End Class

Public Class ScheduleCourseItem
    Public Property CourseCode As String
    Public Property CourseId As Integer

    Public Sub New(code As String, id As Integer)
        CourseCode = code
        CourseId = id
    End Sub

    Public Overrides Function ToString() As String
        Return CourseCode
    End Function
End Class