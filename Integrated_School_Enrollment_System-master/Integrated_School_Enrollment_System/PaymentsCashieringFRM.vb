Imports MySql.Data.MySqlClient

Public Class PaymentsCashieringFRM
    Private connectionString As String = "Server=127.0.0.1;Port=3306;Database=school_db;Uid=root;Pwd=;SslMode=None;"
    Private currentStudentID As Integer = 0
    Private currentBillingID As Integer = 0

    Private Sub PaymentsCashieringFRM_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitializeControls()
        LoadPaymentRecords()
    End Sub

    Private Sub InitializeControls()
        ' Populate school year dropdown
        cmbSchoolYear.Items.Clear()
        cmbSchoolYear.Items.Add("2024-2025")
        cmbSchoolYear.Items.Add("2025-2026")
        cmbSchoolYear.Items.Add("2026-2027")
        cmbSchoolYear.SelectedIndex = 1

        ' Populate semester dropdown
        cmbSemester.Items.Clear()
        cmbSemester.Items.Add("1st Semester")
        cmbSemester.Items.Add("2nd Semester")
        cmbSemester.Items.Add("Summer")
        cmbSemester.SelectedIndex = 0

        ' Populate payment method dropdown
        cmbPaymentMethod.Items.Clear()
        cmbPaymentMethod.Items.Add("Cash")
        cmbPaymentMethod.Items.Add("GCash")
        cmbPaymentMethod.Items.Add("Bank")
        cmbPaymentMethod.SelectedIndex = 0

        ' Set DateTimePicker to today
        dtpPaymentDate.Value = DateTime.Now

        ' Set read-only properties
        txtStudentName.ReadOnly = True
        txtCourse.ReadOnly = True
        txtYearLevel.ReadOnly = True
        txtTotalBilling.ReadOnly = True
        txtCurrentBalance.ReadOnly = True
        txtNewBalance.ReadOnly = True
        txtOfficialReceiptNo.ReadOnly = True

        ' Generate automatic receipt number
        GenerateNextReceiptNumber()

        ' Configure DataGridView
        ConfigureDataGridView()
    End Sub

    Private Sub GenerateNextReceiptNumber()
        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                ' Get the highest OR number from payments table
                Dim query As String = "SELECT official_receipt_no FROM payments WHERE official_receipt_no LIKE 'OR-%' ORDER BY official_receipt_no DESC LIMIT 1"
                Using command As New MySqlCommand(query, connection)
                    Dim result As Object = command.ExecuteScalar()
                    
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                        Dim lastOR As String = result.ToString()
                        ' Extract numeric part and increment
                        Dim numericPart As String = lastOR.Substring(3) ' Remove "OR-"
                        Dim lastNumber As Integer
                        If Integer.TryParse(numericPart, lastNumber) Then
                            txtOfficialReceiptNo.Text = "OR-" & (lastNumber + 1).ToString("D5")
                        Else
                            txtOfficialReceiptNo.Text = "OR-10001" ' Fallback
                        End If
                    Else
                        txtOfficialReceiptNo.Text = "OR-10001" ' Starting number
                    End If
                End Using
            End Using
        Catch ex As Exception
            txtOfficialReceiptNo.Text = "OR-10001" ' Fallback on error
        End Try
    End Sub

    Private Sub ConfigureDataGridView()
        dgvPaymentRecords.ReadOnly = True
        dgvPaymentRecords.AllowUserToAddRows = False
        dgvPaymentRecords.AllowUserToDeleteRows = False
        dgvPaymentRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvPaymentRecords.MultiSelect = False
        dgvPaymentRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub

    Private Sub btnSearchStudent_Click(sender As Object, e As EventArgs) Handles btnSearchStudent.Click
        ' Validate school year and semester selection
        If cmbSchoolYear.SelectedIndex = -1 Then
            MessageBox.Show("Please select School Year and Semester first", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbSchoolYear.Focus()
            Return
        End If

        If cmbSemester.SelectedIndex = -1 Then
            MessageBox.Show("Please select School Year and Semester first", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbSemester.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(txtStudentID.Text) Then
            MessageBox.Show("Please enter a student ID", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtStudentID.Focus()
            Return
        End If

        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                ' Search for student by student_id
                Dim studentQuery As String = "SELECT s.student_id, s.student_number, s.first_name, s.last_name, s.year_level, c.course_name " &
                                           "FROM students s " &
                                           "LEFT JOIN courses c ON s.course_id = c.course_id " &
                                           "WHERE s.student_id = @student_id"

                Using studentCommand As New MySqlCommand(studentQuery, connection)
                    studentCommand.Parameters.AddWithValue("@student_id", Convert.ToInt32(txtStudentID.Text.Trim()))

                    Using reader As MySqlDataReader = studentCommand.ExecuteReader()
                        If reader.Read() Then
                            currentStudentID = Convert.ToInt32(reader("student_id"))
                            txtStudentName.Text = $"{reader("first_name")} {reader("last_name")}"
                            txtCourse.Text = If(IsDBNull(reader("course_name")), "Not Assigned", reader("course_name").ToString())
                            txtYearLevel.Text = reader("year_level").ToString()

                            reader.Close()

                            ' Load billing information
                            LoadBillingInformation()
                        Else
                            MessageBox.Show("Student not found", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            ClearAllFields()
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

    Private Sub LoadBillingInformation()
        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim billingQuery As String = "SELECT billing_id, total_amount, total_balance " &
                                            "FROM vw_student_balance " &
                                            "WHERE student_id = @student_id AND school_year = @school_year AND semester = @semester"

                Using billingCommand As New MySqlCommand(billingQuery, connection)
                    billingCommand.Parameters.AddWithValue("@student_id", Convert.ToInt32(txtStudentID.Text.Trim()))
                    billingCommand.Parameters.AddWithValue("@school_year", cmbSchoolYear.SelectedItem.ToString())
                    billingCommand.Parameters.AddWithValue("@semester", cmbSemester.SelectedItem.ToString())

                    Using reader As MySqlDataReader = billingCommand.ExecuteReader()
                        If reader.Read() Then
                            currentBillingID = Convert.ToInt32(reader("billing_id"))
                            txtTotalBilling.Text = Convert.ToDecimal(reader("total_amount")).ToString("F2")
                            txtCurrentBalance.Text = Convert.ToDecimal(reader("total_balance")).ToString("F2")
                        Else
                            MessageBox.Show("No billing record found for the selected period", "Billing Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            ClearBillingFields()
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

    Private Sub btnComputeBalance_Click(sender As Object, e As EventArgs) Handles btnComputeBalance.Click
        ' Validate current balance
        If String.IsNullOrWhiteSpace(txtCurrentBalance.Text) OrElse Not Decimal.TryParse(txtCurrentBalance.Text, Nothing) Then
            MessageBox.Show("Current balance is not valid", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Validate amount paid
        If String.IsNullOrWhiteSpace(txtAmountPaid.Text) OrElse Not Decimal.TryParse(txtAmountPaid.Text, Nothing) Then
            MessageBox.Show("Please enter a valid amount paid", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtAmountPaid.Focus()
            Return
        End If

        Dim currentBalance As Decimal = Convert.ToDecimal(txtCurrentBalance.Text)
        Dim amountPaid As Decimal = Convert.ToDecimal(txtAmountPaid.Text)

        ' Validate amount paid doesn't exceed current balance
        If amountPaid > currentBalance Then
            MessageBox.Show("Amount paid cannot exceed the current balance", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtAmountPaid.Focus()
            Return
        End If

        ' Calculate new balance
        Dim newBalance As Decimal = currentBalance - amountPaid
        txtNewBalance.Text = newBalance.ToString("F2")
    End Sub

    Private Sub btnSavePayment_Click(sender As Object, e As EventArgs) Handles btnSavePayment.Click
        ' Validate all required fields
        If Not ValidatePaymentFields() Then Return

        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                ' Check if OR number already exists
                Dim orCheckQuery As String = "SELECT COUNT(*) FROM payments WHERE official_receipt_no = @official_receipt_no"
                Using orCheckCommand As New MySqlCommand(orCheckQuery, connection)
                    orCheckCommand.Parameters.AddWithValue("@official_receipt_no", txtOfficialReceiptNo.Text.Trim())

                    Dim count As Integer = Convert.ToInt32(orCheckCommand.ExecuteScalar())
                    If count > 0 Then
                        MessageBox.Show("OR Number already exists", "Duplicate OR", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        txtOfficialReceiptNo.Focus()
                        Return
                    End If
                End Using

                ' Insert payment record
                Dim insertPaymentQuery As String = "INSERT INTO payments (billing_id, official_receipt_no, amount_paid, payment_date, payment_method, new_balance) " &
                                                 "VALUES (@billing_id, @official_receipt_no, @amount_paid, @payment_date, @payment_method, @new_balance)"

                Using insertCommand As New MySqlCommand(insertPaymentQuery, connection)
                    insertCommand.Parameters.AddWithValue("@billing_id", currentBillingID)
                    insertCommand.Parameters.AddWithValue("@official_receipt_no", txtOfficialReceiptNo.Text.Trim())
                    insertCommand.Parameters.AddWithValue("@amount_paid", Convert.ToDecimal(txtAmountPaid.Text))
                    insertCommand.Parameters.AddWithValue("@payment_date", dtpPaymentDate.Value)
                    insertCommand.Parameters.AddWithValue("@payment_method", cmbPaymentMethod.SelectedItem.ToString())
                    insertCommand.Parameters.AddWithValue("@new_balance", Convert.ToDecimal(txtNewBalance.Text))

                    insertCommand.ExecuteNonQuery()
                End Using

                ' Update billing balance
                Dim updateBillingQuery As String = "UPDATE billing SET total_balance = @new_balance WHERE billing_id = @billing_id"
                Using updateCommand As New MySqlCommand(updateBillingQuery, connection)
                    updateCommand.Parameters.AddWithValue("@new_balance", Convert.ToDecimal(txtNewBalance.Text))
                    updateCommand.Parameters.AddWithValue("@billing_id", currentBillingID)

                    updateCommand.ExecuteNonQuery()
                End Using

                ' Refresh current balance display
                txtCurrentBalance.Text = txtNewBalance.Text

                ' Show success message
                MessageBox.Show($"Payment recorded successfully. OR No: {txtOfficialReceiptNo.Text.Trim()}", "Payment Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Refresh payment records
                LoadPaymentRecords()

                ' Clear payment entry fields
                ClearPaymentEntryFields()

            End Using

        Catch ex As MySqlException
            MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ValidatePaymentFields() As Boolean
        If currentStudentID = 0 Then
            MessageBox.Show("Please search for a student first", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtStudentID.Focus()
            Return False
        End If

        If currentBillingID = 0 Then
            MessageBox.Show("No billing record found for this student", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        ' Receipt number is now automatically generated, no validation needed

        If String.IsNullOrWhiteSpace(txtAmountPaid.Text) OrElse Not Decimal.TryParse(txtAmountPaid.Text, Nothing) Then
            MessageBox.Show("Please enter a valid amount paid", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtAmountPaid.Focus()
            Return False
        End If

        If Convert.ToDecimal(txtAmountPaid.Text) <= 0 Then
            MessageBox.Show("Amount paid must be greater than zero", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtAmountPaid.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtNewBalance.Text) OrElse Not Decimal.TryParse(txtNewBalance.Text, Nothing) Then
            MessageBox.Show("Please compute the new balance first", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            btnComputeBalance.Focus()
            Return False
        End If

        If cmbPaymentMethod.SelectedIndex = -1 Then
            MessageBox.Show("Please select a payment method", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbPaymentMethod.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearAllFields()
    End Sub

    Private Sub ClearAllFields()
        ' Clear student and billing information
        txtStudentID.Clear()
        txtStudentName.Clear()
        txtCourse.Clear()
        txtYearLevel.Clear()
        txtTotalBilling.Clear()
        txtCurrentBalance.Clear()

        ' Clear payment entry
        ClearPaymentEntryFields()

        ' Reset dropdowns
        cmbSchoolYear.SelectedIndex = 1
        cmbSemester.SelectedIndex = 0
        cmbPaymentMethod.SelectedIndex = 0

        ' Reset date picker
        dtpPaymentDate.Value = DateTime.Now

        ' Clear stored variables
        currentStudentID = 0
        currentBillingID = 0
    End Sub

    Private Sub ClearPaymentEntryFields()
        GenerateNextReceiptNumber() ' Generate next receipt number
        txtAmountPaid.Clear()
        txtNewBalance.Clear()
    End Sub

    Private Sub ClearBillingFields()
        txtTotalBilling.Clear()
        txtCurrentBalance.Clear()
        currentBillingID = 0
    End Sub

    Private Sub LoadPaymentRecords()
        Try
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                Dim query As String = "SELECT p.official_receipt_no, s.student_id, CONCAT(s.first_name, ' ', s.last_name) AS student_name, " &
                                    "p.amount_paid, p.payment_date, p.payment_method, p.new_balance " &
                                    "FROM payments p " &
                                    "JOIN billing b ON b.billing_id = p.billing_id " &
                                    "JOIN enrollments e ON e.enrollment_id = b.enrollment_id " &
                                    "JOIN students s ON s.student_id = e.student_id " &
                                    "ORDER BY p.created_at DESC"

                Using command As New MySqlCommand(query, connection)
                    Using adapter As New MySqlDataAdapter(command)
                        Dim dataTable As New DataTable()
                        adapter.Fill(dataTable)

                        ' Map columns to DataGridView
                        dgvPaymentRecords.DataSource = dataTable

                        ' Set column headers
                        If dgvPaymentRecords.Columns.Count >= 7 Then
                            dgvPaymentRecords.Columns(0).HeaderText = "OR Number"
                            dgvPaymentRecords.Columns(1).HeaderText = "Student ID"
                            dgvPaymentRecords.Columns(2).HeaderText = "Student Name"
                            dgvPaymentRecords.Columns(3).HeaderText = "Amount Paid"
                            dgvPaymentRecords.Columns(4).HeaderText = "Payment Date"
                            dgvPaymentRecords.Columns(5).HeaderText = "Payment Method"
                            dgvPaymentRecords.Columns(6).HeaderText = "Remaining Balance"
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

    Private Sub txtAmountPaid_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtAmountPaid.KeyPress
        ' Allow only numbers, decimal point, and backspace
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "."c Then
            e.Handled = True
        End If

        ' Allow only one decimal point
        If e.KeyChar = "."c AndAlso txtAmountPaid.Text.Contains(".") Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtStudentID_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtStudentID.KeyPress
        ' Allow only numbers, hyphen, and backspace
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "-"c Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtOfficialReceiptNo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtOfficialReceiptNo.KeyPress
        ' Allow only numbers and backspace
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub
End Class