<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PaymentsCashieringFRM
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        lblTitle = New Label()
        Panel2 = New Panel()
        lblBillingInfoTitle = New Label()
        pnlBillingInfo = New Panel()
        txtCurrentBalance = New TextBox()
        txtTotalBilling = New TextBox()
        lblCurrentBalance = New Label()
        lblTotalBilling = New Label()
        cmbSchoolYear = New ComboBox()
        cmbSemester = New ComboBox()
        btnSearchStudent = New Button()
        txtYearLevel = New TextBox()
        txtCourse = New TextBox()
        txtStudentName = New TextBox()
        txtStudentID = New TextBox()
        lblYearLevel = New Label()
        Label7 = New Label()
        lblSemester = New Label()
        lblStudentName = New Label()
        lblCourse = New Label()
        lblStudentID = New Label()
        pnlPaymentEntry = New Panel()
        btnClear = New Button()
        btnSavePayment = New Button()
        btnComputeBalance = New Button()
        cmbPaymentMethod = New ComboBox()
        dtpPaymentDate = New DateTimePicker()
        txtNewBalance = New TextBox()
        txtAmountPaid = New TextBox()
        txtOfficialReceiptNo = New TextBox()
        lblNewBalance = New Label()
        lblPaymentMethod = New Label()
        lblPaymentDate = New Label()
        lblAmountPaid = New Label()
        lblOfficialReceipt = New Label()
        lblPaymentEntryTitle = New Label()
        pnlPaymentRecords = New Panel()
        dgvPaymentRecords = New DataGridView()
        lblPaymentRecordsTitle = New Label()
        pnlBillingInfo.SuspendLayout()
        pnlPaymentEntry.SuspendLayout()
        pnlPaymentRecords.SuspendLayout()
        CType(dgvPaymentRecords, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Lucida Bright", 22.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.Location = New Point(418, 30)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(416, 42)
        lblTitle.TabIndex = 1
        lblTitle.Text = "Payment / Cashiering"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Panel2.Location = New Point(-4, 0)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1183, 27)
        Panel2.TabIndex = 7
        ' 
        ' lblBillingInfoTitle
        ' 
        lblBillingInfoTitle.AutoSize = True
        lblBillingInfoTitle.Font = New Font("Lucida Bright", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblBillingInfoTitle.Location = New Point(20, 14)
        lblBillingInfoTitle.Name = "lblBillingInfoTitle"
        lblBillingInfoTitle.Size = New Size(379, 26)
        lblBillingInfoTitle.TabIndex = 60
        lblBillingInfoTitle.Text = "Student and Billing Information"
        ' 
        ' pnlBillingInfo
        ' 
        pnlBillingInfo.BackColor = SystemColors.ScrollBar
        pnlBillingInfo.Controls.Add(txtCurrentBalance)
        pnlBillingInfo.Controls.Add(txtTotalBilling)
        pnlBillingInfo.Controls.Add(lblCurrentBalance)
        pnlBillingInfo.Controls.Add(lblTotalBilling)
        pnlBillingInfo.Controls.Add(cmbSchoolYear)
        pnlBillingInfo.Controls.Add(cmbSemester)
        pnlBillingInfo.Controls.Add(btnSearchStudent)
        pnlBillingInfo.Controls.Add(txtYearLevel)
        pnlBillingInfo.Controls.Add(txtCourse)
        pnlBillingInfo.Controls.Add(txtStudentName)
        pnlBillingInfo.Controls.Add(txtStudentID)
        pnlBillingInfo.Controls.Add(lblYearLevel)
        pnlBillingInfo.Controls.Add(Label7)
        pnlBillingInfo.Controls.Add(lblSemester)
        pnlBillingInfo.Controls.Add(lblStudentName)
        pnlBillingInfo.Controls.Add(lblCourse)
        pnlBillingInfo.Controls.Add(lblStudentID)
        pnlBillingInfo.Controls.Add(lblBillingInfoTitle)
        pnlBillingInfo.Location = New Point(34, 90)
        pnlBillingInfo.Name = "pnlBillingInfo"
        pnlBillingInfo.Size = New Size(1102, 276)
        pnlBillingInfo.TabIndex = 61
        ' 
        ' txtCurrentBalance
        ' 
        txtCurrentBalance.Font = New Font("Segoe UI", 12F)
        txtCurrentBalance.Location = New Point(178, 214)
        txtCurrentBalance.Name = "txtCurrentBalance"
        txtCurrentBalance.ReadOnly = True
        txtCurrentBalance.Size = New Size(202, 34)
        txtCurrentBalance.TabIndex = 90
        ' 
        ' txtTotalBilling
        ' 
        txtTotalBilling.Font = New Font("Segoe UI", 12F)
        txtTotalBilling.Location = New Point(178, 165)
        txtTotalBilling.Name = "txtTotalBilling"
        txtTotalBilling.ReadOnly = True
        txtTotalBilling.Size = New Size(202, 34)
        txtTotalBilling.TabIndex = 89
        ' 
        ' lblCurrentBalance
        ' 
        lblCurrentBalance.AutoSize = True
        lblCurrentBalance.Font = New Font("Segoe UI", 12F)
        lblCurrentBalance.Location = New Point(20, 217)
        lblCurrentBalance.Name = "lblCurrentBalance"
        lblCurrentBalance.Size = New Size(152, 28)
        lblCurrentBalance.TabIndex = 88
        lblCurrentBalance.Text = "Current Balance:"
        ' 
        ' lblTotalBilling
        ' 
        lblTotalBilling.AutoSize = True
        lblTotalBilling.Font = New Font("Segoe UI", 12F)
        lblTotalBilling.Location = New Point(20, 168)
        lblTotalBilling.Name = "lblTotalBilling"
        lblTotalBilling.Size = New Size(117, 28)
        lblTotalBilling.TabIndex = 87
        lblTotalBilling.Text = "Total Billing:"
        ' 
        ' cmbSchoolYear
        ' 
        cmbSchoolYear.DropDownStyle = ComboBoxStyle.DropDownList
        cmbSchoolYear.Font = New Font("Segoe UI", 12F)
        cmbSchoolYear.FormattingEnabled = True
        cmbSchoolYear.Items.AddRange(New Object() {"2025-2026", "2026-2027", "2027-2028"})
        cmbSchoolYear.Location = New Point(793, 163)
        cmbSchoolYear.Name = "cmbSchoolYear"
        cmbSchoolYear.Size = New Size(249, 36)
        cmbSchoolYear.TabIndex = 86
        ' 
        ' cmbSemester
        ' 
        cmbSemester.DropDownStyle = ComboBoxStyle.DropDownList
        cmbSemester.Font = New Font("Segoe UI", 12F)
        cmbSemester.FormattingEnabled = True
        cmbSemester.Items.AddRange(New Object() {"1st Semester", "", "2nd Semester", "", "Summer"})
        cmbSemester.Location = New Point(793, 212)
        cmbSemester.Name = "cmbSemester"
        cmbSemester.Size = New Size(249, 36)
        cmbSemester.TabIndex = 85
        ' 
        ' btnSearchStudent
        ' 
        btnSearchStudent.BackColor = Color.DarkGreen
        btnSearchStudent.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSearchStudent.ForeColor = Color.White
        btnSearchStudent.Location = New Point(438, 69)
        btnSearchStudent.Name = "btnSearchStudent"
        btnSearchStudent.Size = New Size(94, 38)
        btnSearchStudent.TabIndex = 84
        btnSearchStudent.Text = "Search"
        btnSearchStudent.UseVisualStyleBackColor = False
        ' 
        ' txtYearLevel
        ' 
        txtYearLevel.Font = New Font("Segoe UI", 12F)
        txtYearLevel.Location = New Point(793, 115)
        txtYearLevel.Name = "txtYearLevel"
        txtYearLevel.ReadOnly = True
        txtYearLevel.Size = New Size(249, 34)
        txtYearLevel.TabIndex = 83
        ' 
        ' txtCourse
        ' 
        txtCourse.Font = New Font("Segoe UI", 12F)
        txtCourse.Location = New Point(793, 68)
        txtCourse.Name = "txtCourse"
        txtCourse.ReadOnly = True
        txtCourse.Size = New Size(249, 34)
        txtCourse.TabIndex = 82
        ' 
        ' txtStudentName
        ' 
        txtStudentName.Font = New Font("Segoe UI", 12F)
        txtStudentName.Location = New Point(178, 118)
        txtStudentName.Name = "txtStudentName"
        txtStudentName.ReadOnly = True
        txtStudentName.Size = New Size(299, 34)
        txtStudentName.TabIndex = 81
        ' 
        ' txtStudentID
        ' 
        txtStudentID.Font = New Font("Segoe UI", 12F)
        txtStudentID.Location = New Point(176, 71)
        txtStudentID.Name = "txtStudentID"
        txtStudentID.Size = New Size(256, 34)
        txtStudentID.TabIndex = 80
        ' 
        ' lblYearLevel
        ' 
        lblYearLevel.AutoSize = True
        lblYearLevel.Font = New Font("Segoe UI", 12F)
        lblYearLevel.Location = New Point(670, 118)
        lblYearLevel.Name = "lblYearLevel"
        lblYearLevel.Size = New Size(101, 28)
        lblYearLevel.TabIndex = 79
        lblYearLevel.Text = "Year Level:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 12F)
        Label7.Location = New Point(670, 166)
        Label7.Name = "Label7"
        Label7.Size = New Size(117, 28)
        Label7.TabIndex = 78
        Label7.Text = "School Year:"
        ' 
        ' lblSemester
        ' 
        lblSemester.AutoSize = True
        lblSemester.Font = New Font("Segoe UI", 12F)
        lblSemester.Location = New Point(670, 215)
        lblSemester.Name = "lblSemester"
        lblSemester.Size = New Size(96, 28)
        lblSemester.TabIndex = 77
        lblSemester.Text = "Semester:"
        ' 
        ' lblStudentName
        ' 
        lblStudentName.AutoSize = True
        lblStudentName.Font = New Font("Segoe UI", 12F)
        lblStudentName.Location = New Point(20, 121)
        lblStudentName.Name = "lblStudentName"
        lblStudentName.Size = New Size(141, 28)
        lblStudentName.TabIndex = 76
        lblStudentName.Text = "Student Name:"
        ' 
        ' lblCourse
        ' 
        lblCourse.AutoSize = True
        lblCourse.Font = New Font("Segoe UI", 12F)
        lblCourse.Location = New Point(670, 71)
        lblCourse.Name = "lblCourse"
        lblCourse.Size = New Size(76, 28)
        lblCourse.TabIndex = 75
        lblCourse.Text = "Course:"
        ' 
        ' lblStudentID
        ' 
        lblStudentID.AutoSize = True
        lblStudentID.Font = New Font("Segoe UI", 12F)
        lblStudentID.Location = New Point(20, 74)
        lblStudentID.Name = "lblStudentID"
        lblStudentID.Size = New Size(108, 28)
        lblStudentID.TabIndex = 74
        lblStudentID.Text = "Student ID:"
        ' 
        ' pnlPaymentEntry
        ' 
        pnlPaymentEntry.BackColor = SystemColors.ScrollBar
        pnlPaymentEntry.Controls.Add(btnClear)
        pnlPaymentEntry.Controls.Add(btnSavePayment)
        pnlPaymentEntry.Controls.Add(btnComputeBalance)
        pnlPaymentEntry.Controls.Add(cmbPaymentMethod)
        pnlPaymentEntry.Controls.Add(dtpPaymentDate)
        pnlPaymentEntry.Controls.Add(txtNewBalance)
        pnlPaymentEntry.Controls.Add(txtAmountPaid)
        pnlPaymentEntry.Controls.Add(txtOfficialReceiptNo)
        pnlPaymentEntry.Controls.Add(lblNewBalance)
        pnlPaymentEntry.Controls.Add(lblPaymentMethod)
        pnlPaymentEntry.Controls.Add(lblPaymentDate)
        pnlPaymentEntry.Controls.Add(lblAmountPaid)
        pnlPaymentEntry.Controls.Add(lblOfficialReceipt)
        pnlPaymentEntry.Controls.Add(lblPaymentEntryTitle)
        pnlPaymentEntry.Location = New Point(34, 387)
        pnlPaymentEntry.Name = "pnlPaymentEntry"
        pnlPaymentEntry.Size = New Size(1102, 267)
        pnlPaymentEntry.TabIndex = 62
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.Maroon
        btnClear.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnClear.ForeColor = Color.White
        btnClear.Location = New Point(953, 203)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(100, 47)
        btnClear.TabIndex = 101
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnSavePayment
        ' 
        btnSavePayment.BackColor = Color.Blue
        btnSavePayment.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnSavePayment.ForeColor = Color.White
        btnSavePayment.Location = New Point(750, 203)
        btnSavePayment.Name = "btnSavePayment"
        btnSavePayment.Size = New Size(197, 47)
        btnSavePayment.TabIndex = 99
        btnSavePayment.Text = "Save Payment"
        btnSavePayment.UseVisualStyleBackColor = False
        ' 
        ' btnComputeBalance
        ' 
        btnComputeBalance.BackColor = Color.DarkGoldenrod
        btnComputeBalance.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnComputeBalance.ForeColor = Color.White
        btnComputeBalance.Location = New Point(830, 150)
        btnComputeBalance.Name = "btnComputeBalance"
        btnComputeBalance.Size = New Size(223, 47)
        btnComputeBalance.TabIndex = 100
        btnComputeBalance.Text = "Compute Balance"
        btnComputeBalance.UseVisualStyleBackColor = False
        ' 
        ' cmbPaymentMethod
        ' 
        cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList
        cmbPaymentMethod.Font = New Font("Segoe UI", 12F)
        cmbPaymentMethod.FormattingEnabled = True
        cmbPaymentMethod.Items.AddRange(New Object() {"Cash", "", "GCash", "", "Bank"})
        cmbPaymentMethod.Location = New Point(219, 214)
        cmbPaymentMethod.Name = "cmbPaymentMethod"
        cmbPaymentMethod.Size = New Size(243, 36)
        cmbPaymentMethod.TabIndex = 98
        ' 
        ' dtpPaymentDate
        ' 
        dtpPaymentDate.Font = New Font("Segoe UI", 12F)
        dtpPaymentDate.Location = New Point(219, 117)
        dtpPaymentDate.Name = "dtpPaymentDate"
        dtpPaymentDate.Size = New Size(333, 34)
        dtpPaymentDate.TabIndex = 97
        ' 
        ' txtNewBalance
        ' 
        txtNewBalance.Enabled = False
        txtNewBalance.Font = New Font("Segoe UI", 12F)
        txtNewBalance.Location = New Point(810, 69)
        txtNewBalance.Name = "txtNewBalance"
        txtNewBalance.ReadOnly = True
        txtNewBalance.Size = New Size(243, 34)
        txtNewBalance.TabIndex = 96
        ' 
        ' txtAmountPaid
        ' 
        txtAmountPaid.Font = New Font("Segoe UI", 12F)
        txtAmountPaid.Location = New Point(219, 166)
        txtAmountPaid.Name = "txtAmountPaid"
        txtAmountPaid.Size = New Size(243, 34)
        txtAmountPaid.TabIndex = 95
        ' 
        ' txtOfficialReceiptNo
        ' 
        txtOfficialReceiptNo.Font = New Font("Segoe UI", 12F)
        txtOfficialReceiptNo.Location = New Point(219, 72)
        txtOfficialReceiptNo.Name = "txtOfficialReceiptNo"
        txtOfficialReceiptNo.Size = New Size(243, 34)
        txtOfficialReceiptNo.TabIndex = 94
        ' 
        ' lblNewBalance
        ' 
        lblNewBalance.AutoSize = True
        lblNewBalance.Font = New Font("Segoe UI", 12F)
        lblNewBalance.Location = New Point(678, 72)
        lblNewBalance.Name = "lblNewBalance"
        lblNewBalance.Size = New Size(126, 28)
        lblNewBalance.TabIndex = 93
        lblNewBalance.Text = "New Balance:"
        ' 
        ' lblPaymentMethod
        ' 
        lblPaymentMethod.AutoSize = True
        lblPaymentMethod.Font = New Font("Segoe UI", 12F)
        lblPaymentMethod.Location = New Point(31, 217)
        lblPaymentMethod.Name = "lblPaymentMethod"
        lblPaymentMethod.Size = New Size(166, 28)
        lblPaymentMethod.TabIndex = 92
        lblPaymentMethod.Text = "Payment Method:"
        ' 
        ' lblPaymentDate
        ' 
        lblPaymentDate.AutoSize = True
        lblPaymentDate.Font = New Font("Segoe UI", 12F)
        lblPaymentDate.Location = New Point(31, 122)
        lblPaymentDate.Name = "lblPaymentDate"
        lblPaymentDate.Size = New Size(137, 28)
        lblPaymentDate.TabIndex = 91
        lblPaymentDate.Text = "Payment Date:"
        ' 
        ' lblAmountPaid
        ' 
        lblAmountPaid.AutoSize = True
        lblAmountPaid.Font = New Font("Segoe UI", 12F)
        lblAmountPaid.Location = New Point(31, 169)
        lblAmountPaid.Name = "lblAmountPaid"
        lblAmountPaid.Size = New Size(129, 28)
        lblAmountPaid.TabIndex = 90
        lblAmountPaid.Text = "Amount Paid:"
        ' 
        ' lblOfficialReceipt
        ' 
        lblOfficialReceipt.AutoSize = True
        lblOfficialReceipt.Font = New Font("Segoe UI", 12F)
        lblOfficialReceipt.Location = New Point(31, 75)
        lblOfficialReceipt.Name = "lblOfficialReceipt"
        lblOfficialReceipt.Size = New Size(182, 28)
        lblOfficialReceipt.TabIndex = 89
        lblOfficialReceipt.Text = "Official Receipt No.:"
        ' 
        ' lblPaymentEntryTitle
        ' 
        lblPaymentEntryTitle.AutoSize = True
        lblPaymentEntryTitle.Font = New Font("Lucida Bright", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblPaymentEntryTitle.Location = New Point(20, 16)
        lblPaymentEntryTitle.Name = "lblPaymentEntryTitle"
        lblPaymentEntryTitle.Size = New Size(178, 26)
        lblPaymentEntryTitle.TabIndex = 61
        lblPaymentEntryTitle.Text = "Payment Entry"
        ' 
        ' pnlPaymentRecords
        ' 
        pnlPaymentRecords.BackColor = SystemColors.ScrollBar
        pnlPaymentRecords.Controls.Add(dgvPaymentRecords)
        pnlPaymentRecords.Controls.Add(lblPaymentRecordsTitle)
        pnlPaymentRecords.Location = New Point(34, 673)
        pnlPaymentRecords.Name = "pnlPaymentRecords"
        pnlPaymentRecords.Size = New Size(1102, 350)
        pnlPaymentRecords.TabIndex = 63
        ' 
        ' dgvPaymentRecords
        ' 
        dgvPaymentRecords.AllowUserToAddRows = False
        dgvPaymentRecords.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle1.BackColor = SystemColors.Control
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle1.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        dgvPaymentRecords.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvPaymentRecords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvPaymentRecords.Location = New Point(24, 61)
        dgvPaymentRecords.MultiSelect = False
        dgvPaymentRecords.Name = "dgvPaymentRecords"
        dgvPaymentRecords.ReadOnly = True
        dgvPaymentRecords.RowHeadersVisible = False
        dgvPaymentRecords.RowHeadersWidth = 51
        dgvPaymentRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvPaymentRecords.Size = New Size(1056, 267)
        dgvPaymentRecords.TabIndex = 63
        ' 
        ' lblPaymentRecordsTitle
        ' 
        lblPaymentRecordsTitle.AutoSize = True
        lblPaymentRecordsTitle.Font = New Font("Lucida Bright", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblPaymentRecordsTitle.Location = New Point(20, 15)
        lblPaymentRecordsTitle.Name = "lblPaymentRecordsTitle"
        lblPaymentRecordsTitle.Size = New Size(207, 26)
        lblPaymentRecordsTitle.TabIndex = 62
        lblPaymentRecordsTitle.Text = "Payment Records"
        ' 
        ' PaymentsCashieringFRM
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        AutoScroll = True
        ClientSize = New Size(1171, 1055)
        Controls.Add(pnlPaymentRecords)
        Controls.Add(pnlPaymentEntry)
        Controls.Add(pnlBillingInfo)
        Controls.Add(Panel2)
        Controls.Add(lblTitle)
        Name = "PaymentsCashieringFRM"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Payment / Cashiering "
        WindowState = FormWindowState.Maximized
        pnlBillingInfo.ResumeLayout(False)
        pnlBillingInfo.PerformLayout()
        pnlPaymentEntry.ResumeLayout(False)
        pnlPaymentEntry.PerformLayout()
        pnlPaymentRecords.ResumeLayout(False)
        pnlPaymentRecords.PerformLayout()
        CType(dgvPaymentRecords, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents lblBillingInfoTitle As Label
    Friend WithEvents pnlBillingInfo As Panel
    Friend WithEvents cmbSchoolYear As ComboBox
    Friend WithEvents cmbSemester As ComboBox
    Friend WithEvents btnSearchStudent As Button
    Friend WithEvents txtYearLevel As TextBox
    Friend WithEvents txtCourse As TextBox
    Friend WithEvents txtStudentName As TextBox
    Friend WithEvents txtStudentID As TextBox
    Friend WithEvents lblYearLevel As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents lblSemester As Label
    Friend WithEvents lblStudentName As Label
    Friend WithEvents lblCourse As Label
    Friend WithEvents lblStudentID As Label
    Friend WithEvents txtCurrentBalance As TextBox
    Friend WithEvents txtTotalBilling As TextBox
    Friend WithEvents lblCurrentBalance As Label
    Friend WithEvents lblTotalBilling As Label
    Friend WithEvents pnlPaymentEntry As Panel
    Friend WithEvents lblPaymentEntryTitle As Label
    Friend WithEvents lblNewBalance As Label
    Friend WithEvents lblPaymentMethod As Label
    Friend WithEvents lblPaymentDate As Label
    Friend WithEvents lblAmountPaid As Label
    Friend WithEvents lblOfficialReceipt As Label
    Friend WithEvents cmbPaymentMethod As ComboBox
    Friend WithEvents dtpPaymentDate As DateTimePicker
    Friend WithEvents txtNewBalance As TextBox
    Friend WithEvents txtAmountPaid As TextBox
    Friend WithEvents txtOfficialReceiptNo As TextBox
    Friend WithEvents btnClear As Button
    Friend WithEvents btnSavePayment As Button
    Friend WithEvents btnComputeBalance As Button
    Friend WithEvents pnlPaymentRecords As Panel
    Friend WithEvents lblPaymentRecordsTitle As Label
    Friend WithEvents dgvPaymentRecords As DataGridView
End Class
