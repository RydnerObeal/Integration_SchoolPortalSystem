<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EnrollmentFRM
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
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Label1 = New Label()
        Panel2 = New Panel()
        pnlStudentInfo = New Panel()
        cmbApprovalStatus = New ComboBox()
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
        lblStatus = New Label()
        lblStudentName = New Label()
        lblCourse = New Label()
        lblStudentID = New Label()
        lblSubjectTitle = New Label()
        pnlSubjects = New Panel()
        btnRemoveSubject = New Button()
        btnAddSubject = New Button()
        txtTotalUnits = New TextBox()
        lblTotalUnits = New Label()
        dgvSelectedSubjects = New DataGridView()
        lblSelectedSubjects = New Label()
        lblAvailableSubjects = New Label()
        dgvAvailableSubjects = New DataGridView()
        Panel1 = New Panel()
        btnClear = New Button()
        btnSaveEnrollment = New Button()
        btnApprove = New Button()
        btnValidate = New Button()
        txtValidationResult = New TextBox()
        lblValidationResult = New Label()
        pnlStudentInfo.SuspendLayout()
        pnlSubjects.SuspendLayout()
        CType(dgvSelectedSubjects, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvAvailableSubjects, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Lucida Bright", 24F, FontStyle.Bold)
        Label1.Location = New Point(624, 30)
        Label1.Name = "Label1"
        Label1.Size = New Size(472, 45)
        Label1.TabIndex = 1
        Label1.Text = "Enrollment Processing"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Panel2.Location = New Point(-2, 0)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1671, 27)
        Panel2.TabIndex = 7
        ' 
        ' pnlStudentInfo
        ' 
        pnlStudentInfo.BackColor = SystemColors.ScrollBar
        pnlStudentInfo.Controls.Add(cmbApprovalStatus)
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
        pnlStudentInfo.Controls.Add(lblStatus)
        pnlStudentInfo.Controls.Add(lblStudentName)
        pnlStudentInfo.Controls.Add(lblCourse)
        pnlStudentInfo.Controls.Add(lblStudentID)
        pnlStudentInfo.Controls.Add(lblSubjectTitle)
        pnlStudentInfo.Location = New Point(281, 93)
        pnlStudentInfo.Name = "pnlStudentInfo"
        pnlStudentInfo.Size = New Size(1075, 264)
        pnlStudentInfo.TabIndex = 8
        ' 
        ' cmbApprovalStatus
        ' 
        cmbApprovalStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cmbApprovalStatus.Font = New Font("Segoe UI", 12F)
        cmbApprovalStatus.FormattingEnabled = True
        cmbApprovalStatus.Items.AddRange(New Object() {"Pending", "Approved", "Rejected"})
        cmbApprovalStatus.Location = New Point(797, 164)
        cmbApprovalStatus.Name = "cmbApprovalStatus"
        cmbApprovalStatus.Size = New Size(249, 36)
        cmbApprovalStatus.TabIndex = 74
        ' 
        ' cmbSchoolYear
        ' 
        cmbSchoolYear.DropDownStyle = ComboBoxStyle.DropDownList
        cmbSchoolYear.Font = New Font("Segoe UI", 12F)
        cmbSchoolYear.FormattingEnabled = True
        cmbSchoolYear.Items.AddRange(New Object() {"2025-2026", "2026-2027", "2027-2028"})
        cmbSchoolYear.Location = New Point(797, 117)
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
        cmbSemester.Location = New Point(797, 69)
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
        btnSearchStudent.Size = New Size(108, 38)
        btnSearchStudent.TabIndex = 71
        btnSearchStudent.Text = "Search"
        btnSearchStudent.UseVisualStyleBackColor = False
        ' 
        ' txtYearLevel
        ' 
        txtYearLevel.Font = New Font("Segoe UI", 12F)
        txtYearLevel.Location = New Point(170, 210)
        txtYearLevel.Name = "txtYearLevel"
        txtYearLevel.ReadOnly = True
        txtYearLevel.Size = New Size(256, 34)
        txtYearLevel.TabIndex = 70
        ' 
        ' txtCourse
        ' 
        txtCourse.Font = New Font("Segoe UI", 12F)
        txtCourse.Location = New Point(170, 164)
        txtCourse.Name = "txtCourse"
        txtCourse.ReadOnly = True
        txtCourse.Size = New Size(256, 34)
        txtCourse.TabIndex = 69
        ' 
        ' txtStudentName
        ' 
        txtStudentName.Font = New Font("Segoe UI", 12F)
        txtStudentName.Location = New Point(170, 119)
        txtStudentName.Name = "txtStudentName"
        txtStudentName.ReadOnly = True
        txtStudentName.Size = New Size(256, 34)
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
        lblYearLevel.Location = New Point(23, 210)
        lblYearLevel.Name = "lblYearLevel"
        lblYearLevel.Size = New Size(101, 28)
        lblYearLevel.TabIndex = 66
        lblYearLevel.Text = "Year Level:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 12F)
        Label7.Location = New Point(674, 119)
        Label7.Name = "Label7"
        Label7.Size = New Size(117, 28)
        Label7.TabIndex = 65
        Label7.Text = "School Year:"
        ' 
        ' lblSemester
        ' 
        lblSemester.AutoSize = True
        lblSemester.Font = New Font("Segoe UI", 12F)
        lblSemester.Location = New Point(674, 74)
        lblSemester.Name = "lblSemester"
        lblSemester.Size = New Size(96, 28)
        lblSemester.TabIndex = 64
        lblSemester.Text = "Semester:"
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Font = New Font("Segoe UI", 12F)
        lblStatus.Location = New Point(674, 167)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(69, 28)
        lblStatus.TabIndex = 63
        lblStatus.Text = "Status:"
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
        lblCourse.Location = New Point(23, 167)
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
        ' pnlSubjects
        ' 
        pnlSubjects.BackColor = SystemColors.ScrollBar
        pnlSubjects.Controls.Add(btnRemoveSubject)
        pnlSubjects.Controls.Add(btnAddSubject)
        pnlSubjects.Controls.Add(txtTotalUnits)
        pnlSubjects.Controls.Add(lblTotalUnits)
        pnlSubjects.Controls.Add(dgvSelectedSubjects)
        pnlSubjects.Controls.Add(lblSelectedSubjects)
        pnlSubjects.Controls.Add(lblAvailableSubjects)
        pnlSubjects.Controls.Add(dgvAvailableSubjects)
        pnlSubjects.Location = New Point(28, 377)
        pnlSubjects.Name = "pnlSubjects"
        pnlSubjects.Size = New Size(1606, 490)
        pnlSubjects.TabIndex = 9
        ' 
        ' btnRemoveSubject
        ' 
        btnRemoveSubject.BackColor = Color.Red
        btnRemoveSubject.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnRemoveSubject.ForeColor = Color.White
        btnRemoveSubject.Location = New Point(1134, 357)
        btnRemoveSubject.Name = "btnRemoveSubject"
        btnRemoveSubject.Size = New Size(212, 49)
        btnRemoveSubject.TabIndex = 8
        btnRemoveSubject.Text = "Remove Subject"
        btnRemoveSubject.UseVisualStyleBackColor = False
        ' 
        ' btnAddSubject
        ' 
        btnAddSubject.BackColor = Color.Green
        btnAddSubject.Font = New Font("Segoe UI Semibold", 14F, FontStyle.Bold)
        btnAddSubject.ForeColor = Color.White
        btnAddSubject.Location = New Point(423, 357)
        btnAddSubject.Name = "btnAddSubject"
        btnAddSubject.Size = New Size(175, 49)
        btnAddSubject.TabIndex = 7
        btnAddSubject.Text = "Add Subject"
        btnAddSubject.UseVisualStyleBackColor = False
        ' 
        ' txtTotalUnits
        ' 
        txtTotalUnits.Font = New Font("Segoe UI", 12F)
        txtTotalUnits.Location = New Point(173, 430)
        txtTotalUnits.Name = "txtTotalUnits"
        txtTotalUnits.ReadOnly = True
        txtTotalUnits.Size = New Size(139, 34)
        txtTotalUnits.TabIndex = 6
        txtTotalUnits.TextAlign = HorizontalAlignment.Center
        ' 
        ' lblTotalUnits
        ' 
        lblTotalUnits.AutoSize = True
        lblTotalUnits.Font = New Font("Segoe UI", 12F)
        lblTotalUnits.Location = New Point(59, 433)
        lblTotalUnits.Name = "lblTotalUnits"
        lblTotalUnits.Size = New Size(108, 28)
        lblTotalUnits.TabIndex = 5
        lblTotalUnits.Text = "Total Units:"
        ' 
        ' dgvSelectedSubjects
        ' 
        dgvSelectedSubjects.AllowUserToAddRows = False
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle1.BackColor = SystemColors.Control
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle1.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        dgvSelectedSubjects.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvSelectedSubjects.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle2.BackColor = SystemColors.Window
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle2.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        dgvSelectedSubjects.DefaultCellStyle = DataGridViewCellStyle2
        dgvSelectedSubjects.Location = New Point(943, 75)
        dgvSelectedSubjects.MultiSelect = False
        dgvSelectedSubjects.Name = "dgvSelectedSubjects"
        dgvSelectedSubjects.ReadOnly = True
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = SystemColors.Control
        DataGridViewCellStyle3.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle3.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.True
        dgvSelectedSubjects.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        dgvSelectedSubjects.RowHeadersVisible = False
        dgvSelectedSubjects.RowHeadersWidth = 51
        dgvSelectedSubjects.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvSelectedSubjects.Size = New Size(639, 261)
        dgvSelectedSubjects.TabIndex = 4
        ' 
        ' lblSelectedSubjects
        ' 
        lblSelectedSubjects.AutoSize = True
        lblSelectedSubjects.Font = New Font("Lucida Bright", 14F)
        lblSelectedSubjects.Location = New Point(1148, 32)
        lblSelectedSubjects.Name = "lblSelectedSubjects"
        lblSelectedSubjects.Size = New Size(210, 28)
        lblSelectedSubjects.TabIndex = 3
        lblSelectedSubjects.Text = "Selected Subjects"
        ' 
        ' lblAvailableSubjects
        ' 
        lblAvailableSubjects.AutoSize = True
        lblAvailableSubjects.Font = New Font("Lucida Bright", 14F)
        lblAvailableSubjects.Location = New Point(410, 32)
        lblAvailableSubjects.Name = "lblAvailableSubjects"
        lblAvailableSubjects.Size = New Size(224, 28)
        lblAvailableSubjects.TabIndex = 2
        lblAvailableSubjects.Text = "Available Subjects"
        ' 
        ' dgvAvailableSubjects
        ' 
        dgvAvailableSubjects.AllowUserToAddRows = False
        DataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle4.BackColor = SystemColors.Control
        DataGridViewCellStyle4.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle4.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = DataGridViewTriState.True
        dgvAvailableSubjects.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle4
        dgvAvailableSubjects.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle5.BackColor = SystemColors.Window
        DataGridViewCellStyle5.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle5.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = DataGridViewTriState.False
        dgvAvailableSubjects.DefaultCellStyle = DataGridViewCellStyle5
        dgvAvailableSubjects.Location = New Point(23, 75)
        dgvAvailableSubjects.MultiSelect = False
        dgvAvailableSubjects.Name = "dgvAvailableSubjects"
        dgvAvailableSubjects.ReadOnly = True
        DataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = SystemColors.Control
        DataGridViewCellStyle6.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle6.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle6.WrapMode = DataGridViewTriState.True
        dgvAvailableSubjects.RowHeadersDefaultCellStyle = DataGridViewCellStyle6
        dgvAvailableSubjects.RowHeadersVisible = False
        dgvAvailableSubjects.RowHeadersWidth = 51
        dgvAvailableSubjects.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvAvailableSubjects.Size = New Size(899, 261)
        dgvAvailableSubjects.TabIndex = 0
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = SystemColors.ScrollBar
        Panel1.Controls.Add(btnClear)
        Panel1.Controls.Add(btnSaveEnrollment)
        Panel1.Controls.Add(btnApprove)
        Panel1.Controls.Add(btnValidate)
        Panel1.Controls.Add(txtValidationResult)
        Panel1.Controls.Add(lblValidationResult)
        Panel1.Location = New Point(374, 889)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(900, 139)
        Panel1.TabIndex = 10
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.DarkRed
        btnClear.Font = New Font("Segoe UI Semibold", 14F, FontStyle.Bold)
        btnClear.ForeColor = Color.White
        btnClear.Location = New Point(656, 78)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(102, 46)
        btnClear.TabIndex = 6
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnSaveEnrollment
        ' 
        btnSaveEnrollment.BackColor = Color.Blue
        btnSaveEnrollment.Font = New Font("Segoe UI Semibold", 14F, FontStyle.Bold)
        btnSaveEnrollment.ForeColor = Color.White
        btnSaveEnrollment.Location = New Point(430, 78)
        btnSaveEnrollment.Name = "btnSaveEnrollment"
        btnSaveEnrollment.Size = New Size(220, 46)
        btnSaveEnrollment.TabIndex = 5
        btnSaveEnrollment.Text = "Save Enrollment"
        btnSaveEnrollment.UseVisualStyleBackColor = False
        ' 
        ' btnApprove
        ' 
        btnApprove.BackColor = Color.Green
        btnApprove.Font = New Font("Segoe UI Semibold", 14F, FontStyle.Bold)
        btnApprove.ForeColor = Color.White
        btnApprove.Location = New Point(289, 78)
        btnApprove.Name = "btnApprove"
        btnApprove.Size = New Size(135, 46)
        btnApprove.TabIndex = 4
        btnApprove.Text = "Approve"
        btnApprove.UseVisualStyleBackColor = False
        ' 
        ' btnValidate
        ' 
        btnValidate.BackColor = Color.DarkOrange
        btnValidate.Font = New Font("Segoe UI Semibold", 14F, FontStyle.Bold)
        btnValidate.ForeColor = Color.White
        btnValidate.Location = New Point(155, 78)
        btnValidate.Name = "btnValidate"
        btnValidate.Size = New Size(128, 46)
        btnValidate.TabIndex = 3
        btnValidate.Text = "Validate"
        btnValidate.UseVisualStyleBackColor = False
        ' 
        ' txtValidationResult
        ' 
        txtValidationResult.BackColor = Color.LightYellow
        txtValidationResult.Font = New Font("Segoe UI", 12F)
        txtValidationResult.Location = New Point(196, 18)
        txtValidationResult.Name = "txtValidationResult"
        txtValidationResult.ReadOnly = True
        txtValidationResult.ScrollBars = ScrollBars.Both
        txtValidationResult.Size = New Size(267, 34)
        txtValidationResult.TabIndex = 2
        ' 
        ' lblValidationResult
        ' 
        lblValidationResult.AutoSize = True
        lblValidationResult.Font = New Font("Segoe UI", 12F)
        lblValidationResult.Location = New Point(29, 21)
        lblValidationResult.Name = "lblValidationResult"
        lblValidationResult.Size = New Size(161, 28)
        lblValidationResult.TabIndex = 0
        lblValidationResult.Text = "Validation Result:"
        ' 
        ' EnrollmentFRM
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        AutoScroll = True
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(1662, 1055)
        Controls.Add(Panel1)
        Controls.Add(pnlSubjects)
        Controls.Add(pnlStudentInfo)
        Controls.Add(Panel2)
        Controls.Add(Label1)
        Name = "EnrollmentFRM"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Enrollment Processing"
        WindowState = FormWindowState.Maximized
        pnlStudentInfo.ResumeLayout(False)
        pnlStudentInfo.PerformLayout()
        pnlSubjects.ResumeLayout(False)
        pnlSubjects.PerformLayout()
        CType(dgvSelectedSubjects, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvAvailableSubjects, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents pnlStudentInfo As Panel
    Friend WithEvents lblYearLevel As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents lblSemester As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents lblStudentName As Label
    Friend WithEvents lblCourse As Label
    Friend WithEvents lblStudentID As Label
    Friend WithEvents lblSubjectTitle As Label
    Friend WithEvents txtYearLevel As TextBox
    Friend WithEvents txtCourse As TextBox
    Friend WithEvents txtStudentName As TextBox
    Friend WithEvents txtStudentID As TextBox
    Friend WithEvents btnSearchStudent As Button
    Friend WithEvents cmbSchoolYear As ComboBox
    Friend WithEvents cmbSemester As ComboBox
    Friend WithEvents cmbApprovalStatus As ComboBox
    Friend WithEvents pnlSubjects As Panel
    Friend WithEvents lblSelectedSubjects As Label
    Friend WithEvents lblAvailableSubjects As Label
    Friend WithEvents dgvAvailableSubjects As DataGridView
    Friend WithEvents dgvSelectedSubjects As DataGridView
    Friend WithEvents btnRemoveSubject As Button
    Friend WithEvents btnAddSubject As Button
    Friend WithEvents txtTotalUnits As TextBox
    Friend WithEvents lblTotalUnits As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents txtValidationResult As TextBox
    Friend WithEvents lblValidationResult As Label
    Friend WithEvents btnClear As Button
    Friend WithEvents btnSaveEnrollment As Button
    Friend WithEvents btnApprove As Button
    Friend WithEvents btnValidate As Button
End Class
