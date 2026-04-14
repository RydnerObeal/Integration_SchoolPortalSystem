Imports MySql.Data.MySqlClient
Imports System.Linq

Public Class RegistrarDashboardFRM
    Private connectionString As String = "Server=127.0.0.1;Port=3306;Database=school_db;Uid=root;Pwd=;SslMode=None;"

    Public Sub New()
        InitializeComponent()
    End Sub

    ' ===============================
    ' FORM LOAD
    ' ===============================
    Private Sub RegistrarDashboardFRM_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' Display welcome message using UserSession
            If Not String.IsNullOrEmpty(UserSession.LoggedInFullName) Then
                lblWelcome.Text = $"Welcome, {UserSession.LoggedInFullName} ({UserSession.LoggedInRole})"
            Else
                lblWelcome.Text = "Welcome, Registrar"
            End If

            ' Set DateTimePicker to current date/time and make it read-only
            dtpregistrardashboard.Value = DateTime.Now
            dtpregistrardashboard.Enabled = False

            ' Configure timer for live clock
            tmrClock.Interval = 1000
            AddHandler tmrClock.Tick, AddressOf tmrClock_Tick
            tmrClock.Start()

            ' Load summary counts
            LoadSummary()

            ' Populate static notes
            rtbNotes.Text = "Registrar Tasks:" & vbCrLf & vbCrLf &
                           "• Verify student records" & vbCrLf &
                           "• Check schedules" & vbCrLf &
                           "• Process enrollments" & vbCrLf &
                           "• Generate reports" & vbCrLf &
                           "• Manage course offerings"

        Catch ex As Exception
            MessageBox.Show($"Error loading dashboard: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===============================
    ' LIVE CLOCK TIMER
    ' ===============================
    Private Sub tmrClock_Tick(sender As Object, e As EventArgs) Handles tmrClock.Tick
        Try
            dtpregistrardashboard.Value = DateTime.Now
        Catch ex As Exception
            ' Timer errors are non-critical, ignore them
        End Try
    End Sub

    ' ===============================
    ' LOAD SUMMARY COUNTS
    ' ===============================
    Private Sub LoadSummary()
        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                ' Total Students
                Using cmd As New MySqlCommand("SELECT COUNT(*) FROM students WHERE status = 'Active'", connection)
                    Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                    lblTotalStudents.Text = "Total Students: " & count.ToString()
                End Using

                ' Total Courses
                Using cmd As New MySqlCommand("SELECT COUNT(*) FROM courses WHERE status = 'Active'", connection)
                    Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                    lblTotalCourses.Text = "Total Courses: " & count.ToString()
                End Using

                ' Total Subjects
                Using cmd As New MySqlCommand("SELECT COUNT(*) FROM subjects WHERE status = 'Active'", connection)
                    Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                    lblTotalSubjects.Text = "Total Subjects: " & count.ToString()
                End Using

                ' Enrolled Students
                Using cmd As New MySqlCommand("SELECT COUNT(*) FROM enrollments WHERE approval_status = 'Approved'", connection)
                    Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                    lblTotalEnrolled.Text = "Enrolled Students: " & count.ToString()
                End Using

            End Using
        Catch ex As Exception
            MessageBox.Show($"Error loading summary counts: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ' Set default values on error
            lblTotalStudents.Text = "Total Students: 0"
            lblTotalCourses.Text = "Total Courses: 0"
            lblTotalSubjects.Text = "Total Subjects: 0"
            lblTotalEnrolled.Text = "Enrolled Students: 0"
        End Try
    End Sub

    ' ===============================
    ' NAVIGATION BUTTONS
    ' ===============================
    Private Sub btnStudentInfo_Click(sender As Object, e As EventArgs) Handles btnStudentInfo.Click
        Try
            Dim existing = Application.OpenForms.OfType(Of StudentInformationFRM)().FirstOrDefault()
            If existing IsNot Nothing Then
                existing.BringToFront()
            Else
                Dim frm As New StudentInformationFRM()
                frm.Show()
            End If
            ' Refresh counts after form closes (handled by form events)
        Catch ex As Exception
            MessageBox.Show($"Unable to open Student Information: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCourseSchedule_Click(sender As Object, e As EventArgs) Handles btnCourseSchedule.Click
        Try
            Dim existing = Application.OpenForms.OfType(Of CourseSubjectScheduleFRM)().FirstOrDefault()
            If existing IsNot Nothing Then
                existing.BringToFront()
            Else
                Dim frm As New CourseSubjectScheduleFRM()
                frm.Show()
            End If
            ' Refresh counts after form closes (handled by form events)
        Catch ex As Exception
            MessageBox.Show($"Unable to open Course Schedule: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnEnrollment_Click(sender As Object, e As EventArgs) Handles btnEnrollment.Click
        Try
            Dim existing = Application.OpenForms.OfType(Of EnrollmentFRM)().FirstOrDefault()
            If existing IsNot Nothing Then
                existing.BringToFront()
            Else
                Dim frm As New EnrollmentFRM()
                frm.Show()
            End If
            ' Refresh counts after form closes (handled by form events)
        Catch ex As Exception
            MessageBox.Show($"Unable to open Enrollment: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnReports_Click(sender As Object, e As EventArgs) Handles btnReports.Click
        Try
            Dim existing = Application.OpenForms.OfType(Of RegistrarReportsFRM)().FirstOrDefault()
            If existing IsNot Nothing Then
                existing.BringToFront()
            Else
                Dim frm As New RegistrarReportsFRM()
                frm.ShowDialog() ' Show as dialog as specified
            End If
        Catch ex As Exception
            MessageBox.Show($"Unable to open Reports: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===============================
    ' SUMMARY GROUP BUTTONS
    ' ===============================
    Private Sub btnOpenStudentInfo_Click(sender As Object, e As EventArgs)
        btnStudentInfo_Click(sender, e)
    End Sub

    Private Sub btnOpenCourse_Click(sender As Object, e As EventArgs)
        btnCourseSchedule_Click(sender, e)
    End Sub

    Private Sub btnOpenEnrollment_Click(sender As Object, e As EventArgs)
        btnEnrollment_Click(sender, e)
    End Sub

    ' ===============================
    ' LOGOUT
    ' ===============================
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        If MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                ' Clear UserSession
                UserSession.LoggedInUserID = 0
                UserSession.LoggedInFullName = String.Empty
                UserSession.LoggedInRole = String.Empty
                UserSession.LoggedInUsername = String.Empty

                ' Show Form1 and close current form
                Dim loginForm As New Form1()
                loginForm.Show()
                Me.Close()
            Catch ex As Exception
                MessageBox.Show($"Error during logout: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ' ===============================
    ' FORM CLOSING
    ' ===============================
    Private Sub RegistrarDashboardFRM_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Try
            ' Stop the timer to prevent errors after form closes
            If tmrClock IsNot Nothing Then
                tmrClock.Stop()
            End If
        Catch ex As Exception
            ' Ignore timer stopping errors
        End Try
    End Sub

End Class