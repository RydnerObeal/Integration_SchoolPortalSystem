Imports MySql.Data.MySqlClient
Imports System.Diagnostics
Imports System.IO
Imports System.Text

Public Class AccountManagementFRM

    ' Added robust local options for common XAMPP/MySQL setups.
    Private connectionString As String = "Server=127.0.0.1;Port=3306;Database=school_db;Uid=root;Pwd=;Charset=utf8mb4;AllowPublicKeyRetrieval=True;SslMode=None;"

    Dim conn As New MySqlConnection("server=127.0.0.1;userid=root;password=;database=school_db;SslMode=None;")
    Friend WithEvents chkShowPassword As CheckBox

    ' ===============================
    ' LOAD USERS
    ' ===============================
    Private Sub LoadUsers()
        Try
            conn.Open()

            Dim query As String = "SELECT user_id, full_name, username, password, role, status FROM users"
            Dim cmd As New MySqlCommand(query, conn)
            Dim adapter As New MySqlDataAdapter(cmd)
            Dim dt As New DataTable()

            adapter.Fill(dt)

            dgvUsers.AutoGenerateColumns = False
            dgvUsers.DataSource = dt

            ' Highlight pending users
            For Each row As DataGridViewRow In dgvUsers.Rows
                If Not IsDBNull(row.Cells("ColStatus").Value) Then
                    If row.Cells("ColStatus").Value.ToString() = "PENDING" Then
                        row.DefaultCellStyle.BackColor = Color.LightYellow
                    End If
                End If
            Next

            conn.Close()

        Catch ex As Exception
            MessageBox.Show("Load error: " & ex.Message)
            conn.Close()
        End Try
    End Sub

    ' ===============================
    ' FORM LOAD
    ' ===============================
    Private Sub AccountManagementFRM_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' Mask password by default
        txtPassword.UseSystemPasswordChar = True

        ' Bind columns to database fields
        dgvUsers.AutoGenerateColumns = False

        ColUserId.DataPropertyName = "user_id"
        ColFullName.DataPropertyName = "full_name"
        ColUsername.DataPropertyName = "username"
        ColPassword.DataPropertyName = "password"
        ColRole.DataPropertyName = "role"
        ColStatus.DataPropertyName = "status"

        LoadUsers()
    End Sub

    ' ===============================
    ' PASSWORD SHOW/HIDE
    ' ===============================
    Private Sub chkShowPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowPassword.CheckedChanged
        txtPassword.UseSystemPasswordChar = Not chkShowPassword.Checked
    End Sub

    ' ===============================
    ' CLICK ROW → LOAD DATA
    ' ===============================
    Private Sub dgvUsers_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvUsers.CellClick

        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvUsers.Rows(e.RowIndex)

            txtUserID.Text = row.Cells("ColUserId").Value.ToString()
            txtFullName.Text = row.Cells("ColFullName").Value.ToString()
            txtUsername.Text = row.Cells("ColUsername").Value.ToString()
            txtPassword.Text = row.Cells("ColPassword").Value.ToString()
            cmbRole.Text = row.Cells("ColRole").Value.ToString()
            cmbStatus.Text = row.Cells("ColStatus").Value.ToString()
        End If

    End Sub

    ' ===============================
    ' ADD USER
    ' ===============================
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

        Try
            conn.Open()

            Dim query As String = "INSERT INTO users (full_name, username, password, role, status) VALUES (@fn, @un, @pw, @role, @status)"
            Dim cmd As New MySqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@fn", txtFullName.Text.Trim())
            cmd.Parameters.AddWithValue("@un", txtUsername.Text.Trim())
            cmd.Parameters.AddWithValue("@pw", txtPassword.Text.Trim())
            cmd.Parameters.AddWithValue("@role", cmbRole.Text)
            cmd.Parameters.AddWithValue("@status", cmbStatus.Text)

            cmd.ExecuteNonQuery()
            conn.Close()

            MessageBox.Show("User added successfully!")

            LoadUsers()
            ClearFields()

        Catch ex As Exception
            MessageBox.Show("Add error: " & ex.Message)
            conn.Close()
        End Try

    End Sub

    ' ===============================
    ' UPDATE USER
    ' ===============================
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        Try
            conn.Open()

            Dim query As String = "UPDATE users SET full_name=@fn, username=@un, password=@pw, role=@role, status=@status WHERE user_id=@id"
            Dim cmd As New MySqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@fn", txtFullName.Text.Trim())
            cmd.Parameters.AddWithValue("@un", txtUsername.Text.Trim())
            cmd.Parameters.AddWithValue("@pw", txtPassword.Text.Trim())
            cmd.Parameters.AddWithValue("@role", cmbRole.Text)
            cmd.Parameters.AddWithValue("@status", cmbStatus.Text)
            cmd.Parameters.AddWithValue("@id", txtUserID.Text)

            cmd.ExecuteNonQuery()
            conn.Close()

            MessageBox.Show("User updated!")

            LoadUsers()
            ClearFields()

        Catch ex As Exception
            MessageBox.Show("Update error: " & ex.Message)
            conn.Close()
        End Try

    End Sub

    ' ===============================
    ' DELETE USER
    ' ===============================
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

        If MessageBox.Show("Delete this user?", "Confirm", MessageBoxButtons.YesNo) = DialogResult.Yes Then

            Try
                conn.Open()

                Dim query As String = "DELETE FROM users WHERE user_id=@id"
                Dim cmd As New MySqlCommand(query, conn)

                cmd.Parameters.AddWithValue("@id", txtUserID.Text)

                cmd.ExecuteNonQuery()
                conn.Close()

                MessageBox.Show("User deleted!")

                LoadUsers()
                ClearFields()

            Catch ex As Exception
                MessageBox.Show("Delete error: " & ex.Message)
                conn.Close()
            End Try

        End If

    End Sub

    ' ===============================
    ' CLEAR
    ' ===============================
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearFields()
    End Sub

    Private Sub ClearFields()
        txtUserID.Clear()
        txtFullName.Clear()
        txtUsername.Clear()
        txtPassword.Clear()
        cmbRole.SelectedIndex = -1
        cmbStatus.SelectedIndex = -1
    End Sub

    ' ===============================
    ' REPORTS BUTTON → OPEN ADMIN REPORTS
    ' ===============================
    Private Sub btnReports_Click(sender As Object, e As EventArgs) Handles btnReports.Click
        Try
            Dim existing = Application.OpenForms.OfType(Of AdminReportsFRM)().FirstOrDefault()
            If existing IsNot Nothing Then
                existing.BringToFront()
            Else
                Dim frm As New AdminReportsFRM()
                frm.ShowDialog()
            End If
        Catch ex As Exception
            MessageBox.Show($"Unable to open Reports: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LogDbError(context As String, ex As MySqlException, Optional sql As String = Nothing)
        Try
            Dim logsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs")
            If Not Directory.Exists(logsDir) Then Directory.CreateDirectory(logsDir)
            Dim filePath = Path.Combine(logsDir, "db_errors.txt")
            Dim sb As New StringBuilder()
            sb.AppendLine("-----")
            sb.AppendLine($"Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}")
            sb.AppendLine($"Context: {context}")
            If Not String.IsNullOrWhiteSpace(sql) Then
                sb.AppendLine("SQL:")
                sb.AppendLine(sql)
            End If
            sb.AppendLine($"Error Number: {ex.Number}")
            sb.AppendLine($"Message: {ex.Message}")
            sb.AppendLine("StackTrace:")
            sb.AppendLine(ex.ToString())
            sb.AppendLine("-----")
            File.AppendAllText(filePath, sb.ToString())
        Catch
            ' Swallow logging exceptions to avoid hiding original error
        End Try
    End Sub

End Class