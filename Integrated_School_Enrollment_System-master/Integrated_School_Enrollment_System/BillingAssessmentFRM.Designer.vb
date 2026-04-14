<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class BillingAssessmentFRM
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
        Panel2 = New Panel()
        Label1 = New Label()
        pnlStudentInfo = New Panel()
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
        lblSubjectTitle = New Label()
        pnlEnrolledSubjects = New Panel()
        dgvEnrolledSubjects = New DataGridView()
        lblEnrolledSubjectsTitle = New Label()
        lblBillingComputationTitle = New Label()
        lblTuitionFee = New Label()
        lblOtherFeeLabFee = New Label()
        lblMiscFee = New Label()
        Panel1 = New Panel()
        btnClear = New Button()
        btnSave = New Button()
        btnCompute = New Button()
        lblTotalBalance = New Label()
        lblTotalAmount = New Label()
        txtTotalBalance = New TextBox()
        txtTotalAmount = New TextBox()
        txtOtherFeeLabFee = New TextBox()
        txtMiscellaneousFee = New TextBox()
        txtTuitionFee = New TextBox()
        pnlStudentInfo.SuspendLayout()
        pnlEnrolledSubjects.SuspendLayout()
        CType(dgvEnrolledSubjects, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Panel2.Location = New Point(-2, -1)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1302, 28)
        Panel2.TabIndex = 7
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Lucida Bright", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(451, 30)
        Label1.Name = "Label1"
        Label1.Size = New Size(489, 45)
        Label1.TabIndex = 8
        Label1.Text = "Billing and Assessment"
        ' 
        ' pnlStudentInfo
        ' 
        pnlStudentInfo.BackColor = SystemColors.ScrollBar
        pnlStudentInfo.Controls.Add(cmbSchoolYear)
        pnlStudentInfo.Controls.Add(cmbSemester)
        pnlStudentInfo.Controls.Add(btnSearchStudent)
        pnlStudentInfo.Controls.Add(txtYearLevel)
        pnlStudentInfo.Controls.Add(txtCourse)
        pnlStudentInfo.Controls.Add(txtStudentName)
        pnlStudentInfo.Controls.Add(txtStudentID)
        pnlStudentInfo.Controls.Add(lblYearLevel)
        pnlStudentInfo.Controls.Add(Label7)
        pnlStudentInfo.Controls.Add(lblSemester)
        pnlStudentInfo.Controls.Add(lblStudentName)
        pnlStudentInfo.Controls.Add(lblCourse)
        pnlStudentInfo.Controls.Add(lblStudentID)
        pnlStudentInfo.Controls.Add(lblSubjectTitle)
        pnlStudentInfo.Location = New Point(65, 98)
        pnlStudentInfo.Name = "pnlStudentInfo"
        pnlStudentInfo.Size = New Size(1160, 236)
        pnlStudentInfo.TabIndex = 9
        ' 
        ' cmbSchoolYear
        ' 
        cmbSchoolYear.DropDownStyle = ComboBoxStyle.DropDownList
        cmbSchoolYear.Font = New Font("Segoe UI", 12F)
        cmbSchoolYear.ForeColor = SystemColors.ActiveCaptionText
        cmbSchoolYear.FormattingEnabled = True
        cmbSchoolYear.Items.AddRange(New Object() {"2025-2026", "2026-2027", "2027-2028"})
        cmbSchoolYear.Location = New Point(797, 170)
        cmbSchoolYear.Name = "cmbSchoolYear"
        cmbSchoolYear.Size = New Size(249, 36)
        cmbSchoolYear.TabIndex = 73
        ' 
        ' cmbSemester
        ' 
        cmbSemester.DropDownStyle = ComboBoxStyle.DropDownList
        cmbSemester.Font = New Font("Segoe UI", 12F)
        cmbSemester.FormattingEnabled = True
        cmbSemester.Items.AddRange(New Object() {"1st Semester", "", "2nd Semester", "", "Summer"})
        cmbSemester.Location = New Point(170, 173)
        cmbSemester.Name = "cmbSemester"
        cmbSemester.Size = New Size(249, 36)
        cmbSemester.TabIndex = 72
        ' 
        ' btnSearchStudent
        ' 
        btnSearchStudent.BackColor = Color.DarkGreen
        btnSearchStudent.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSearchStudent.ForeColor = Color.White
        btnSearchStudent.Location = New Point(441, 72)
        btnSearchStudent.Name = "btnSearchStudent"
        btnSearchStudent.Size = New Size(94, 38)
        btnSearchStudent.TabIndex = 71
        btnSearchStudent.Text = "Search"
        btnSearchStudent.UseVisualStyleBackColor = False
        ' 
        ' txtYearLevel
        ' 
        txtYearLevel.Font = New Font("Segoe UI", 12F)
        txtYearLevel.Location = New Point(797, 119)
        txtYearLevel.Name = "txtYearLevel"
        txtYearLevel.ReadOnly = True
        txtYearLevel.Size = New Size(327, 34)
        txtYearLevel.TabIndex = 70
        ' 
        ' txtCourse
        ' 
        txtCourse.Font = New Font("Segoe UI", 12F)
        txtCourse.Location = New Point(797, 74)
        txtCourse.Name = "txtCourse"
        txtCourse.ReadOnly = True
        txtCourse.Size = New Size(327, 34)
        txtCourse.TabIndex = 69
        ' 
        ' txtStudentName
        ' 
        txtStudentName.Font = New Font("Segoe UI", 12F)
        txtStudentName.Location = New Point(170, 119)
        txtStudentName.Name = "txtStudentName"
        txtStudentName.ReadOnly = True
        txtStudentName.Size = New Size(327, 34)
        txtStudentName.TabIndex = 68
        ' 
        ' txtStudentID
        ' 
        txtStudentID.Font = New Font("Segoe UI", 12F)
        txtStudentID.Location = New Point(170, 74)
        txtStudentID.Name = "txtStudentID"
        txtStudentID.Size = New Size(256, 34)
        txtStudentID.TabIndex = 67
        ' 
        ' lblYearLevel
        ' 
        lblYearLevel.AutoSize = True
        lblYearLevel.Font = New Font("Segoe UI", 12F)
        lblYearLevel.Location = New Point(674, 122)
        lblYearLevel.Name = "lblYearLevel"
        lblYearLevel.Size = New Size(101, 28)
        lblYearLevel.TabIndex = 66
        lblYearLevel.Text = "Year Level:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 12F)
        Label7.Location = New Point(674, 173)
        Label7.Name = "Label7"
        Label7.Size = New Size(117, 28)
        Label7.TabIndex = 65
        Label7.Text = "School Year:"
        ' 
        ' lblSemester
        ' 
        lblSemester.AutoSize = True
        lblSemester.Font = New Font("Segoe UI", 12F)
        lblSemester.Location = New Point(23, 173)
        lblSemester.Name = "lblSemester"
        lblSemester.Size = New Size(96, 28)
        lblSemester.TabIndex = 64
        lblSemester.Text = "Semester:"
        ' 
        ' lblStudentName
        ' 
        lblStudentName.AutoSize = True
        lblStudentName.Font = New Font("Segoe UI", 12F)
        lblStudentName.Location = New Point(23, 122)
        lblStudentName.Name = "lblStudentName"
        lblStudentName.Size = New Size(141, 28)
        lblStudentName.TabIndex = 62
        lblStudentName.Text = "Student Name:"
        ' 
        ' lblCourse
        ' 
        lblCourse.AutoSize = True
        lblCourse.Font = New Font("Segoe UI", 12F)
        lblCourse.Location = New Point(674, 77)
        lblCourse.Name = "lblCourse"
        lblCourse.Size = New Size(76, 28)
        lblCourse.TabIndex = 61
        lblCourse.Text = "Course:"
        ' 
        ' lblStudentID
        ' 
        lblStudentID.AutoSize = True
        lblStudentID.Font = New Font("Segoe UI", 12F)
        lblStudentID.Location = New Point(23, 77)
        lblStudentID.Name = "lblStudentID"
        lblStudentID.Size = New Size(108, 28)
        lblStudentID.TabIndex = 60
        lblStudentID.Text = "Student ID:"
        ' 
        ' lblSubjectTitle
        ' 
        lblSubjectTitle.AutoSize = True
        lblSubjectTitle.Font = New Font("Lucida Bright", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblSubjectTitle.Location = New Point(23, 16)
        lblSubjectTitle.Name = "lblSubjectTitle"
        lblSubjectTitle.Size = New Size(247, 26)
        lblSubjectTitle.TabIndex = 59
        lblSubjectTitle.Text = "Student Information"
        ' 
        ' pnlEnrolledSubjects
        ' 
        pnlEnrolledSubjects.BackColor = SystemColors.ScrollBar
        pnlEnrolledSubjects.Controls.Add(dgvEnrolledSubjects)
        pnlEnrolledSubjects.Controls.Add(lblEnrolledSubjectsTitle)
        pnlEnrolledSubjects.Location = New Point(29, 354)
        pnlEnrolledSubjects.Name = "pnlEnrolledSubjects"
        pnlEnrolledSubjects.Size = New Size(811, 475)
        pnlEnrolledSubjects.TabIndex = 10
        ' 
        ' dgvEnrolledSubjects
        ' 
        dgvEnrolledSubjects.AllowUserToAddRows = False
        dgvEnrolledSubjects.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle1.BackColor = SystemColors.Control
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle1.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        dgvEnrolledSubjects.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvEnrolledSubjects.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvEnrolledSubjects.Location = New Point(31, 65)
        dgvEnrolledSubjects.MultiSelect = False
        dgvEnrolledSubjects.Name = "dgvEnrolledSubjects"
        dgvEnrolledSubjects.ReadOnly = True
        dgvEnrolledSubjects.RowHeadersVisible = False
        dgvEnrolledSubjects.RowHeadersWidth = 51
        dgvEnrolledSubjects.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvEnrolledSubjects.Size = New Size(755, 390)
        dgvEnrolledSubjects.TabIndex = 61
        ' 
        ' lblEnrolledSubjectsTitle
        ' 
        lblEnrolledSubjectsTitle.AutoSize = True
        lblEnrolledSubjectsTitle.Font = New Font("Lucida Bright", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblEnrolledSubjectsTitle.Location = New Point(312, 20)
        lblEnrolledSubjectsTitle.Name = "lblEnrolledSubjectsTitle"
        lblEnrolledSubjectsTitle.Size = New Size(210, 26)
        lblEnrolledSubjectsTitle.TabIndex = 60
        lblEnrolledSubjectsTitle.Text = "Enrolled Subjects"
        ' 
        ' lblBillingComputationTitle
        ' 
        lblBillingComputationTitle.AutoSize = True
        lblBillingComputationTitle.Font = New Font("Lucida Bright", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblBillingComputationTitle.Location = New Point(83, 21)
        lblBillingComputationTitle.Name = "lblBillingComputationTitle"
        lblBillingComputationTitle.Size = New Size(244, 26)
        lblBillingComputationTitle.TabIndex = 62
        lblBillingComputationTitle.Text = "Billing Computation"
        ' 
        ' lblTuitionFee
        ' 
        lblTuitionFee.AutoSize = True
        lblTuitionFee.Font = New Font("Segoe UI", 12F)
        lblTuitionFee.Location = New Point(25, 79)
        lblTuitionFee.Name = "lblTuitionFee"
        lblTuitionFee.Size = New Size(112, 28)
        lblTuitionFee.TabIndex = 63
        lblTuitionFee.Text = "Tuition Fee:"
        ' 
        ' lblOtherFeeLabFee
        ' 
        lblOtherFeeLabFee.AutoSize = True
        lblOtherFeeLabFee.Font = New Font("Segoe UI", 12F)
        lblOtherFeeLabFee.Location = New Point(25, 179)
        lblOtherFeeLabFee.Name = "lblOtherFeeLabFee"
        lblOtherFeeLabFee.Size = New Size(175, 28)
        lblOtherFeeLabFee.TabIndex = 64
        lblOtherFeeLabFee.Text = "Other Fee/Lab Fee:"
        ' 
        ' lblMiscFee
        ' 
        lblMiscFee.AutoSize = True
        lblMiscFee.Font = New Font("Segoe UI", 12F)
        lblMiscFee.Location = New Point(25, 126)
        lblMiscFee.Name = "lblMiscFee"
        lblMiscFee.Size = New Size(173, 28)
        lblMiscFee.TabIndex = 65
        lblMiscFee.Text = "Miscellaneous Fee:"
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = SystemColors.ScrollBar
        Panel1.Controls.Add(btnClear)
        Panel1.Controls.Add(btnSave)
        Panel1.Controls.Add(btnCompute)
        Panel1.Controls.Add(lblTotalBalance)
        Panel1.Controls.Add(lblTotalAmount)
        Panel1.Controls.Add(txtTotalBalance)
        Panel1.Controls.Add(txtTotalAmount)
        Panel1.Controls.Add(txtOtherFeeLabFee)
        Panel1.Controls.Add(txtMiscellaneousFee)
        Panel1.Controls.Add(txtTuitionFee)
        Panel1.Controls.Add(lblBillingComputationTitle)
        Panel1.Controls.Add(lblMiscFee)
        Panel1.Controls.Add(lblTuitionFee)
        Panel1.Controls.Add(lblOtherFeeLabFee)
        Panel1.Location = New Point(862, 353)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(408, 476)
        Panel1.TabIndex = 66
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.DarkRed
        btnClear.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnClear.ForeColor = Color.White
        btnClear.Location = New Point(275, 407)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(94, 49)
        btnClear.TabIndex = 75
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnSave
        ' 
        btnSave.BackColor = Color.DarkBlue
        btnSave.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnSave.ForeColor = Color.White
        btnSave.Location = New Point(181, 407)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(88, 49)
        btnSave.TabIndex = 74
        btnSave.Text = "Save"
        btnSave.UseVisualStyleBackColor = False
        ' 
        ' btnCompute
        ' 
        btnCompute.BackColor = Color.DarkGreen
        btnCompute.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnCompute.ForeColor = Color.White
        btnCompute.Location = New Point(41, 407)
        btnCompute.Name = "btnCompute"
        btnCompute.Size = New Size(134, 49)
        btnCompute.TabIndex = 73
        btnCompute.Text = "Compute"
        btnCompute.UseVisualStyleBackColor = False
        ' 
        ' lblTotalBalance
        ' 
        lblTotalBalance.AutoSize = True
        lblTotalBalance.Font = New Font("Segoe UI", 12F)
        lblTotalBalance.Location = New Point(25, 330)
        lblTotalBalance.Name = "lblTotalBalance"
        lblTotalBalance.Size = New Size(129, 28)
        lblTotalBalance.TabIndex = 72
        lblTotalBalance.Text = "Total Balance:"
        ' 
        ' lblTotalAmount
        ' 
        lblTotalAmount.AutoSize = True
        lblTotalAmount.Font = New Font("Segoe UI", 12F)
        lblTotalAmount.Location = New Point(25, 280)
        lblTotalAmount.Name = "lblTotalAmount"
        lblTotalAmount.Size = New Size(134, 28)
        lblTotalAmount.TabIndex = 71
        lblTotalAmount.Text = "Total Amount:"
        ' 
        ' txtTotalBalance
        ' 
        txtTotalBalance.Font = New Font("Segoe UI", 12F)
        txtTotalBalance.Location = New Point(171, 327)
        txtTotalBalance.Name = "txtTotalBalance"
        txtTotalBalance.ReadOnly = True
        txtTotalBalance.Size = New Size(216, 34)
        txtTotalBalance.TabIndex = 70
        ' 
        ' txtTotalAmount
        ' 
        txtTotalAmount.Font = New Font("Segoe UI", 12F)
        txtTotalAmount.Location = New Point(171, 277)
        txtTotalAmount.Name = "txtTotalAmount"
        txtTotalAmount.ReadOnly = True
        txtTotalAmount.Size = New Size(216, 34)
        txtTotalAmount.TabIndex = 69
        ' 
        ' txtOtherFeeLabFee
        ' 
        txtOtherFeeLabFee.Font = New Font("Segoe UI", 12F)
        txtOtherFeeLabFee.Location = New Point(204, 173)
        txtOtherFeeLabFee.Name = "txtOtherFeeLabFee"
        txtOtherFeeLabFee.Size = New Size(183, 34)
        txtOtherFeeLabFee.TabIndex = 68
        ' 
        ' txtMiscellaneousFee
        ' 
        txtMiscellaneousFee.Font = New Font("Segoe UI", 12F)
        txtMiscellaneousFee.Location = New Point(204, 123)
        txtMiscellaneousFee.Name = "txtMiscellaneousFee"
        txtMiscellaneousFee.Size = New Size(183, 34)
        txtMiscellaneousFee.TabIndex = 67
        ' 
        ' txtTuitionFee
        ' 
        txtTuitionFee.Font = New Font("Segoe UI", 12F)
        txtTuitionFee.Location = New Point(171, 73)
        txtTuitionFee.Name = "txtTuitionFee"
        txtTuitionFee.Size = New Size(216, 34)
        txtTuitionFee.TabIndex = 66
        ' 
        ' BillingAssessmentFRM
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        AutoScroll = True
        ClientSize = New Size(1299, 853)
        Controls.Add(Panel1)
        Controls.Add(pnlEnrolledSubjects)
        Controls.Add(pnlStudentInfo)
        Controls.Add(Label1)
        Controls.Add(Panel2)
        Name = "BillingAssessmentFRM"
        StartPosition = FormStartPosition.CenterScreen
        Text = "x"
        WindowState = FormWindowState.Maximized
        pnlStudentInfo.ResumeLayout(False)
        pnlStudentInfo.PerformLayout()
        pnlEnrolledSubjects.ResumeLayout(False)
        pnlEnrolledSubjects.PerformLayout()
        CType(dgvEnrolledSubjects, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents pnlStudentInfo As Panel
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
    Friend WithEvents lblSubjectTitle As Label
    Friend WithEvents pnlEnrolledSubjects As Panel
    Friend WithEvents dgvEnrolledSubjects As DataGridView
    Friend WithEvents lblEnrolledSubjectsTitle As Label
    Friend WithEvents lblBillingComputationTitle As Label
    Friend WithEvents lblMiscFee As Label
    Friend WithEvents lblOtherFeeLabFee As Label
    Friend WithEvents lblTuitionFee As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents txtOtherFeeLabFee As TextBox
    Friend WithEvents txtMiscellaneousFee As TextBox
    Friend WithEvents txtTuitionFee As TextBox
    Friend WithEvents lblTotalBalance As Label
    Friend WithEvents lblTotalAmount As Label
    Friend WithEvents txtTotalBalance As TextBox
    Friend WithEvents txtTotalAmount As TextBox
    Friend WithEvents btnClear As Button
    Friend WithEvents btnSave As Button
    Friend WithEvents btnCompute As Button
End Class
