<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class GradesAnnouncementsFRM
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
        lblGradesAnnouncementTitle = New Label()
        Panel2 = New Panel()
        pnlGradesEncoding = New Panel()
        btnClear = New Button()
        btnUpdateGrade = New Button()
        btnSaveGrade = New Button()
        cmbSubjectCode = New ComboBox()
        cmbGrade = New ComboBox()
        lblGradesEncoding = New Label()
        cmbSchoolYear = New ComboBox()
        cmbSemester = New ComboBox()
        btnSearchStudent = New Button()
        txtSubjectName = New TextBox()
        txtStudentName = New TextBox()
        txtStudentID = New TextBox()
        lblSubjectName = New Label()
        Label7 = New Label()
        lblSemester = New Label()
        lblGrade = New Label()
        lblStudentName = New Label()
        lblSubjectCode = New Label()
        lblStudentID = New Label()
        pnlStudentsGrades = New Panel()
        dgvAvailableSubjects = New DataGridView()
        pnlAnnouncements = New Panel()
        btnReports = New Button()
        dgvAnnounce = New DataGridView()
        btnClearAnnounce = New Button()
        btnSave = New Button()
        DateTimePicker1 = New DateTimePicker()
        rtbAnnouncementMessage = New RichTextBox()
        txtAnnouncementTitle = New TextBox()
        lblDatePosted = New Label()
        lblTitle = New Label()
        lblMessage = New Label()
        lblAnnouncementsTitle = New Label()
        pnlGradesEncoding.SuspendLayout()
        pnlStudentsGrades.SuspendLayout()
        CType(dgvAvailableSubjects, ComponentModel.ISupportInitialize).BeginInit()
        pnlAnnouncements.SuspendLayout()
        CType(dgvAnnounce, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblGradesAnnouncementTitle
        ' 
        lblGradesAnnouncementTitle.AutoSize = True
        lblGradesAnnouncementTitle.Font = New Font("Lucida Bright", 24F, FontStyle.Bold)
        lblGradesAnnouncementTitle.Location = New Point(314, 32)
        lblGradesAnnouncementTitle.Name = "lblGradesAnnouncementTitle"
        lblGradesAnnouncementTitle.Size = New Size(588, 45)
        lblGradesAnnouncementTitle.TabIndex = 2
        lblGradesAnnouncementTitle.Text = "Grades and Announcements"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Panel2.Location = New Point(-7, -29)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1201, 58)
        Panel2.TabIndex = 8
        ' 
        ' pnlGradesEncoding
        ' 
        pnlGradesEncoding.BackColor = SystemColors.ScrollBar
        pnlGradesEncoding.Controls.Add(btnClear)
        pnlGradesEncoding.Controls.Add(btnUpdateGrade)
        pnlGradesEncoding.Controls.Add(btnSaveGrade)
        pnlGradesEncoding.Controls.Add(cmbSubjectCode)
        pnlGradesEncoding.Controls.Add(cmbGrade)
        pnlGradesEncoding.Controls.Add(lblGradesEncoding)
        pnlGradesEncoding.Controls.Add(cmbSchoolYear)
        pnlGradesEncoding.Controls.Add(cmbSemester)
        pnlGradesEncoding.Controls.Add(btnSearchStudent)
        pnlGradesEncoding.Controls.Add(txtSubjectName)
        pnlGradesEncoding.Controls.Add(txtStudentName)
        pnlGradesEncoding.Controls.Add(txtStudentID)
        pnlGradesEncoding.Controls.Add(lblSubjectName)
        pnlGradesEncoding.Controls.Add(Label7)
        pnlGradesEncoding.Controls.Add(lblSemester)
        pnlGradesEncoding.Controls.Add(lblGrade)
        pnlGradesEncoding.Controls.Add(lblStudentName)
        pnlGradesEncoding.Controls.Add(lblSubjectCode)
        pnlGradesEncoding.Controls.Add(lblStudentID)
        pnlGradesEncoding.Location = New Point(32, 99)
        pnlGradesEncoding.Name = "pnlGradesEncoding"
        pnlGradesEncoding.Size = New Size(1130, 273)
        pnlGradesEncoding.TabIndex = 9
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.Gray
        btnClear.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnClear.ForeColor = Color.White
        btnClear.Location = New Point(978, 204)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(99, 47)
        btnClear.TabIndex = 109
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnUpdateGrade
        ' 
        btnUpdateGrade.BackColor = SystemColors.MenuText
        btnUpdateGrade.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnUpdateGrade.ForeColor = Color.White
        btnUpdateGrade.Location = New Point(780, 204)
        btnUpdateGrade.Name = "btnUpdateGrade"
        btnUpdateGrade.Size = New Size(192, 47)
        btnUpdateGrade.TabIndex = 107
        btnUpdateGrade.Text = "Update Grade"
        btnUpdateGrade.UseVisualStyleBackColor = False
        ' 
        ' btnSaveGrade
        ' 
        btnSaveGrade.BackColor = Color.Blue
        btnSaveGrade.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnSaveGrade.ForeColor = Color.White
        btnSaveGrade.Location = New Point(600, 204)
        btnSaveGrade.Name = "btnSaveGrade"
        btnSaveGrade.Size = New Size(174, 47)
        btnSaveGrade.TabIndex = 108
        btnSaveGrade.Text = "Save Grade"
        btnSaveGrade.UseVisualStyleBackColor = False
        ' 
        ' cmbSubjectCode
        ' 
        cmbSubjectCode.DropDownStyle = ComboBoxStyle.DropDownList
        cmbSubjectCode.Font = New Font("Segoe UI", 12F)
        cmbSubjectCode.FormattingEnabled = True
        cmbSubjectCode.Location = New Point(176, 158)
        cmbSubjectCode.Name = "cmbSubjectCode"
        cmbSubjectCode.Size = New Size(256, 36)
        cmbSubjectCode.TabIndex = 92
        ' 
        ' cmbGrade
        ' 
        cmbGrade.DropDownStyle = ComboBoxStyle.DropDownList
        cmbGrade.Font = New Font("Segoe UI", 12F)
        cmbGrade.FormattingEnabled = True
        cmbGrade.Items.AddRange(New Object() {"1.00", "1.25", "1.50", "1.75", "2.00", "2.25", "2.50", "2.75", "3.00", "5.00", "INC", "DROP"})
        cmbGrade.Location = New Point(828, 144)
        cmbGrade.Name = "cmbGrade"
        cmbGrade.Size = New Size(157, 36)
        cmbGrade.TabIndex = 91
        ' 
        ' lblGradesEncoding
        ' 
        lblGradesEncoding.AutoSize = True
        lblGradesEncoding.Font = New Font("Lucida Bright", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblGradesEncoding.Location = New Point(18, 16)
        lblGradesEncoding.Name = "lblGradesEncoding"
        lblGradesEncoding.Size = New Size(203, 26)
        lblGradesEncoding.TabIndex = 90
        lblGradesEncoding.Text = "Grades Encoding"
        ' 
        ' cmbSchoolYear
        ' 
        cmbSchoolYear.DropDownStyle = ComboBoxStyle.DropDownList
        cmbSchoolYear.Font = New Font("Segoe UI", 12F)
        cmbSchoolYear.FormattingEnabled = True
        cmbSchoolYear.Items.AddRange(New Object() {"2025-2026", "2026-2027", "2027-2028"})
        cmbSchoolYear.Location = New Point(828, 97)
        cmbSchoolYear.Name = "cmbSchoolYear"
        cmbSchoolYear.Size = New Size(249, 36)
        cmbSchoolYear.TabIndex = 88
        ' 
        ' cmbSemester
        ' 
        cmbSemester.DropDownStyle = ComboBoxStyle.DropDownList
        cmbSemester.Font = New Font("Segoe UI", 12F)
        cmbSemester.FormattingEnabled = True
        cmbSemester.Items.AddRange(New Object() {"1st Semester", "", "2nd Semester", "", "Summer"})
        cmbSemester.Location = New Point(828, 49)
        cmbSemester.Name = "cmbSemester"
        cmbSemester.Size = New Size(249, 36)
        cmbSemester.TabIndex = 87
        ' 
        ' btnSearchStudent
        ' 
        btnSearchStudent.BackColor = Color.DarkGreen
        btnSearchStudent.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSearchStudent.ForeColor = Color.White
        btnSearchStudent.Location = New Point(447, 66)
        btnSearchStudent.Name = "btnSearchStudent"
        btnSearchStudent.Size = New Size(108, 38)
        btnSearchStudent.TabIndex = 86
        btnSearchStudent.Text = "Search"
        btnSearchStudent.UseVisualStyleBackColor = False
        ' 
        ' txtSubjectName
        ' 
        txtSubjectName.Font = New Font("Segoe UI", 12F)
        txtSubjectName.Location = New Point(176, 204)
        txtSubjectName.Name = "txtSubjectName"
        txtSubjectName.ReadOnly = True
        txtSubjectName.Size = New Size(256, 34)
        txtSubjectName.TabIndex = 85
        ' 
        ' txtStudentName
        ' 
        txtStudentName.Font = New Font("Segoe UI", 12F)
        txtStudentName.Location = New Point(176, 113)
        txtStudentName.Name = "txtStudentName"
        txtStudentName.ReadOnly = True
        txtStudentName.Size = New Size(327, 34)
        txtStudentName.TabIndex = 83
        ' 
        ' txtStudentID
        ' 
        txtStudentID.Font = New Font("Segoe UI", 12F)
        txtStudentID.Location = New Point(176, 68)
        txtStudentID.Name = "txtStudentID"
        txtStudentID.Size = New Size(256, 34)
        txtStudentID.TabIndex = 82
        ' 
        ' lblSubjectName
        ' 
        lblSubjectName.AutoSize = True
        lblSubjectName.Font = New Font("Segoe UI", 12F)
        lblSubjectName.Location = New Point(29, 204)
        lblSubjectName.Name = "lblSubjectName"
        lblSubjectName.Size = New Size(138, 28)
        lblSubjectName.TabIndex = 81
        lblSubjectName.Text = "Subject Name:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 12F)
        Label7.Location = New Point(705, 99)
        Label7.Name = "Label7"
        Label7.Size = New Size(117, 28)
        Label7.TabIndex = 80
        Label7.Text = "School Year:"
        ' 
        ' lblSemester
        ' 
        lblSemester.AutoSize = True
        lblSemester.Font = New Font("Segoe UI", 12F)
        lblSemester.Location = New Point(705, 54)
        lblSemester.Name = "lblSemester"
        lblSemester.Size = New Size(96, 28)
        lblSemester.TabIndex = 79
        lblSemester.Text = "Semester:"
        ' 
        ' lblGrade
        ' 
        lblGrade.AutoSize = True
        lblGrade.Font = New Font("Segoe UI", 12F)
        lblGrade.Location = New Point(705, 147)
        lblGrade.Name = "lblGrade"
        lblGrade.Size = New Size(69, 28)
        lblGrade.TabIndex = 78
        lblGrade.Text = "Grade:"
        ' 
        ' lblStudentName
        ' 
        lblStudentName.AutoSize = True
        lblStudentName.Font = New Font("Segoe UI", 12F)
        lblStudentName.Location = New Point(29, 116)
        lblStudentName.Name = "lblStudentName"
        lblStudentName.Size = New Size(141, 28)
        lblStudentName.TabIndex = 77
        lblStudentName.Text = "Student Name:"
        ' 
        ' lblSubjectCode
        ' 
        lblSubjectCode.AutoSize = True
        lblSubjectCode.Font = New Font("Segoe UI", 12F)
        lblSubjectCode.Location = New Point(29, 161)
        lblSubjectCode.Name = "lblSubjectCode"
        lblSubjectCode.Size = New Size(132, 28)
        lblSubjectCode.TabIndex = 76
        lblSubjectCode.Text = "Subject Code:"
        ' 
        ' lblStudentID
        ' 
        lblStudentID.AutoSize = True
        lblStudentID.Font = New Font("Segoe UI", 12F)
        lblStudentID.Location = New Point(29, 71)
        lblStudentID.Name = "lblStudentID"
        lblStudentID.Size = New Size(108, 28)
        lblStudentID.TabIndex = 75
        lblStudentID.Text = "Student ID:"
        ' 
        ' pnlStudentsGrades
        ' 
        pnlStudentsGrades.BackColor = SystemColors.ScrollBar
        pnlStudentsGrades.Controls.Add(dgvAvailableSubjects)
        pnlStudentsGrades.Location = New Point(32, 390)
        pnlStudentsGrades.Name = "pnlStudentsGrades"
        pnlStudentsGrades.Size = New Size(1130, 273)
        pnlStudentsGrades.TabIndex = 10
        ' 
        ' dgvAvailableSubjects
        ' 
        dgvAvailableSubjects.AllowUserToAddRows = False
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle1.BackColor = SystemColors.Control
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle1.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        dgvAvailableSubjects.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvAvailableSubjects.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle2.BackColor = SystemColors.Window
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle2.ForeColor = SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
        dgvAvailableSubjects.DefaultCellStyle = DataGridViewCellStyle2
        dgvAvailableSubjects.Location = New Point(29, 25)
        dgvAvailableSubjects.MultiSelect = False
        dgvAvailableSubjects.Name = "dgvAvailableSubjects"
        dgvAvailableSubjects.ReadOnly = True
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = SystemColors.Control
        DataGridViewCellStyle3.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle3.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.True
        dgvAvailableSubjects.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        dgvAvailableSubjects.RowHeadersVisible = False
        dgvAvailableSubjects.RowHeadersWidth = 51
        dgvAvailableSubjects.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvAvailableSubjects.Size = New Size(1074, 221)
        dgvAvailableSubjects.TabIndex = 1
        ' 
        ' pnlAnnouncements
        ' 
        pnlAnnouncements.BackColor = SystemColors.ScrollBar
        pnlAnnouncements.Controls.Add(btnReports)
        pnlAnnouncements.Controls.Add(dgvAnnounce)
        pnlAnnouncements.Controls.Add(btnClearAnnounce)
        pnlAnnouncements.Controls.Add(btnSave)
        pnlAnnouncements.Controls.Add(DateTimePicker1)
        pnlAnnouncements.Controls.Add(rtbAnnouncementMessage)
        pnlAnnouncements.Controls.Add(txtAnnouncementTitle)
        pnlAnnouncements.Controls.Add(lblDatePosted)
        pnlAnnouncements.Controls.Add(lblTitle)
        pnlAnnouncements.Controls.Add(lblMessage)
        pnlAnnouncements.Controls.Add(lblAnnouncementsTitle)
        pnlAnnouncements.Location = New Point(32, 683)
        pnlAnnouncements.Name = "pnlAnnouncements"
        pnlAnnouncements.Size = New Size(1130, 341)
        pnlAnnouncements.TabIndex = 11
        ' 
        ' btnReports
        ' 
        btnReports.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(128))
        btnReports.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnReports.Location = New Point(379, 268)
        btnReports.Name = "btnReports"
        btnReports.Size = New Size(124, 49)
        btnReports.TabIndex = 102
        btnReports.Text = "Reports"
        btnReports.UseVisualStyleBackColor = False
        ' 
        ' dgvAnnounce
        ' 
        dgvAnnounce.AllowUserToAddRows = False
        dgvAnnounce.AllowUserToDeleteRows = False
        DataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle4.BackColor = SystemColors.Control
        DataGridViewCellStyle4.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle4.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = DataGridViewTriState.True
        dgvAnnounce.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle4
        dgvAnnounce.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvAnnounce.Location = New Point(532, 26)
        dgvAnnounce.MultiSelect = False
        dgvAnnounce.Name = "dgvAnnounce"
        dgvAnnounce.ReadOnly = True
        dgvAnnounce.RowHeadersVisible = False
        dgvAnnounce.RowHeadersWidth = 51
        dgvAnnounce.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvAnnounce.Size = New Size(571, 291)
        dgvAnnounce.TabIndex = 101
        ' 
        ' btnClearAnnounce
        ' 
        btnClearAnnounce.BackColor = Color.DarkRed
        btnClearAnnounce.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnClearAnnounce.ForeColor = Color.White
        btnClearAnnounce.Location = New Point(261, 268)
        btnClearAnnounce.Name = "btnClearAnnounce"
        btnClearAnnounce.Size = New Size(94, 49)
        btnClearAnnounce.TabIndex = 100
        btnClearAnnounce.Text = "Clear"
        btnClearAnnounce.UseVisualStyleBackColor = False
        ' 
        ' btnSave
        ' 
        btnSave.BackColor = Color.DarkBlue
        btnSave.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnSave.ForeColor = Color.White
        btnSave.Location = New Point(167, 268)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(88, 49)
        btnSave.TabIndex = 99
        btnSave.Text = "Save"
        btnSave.UseVisualStyleBackColor = False
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.Font = New Font("Segoe UI", 12F)
        DateTimePicker1.Location = New Point(167, 204)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New Size(328, 34)
        DateTimePicker1.TabIndex = 97
        ' 
        ' rtbAnnouncementMessage
        ' 
        rtbAnnouncementMessage.Font = New Font("Segoe UI", 12F)
        rtbAnnouncementMessage.Location = New Point(167, 113)
        rtbAnnouncementMessage.Name = "rtbAnnouncementMessage"
        rtbAnnouncementMessage.ScrollBars = RichTextBoxScrollBars.Vertical
        rtbAnnouncementMessage.Size = New Size(328, 79)
        rtbAnnouncementMessage.TabIndex = 96
        rtbAnnouncementMessage.Text = ""
        ' 
        ' txtAnnouncementTitle
        ' 
        txtAnnouncementTitle.Font = New Font("Segoe UI", 12F)
        txtAnnouncementTitle.Location = New Point(167, 68)
        txtAnnouncementTitle.Name = "txtAnnouncementTitle"
        txtAnnouncementTitle.Size = New Size(328, 34)
        txtAnnouncementTitle.TabIndex = 95
        ' 
        ' lblDatePosted
        ' 
        lblDatePosted.AutoSize = True
        lblDatePosted.Font = New Font("Segoe UI", 12F)
        lblDatePosted.Location = New Point(29, 209)
        lblDatePosted.Name = "lblDatePosted"
        lblDatePosted.Size = New Size(121, 28)
        lblDatePosted.TabIndex = 94
        lblDatePosted.Text = "Date Posted:"
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 12F)
        lblTitle.Location = New Point(29, 71)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(53, 28)
        lblTitle.TabIndex = 93
        lblTitle.Text = "Title:"
        ' 
        ' lblMessage
        ' 
        lblMessage.AutoSize = True
        lblMessage.Font = New Font("Segoe UI", 12F)
        lblMessage.Location = New Point(29, 113)
        lblMessage.Name = "lblMessage"
        lblMessage.Size = New Size(92, 28)
        lblMessage.TabIndex = 92
        lblMessage.Text = "Message:"
        ' 
        ' lblAnnouncementsTitle
        ' 
        lblAnnouncementsTitle.AutoSize = True
        lblAnnouncementsTitle.Font = New Font("Lucida Bright", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblAnnouncementsTitle.Location = New Point(18, 16)
        lblAnnouncementsTitle.Name = "lblAnnouncementsTitle"
        lblAnnouncementsTitle.Size = New Size(201, 26)
        lblAnnouncementsTitle.TabIndex = 91
        lblAnnouncementsTitle.Text = "Announcements"
        ' 
        ' GradesAnnouncementsFRM
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        AutoScroll = True
        ClientSize = New Size(1192, 1055)
        Controls.Add(pnlAnnouncements)
        Controls.Add(pnlStudentsGrades)
        Controls.Add(pnlGradesEncoding)
        Controls.Add(Panel2)
        Controls.Add(lblGradesAnnouncementTitle)
        Name = "GradesAnnouncementsFRM"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Grades & Announcements "
        WindowState = FormWindowState.Maximized
        pnlGradesEncoding.ResumeLayout(False)
        pnlGradesEncoding.PerformLayout()
        pnlStudentsGrades.ResumeLayout(False)
        CType(dgvAvailableSubjects, ComponentModel.ISupportInitialize).EndInit()
        pnlAnnouncements.ResumeLayout(False)
        pnlAnnouncements.PerformLayout()
        CType(dgvAnnounce, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblGradesAnnouncementTitle As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents pnlGradesEncoding As Panel
    Friend WithEvents cmbSchoolYear As ComboBox
    Friend WithEvents cmbSemester As ComboBox
    Friend WithEvents btnSearchStudent As Button
    Friend WithEvents txtSubjectName As TextBox
    Friend WithEvents txtStudentName As TextBox
    Friend WithEvents txtStudentID As TextBox
    Friend WithEvents lblSubjectName As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents lblSemester As Label
    Friend WithEvents lblGrade As Label
    Friend WithEvents lblStudentName As Label
    Friend WithEvents lblSubjectCode As Label
    Friend WithEvents lblStudentID As Label
    Friend WithEvents lblGradesEncoding As Label
    Friend WithEvents cmbGrade As ComboBox
    Friend WithEvents cmbSubjectCode As ComboBox
    Friend WithEvents btnClear As Button
    Friend WithEvents btnUpdateGrade As Button
    Friend WithEvents btnSaveGrade As Button
    Friend WithEvents pnlStudentsGrades As Panel
    Friend WithEvents dgvAvailableSubjects As DataGridView
    Friend WithEvents pnlAnnouncements As Panel
    Friend WithEvents lblAnnouncementsTitle As Label
    Friend WithEvents lblDatePosted As Label
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblMessage As Label
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents rtbAnnouncementMessage As RichTextBox
    Friend WithEvents txtAnnouncementTitle As TextBox
    Friend WithEvents btnClearAnnounce As Button
    Friend WithEvents btnSave As Button
    Friend WithEvents dgvAnnounce As DataGridView
    Friend WithEvents btnReports As Button
End Class
