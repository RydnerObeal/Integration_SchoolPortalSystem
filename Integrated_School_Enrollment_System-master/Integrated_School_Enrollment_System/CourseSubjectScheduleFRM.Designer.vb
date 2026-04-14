<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CourseSubjectScheduleFRM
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
        lblTitle = New Label()
        Panel2 = New Panel()
        pnlSubject = New Panel()
        btnDelete = New Button()
        btnUpdate = New Button()
        btnSave = New Button()
        txtSection = New TextBox()
        btnNew = New Button()
        txtYearLevel = New TextBox()
        txtSubjectName = New TextBox()
        txtCourse = New TextBox()
        txtSemester = New TextBox()
        txtUnits = New TextBox()
        txtSubject = New TextBox()
        Label13 = New Label()
        Label12 = New Label()
        Label11 = New Label()
        Label10 = New Label()
        Label9 = New Label()
        Label8 = New Label()
        Label7 = New Label()
        lblSubjectTitle = New Label()
        pnlSched = New Panel()
        cmbSemester = New ComboBox()
        cmbCourse = New ComboBox()
        cmbSubject = New ComboBox()
        cmbDay = New ComboBox()
        cmbSchedStatus = New ComboBox()
        dtpEnd = New DateTimePicker()
        dtpStart = New DateTimePicker()
        lblScheduleTitle = New Label()
        btnSchedClear = New Button()
        btnSchedRemove = New Button()
        btnSchedUpdate = New Button()
        btnAssign = New Button()
        Label27 = New Label()
        Label26 = New Label()
        txtSchoolYear = New TextBox()
        Label19 = New Label()
        txtFaculty = New TextBox()
        Label25 = New Label()
        txtSchedSection = New TextBox()
        Label24 = New Label()
        txtRoom = New TextBox()
        Label23 = New Label()
        Label16 = New Label()
        Label22 = New Label()
        Label18 = New Label()
        Label14 = New Label()
        Label17 = New Label()
        Label15 = New Label()
        pnlCourse = New Panel()
        cmbStatus = New ComboBox()
        btnCourseDelete = New Button()
        btnCourseUpdate = New Button()
        btnCourseSave = New Button()
        Label20 = New Label()
        lblCourseTitle = New Label()
        Label3 = New Label()
        txtDepartment = New TextBox()
        Label5 = New Label()
        Label4 = New Label()
        txtCourseName = New TextBox()
        txtCourseCode = New TextBox()
        pnlSubject.SuspendLayout()
        pnlSched.SuspendLayout()
        pnlCourse.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Lucida Bright", 22.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.Location = New Point(207, 31)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(812, 42)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Course, Subject and Schedule Management"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Panel2.Location = New Point(0, 0)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1199, 26)
        Panel2.TabIndex = 6
        ' 
        ' pnlSubject
        ' 
        pnlSubject.BackColor = SystemColors.ScrollBar
        pnlSubject.Controls.Add(btnDelete)
        pnlSubject.Controls.Add(btnUpdate)
        pnlSubject.Controls.Add(btnSave)
        pnlSubject.Controls.Add(txtSection)
        pnlSubject.Controls.Add(btnNew)
        pnlSubject.Controls.Add(txtYearLevel)
        pnlSubject.Controls.Add(txtSubjectName)
        pnlSubject.Controls.Add(txtCourse)
        pnlSubject.Controls.Add(txtSemester)
        pnlSubject.Controls.Add(txtUnits)
        pnlSubject.Controls.Add(txtSubject)
        pnlSubject.Controls.Add(Label13)
        pnlSubject.Controls.Add(Label12)
        pnlSubject.Controls.Add(Label11)
        pnlSubject.Controls.Add(Label10)
        pnlSubject.Controls.Add(Label9)
        pnlSubject.Controls.Add(Label8)
        pnlSubject.Controls.Add(Label7)
        pnlSubject.Controls.Add(lblSubjectTitle)
        pnlSubject.Location = New Point(28, 95)
        pnlSubject.Name = "pnlSubject"
        pnlSubject.Size = New Size(508, 546)
        pnlSubject.TabIndex = 7
        ' 
        ' btnDelete
        ' 
        btnDelete.BackColor = Color.Maroon
        btnDelete.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnDelete.ForeColor = Color.White
        btnDelete.Location = New Point(364, 475)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(100, 47)
        btnDelete.TabIndex = 76
        btnDelete.Text = "Delete"
        btnDelete.UseVisualStyleBackColor = False
        ' 
        ' btnUpdate
        ' 
        btnUpdate.BackColor = Color.Blue
        btnUpdate.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnUpdate.ForeColor = Color.White
        btnUpdate.Location = New Point(258, 475)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(100, 47)
        btnUpdate.TabIndex = 74
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = False
        ' 
        ' btnSave
        ' 
        btnSave.BackColor = Color.DarkGoldenrod
        btnSave.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnSave.ForeColor = Color.White
        btnSave.Location = New Point(152, 475)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(100, 47)
        btnSave.TabIndex = 75
        btnSave.Text = "Save"
        btnSave.UseVisualStyleBackColor = False
        ' 
        ' txtSection
        ' 
        txtSection.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtSection.Location = New Point(179, 403)
        txtSection.Name = "txtSection"
        txtSection.Size = New Size(293, 34)
        txtSection.TabIndex = 72
        ' 
        ' btnNew
        ' 
        btnNew.BackColor = Color.Green
        btnNew.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnNew.ForeColor = Color.White
        btnNew.Location = New Point(46, 475)
        btnNew.Name = "btnNew"
        btnNew.Size = New Size(100, 47)
        btnNew.TabIndex = 73
        btnNew.Text = "New"
        btnNew.UseVisualStyleBackColor = False
        ' 
        ' txtYearLevel
        ' 
        txtYearLevel.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtYearLevel.Location = New Point(179, 346)
        txtYearLevel.Name = "txtYearLevel"
        txtYearLevel.Size = New Size(293, 34)
        txtYearLevel.TabIndex = 71
        ' 
        ' txtSubjectName
        ' 
        txtSubjectName.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtSubjectName.Location = New Point(179, 134)
        txtSubjectName.Name = "txtSubjectName"
        txtSubjectName.Size = New Size(293, 34)
        txtSubjectName.TabIndex = 70
        ' 
        ' txtCourse
        ' 
        txtCourse.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtCourse.Location = New Point(179, 237)
        txtCourse.Name = "txtCourse"
        txtCourse.Size = New Size(293, 34)
        txtCourse.TabIndex = 69
        ' 
        ' txtSemester
        ' 
        txtSemester.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtSemester.Location = New Point(179, 291)
        txtSemester.Name = "txtSemester"
        txtSemester.Size = New Size(293, 34)
        txtSemester.TabIndex = 68
        ' 
        ' txtUnits
        ' 
        txtUnits.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtUnits.Location = New Point(179, 184)
        txtUnits.Name = "txtUnits"
        txtUnits.Size = New Size(293, 34)
        txtUnits.TabIndex = 67
        ' 
        ' txtSubject
        ' 
        txtSubject.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtSubject.Location = New Point(179, 85)
        txtSubject.Name = "txtSubject"
        txtSubject.Size = New Size(293, 34)
        txtSubject.TabIndex = 66
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Segoe UI", 12F)
        Label13.Location = New Point(37, 237)
        Label13.Name = "Label13"
        Label13.Size = New Size(76, 28)
        Label13.TabIndex = 65
        Label13.Text = "Course:"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Segoe UI", 12F)
        Label12.Location = New Point(37, 406)
        Label12.Name = "Label12"
        Label12.Size = New Size(81, 28)
        Label12.TabIndex = 64
        Label12.Text = "Section:"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Segoe UI", 12F)
        Label11.Location = New Point(37, 349)
        Label11.Name = "Label11"
        Label11.Size = New Size(101, 28)
        Label11.TabIndex = 63
        Label11.Text = "Year Level:"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI", 12F)
        Label10.Location = New Point(37, 294)
        Label10.Name = "Label10"
        Label10.Size = New Size(96, 28)
        Label10.TabIndex = 62
        Label10.Text = "Semester:"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 12F)
        Label9.Location = New Point(37, 184)
        Label9.Name = "Label9"
        Label9.Size = New Size(61, 28)
        Label9.TabIndex = 61
        Label9.Text = "Units:"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 12F)
        Label8.Location = New Point(37, 137)
        Label8.Name = "Label8"
        Label8.Size = New Size(138, 28)
        Label8.TabIndex = 60
        Label8.Text = "Subject Name:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 12F)
        Label7.Location = New Point(37, 85)
        Label7.Name = "Label7"
        Label7.Size = New Size(81, 28)
        Label7.TabIndex = 59
        Label7.Text = "Subject:"
        ' 
        ' lblSubjectTitle
        ' 
        lblSubjectTitle.AutoSize = True
        lblSubjectTitle.Font = New Font("Lucida Bright", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblSubjectTitle.Location = New Point(98, 22)
        lblSubjectTitle.Name = "lblSubjectTitle"
        lblSubjectTitle.Size = New Size(339, 26)
        lblSubjectTitle.TabIndex = 58
        lblSubjectTitle.Text = "Subject and Schedule Details"
        ' 
        ' pnlSched
        ' 
        pnlSched.BackColor = SystemColors.ScrollBar
        pnlSched.Controls.Add(cmbSemester)
        pnlSched.Controls.Add(cmbCourse)
        pnlSched.Controls.Add(cmbSubject)
        pnlSched.Controls.Add(cmbDay)
        pnlSched.Controls.Add(cmbSchedStatus)
        pnlSched.Controls.Add(dtpEnd)
        pnlSched.Controls.Add(dtpStart)
        pnlSched.Controls.Add(lblScheduleTitle)
        pnlSched.Controls.Add(btnSchedClear)
        pnlSched.Controls.Add(btnSchedRemove)
        pnlSched.Controls.Add(btnSchedUpdate)
        pnlSched.Controls.Add(btnAssign)
        pnlSched.Controls.Add(Label27)
        pnlSched.Controls.Add(Label26)
        pnlSched.Controls.Add(txtSchoolYear)
        pnlSched.Controls.Add(Label19)
        pnlSched.Controls.Add(txtFaculty)
        pnlSched.Controls.Add(Label25)
        pnlSched.Controls.Add(txtSchedSection)
        pnlSched.Controls.Add(Label24)
        pnlSched.Controls.Add(txtRoom)
        pnlSched.Controls.Add(Label23)
        pnlSched.Controls.Add(Label16)
        pnlSched.Controls.Add(Label22)
        pnlSched.Controls.Add(Label18)
        pnlSched.Controls.Add(Label14)
        pnlSched.Controls.Add(Label17)
        pnlSched.Controls.Add(Label15)
        pnlSched.Location = New Point(556, 95)
        pnlSched.Name = "pnlSched"
        pnlSched.Size = New Size(610, 929)
        pnlSched.TabIndex = 8
        ' 
        ' cmbSemester
        ' 
        cmbSemester.Font = New Font("Segoe UI", 12F)
        cmbSemester.FormattingEnabled = True
        cmbSemester.Items.AddRange(New Object() {"1st Semester", "2nd Semester", "Summer"})
        cmbSemester.Location = New Point(318, 494)
        cmbSemester.Name = "cmbSemester"
        cmbSemester.Size = New Size(265, 36)
        cmbSemester.TabIndex = 113
        ' 
        ' cmbCourse
        ' 
        cmbCourse.Font = New Font("Segoe UI", 12F)
        cmbCourse.FormattingEnabled = True
        cmbCourse.Location = New Point(318, 143)
        cmbCourse.Name = "cmbCourse"
        cmbCourse.Size = New Size(265, 36)
        cmbCourse.TabIndex = 112
        ' 
        ' cmbSubject
        ' 
        cmbSubject.Font = New Font("Segoe UI", 12F)
        cmbSubject.FormattingEnabled = True
        cmbSubject.Location = New Point(31, 143)
        cmbSubject.Name = "cmbSubject"
        cmbSubject.Size = New Size(268, 36)
        cmbSubject.TabIndex = 111
        ' 
        ' cmbDay
        ' 
        cmbDay.Font = New Font("Segoe UI", 12F)
        cmbDay.FormattingEnabled = True
        cmbDay.Items.AddRange(New Object() {"Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday "})
        cmbDay.Location = New Point(318, 222)
        cmbDay.Name = "cmbDay"
        cmbDay.Size = New Size(265, 36)
        cmbDay.TabIndex = 110
        ' 
        ' cmbSchedStatus
        ' 
        cmbSchedStatus.Font = New Font("Segoe UI", 12F)
        cmbSchedStatus.FormattingEnabled = True
        cmbSchedStatus.Items.AddRange(New Object() {"Active", "Inactive"})
        cmbSchedStatus.Location = New Point(31, 585)
        cmbSchedStatus.Name = "cmbSchedStatus"
        cmbSchedStatus.Size = New Size(268, 36)
        cmbSchedStatus.TabIndex = 109
        ' 
        ' dtpEnd
        ' 
        dtpEnd.Font = New Font("Segoe UI", 12F)
        dtpEnd.Format = DateTimePickerFormat.Time
        dtpEnd.Location = New Point(318, 311)
        dtpEnd.Name = "dtpEnd"
        dtpEnd.ShowUpDown = True
        dtpEnd.Size = New Size(192, 34)
        dtpEnd.TabIndex = 108
        ' 
        ' dtpStart
        ' 
        dtpStart.Font = New Font("Segoe UI", 12F)
        dtpStart.Format = DateTimePickerFormat.Time
        dtpStart.Location = New Point(31, 311)
        dtpStart.Name = "dtpStart"
        dtpStart.ShowUpDown = True
        dtpStart.Size = New Size(190, 34)
        dtpStart.TabIndex = 107
        ' 
        ' lblScheduleTitle
        ' 
        lblScheduleTitle.AutoSize = True
        lblScheduleTitle.Font = New Font("Lucida Bright", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblScheduleTitle.Location = New Point(189, 22)
        lblScheduleTitle.Name = "lblScheduleTitle"
        lblScheduleTitle.Size = New Size(260, 26)
        lblScheduleTitle.TabIndex = 106
        lblScheduleTitle.Text = "Schedule and Faculty "
        ' 
        ' btnSchedClear
        ' 
        btnSchedClear.BackColor = Color.Gray
        btnSchedClear.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnSchedClear.ForeColor = Color.White
        btnSchedClear.Location = New Point(430, 682)
        btnSchedClear.Name = "btnSchedClear"
        btnSchedClear.Size = New Size(110, 47)
        btnSchedClear.TabIndex = 105
        btnSchedClear.Text = "Clear"
        btnSchedClear.UseVisualStyleBackColor = False
        ' 
        ' btnSchedRemove
        ' 
        btnSchedRemove.BackColor = Color.Maroon
        btnSchedRemove.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnSchedRemove.ForeColor = Color.White
        btnSchedRemove.Location = New Point(315, 682)
        btnSchedRemove.Name = "btnSchedRemove"
        btnSchedRemove.Size = New Size(110, 47)
        btnSchedRemove.TabIndex = 103
        btnSchedRemove.Text = "Remove"
        btnSchedRemove.UseVisualStyleBackColor = False
        ' 
        ' btnSchedUpdate
        ' 
        btnSchedUpdate.BackColor = Color.Blue
        btnSchedUpdate.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnSchedUpdate.ForeColor = Color.White
        btnSchedUpdate.Location = New Point(199, 682)
        btnSchedUpdate.Name = "btnSchedUpdate"
        btnSchedUpdate.Size = New Size(110, 47)
        btnSchedUpdate.TabIndex = 104
        btnSchedUpdate.Text = "Update"
        btnSchedUpdate.UseVisualStyleBackColor = False
        ' 
        ' btnAssign
        ' 
        btnAssign.BackColor = Color.Green
        btnAssign.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnAssign.ForeColor = Color.White
        btnAssign.Location = New Point(83, 682)
        btnAssign.Name = "btnAssign"
        btnAssign.Size = New Size(110, 47)
        btnAssign.TabIndex = 102
        btnAssign.Text = "Assign"
        btnAssign.UseVisualStyleBackColor = False
        ' 
        ' Label27
        ' 
        Label27.AutoSize = True
        Label27.Font = New Font("Segoe UI", 12F)
        Label27.Location = New Point(31, 554)
        Label27.Name = "Label27"
        Label27.Size = New Size(65, 28)
        Label27.TabIndex = 101
        Label27.Text = "Status"
        ' 
        ' Label26
        ' 
        Label26.AutoSize = True
        Label26.Font = New Font("Segoe UI", 12F)
        Label26.Location = New Point(315, 463)
        Label26.Name = "Label26"
        Label26.Size = New Size(92, 28)
        Label26.TabIndex = 100
        Label26.Text = "Semester"
        ' 
        ' txtSchoolYear
        ' 
        txtSchoolYear.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtSchoolYear.Location = New Point(31, 494)
        txtSchoolYear.Name = "txtSchoolYear"
        txtSchoolYear.Size = New Size(268, 34)
        txtSchoolYear.TabIndex = 99
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.Font = New Font("Segoe UI", 12F)
        Label19.Location = New Point(31, 463)
        Label19.Name = "Label19"
        Label19.Size = New Size(113, 28)
        Label19.TabIndex = 98
        Label19.Text = "School Year"
        ' 
        ' txtFaculty
        ' 
        txtFaculty.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtFaculty.Location = New Point(315, 400)
        txtFaculty.Name = "txtFaculty"
        txtFaculty.Size = New Size(268, 34)
        txtFaculty.TabIndex = 97
        ' 
        ' Label25
        ' 
        Label25.AutoSize = True
        Label25.Font = New Font("Segoe UI", 12F)
        Label25.Location = New Point(315, 369)
        Label25.Name = "Label25"
        Label25.Size = New Size(73, 28)
        Label25.TabIndex = 96
        Label25.Text = "Faculty"
        ' 
        ' txtSchedSection
        ' 
        txtSchedSection.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtSchedSection.Location = New Point(31, 224)
        txtSchedSection.Name = "txtSchedSection"
        txtSchedSection.Size = New Size(268, 34)
        txtSchedSection.TabIndex = 95
        ' 
        ' Label24
        ' 
        Label24.AutoSize = True
        Label24.Font = New Font("Segoe UI", 12F)
        Label24.Location = New Point(31, 190)
        Label24.Name = "Label24"
        Label24.Size = New Size(77, 28)
        Label24.TabIndex = 94
        Label24.Text = "Section"
        ' 
        ' txtRoom
        ' 
        txtRoom.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtRoom.Location = New Point(31, 400)
        txtRoom.Name = "txtRoom"
        txtRoom.Size = New Size(268, 34)
        txtRoom.TabIndex = 90
        ' 
        ' Label23
        ' 
        Label23.AutoSize = True
        Label23.Font = New Font("Segoe UI", 12F)
        Label23.Location = New Point(315, 109)
        Label23.Name = "Label23"
        Label23.Size = New Size(72, 28)
        Label23.TabIndex = 93
        Label23.Text = "Course"
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Font = New Font("Segoe UI", 12F)
        Label16.Location = New Point(31, 369)
        Label16.Name = "Label16"
        Label16.Size = New Size(64, 28)
        Label16.TabIndex = 88
        Label16.Text = "Room"
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Font = New Font("Segoe UI", 12F)
        Label22.Location = New Point(31, 112)
        Label22.Name = "Label22"
        Label22.Size = New Size(77, 28)
        Label22.TabIndex = 92
        Label22.Text = "Subject"
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Font = New Font("Lucida Bright", 16.2F)
        Label18.Location = New Point(13, 273)
        Label18.Name = "Label18"
        Label18.Size = New Size(0, 32)
        Label18.TabIndex = 91
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Font = New Font("Segoe UI", 12F)
        Label14.Location = New Point(318, 190)
        Label14.Name = "Label14"
        Label14.Size = New Size(46, 28)
        Label14.TabIndex = 86
        Label14.Text = "Day"
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Font = New Font("Segoe UI", 12F)
        Label17.Location = New Point(315, 280)
        Label17.Name = "Label17"
        Label17.Size = New Size(50, 28)
        Label17.TabIndex = 89
        Label17.Text = "End "
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Font = New Font("Segoe UI", 12F)
        Label15.Location = New Point(31, 280)
        Label15.Name = "Label15"
        Label15.Size = New Size(58, 28)
        Label15.TabIndex = 87
        Label15.Text = "Start "
        ' 
        ' pnlCourse
        ' 
        pnlCourse.BackColor = SystemColors.ScrollBar
        pnlCourse.Controls.Add(cmbStatus)
        pnlCourse.Controls.Add(btnCourseDelete)
        pnlCourse.Controls.Add(btnCourseUpdate)
        pnlCourse.Controls.Add(btnCourseSave)
        pnlCourse.Controls.Add(Label20)
        pnlCourse.Controls.Add(lblCourseTitle)
        pnlCourse.Controls.Add(Label3)
        pnlCourse.Controls.Add(txtDepartment)
        pnlCourse.Controls.Add(Label5)
        pnlCourse.Controls.Add(Label4)
        pnlCourse.Controls.Add(txtCourseName)
        pnlCourse.Controls.Add(txtCourseCode)
        pnlCourse.Location = New Point(28, 662)
        pnlCourse.Name = "pnlCourse"
        pnlCourse.Size = New Size(508, 362)
        pnlCourse.TabIndex = 9
        ' 
        ' cmbStatus
        ' 
        cmbStatus.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbStatus.FormattingEnabled = True
        cmbStatus.Items.AddRange(New Object() {"Active", "Inactive"})
        cmbStatus.Location = New Point(206, 227)
        cmbStatus.Name = "cmbStatus"
        cmbStatus.Size = New Size(231, 36)
        cmbStatus.TabIndex = 67
        ' 
        ' btnCourseDelete
        ' 
        btnCourseDelete.BackColor = Color.Maroon
        btnCourseDelete.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnCourseDelete.ForeColor = Color.White
        btnCourseDelete.Location = New Point(312, 290)
        btnCourseDelete.Name = "btnCourseDelete"
        btnCourseDelete.Size = New Size(100, 47)
        btnCourseDelete.TabIndex = 66
        btnCourseDelete.Text = "Delete"
        btnCourseDelete.UseVisualStyleBackColor = False
        ' 
        ' btnCourseUpdate
        ' 
        btnCourseUpdate.BackColor = Color.Blue
        btnCourseUpdate.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnCourseUpdate.ForeColor = Color.White
        btnCourseUpdate.Location = New Point(206, 290)
        btnCourseUpdate.Name = "btnCourseUpdate"
        btnCourseUpdate.Size = New Size(100, 47)
        btnCourseUpdate.TabIndex = 64
        btnCourseUpdate.Text = "Update"
        btnCourseUpdate.UseVisualStyleBackColor = False
        ' 
        ' btnCourseSave
        ' 
        btnCourseSave.BackColor = Color.DarkGoldenrod
        btnCourseSave.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnCourseSave.ForeColor = Color.White
        btnCourseSave.Location = New Point(100, 290)
        btnCourseSave.Name = "btnCourseSave"
        btnCourseSave.Size = New Size(100, 47)
        btnCourseSave.TabIndex = 65
        btnCourseSave.Text = "Save"
        btnCourseSave.UseVisualStyleBackColor = False
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Cursor = Cursors.IBeam
        Label20.Font = New Font("Segoe UI", 12F)
        Label20.Location = New Point(73, 230)
        Label20.Name = "Label20"
        Label20.Size = New Size(69, 28)
        Label20.TabIndex = 63
        Label20.Text = "Status:"
        ' 
        ' lblCourseTitle
        ' 
        lblCourseTitle.AutoSize = True
        lblCourseTitle.Font = New Font("Lucida Bright", 13.8F)
        lblCourseTitle.Location = New Point(122, 25)
        lblCourseTitle.Name = "lblCourseTitle"
        lblCourseTitle.Size = New Size(238, 26)
        lblCourseTitle.TabIndex = 56
        lblCourseTitle.Text = "Course Information"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 12F)
        Label3.Location = New Point(73, 87)
        Label3.Name = "Label3"
        Label3.Size = New Size(127, 28)
        Label3.TabIndex = 57
        Label3.Text = "Course Code:"
        ' 
        ' txtDepartment
        ' 
        txtDepartment.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtDepartment.Location = New Point(206, 177)
        txtDepartment.Name = "txtDepartment"
        txtDepartment.Size = New Size(231, 34)
        txtDepartment.TabIndex = 62
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 12F)
        Label5.Location = New Point(73, 180)
        Label5.Name = "Label5"
        Label5.Size = New Size(121, 28)
        Label5.TabIndex = 59
        Label5.Text = "Department:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 12F)
        Label4.Location = New Point(73, 134)
        Label4.Name = "Label4"
        Label4.Size = New Size(133, 28)
        Label4.TabIndex = 58
        Label4.Text = "Course Name:"
        ' 
        ' txtCourseName
        ' 
        txtCourseName.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtCourseName.Location = New Point(206, 131)
        txtCourseName.Name = "txtCourseName"
        txtCourseName.Size = New Size(231, 34)
        txtCourseName.TabIndex = 61
        ' 
        ' txtCourseCode
        ' 
        txtCourseCode.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtCourseCode.Location = New Point(206, 84)
        txtCourseCode.Name = "txtCourseCode"
        txtCourseCode.Size = New Size(231, 34)
        txtCourseCode.TabIndex = 60
        ' 
        ' CourseSubjectScheduleFRM
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        AutoScroll = True
        ClientSize = New Size(1196, 1055)
        Controls.Add(pnlCourse)
        Controls.Add(pnlSched)
        Controls.Add(pnlSubject)
        Controls.Add(Panel2)
        Controls.Add(lblTitle)
        Name = "CourseSubjectScheduleFRM"
        StartPosition = FormStartPosition.CenterScreen
        Text = "CourseSubjectScheduleFRM"
        WindowState = FormWindowState.Maximized
        pnlSubject.ResumeLayout(False)
        pnlSubject.PerformLayout()
        pnlSched.ResumeLayout(False)
        pnlSched.PerformLayout()
        pnlCourse.ResumeLayout(False)
        pnlCourse.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents pnlSubject As Panel
    Friend WithEvents pnlSched As Panel
    Friend WithEvents pnlCourse As Panel
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnSave As Button
    Friend WithEvents txtSection As TextBox
    Friend WithEvents btnNew As Button
    Friend WithEvents txtYearLevel As TextBox
    Friend WithEvents txtSubjectName As TextBox
    Friend WithEvents txtCourse As TextBox
    Friend WithEvents txtSemester As TextBox
    Friend WithEvents txtUnits As TextBox
    Friend WithEvents txtSubject As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents lblSubjectTitle As Label
    Friend WithEvents cmbSemester As ComboBox
    Friend WithEvents cmbCourse As ComboBox
    Friend WithEvents cmbSubject As ComboBox
    Friend WithEvents cmbDay As ComboBox
    Friend WithEvents cmbSchedStatus As ComboBox
    Friend WithEvents dtpEnd As DateTimePicker
    Friend WithEvents dtpStart As DateTimePicker
    Friend WithEvents lblScheduleTitle As Label
    Friend WithEvents btnSchedClear As Button
    Friend WithEvents btnSchedRemove As Button
    Friend WithEvents btnSchedUpdate As Button
    Friend WithEvents btnAssign As Button
    Friend WithEvents Label27 As Label
    Friend WithEvents Label26 As Label
    Friend WithEvents txtSchoolYear As TextBox
    Friend WithEvents Label19 As Label
    Friend WithEvents txtFaculty As TextBox
    Friend WithEvents Label25 As Label
    Friend WithEvents txtSchedSection As TextBox
    Friend WithEvents Label24 As Label
    Friend WithEvents txtRoom As TextBox
    Friend WithEvents Label23 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents cmbStatus As ComboBox
    Friend WithEvents btnCourseDelete As Button
    Friend WithEvents btnCourseUpdate As Button
    Friend WithEvents btnCourseSave As Button
    Friend WithEvents Label20 As Label
    Friend WithEvents lblCourseTitle As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtDepartment As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtCourseName As TextBox
    Friend WithEvents txtCourseCode As TextBox
End Class
