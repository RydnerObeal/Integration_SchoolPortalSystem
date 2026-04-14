Imports MySql.Data.MySqlClient

Public Class Form1
    Private connectionString As String = "Server=127.0.0.1;Port=3306;Database=school_db;Uid=root;Pwd=;SslMode=None;"

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Mask password by default
        txtPassword.UseSystemPasswordChar = True
    End Sub

    Private Sub chkShowPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowPassword.CheckedChanged
        txtPassword.UseSystemPasswordChar = Not chkShowPassword.Checked
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtUsername.Clear()
        txtPassword.Clear()
        txtUsername.Focus()
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If String.IsNullOrWhiteSpace(txtUsername.Text) Then
            MessageBox.Show("Please enter username", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtUsername.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(txtPassword.Text) Then
            MessageBox.Show("Please enter password", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPassword.Focus()
            Return
        End If


        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim query As String = "SELECT user_id, student_id, full_name, username, role, status FROM users WHERE username=@username AND password=@password LIMIT 1"
                Using cmd As New MySqlCommand(query, connection)
                    cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim())
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text)

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If Not reader.Read() Then
                            MessageBox.Show("Invalid credentials", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Return
                        End If

                        Dim status As String = reader("status").ToString().Trim().ToUpperInvariant()
                        Dim role As String = reader("role").ToString().Trim()

                        If status = "PENDING" Then
                            MessageBox.Show("Your account is not yet verified by the admin", "Account Pending", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Return
                        End If

                        If status <> "VERIFIED" Then
                            MessageBox.Show("Account status invalid for login", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Return
                        End If

                        ' Save session
                        UserSession.LoggedInUserID = Convert.ToInt32(reader("user_id"))
                        UserSession.LoggedInFullName = reader("full_name").ToString()
                        UserSession.LoggedInRole = role
                        UserSession.LoggedInUsername = reader("username").ToString()

                        ' Open role-appropriate form
                        Select Case role
                            Case "Admin"
                                Dim adminFrm As New AccountManagementFRM()
                                adminFrm.Show()
                                Me.Hide()
                            Case "Registrar"
                                Dim regFrm As New RegistrarDashboardFRM()
                                regFrm.Show()
                                Me.Hide()
                            Case "Cashier"
                                Dim cashFrm As New DASHBOARDCASHIERfrm()
                                cashFrm.Show()
                                Me.Hide()
                            Case "Faculty"
                                ' Faculty may only access Grades & Announcements
                                Dim facultyFrm As New GradesAnnouncementsFRM()
                                facultyFrm.Show()
                                Me.Hide()
                            Case "Student"
                                MessageBox.Show("Please use the web portal to access your student account.", "Access Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                Return
                            Case Else
                                Dim dashFallback As New RegistrarDashboardFRM()
                                dashFallback.Show()
                                Me.Hide()
                        End Select
                    End Using
                End Using
            End Using
        Catch ex As MySqlException
            MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
