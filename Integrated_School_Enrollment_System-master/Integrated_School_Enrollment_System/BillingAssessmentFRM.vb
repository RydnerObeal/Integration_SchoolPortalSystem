Imports MySql.Data.MySqlClient
Imports System.Data

Public Class BillingAssessmentFRM
    Private connectionString As String = "Server=127.0.0.1;Port=3306;Database=school_db;Uid=root;Pwd=;SslMode=None;"
    Private currentStudentID As Integer = 0
    Private currentEnrollmentID As Integer = 0
    Private currentBillingID As Integer = 0

    Private Sub BillingAssessmentFRM_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitializeControls()
    End Sub

    Private Sub InitializeControls()
        ' Populate semester dropdown
        cmbSemester.Items.Clear()
        cmbSemester.Items.Add("1st Semester")
        cmbSemester.Items.Add("2nd Semester")
        cmbSemester.Items.Add("Summer")

        ' Populate school year dropdown
        cmbSchoolYear.Items.Clear()
        cmbSchoolYear.Items.Add("2024-2025")
        cmbSchoolYear.Items.Add("2025-2026")
        cmbSchoolYear.Items.Add("2026-2027")

        ' Configure DataGridView
        dgvEnrolledSubjects.ReadOnly = True
        dgvEnrolledSubjects.AllowUserToAddRows = False
        dgvEnrolledSubjects.AllowUserToDeleteRows = False
        dgvEnrolledSubjects.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvEnrolledSubjects.MultiSelect = False
        dgvEnrolledSubjects.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        ' Set read-only properties
        txtStudentName.ReadOnly = True
        txtCourse.ReadOnly = True
        txtYearLevel.ReadOnly = True
        txtTotalAmount.ReadOnly = True
        txtTotalBalance.ReadOnly = True

        ' Add event handlers for fee field changes
        AddHandler txtTuitionFee.TextChanged, AddressOf FeeFields_TextChanged
        AddHandler txtMiscellaneousFee.TextChanged, AddressOf FeeFields_TextChanged
        AddHandler txtOtherFeeLabFee.TextChanged, AddressOf FeeFields_TextChanged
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

                ' Search for student by student_id
                Dim studentQuery As String = "SELECT s.student_id, s.student_number, s.first_name, s.last_name, s.year_level, s.course_id, c.course_code " &
                                           "FROM students s " &
                                           "LEFT JOIN courses c ON s.course_id = c.course_id " &
                                           "WHERE s.student_id = @student_id"

                Using studentCommand As New MySqlCommand(studentQuery, connection)
                    studentCommand.Parameters.AddWithValue("@student_id", Convert.ToInt32(txtStudentID.Text.Trim()))

                    Using reader As MySqlDataReader = studentCommand.ExecuteReader()
                        If reader.Read() Then
                            currentStudentID = Convert.ToInt32(reader("student_id"))
                            txtStudentName.Text = $"{reader("first_name")} {reader("last_name")}"
                            txtCourse.Text = reader("course_code").ToString()
                            txtYearLevel.Text = reader("year_level").ToString()
                            reader.Close()

                            ' If semester/school year not selected, auto-select latest approved enrollment
                            If cmbSemester.SelectedIndex = -1 OrElse cmbSchoolYear.SelectedIndex = -1 Then
                                Using selEnrollCmd As New MySqlCommand("SELECT enrollment_id, school_year, semester, approval_status FROM enrollments WHERE student_id = @studentId AND approval_status = 'Approved' LIMIT 1", connection)
                                    selEnrollCmd.Parameters.AddWithValue("@studentId", currentStudentID)
                                    Using enrRdr = selEnrollCmd.ExecuteReader()
                                        If enrRdr.Read() Then
                                            Dim foundEnrollmentId = Convert.ToInt32(enrRdr("enrollment_id"))
                                            Dim foundSY = enrRdr("school_year").ToString()
                                            Dim foundSem = enrRdr("semester").ToString()

                                            ' Ensure items exist in combo boxes
                                            If Not String.IsNullOrWhiteSpace(foundSem) Then
                                                If Not cmbSemester.Items.Contains(foundSem) Then cmbSemester.Items.Add(foundSem)
                                                cmbSemester.SelectedItem = foundSem
                                            End If
                                            If Not String.IsNullOrWhiteSpace(foundSY) Then
                                                If Not cmbSchoolYear.Items.Contains(foundSY) Then cmbSchoolYear.Items.Add(foundSY)
                                                cmbSchoolYear.SelectedItem = foundSY
                                            End If

                                            currentEnrollmentID = foundEnrollmentId
                                        End If
                                    End Using
                                End Using

                                If currentEnrollmentID <> 0 Then
                                    ' Load enrolled subjects and billing for this enrollment/term
                                    LoadEnrolledSubjects()
                                    LoadBillingRecord()
                                    Return
                                Else
                                    ' no approved enrollment found; fall through to check enrollment using selected values (which may be empty)
                                End If
                            End If

                            ' Otherwise, check enrollment based on selected semester/school year
                            CheckEnrollment()
                        Else
                            MessageBox.Show("Student not found", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            ClearForm()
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

    ' Optional parameters: if not supplied, method will use current combo selections
    Private Sub CheckEnrollment(Optional semesterParam As String = Nothing, Optional schoolYearParam As String = Nothing)
        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim semesterToUse As String = If(String.IsNullOrWhiteSpace(semesterParam),
                                                 If(cmbSemester.SelectedItem IsNot Nothing, cmbSemester.SelectedItem.ToString(), String.Empty),
                                                 semesterParam)
                Dim schoolYearToUse As String = If(String.IsNullOrWhiteSpace(schoolYearParam),
                                                   If(cmbSchoolYear.SelectedItem IsNot Nothing, cmbSchoolYear.SelectedItem.ToString(), String.Empty),
                                                   schoolYearParam)

                If String.IsNullOrWhiteSpace(semesterToUse) OrElse String.IsNullOrWhiteSpace(schoolYearToUse) Then
                    MessageBox.Show("Please select Semester and School Year or ensure an approved enrollment exists.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                ' Check for enrollment
                Dim enrollmentQuery As String = "SELECT enrollment_id, approval_status FROM enrollments " &
                                              "WHERE student_id = @studentId AND school_year = @schoolYear AND semester = @semester LIMIT 1"

                Using enrollmentCommand As New MySqlCommand(enrollmentQuery, connection)
                    enrollmentCommand.Parameters.AddWithValue("@studentId", currentStudentID)
                    enrollmentCommand.Parameters.AddWithValue("@schoolYear", schoolYearToUse)
                    enrollmentCommand.Parameters.AddWithValue("@semester", semesterToUse)

                    Using reader As MySqlDataReader = enrollmentCommand.ExecuteReader()
                        If reader.Read() Then
                            currentEnrollmentID = Convert.ToInt32(reader("enrollment_id"))
                            Dim approvalStatus As String = reader("approval_status").ToString()
                            reader.Close()

                            If Not String.Equals(approvalStatus, "Approved", StringComparison.OrdinalIgnoreCase) Then
                                MessageBox.Show("Enrollment is not yet approved. Billing can only be assessed for approved enrollments.", "Enrollment Status", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                ClearForm()
                                Return
                            End If

                            ' Ensure combo boxes reflect the used semester / school year
                            If cmbSemester.SelectedIndex = -1 Then
                                If Not cmbSemester.Items.Contains(semesterToUse) Then cmbSemester.Items.Add(semesterToUse)
                                cmbSemester.SelectedItem = semesterToUse
                            End If
                            If cmbSchoolYear.SelectedIndex = -1 Then
                                If Not cmbSchoolYear.Items.Contains(schoolYearToUse) Then cmbSchoolYear.Items.Add(schoolYearToUse)
                                cmbSchoolYear.SelectedItem = schoolYearToUse
                            End If

                            ' Load enrolled subjects and billing
                            LoadEnrolledSubjects()
                            LoadBillingRecord()
                        Else
                            MessageBox.Show("No enrollment record found for the selected period. Please enroll the student first.", "No Enrollment", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            ClearForm()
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

    Private Sub LoadEnrolledSubjects()
        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim schoolYear As String = If(cmbSchoolYear.SelectedItem IsNot Nothing, cmbSchoolYear.SelectedItem.ToString(), String.Empty)
                Dim semester As String = If(cmbSemester.SelectedItem IsNot Nothing, cmbSemester.SelectedItem.ToString(), String.Empty)

                Dim query As String = "SELECT subject_code, subject_name, units, " &
                                    "CONCAT(day, ' ', time_start, '-', time_end) AS schedule " &
                                    "FROM vw_student_subjects " &
                                    "WHERE student_id = @studentId AND school_year = @schoolYear AND semester = @semester"

                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@studentId", currentStudentID)
                    command.Parameters.AddWithValue("@schoolYear", schoolYear)
                    command.Parameters.AddWithValue("@semester", semester)

                    Using adapter As New MySqlDataAdapter(command)
                        Dim dataTable As New DataTable()
                        adapter.Fill(dataTable)
                        dgvEnrolledSubjects.DataSource = dataTable
                    End Using
                End Using
            End Using

        Catch ex As MySqlException
            MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadBillingRecord()
        Try
            If currentEnrollmentID = 0 Then Return

            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim query As String = "SELECT billing_id, tuition_fee, miscellaneous_fee, other_fee_lab_fee, total_amount, total_balance " &
                                    "FROM billing WHERE enrollment_id = @enrollmentId LIMIT 1"

                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@enrollmentId", currentEnrollmentID)

                    Using reader As MySqlDataReader = command.ExecuteReader()
                        If reader.Read() Then
                            currentBillingID = Convert.ToInt32(reader("billing_id"))
                            txtTuitionFee.Text = If(IsDBNull(reader("tuition_fee")), "0.00", Convert.ToDecimal(reader("tuition_fee")).ToString("F2"))
                            txtMiscellaneousFee.Text = If(IsDBNull(reader("miscellaneous_fee")), "0.00", Convert.ToDecimal(reader("miscellaneous_fee")).ToString("F2"))
                            txtOtherFeeLabFee.Text = If(IsDBNull(reader("other_fee_lab_fee")), "0.00", Convert.ToDecimal(reader("other_fee_lab_fee")).ToString("F2"))
                            txtTotalAmount.Text = If(IsDBNull(reader("total_amount")), "0.00", Convert.ToDecimal(reader("total_amount")).ToString("F2"))
                            txtTotalBalance.Text = If(IsDBNull(reader("total_balance")), "0.00", Convert.ToDecimal(reader("total_balance")).ToString("F2"))
                        Else
                            currentBillingID = 0
                            ' Leave billing fields empty for computation
                            txtTuitionFee.Text = ""
                            txtMiscellaneousFee.Text = ""
                            txtOtherFeeLabFee.Text = ""
                            txtTotalAmount.Text = ""
                            txtTotalBalance.Text = ""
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

    Private Sub btnCompute_Click(sender As Object, e As EventArgs) Handles btnCompute.Click
        ' Validate that student has been searched and enrollment is loaded
        If currentStudentID = 0 OrElse currentEnrollmentID = 0 Then
            MessageBox.Show("Please search for a student and ensure enrollment is loaded", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Count total units from enrolled subjects
        Dim totalUnits As Integer = 0
        If dgvEnrolledSubjects.Rows.Count > 0 AndAlso dgvEnrolledSubjects.DataSource IsNot Nothing Then
            For Each row As DataGridViewRow In dgvEnrolledSubjects.Rows
                Dim val = row.Cells("units").Value
                Dim unitsInt As Integer = 0
                If val IsNot Nothing AndAlso Integer.TryParse(val.ToString(), unitsInt) Then
                    totalUnits += unitsInt
                End If
            Next
        End If

        ' Apply fixed rates (modify as needed)
        Dim tuitionFee As Decimal = totalUnits * 500D
        Dim miscellaneousFee As Decimal = 1500D
        Dim otherFeeLabFee As Decimal = 500D

        ' Fill computed values
        txtTuitionFee.Text = tuitionFee.ToString("F2")
        txtMiscellaneousFee.Text = miscellaneousFee.ToString("F2")
        txtOtherFeeLabFee.Text = otherFeeLabFee.ToString("F2")

        ' Compute total
        ComputeTotalAmount()
    End Sub

    Private Sub FeeFields_TextChanged(sender As Object, e As EventArgs)
        ComputeTotalAmount()
    End Sub

    Private Sub ComputeTotalAmount()
        ' Only recompute if fee fields contain valid decimals (allow empty -> treated as zero)
        Dim tuition As Decimal = 0D
        Dim miscellaneous As Decimal = 0D
        Dim labFee As Decimal = 0D

        Decimal.TryParse(txtTuitionFee.Text, tuition)
        Decimal.TryParse(txtMiscellaneousFee.Text, miscellaneous)
        Decimal.TryParse(txtOtherFeeLabFee.Text, labFee)

        Dim total As Decimal = tuition + miscellaneous + labFee
        txtTotalAmount.Text = total.ToString("F2")

        ' If this is a new billing record, set total balance to total amount
        If currentBillingID = 0 Then
            txtTotalBalance.Text = total.ToString("F2")
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        ' Validate fee fields
        Dim tuition As Decimal
        Dim miscellaneous As Decimal
        Dim labFee As Decimal
        Dim totalAmount As Decimal

        If Not Decimal.TryParse(txtTuitionFee.Text, tuition) Then
            MessageBox.Show("Please enter a valid tuition fee", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtTuitionFee.Focus()
            Return
        End If

        If Not Decimal.TryParse(txtMiscellaneousFee.Text, miscellaneous) Then
            MessageBox.Show("Please enter a valid miscellaneous fee", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtMiscellaneousFee.Focus()
            Return
        End If

        If Not Decimal.TryParse(txtOtherFeeLabFee.Text, labFee) Then
            MessageBox.Show("Please enter a valid lab/other fee", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtOtherFeeLabFee.Focus()
            Return
        End If

        If Not Decimal.TryParse(txtTotalAmount.Text, totalAmount) Then
            MessageBox.Show("Please ensure total amount is valid", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Validate that student and enrollment are loaded
        If currentStudentID = 0 OrElse currentEnrollmentID = 0 Then
            MessageBox.Show("Please search for a student and ensure enrollment is loaded", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                If currentBillingID > 0 Then
                    ' Update existing billing record
                    Dim updateQuery As String = "UPDATE billing SET tuition_fee = @tuition_fee, miscellaneous_fee = @miscellaneous_fee, " &
                                               "other_fee_lab_fee = @other_fee_lab_fee, total_amount = @total_amount, " &
                                               "total_balance = @total_balance WHERE billing_id = @billing_id"

                    Using updateCommand As New MySqlCommand(updateQuery, connection)
                        updateCommand.Parameters.AddWithValue("@tuition_fee", tuition)
                        updateCommand.Parameters.AddWithValue("@miscellaneous_fee", miscellaneous)
                        updateCommand.Parameters.AddWithValue("@other_fee_lab_fee", labFee)
                        updateCommand.Parameters.AddWithValue("@total_amount", totalAmount)
                        updateCommand.Parameters.AddWithValue("@total_balance", Decimal.Parse(txtTotalBalance.Text))
                        updateCommand.Parameters.AddWithValue("@billing_id", currentBillingID)

                        updateCommand.ExecuteNonQuery()
                    End Using

                    MessageBox.Show("Billing record updated successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    ' Insert new billing record
                    Dim insertQuery As String = "INSERT INTO billing (enrollment_id, tuition_fee, miscellaneous_fee, other_fee_lab_fee, total_amount, total_balance, billing_date) " &
                                               "VALUES (@enrollment_id, @tuition_fee, @miscellaneous_fee, @other_fee_lab_fee, @total_amount, @total_balance, @billing_date)"

                    Using insertCommand As New MySqlCommand(insertQuery, connection)
                        insertCommand.Parameters.AddWithValue("@enrollment_id", currentEnrollmentID)
                        insertCommand.Parameters.AddWithValue("@tuition_fee", tuition)
                        insertCommand.Parameters.AddWithValue("@miscellaneous_fee", miscellaneous)
                        insertCommand.Parameters.AddWithValue("@other_fee_lab_fee", labFee)
                        insertCommand.Parameters.AddWithValue("@total_amount", totalAmount)
                        insertCommand.Parameters.AddWithValue("@total_balance", totalAmount)
                        insertCommand.Parameters.AddWithValue("@billing_date", DateTime.Now)

                        insertCommand.ExecuteNonQuery()
                        currentBillingID = Convert.ToInt32(insertCommand.LastInsertedId)
                    End Using

                    MessageBox.Show("Billing record saved successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If

                ' Refresh billing fields from database
                LoadBillingRecord()
            End Using

        Catch ex As MySqlException
            MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearForm()
    End Sub

    Private Sub ClearForm()
        ' Clear student information
        txtStudentID.Clear()
        txtStudentName.Clear()
        txtCourse.Clear()
        txtYearLevel.Clear()

        ' Clear billing information
        txtTuitionFee.Clear()
        txtMiscellaneousFee.Clear()
        txtOtherFeeLabFee.Clear()
        txtTotalAmount.Clear()
        txtTotalBalance.Clear()

        ' Reset dropdowns
        cmbSemester.SelectedIndex = -1
        cmbSchoolYear.SelectedIndex = -1

        ' Clear DataGridView
        If dgvEnrolledSubjects.DataSource IsNot Nothing Then
            Dim dt = TryCast(dgvEnrolledSubjects.DataSource, DataTable)
            If dt IsNot Nothing Then dt.Clear()
            dgvEnrolledSubjects.DataSource = Nothing
        End If

        ' Reset form-level variables
        currentStudentID = 0
        currentEnrollmentID = 0
        currentBillingID = 0

        ' Set focus to student ID
        txtStudentID.Focus()
    End Sub

    Private Sub lblSubjectTitle_Click(sender As Object, e As EventArgs) Handles lblSubjectTitle.Click

    End Sub
End Class