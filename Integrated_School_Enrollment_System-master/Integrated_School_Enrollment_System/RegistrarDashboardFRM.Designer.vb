<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class RegistrarDashboardFRM
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        pnlHeader = New Panel()
        dtpregistrardashboard = New DateTimePicker()
        lblTitle = New Label()
        lblWelcome = New Label()
        btnLogoutTop = New Button()
        pnlSidebar = New Panel()
        btnLogout = New Button()
        btnReports = New Button()
        btnEnrollment = New Button()
        btnCourseSchedule = New Button()
        btnStudentInfo = New Button()
        pnlMain = New Panel()
        cardStudent = New Panel()
        lblCardStudentTitle = New Label()
        lblCardStudentDesc = New Label()
        cardCourse = New Panel()
        lblCardCourseTitle = New Label()
        lblCardCourseDesc = New Label()
        cardEnrollment = New Panel()
        lblCardEnrollTitle = New Label()
        lblCardEnrollDesc = New Label()
        grpSummary = New GroupBox()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        lblTotalEnrolled = New Label()
        lblTotalSubjects = New Label()
        lblTotalCourses = New Label()
        lblTotalStudents = New Label()
        grpNotes = New GroupBox()
        rtbNotes = New RichTextBox()
        tmrClock = New Timer(components)
        pnlHeader.SuspendLayout()
        pnlSidebar.SuspendLayout()
        pnlMain.SuspendLayout()
        cardStudent.SuspendLayout()
        cardCourse.SuspendLayout()
        cardEnrollment.SuspendLayout()
        grpSummary.SuspendLayout()
        grpNotes.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        pnlHeader.Controls.Add(dtpregistrardashboard)
        pnlHeader.Controls.Add(lblTitle)
        pnlHeader.Controls.Add(lblWelcome)
        pnlHeader.Controls.Add(btnLogoutTop)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(1365, 70)
        pnlHeader.TabIndex = 2
        ' 
        ' dtpregistrardashboard
        ' 
        dtpregistrardashboard.Location = New Point(849, 35)
        dtpregistrardashboard.Name = "dtpregistrardashboard"
        dtpregistrardashboard.Size = New Size(250, 27)
        dtpregistrardashboard.TabIndex = 5
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Lucida Bright", 18F, FontStyle.Bold)
        lblTitle.ForeColor = Color.White
        lblTitle.Location = New Point(21, 21)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(330, 34)
        lblTitle.TabIndex = 1
        lblTitle.Text = "Registrar Dashboard"
        ' 
        ' lblWelcome
        ' 
        lblWelcome.AutoSize = True
        lblWelcome.Font = New Font("Segoe UI", 10F)
        lblWelcome.ForeColor = Color.White
        lblWelcome.Location = New Point(849, 9)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(156, 23)
        lblWelcome.TabIndex = 2
        lblWelcome.Text = "Welcome, Registrar"
        ' 
        ' btnLogoutTop
        ' 
        btnLogoutTop.BackColor = Color.Maroon
        btnLogoutTop.FlatStyle = FlatStyle.Flat
        btnLogoutTop.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLogoutTop.ForeColor = Color.White
        btnLogoutTop.Location = New Point(1250, 19)
        btnLogoutTop.Name = "btnLogoutTop"
        btnLogoutTop.Size = New Size(103, 42)
        btnLogoutTop.TabIndex = 4
        btnLogoutTop.Text = "Logout"
        btnLogoutTop.UseVisualStyleBackColor = False
        ' 
        ' pnlSidebar
        ' 
        pnlSidebar.BackColor = Color.FromArgb(CByte(0), CByte(38), CByte(77))
        pnlSidebar.Controls.Add(btnLogout)
        pnlSidebar.Controls.Add(btnReports)
        pnlSidebar.Controls.Add(btnEnrollment)
        pnlSidebar.Controls.Add(btnCourseSchedule)
        pnlSidebar.Controls.Add(btnStudentInfo)
        pnlSidebar.Dock = DockStyle.Left
        pnlSidebar.Location = New Point(0, 70)
        pnlSidebar.Name = "pnlSidebar"
        pnlSidebar.Size = New Size(293, 577)
        pnlSidebar.TabIndex = 1
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.Transparent
        btnLogout.Dock = DockStyle.Top
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnLogout.ForeColor = Color.White
        btnLogout.Location = New Point(0, 304)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(293, 76)
        btnLogout.TabIndex = 0
        btnLogout.Text = "Logout"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' btnReports
        ' 
        btnReports.BackColor = Color.Transparent
        btnReports.Dock = DockStyle.Top
        btnReports.FlatStyle = FlatStyle.Flat
        btnReports.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnReports.ForeColor = Color.White
        btnReports.Location = New Point(0, 228)
        btnReports.Name = "btnReports"
        btnReports.Size = New Size(293, 76)
        btnReports.TabIndex = 1
        btnReports.Text = "Reports"
        btnReports.UseVisualStyleBackColor = False
        ' 
        ' btnEnrollment
        ' 
        btnEnrollment.BackColor = Color.Transparent
        btnEnrollment.Dock = DockStyle.Top
        btnEnrollment.FlatStyle = FlatStyle.Flat
        btnEnrollment.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnEnrollment.ForeColor = Color.White
        btnEnrollment.Location = New Point(0, 152)
        btnEnrollment.Name = "btnEnrollment"
        btnEnrollment.Size = New Size(293, 76)
        btnEnrollment.TabIndex = 2
        btnEnrollment.Text = "Enrollment"
        btnEnrollment.UseVisualStyleBackColor = False
        ' 
        ' btnCourseSchedule
        ' 
        btnCourseSchedule.BackColor = Color.Transparent
        btnCourseSchedule.Dock = DockStyle.Top
        btnCourseSchedule.FlatStyle = FlatStyle.Flat
        btnCourseSchedule.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnCourseSchedule.ForeColor = Color.White
        btnCourseSchedule.Location = New Point(0, 76)
        btnCourseSchedule.Name = "btnCourseSchedule"
        btnCourseSchedule.Size = New Size(293, 76)
        btnCourseSchedule.TabIndex = 3
        btnCourseSchedule.Text = "Course / Schedule"
        btnCourseSchedule.UseVisualStyleBackColor = False
        ' 
        ' btnStudentInfo
        ' 
        btnStudentInfo.BackColor = Color.Transparent
        btnStudentInfo.Dock = DockStyle.Top
        btnStudentInfo.FlatStyle = FlatStyle.Flat
        btnStudentInfo.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnStudentInfo.ForeColor = Color.White
        btnStudentInfo.Location = New Point(0, 0)
        btnStudentInfo.Name = "btnStudentInfo"
        btnStudentInfo.Size = New Size(293, 76)
        btnStudentInfo.TabIndex = 4
        btnStudentInfo.Text = "Student Information"
        btnStudentInfo.UseVisualStyleBackColor = False
        ' 
        ' pnlMain
        ' 
        pnlMain.BackColor = SystemColors.ControlLight
        pnlMain.Controls.Add(cardStudent)
        pnlMain.Controls.Add(cardCourse)
        pnlMain.Controls.Add(cardEnrollment)
        pnlMain.Controls.Add(grpSummary)
        pnlMain.Controls.Add(grpNotes)
        pnlMain.Dock = DockStyle.Fill
        pnlMain.Location = New Point(293, 70)
        pnlMain.Name = "pnlMain"
        pnlMain.Size = New Size(1072, 577)
        pnlMain.TabIndex = 0
        ' 
        ' cardStudent
        ' 
        cardStudent.BackColor = Color.LightBlue
        cardStudent.Controls.Add(lblCardStudentTitle)
        cardStudent.Controls.Add(lblCardStudentDesc)
        cardStudent.Font = New Font("Segoe UI", 12F)
        cardStudent.Location = New Point(50, 34)
        cardStudent.Name = "cardStudent"
        cardStudent.Size = New Size(250, 92)
        cardStudent.TabIndex = 0
        ' 
        ' lblCardStudentTitle
        ' 
        lblCardStudentTitle.AutoSize = True
        lblCardStudentTitle.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        lblCardStudentTitle.Location = New Point(12, 12)
        lblCardStudentTitle.Name = "lblCardStudentTitle"
        lblCardStudentTitle.Size = New Size(175, 23)
        lblCardStudentTitle.TabIndex = 0
        lblCardStudentTitle.Text = "Student Information"
        ' 
        ' lblCardStudentDesc
        ' 
        lblCardStudentDesc.AutoSize = True
        lblCardStudentDesc.Font = New Font("Segoe UI", 9F)
        lblCardStudentDesc.Location = New Point(12, 42)
        lblCardStudentDesc.Name = "lblCardStudentDesc"
        lblCardStudentDesc.Size = New Size(169, 20)
        lblCardStudentDesc.TabIndex = 1
        lblCardStudentDesc.Text = "Manage student records"
        ' 
        ' cardCourse
        ' 
        cardCourse.BackColor = Color.LightSkyBlue
        cardCourse.Controls.Add(lblCardCourseTitle)
        cardCourse.Controls.Add(lblCardCourseDesc)
        cardCourse.Font = New Font("Segoe UI", 12F)
        cardCourse.Location = New Point(360, 34)
        cardCourse.Name = "cardCourse"
        cardCourse.Size = New Size(250, 92)
        cardCourse.TabIndex = 1
        ' 
        ' lblCardCourseTitle
        ' 
        lblCardCourseTitle.AutoSize = True
        lblCardCourseTitle.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        lblCardCourseTitle.Location = New Point(12, 12)
        lblCardCourseTitle.Name = "lblCardCourseTitle"
        lblCardCourseTitle.Size = New Size(154, 23)
        lblCardCourseTitle.TabIndex = 0
        lblCardCourseTitle.Text = "Course / Schedule"
        ' 
        ' lblCardCourseDesc
        ' 
        lblCardCourseDesc.AutoSize = True
        lblCardCourseDesc.Font = New Font("Segoe UI", 9F)
        lblCardCourseDesc.Location = New Point(12, 36)
        lblCardCourseDesc.Name = "lblCardCourseDesc"
        lblCardCourseDesc.Size = New Size(217, 20)
        lblCardCourseDesc.TabIndex = 1
        lblCardCourseDesc.Text = "Manage subjects and schedules"
        ' 
        ' cardEnrollment
        ' 
        cardEnrollment.BackColor = Color.LightCyan
        cardEnrollment.Controls.Add(lblCardEnrollTitle)
        cardEnrollment.Controls.Add(lblCardEnrollDesc)
        cardEnrollment.Font = New Font("Segoe UI", 12F)
        cardEnrollment.Location = New Point(670, 34)
        cardEnrollment.Name = "cardEnrollment"
        cardEnrollment.Size = New Size(250, 92)
        cardEnrollment.TabIndex = 2
        ' 
        ' lblCardEnrollTitle
        ' 
        lblCardEnrollTitle.AutoSize = True
        lblCardEnrollTitle.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        lblCardEnrollTitle.Location = New Point(12, 12)
        lblCardEnrollTitle.Name = "lblCardEnrollTitle"
        lblCardEnrollTitle.Size = New Size(98, 23)
        lblCardEnrollTitle.TabIndex = 0
        lblCardEnrollTitle.Text = "Enrollment"
        ' 
        ' lblCardEnrollDesc
        ' 
        lblCardEnrollDesc.AutoSize = True
        lblCardEnrollDesc.Font = New Font("Segoe UI", 9F)
        lblCardEnrollDesc.Location = New Point(12, 36)
        lblCardEnrollDesc.Name = "lblCardEnrollDesc"
        lblCardEnrollDesc.Size = New Size(187, 20)
        lblCardEnrollDesc.TabIndex = 1
        lblCardEnrollDesc.Text = "Process student enrollment"
        ' 
        ' grpSummary
        ' 
        grpSummary.BackColor = SystemColors.ScrollBar
        grpSummary.Controls.Add(Label4)
        grpSummary.Controls.Add(Label3)
        grpSummary.Controls.Add(Label2)
        grpSummary.Controls.Add(Label1)
        grpSummary.Controls.Add(lblTotalEnrolled)
        grpSummary.Controls.Add(lblTotalSubjects)
        grpSummary.Controls.Add(lblTotalCourses)
        grpSummary.Controls.Add(lblTotalStudents)
        grpSummary.Font = New Font("Segoe UI", 12F)
        grpSummary.Location = New Point(50, 177)
        grpSummary.Name = "grpSummary"
        grpSummary.Size = New Size(520, 158)
        grpSummary.TabIndex = 3
        grpSummary.TabStop = False
        grpSummary.Text = "System Summary"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(12, 117)
        Label4.Name = "Label4"
        Label4.Size = New Size(169, 28)
        Label4.TabIndex = 7
        Label4.Text = "Enrolled Students:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(12, 89)
        Label3.Name = "Label3"
        Label3.Size = New Size(136, 28)
        Label3.TabIndex = 6
        Label3.Text = "Total Subjects:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(164, 61)
        Label2.Name = "Label2"
        Label2.Size = New Size(23, 28)
        Label2.TabIndex = 5
        Label2.Text = "0"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(12, 33)
        Label1.Name = "Label1"
        Label1.Size = New Size(139, 28)
        Label1.TabIndex = 4
        Label1.Text = "Total Students:"
        ' 
        ' lblTotalEnrolled
        ' 
        lblTotalEnrolled.AutoSize = True
        lblTotalEnrolled.Location = New Point(187, 117)
        lblTotalEnrolled.Name = "lblTotalEnrolled"
        lblTotalEnrolled.Size = New Size(23, 28)
        lblTotalEnrolled.TabIndex = 0
        lblTotalEnrolled.Text = "0"
        ' 
        ' lblTotalSubjects
        ' 
        lblTotalSubjects.AutoSize = True
        lblTotalSubjects.Location = New Point(164, 89)
        lblTotalSubjects.Name = "lblTotalSubjects"
        lblTotalSubjects.Size = New Size(23, 28)
        lblTotalSubjects.TabIndex = 1
        lblTotalSubjects.Text = "0"
        ' 
        ' lblTotalCourses
        ' 
        lblTotalCourses.AutoSize = True
        lblTotalCourses.Location = New Point(12, 61)
        lblTotalCourses.Name = "lblTotalCourses"
        lblTotalCourses.Size = New Size(131, 28)
        lblTotalCourses.TabIndex = 2
        lblTotalCourses.Text = "Total Courses:"
        ' 
        ' lblTotalStudents
        ' 
        lblTotalStudents.AutoSize = True
        lblTotalStudents.Location = New Point(164, 33)
        lblTotalStudents.Name = "lblTotalStudents"
        lblTotalStudents.Size = New Size(23, 28)
        lblTotalStudents.TabIndex = 3
        lblTotalStudents.Text = "0"
        ' 
        ' grpNotes
        ' 
        grpNotes.Controls.Add(rtbNotes)
        grpNotes.Font = New Font("Segoe UI", 12F)
        grpNotes.Location = New Point(605, 243)
        grpNotes.Name = "grpNotes"
        grpNotes.Size = New Size(350, 300)
        grpNotes.TabIndex = 4
        grpNotes.TabStop = False
        grpNotes.Text = "Registrar Notes / Tasks"
        ' 
        ' rtbNotes
        ' 
        rtbNotes.Dock = DockStyle.Fill
        rtbNotes.Location = New Point(3, 30)
        rtbNotes.Name = "rtbNotes"
        rtbNotes.Size = New Size(344, 267)
        rtbNotes.TabIndex = 0
        rtbNotes.Text = "Verify student records" & vbLf & "Check schedules" & vbLf & "Process enrollments"
        ' 
        ' tmrClock
        ' 
        tmrClock.Enabled = True
        tmrClock.Interval = 1000
        ' 
        ' RegistrarDashboardFRM
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1365, 647)
        Controls.Add(pnlMain)
        Controls.Add(pnlSidebar)
        Controls.Add(pnlHeader)
        Name = "RegistrarDashboardFRM"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Registrar Dashboard"
        WindowState = FormWindowState.Maximized
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlSidebar.ResumeLayout(False)
        pnlMain.ResumeLayout(False)
        cardStudent.ResumeLayout(False)
        cardStudent.PerformLayout()
        cardCourse.ResumeLayout(False)
        cardCourse.PerformLayout()
        cardEnrollment.ResumeLayout(False)
        cardEnrollment.PerformLayout()
        grpSummary.ResumeLayout(False)
        grpSummary.PerformLayout()
        grpNotes.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblWelcome As Label
    Friend WithEvents btnLogoutTop As Button

    Friend WithEvents pnlSidebar As Panel
    Friend WithEvents btnStudentInfo As Button
    Friend WithEvents btnCourseSchedule As Button
    Friend WithEvents btnEnrollment As Button
    Friend WithEvents btnReports As Button
    Friend WithEvents btnLogout As Button

    Friend WithEvents pnlMain As Panel
    Friend WithEvents cardStudent As Panel
    Friend WithEvents lblCardStudentTitle As Label
    Friend WithEvents lblCardStudentDesc As Label

    Friend WithEvents cardCourse As Panel
    Friend WithEvents lblCardCourseTitle As Label
    Friend WithEvents lblCardCourseDesc As Label

    Friend WithEvents cardEnrollment As Panel
    Friend WithEvents lblCardEnrollTitle As Label
    Friend WithEvents lblCardEnrollDesc As Label

    Friend WithEvents grpSummary As GroupBox
    Friend WithEvents lblTotalStudents As Label
    Friend WithEvents lblTotalCourses As Label
    Friend WithEvents lblTotalSubjects As Label
    Friend WithEvents lblTotalEnrolled As Label

    Friend WithEvents grpNotes As GroupBox
    Friend WithEvents rtbNotes As RichTextBox

    Friend WithEvents tmrClock As Timer
    Friend WithEvents dtpregistrardashboard As DateTimePicker
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
End Class
