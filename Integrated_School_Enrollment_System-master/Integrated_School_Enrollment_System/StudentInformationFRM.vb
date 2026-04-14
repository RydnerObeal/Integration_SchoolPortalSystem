Imports MySql.Data.MySqlClient

Public Class StudentInformationFRM
    Private connectionString As String = "Server=127.0.0.1;Port=3306;Database=school_db;Uid=root;Pwd=;SslMode=None;"
    Private selectedStudentID As Integer = 0

    Private Sub StudentInformationFRM_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitializeControls()
        LoadStudents()
        GenerateNextStudentNumber()

        ' Attach handlers for buttons & controls (designer buttons exist)
        AddHandler btnGenerateStudentID.Click, AddressOf GenerateNextStudentNumber
        AddHandler btnRefresh.Click, AddressOf LoadStudents
        AddHandler btnAdd.Click, AddressOf BtnAdd_Click
        AddHandler btnUpdate.Click, AddressOf BtnUpdate_Click
        AddHandler btnDelete.Click, AddressOf BtnDelete_Click
        AddHandler dtpDateOfBirth.ValueChanged, AddressOf dtpbirthdate_ValueChanged
        AddHandler dgvStudentRecords.CellClick, AddressOf dgvStudentRecords_CellClick
    End Sub

    Private Sub InitializeControls()
        ' Populate gender dropdown
        cmbGender.Items.Clear()
        cmbGender.Items.Add("Male")
        cmbGender.Items.Add("Female")

        ' Populate year level dropdown
        cmbYearLevel.Items.Clear()
        cmbYearLevel.Items.Add("1st Year")
        cmbYearLevel.Items.Add("2nd Year")
        cmbYearLevel.Items.Add("3rd Year")
        cmbYearLevel.Items.Add("4th Year")

        ' Populate status dropdown
        cmbStatus.Items.Clear()
        cmbStatus.Items.Add("Active")
        cmbStatus.Items.Add("Inactive")
        cmbStatus.Items.Add("Graduated")
        cmbStatus.Items.Add("Dropped")

        ' Set read-only properties
        txtStudentID.ReadOnly = True
        txtAge.ReadOnly = True

        ' Set reasonable default date of birth (18 years ago)
        dtpDateOfBirth.Value = DateTime.Now.AddYears(-18)

        ' Load courses into program dropdown
        LoadCourses()
    End Sub

    Private Sub LoadCourses()
        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim query As String = "SELECT course_id, course_name FROM courses ORDER BY course_name"
                Using command As New MySqlCommand(query, connection)
                    Using reader As MySqlDataReader = command.ExecuteReader()
                        cmbCourseProgram.Items.Clear()
                        While reader.Read()
                            cmbCourseProgram.Items.Add(New CourseItem(reader("course_name").ToString(), Convert.ToInt32(reader("course_id"))))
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

    Private Sub LoadStudents()
        Try
            dgvStudentRecords.Rows.Clear()

            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim query As String =
                    "SELECT s.student_id, s.student_number, CONCAT(s.last_name, ', ', s.first_name, ' ', IFNULL(s.middle_name,'')) AS full_name, " &
                    "s.gender, IFNULL(c.course_name,'') AS course_name, s.year_level, s.status " &
                    "FROM students s LEFT JOIN courses c ON s.course_id = c.course_id ORDER BY s.last_name"

                Using command As New MySqlCommand(query, connection)
                    Using reader As MySqlDataReader = command.ExecuteReader()
                        While reader.Read()
                            Dim studentNumber = reader("student_number").ToString()
                            Dim fullName = reader("full_name").ToString()
                            Dim gender = reader("gender").ToString()
                            Dim course = reader("course_name").ToString()
                            Dim yearLevel = reader("year_level").ToString()
                            Dim status = reader("status").ToString()

                            dgvStudentRecords.Rows.Add(studentNumber, fullName, gender, course, yearLevel, status)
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

    Private Sub dgvStudentRecords_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return
        Dim row As DataGridViewRow = dgvStudentRecords.Rows(e.RowIndex)
        Dim studentNumber As String = row.Cells("ColStudentID").Value?.ToString()
        If String.IsNullOrEmpty(studentNumber) Then Return

        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim query As String = "SELECT * FROM students WHERE student_number = @studentNumber LIMIT 1"
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@studentNumber", studentNumber)
                    Using reader As MySqlDataReader = command.ExecuteReader()
                        If reader.Read() Then
                            selectedStudentID = Convert.ToInt32(reader("student_id"))
                            txtStudentID.Text = reader("student_number").ToString()
                            txtLastName.Text = reader("last_name").ToString()
                            txtFirstName.Text = reader("first_name").ToString()
                            txtMiddleName.Text = reader("middle_name").ToString()
                            cmbGender.SelectedItem = reader("gender").ToString()
                            txtStreetAddress.Text = reader("street_address").ToString()
                            txtCity.Text = reader("city").ToString()
                            txtStateProvince.Text = reader("state_province").ToString()
                            txtContactInformation.Text = reader("contact_information").ToString()
                            txtGuardianName.Text = reader("guardian_name").ToString()
                            txtRelationship.Text = reader("relationship_with_student").ToString()
                            txtEmergencyContact.Text = reader("emergency_contact").ToString()
                            cmbStatus.SelectedItem = reader("status").ToString()
                            cmbYearLevel.SelectedItem = reader("year_level").ToString()

                            ' Date of birth & age
                            If Not IsDBNull(reader("birthdate")) Then
                                Dim dob As DateTime = Convert.ToDateTime(reader("birthdate"))
                                dtpDateOfBirth.Value = dob
                            Else
                                dtpDateOfBirth.Value = DateTime.Now.AddYears(-18)
                            End If

                            ' Load age from database
                            If Not IsDBNull(reader("age")) Then
                                txtAge.Text = reader("age").ToString()
                            Else
                                txtAge.Text = ""
                            End If

                            ' Select course in combo
                            If Not IsDBNull(reader("course_id")) Then
                                Dim courseId = Convert.ToInt32(reader("course_id"))
                                For i As Integer = 0 To cmbCourseProgram.Items.Count - 1
                                    Dim ci = TryCast(cmbCourseProgram.Items(i), CourseItem)
                                    If ci IsNot Nothing AndAlso ci.Id = courseId Then
                                        cmbCourseProgram.SelectedIndex = i
                                        Exit For
                                    End If
                                Next
                            Else
                                cmbCourseProgram.SelectedIndex = -1
                            End If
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

    Private Sub dtpbirthdate_ValueChanged(sender As Object, e As EventArgs)
        Try
            Dim dob = dtpDateOfBirth.Value
            txtAge.Text = CalculateAge(dob).ToString()
        Catch
        End Try
    End Sub

    Private Function CalculateAge(dob As DateTime) As Integer
        Dim today = DateTime.Today
        Dim age = today.Year - dob.Year
        If (dob > today.AddYears(-age)) Then age -= 1
        Return age
    End Function

    Private Sub GenerateNextStudentNumber()
        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim currentYear As String = DateTime.Now.Year.ToString()
                Dim prefix As String = currentYear & "-"

                Dim query As String = "SELECT MAX(student_number) FROM students WHERE student_number LIKE @prefix"
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@prefix", prefix & "%")
                    Dim result As Object = command.ExecuteScalar()
                    If result IsNot DBNull.Value AndAlso result IsNot Nothing Then
                        Dim maxStudentNumber As String = result.ToString()
                        Dim numericPart As String = maxStudentNumber.Substring(prefix.Length)
                        Dim nextNumber As Integer = Convert.ToInt32(numericPart) + 1
                        txtStudentID.Text = prefix & nextNumber.ToString("D4")
                    Else
                        txtStudentID.Text = prefix & "0001"
                    End If
                End Using
            End Using

        Catch ex As MySqlException
            MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnAdd_Click(sender As Object, e As EventArgs)
        ' Basic validation
        If String.IsNullOrWhiteSpace(txtFirstName.Text) OrElse String.IsNullOrWhiteSpace(txtLastName.Text) Then
            MessageBox.Show("First and last name are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim selectedCourseId As Integer? = Nothing
        Dim ci = TryCast(cmbCourseProgram.SelectedItem, CourseItem)
        If ci IsNot Nothing Then selectedCourseId = ci.Id

        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim query As String =
                    "INSERT INTO students (student_number, first_name, last_name, middle_name, gender, birthdate, course_id, year_level, status, street_address, city, state_province, contact_information, guardian_name, relationship_with_student, emergency_contact) " &
                    "VALUES (@studentNumber, @firstName, @lastName, @middleName, @gender, @dob, @courseId, @yearLevel, @status, @address, @city, @stateProvince, @contactInfo, @guardian, @studentWithStudent, @emergency)"

                Using cmd As New MySqlCommand(query, connection)
                    cmd.Parameters.AddWithValue("@studentNumber", txtStudentID.Text)
                    cmd.Parameters.AddWithValue("@firstName", txtFirstName.Text)
                    cmd.Parameters.AddWithValue("@lastName", txtLastName.Text)
                    cmd.Parameters.AddWithValue("@middleName", txtMiddleName.Text)
                    cmd.Parameters.AddWithValue("@gender", If(cmbGender.SelectedItem?.ToString(), ""))
                    cmd.Parameters.AddWithValue("@dob", dtpDateOfBirth.Value.Date)
                    cmd.Parameters.AddWithValue("@courseId", If(selectedCourseId.HasValue, selectedCourseId.Value, CType(Nothing, Object)))
                    cmd.Parameters.AddWithValue("@yearLevel", If(cmbYearLevel.SelectedItem?.ToString(), ""))
                    cmd.Parameters.AddWithValue("@status", If(cmbStatus.SelectedItem?.ToString(), ""))
                    cmd.Parameters.AddWithValue("@address", txtStreetAddress.Text)
                    cmd.Parameters.AddWithValue("@city", txtCity.Text)
                    cmd.Parameters.AddWithValue("@stateProvince", txtStateProvince.Text)
                    cmd.Parameters.AddWithValue("@contactInfo", txtContactInformation.Text)
                    cmd.Parameters.AddWithValue("@guardian", txtGuardianName.Text)
                    cmd.Parameters.AddWithValue("@studentWithStudent", txtRelationship.Text)
                    cmd.Parameters.AddWithValue("@emergency", txtEmergencyContact.Text)

                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Student added.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadStudents()
            GenerateNextStudentNumber()
            ClearFormFields()
        Catch ex As MySqlException
            MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnUpdate_Click(sender As Object, e As EventArgs)
        If selectedStudentID = 0 Then
            MessageBox.Show("Select a student to update.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim selectedCourseId As Integer? = Nothing
        Dim ci = TryCast(cmbCourseProgram.SelectedItem, CourseItem)
        If ci IsNot Nothing Then selectedCourseId = ci.Id

        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim query As String =
                    "UPDATE students SET first_name=@firstName, last_name=@lastName, middle_name=@middleName, gender=@gender, birthdate=@dob, course_id=@courseId, year_level=@yearLevel, status=@status, street_address=@address, city=@city, state_provence=@stateProvince, contact_information=@contactInfo, guardian_name=@guardian, relationship_with_student=@studentWithStudent, emergency_contact=@emergency WHERE student_id=@id"

                Using cmd As New MySqlCommand(query, connection)
                    cmd.Parameters.AddWithValue("@firstName", txtFirstName.Text)
                    cmd.Parameters.AddWithValue("@lastName", txtLastName.Text)
                    cmd.Parameters.AddWithValue("@middleName", txtMiddleName.Text)
                    cmd.Parameters.AddWithValue("@gender", If(cmbGender.SelectedItem?.ToString(), ""))
                    cmd.Parameters.AddWithValue("@dob", dtpDateOfBirth.Value.Date)
                    cmd.Parameters.AddWithValue("@courseId", If(selectedCourseId.HasValue, selectedCourseId.Value, CType(Nothing, Object)))
                    cmd.Parameters.AddWithValue("@yearLevel", If(cmbYearLevel.SelectedItem?.ToString(), ""))
                    cmd.Parameters.AddWithValue("@status", If(cmbStatus.SelectedItem?.ToString(), ""))
                    cmd.Parameters.AddWithValue("@address", txtStreetAddress.Text)
                    cmd.Parameters.AddWithValue("@city", txtCity.Text)
                    cmd.Parameters.AddWithValue("@stateProvince", txtStateProvince.Text)
                    cmd.Parameters.AddWithValue("@contactInfo", txtContactInformation.Text)
                    cmd.Parameters.AddWithValue("@guardian", txtGuardianName.Text)
                    cmd.Parameters.AddWithValue("@studentWithStudent", txtRelationship.Text)
                    cmd.Parameters.AddWithValue("@emergency", txtEmergencyContact.Text)
                    cmd.Parameters.AddWithValue("@id", selectedStudentID)

                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Student updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadStudents()
            ClearFormFields()
        Catch ex As MySqlException
            MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnDelete_Click(sender As Object, e As EventArgs)
        If selectedStudentID = 0 Then
            MessageBox.Show("Select a student to delete.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If MessageBox.Show("Delete selected student?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim query As String = "DELETE FROM students WHERE student_id = @id"
                Using cmd As New MySqlCommand(query, connection)
                    cmd.Parameters.AddWithValue("@id", selectedStudentID)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Student deleted.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadStudents()
            ClearFormFields()
        Catch ex As MySqlException
            MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ClearFormFields()
        selectedStudentID = 0
        txtStudentID.Text = ""
        txtFirstName.Text = ""
        txtLastName.Text = ""
        txtMiddleName.Text = ""
        cmbGender.SelectedIndex = -1
        cmbCourseProgram.SelectedIndex = -1
        cmbYearLevel.SelectedIndex = -1
        cmbStatus.SelectedIndex = -1
        txtStreetAddress.Text = ""
        txtCity.Text = ""
        txtStateProvince.Text = ""
        txtContactInformation.Text = ""
        txtGuardianName.Text = ""
        txtRelationship.Text = ""
        txtEmergencyContact.Text = ""
        txtAge.Text = ""
        dtpDateOfBirth.Value = DateTime.Now.AddYears(-18)
    End Sub

    ' Helper lightweight CourseItem to store ID & display name in the combo
    Private Class CourseItem
        Public Property Name As String
        Public Property Id As Integer

        Public Sub New(name As String, id As Integer)
            Me.Name = name
            Me.Id = id
        End Sub

        Public Overrides Function ToString() As String
            Return Name
        End Function
    End Class

    Private Sub cmbLinkedUser_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbLinkedUser.SelectedIndexChanged

    End Sub

    Private Sub pnlAccountLink_Paint(sender As Object, e As PaintEventArgs) Handles pnlAccountLink.Paint

    End Sub

    Private Sub pnlStudentInformation_Paint(sender As Object, e As PaintEventArgs) Handles pnlStudentInformation.Paint

    End Sub
End Class

