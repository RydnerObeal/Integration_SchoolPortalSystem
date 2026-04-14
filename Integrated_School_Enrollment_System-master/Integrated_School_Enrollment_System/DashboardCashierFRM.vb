Imports MySql.Data.MySqlClient
Imports System.Data

Public Class DashboardCashierFRM
    Private connectionString As String = "Server=127.0.0.1;Port=3306;Database=school_db;Uid=root;Pwd=;SslMode=None;"

    Public Sub New()
        InitializeComponent()
    End Sub

    ' ===============================
    ' FORM LOAD
    ' ===============================
    Private Sub DashboardCashierFRM_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' Display welcome message using UserSession
            If Not String.IsNullOrEmpty(UserSession.LoggedInFullName) Then
                lblWelcome.Text = $"Welcome, {UserSession.LoggedInFullName} ({UserSession.LoggedInRole})"
            Else
                lblWelcome.Text = "Welcome, Cashier"
            End If

            ' Configure timer for live clock
            tmrClock.Interval = 1000
            AddHandler tmrClock.Tick, AddressOf tmrClock_Tick
            tmrClock.Start()

            ' Configure DataGridView
            dgvTransactions.ReadOnly = True
            dgvTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvTransactions.AllowUserToAddRows = False
            dgvTransactions.AllowUserToDeleteRows = False

            ' Load data
            LoadSummary()
            LoadRecentTransactions()

        Catch ex As Exception
            MessageBox.Show($"Error loading dashboard: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===============================
    ' LIVE CLOCK TIMER
    ' ===============================
    Private Sub tmrClock_Tick(sender As Object, e As EventArgs) Handles tmrClock.Tick
        Try
            lblDateTime.Text = DateTime.Now.ToString("MMMM dd, yyyy HH:mm:ss")
        Catch ex As Exception
            ' Timer errors are non-critical, ignore them
        End Try
    End Sub

    ' ===============================
    ' LOAD SUMMARY
    ' ===============================
    Private Sub LoadSummary()
        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                ' Total active students
                Using cmd As New MySqlCommand("SELECT COUNT(*) FROM students WHERE status = 'Active'", connection)
                    Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                    lblTotalStudents.Text = "Total Students: " & count.ToString()
                End Using

                ' Total billing amount
                Using cmd As New MySqlCommand("SELECT IFNULL(SUM(total_amount), 0) FROM billing", connection)
                    Dim amount As Decimal = Convert.ToDecimal(cmd.ExecuteScalar())
                    lblTotalBilling.Text = "Total Billing: ₱" & amount.ToString("N2")
                End Using

                ' Total payments collected
                Using cmd As New MySqlCommand("SELECT IFNULL(SUM(amount_paid), 0) FROM payments", connection)
                    Dim amount As Decimal = Convert.ToDecimal(cmd.ExecuteScalar())
                    lblTotalPayments.Text = "Total Collected: ₱" & amount.ToString("N2")
                End Using

                ' Today's collection
                Using cmd As New MySqlCommand("SELECT IFNULL(SUM(amount_paid), 0) FROM payments WHERE DATE(payment_date) = CURDATE()", connection)
                    Dim amount As Decimal = Convert.ToDecimal(cmd.ExecuteScalar())
                    lblTodayCollection.Text = "Today's Collection: ₱" & amount.ToString("N2")
                End Using

            End Using
        Catch ex As Exception
            MessageBox.Show($"Error loading summary: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ' Set default values on error
            lblTotalStudents.Text = "Total Students: 0"
            lblTotalBilling.Text = "Total Billing: ₱0.00"
            lblTotalPayments.Text = "Total Collected: ₱0.00"
            lblTodayCollection.Text = "Today's Collection: ₱0.00"
        End Try
    End Sub

    ' ===============================
    ' LOAD RECENT TRANSACTIONS
    ' ===============================
    Private Sub LoadRecentTransactions()
        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim query As String = "SELECT p.official_receipt_no AS 'Receipt No.', " &
                                   "CONCAT(s.first_name, ' ', s.last_name) AS 'Student Name', " &
                                   "p.amount_paid AS 'Amount Paid', " &
                                   "p.payment_date AS 'Date' " &
                                   "FROM payments p " &
                                   "JOIN billing b ON b.billing_id = p.billing_id " &
                                   "JOIN enrollments e ON e.enrollment_id = b.enrollment_id " &
                                   "JOIN students s ON s.student_id = e.student_id " &
                                   "ORDER BY p.created_at DESC " &
                                   "LIMIT 20"

                Using cmd As New MySqlCommand(query, connection)
                    Using adapter As New MySqlDataAdapter(cmd)
                        Dim dataTable As New DataTable()
                        adapter.Fill(dataTable)
                        dgvTransactions.DataSource = dataTable
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show($"Error loading recent transactions: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            dgvTransactions.DataSource = Nothing
        End Try
    End Sub

    ' ===============================
    ' NAVIGATION BUTTONS
    ' ===============================
    Private Sub btnBilling_Click(sender As Object, e As EventArgs) Handles btnBilling.Click
        Try
            Dim existing = Application.OpenForms.OfType(Of BillingAssessmentFRM)().FirstOrDefault()
            If existing IsNot Nothing Then
                existing.BringToFront()
            Else
                Dim frm As New BillingAssessmentFRM()
                frm.Show()
            End If
            ' Refresh data after form closes
            LoadSummary()
            LoadRecentTransactions()
        Catch ex As Exception
            MessageBox.Show($"Unable to open Billing Assessment: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnPayments_Click(sender As Object, e As EventArgs) Handles btnPayments.Click
        Try
            Dim existing = Application.OpenForms.OfType(Of PaymentsCashieringFRM)().FirstOrDefault()
            If existing IsNot Nothing Then
                existing.BringToFront()
            Else
                Dim frm As New PaymentsCashieringFRM()
                frm.Show()
            End If
            ' Refresh data after form closes
            LoadSummary()
            LoadRecentTransactions()
        Catch ex As Exception
            MessageBox.Show($"Unable to open Payments: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnReports_Click(sender As Object, e As EventArgs) Handles btnReports.Click
        Try
            Dim existing = Application.OpenForms.OfType(Of CashierReportsFRM)().FirstOrDefault()
            If existing IsNot Nothing Then
                existing.BringToFront()
            Else
                Dim frm As New CashierReportsFRM()
                frm.ShowDialog() ' Show as dialog as specified
                ' Refresh data after dialog closes
                LoadSummary()
                LoadRecentTransactions()
            End If
        Catch ex As Exception
            MessageBox.Show($"Unable to open Reports: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ===============================
    ' LOGOUT
    ' ===============================
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        LogoutUser()
    End Sub

    Private Sub btnLogoutTop_Click(sender As Object, e As EventArgs) Handles btnLogoutTop.Click
        LogoutUser()
    End Sub

    Private Sub LogoutUser()
        If MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                ' Clear all UserSession variables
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
    Private Sub DashboardCashierFRM_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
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