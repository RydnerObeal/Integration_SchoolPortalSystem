<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FacultyReportsFRM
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
        components = New ComponentModel.Container()
        pnlHeader = New Panel()
        lblTitle = New Label()
        lblSubtitle = New Label()
        btnBack = New Button()
        grpFilters = New GroupBox()
        lblReportType = New Label()
        cboReportType = New ComboBox()
        lblSubjectCode = New Label()
        cboSubjectCode = New ComboBox()
        lblSubjectName = New Label()
        txtSubjectName = New TextBox()
        lblSemester = New Label()
        cboSemester = New ComboBox()
        lblSchoolYear = New Label()
        txtSchoolYear = New TextBox()
        btnGenerate = New Button()
        btnClear = New Button()
        btnPrint = New Button()
        btnExport = New Button()
        grpReportPreview = New GroupBox()
        dgvReports = New DataGridView()
        grpSummary = New GroupBox()
        lblTotalRecords = New Label()
        lblTotalStudents = New Label()
        lblSubmittedGrades = New Label()
        lblPendingGrades = New Label()
        lblGeneratedBy = New Label()
        lblGeneratedDate = New Label()
        tmrClock = New Timer(components)
        pnlHeader.SuspendLayout()
        grpFilters.SuspendLayout()
        grpReportPreview.SuspendLayout()
        CType(dgvReports, ComponentModel.ISupportInitialize).BeginInit()
        grpSummary.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        pnlHeader.Controls.Add(lblTitle)
        pnlHeader.Controls.Add(lblSubtitle)
        pnlHeader.Controls.Add(btnBack)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(1275, 80)
        pnlHeader.TabIndex = 0
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Lucida Bright", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.ForeColor = Color.White
        lblTitle.Location = New Point(28, 13)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(235, 31)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Faculty Reports"
        ' 
        ' lblSubtitle
        ' 
        lblSubtitle.AutoSize = True
        lblSubtitle.Font = New Font("Segoe UI", 9F)
        lblSubtitle.ForeColor = Color.White
        lblSubtitle.Location = New Point(12, 44)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New Size(275, 20)
        lblSubtitle.TabIndex = 1
        lblSubtitle.Text = "Class List and Grade Submission Reports"
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = Color.LightGray
        btnBack.FlatStyle = FlatStyle.Flat
        btnBack.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBack.Location = New Point(1151, 20)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(93, 44)
        btnBack.TabIndex = 2
        btnBack.Text = "Back"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' grpFilters
        ' 
        grpFilters.BackColor = SystemColors.ScrollBar
        grpFilters.Controls.Add(lblReportType)
        grpFilters.Controls.Add(cboReportType)
        grpFilters.Controls.Add(lblSubjectCode)
        grpFilters.Controls.Add(cboSubjectCode)
        grpFilters.Controls.Add(lblSubjectName)
        grpFilters.Controls.Add(txtSubjectName)
        grpFilters.Controls.Add(lblSemester)
        grpFilters.Controls.Add(cboSemester)
        grpFilters.Controls.Add(lblSchoolYear)
        grpFilters.Controls.Add(txtSchoolYear)
        grpFilters.Controls.Add(btnGenerate)
        grpFilters.Controls.Add(btnClear)
        grpFilters.Controls.Add(btnPrint)
        grpFilters.Controls.Add(btnExport)
        grpFilters.Font = New Font("Segoe UI", 12F)
        grpFilters.Location = New Point(12, 100)
        grpFilters.Name = "grpFilters"
        grpFilters.Size = New Size(1251, 147)
        grpFilters.TabIndex = 1
        grpFilters.TabStop = False
        grpFilters.Text = "Report Filters"
        ' 
        ' lblReportType
        ' 
        lblReportType.AutoSize = True
        lblReportType.Location = New Point(12, 44)
        lblReportType.Name = "lblReportType"
        lblReportType.Size = New Size(121, 28)
        lblReportType.TabIndex = 0
        lblReportType.Text = "Report Type:"
        ' 
        ' cboReportType
        ' 
        cboReportType.DropDownStyle = ComboBoxStyle.DropDownList
        cboReportType.Items.AddRange(New Object() {"Class List per Subject", "Grade Submission Summary"})
        cboReportType.Location = New Point(156, 40)
        cboReportType.Name = "cboReportType"
        cboReportType.Size = New Size(308, 36)
        cboReportType.TabIndex = 1
        ' 
        ' lblSubjectCode
        ' 
        lblSubjectCode.AutoSize = True
        lblSubjectCode.Location = New Point(523, 43)
        lblSubjectCode.Name = "lblSubjectCode"
        lblSubjectCode.Size = New Size(132, 28)
        lblSubjectCode.TabIndex = 2
        lblSubjectCode.Text = "Subject Code:"
        ' 
        ' cboSubjectCode
        ' 
        cboSubjectCode.DropDownStyle = ComboBoxStyle.DropDownList
        cboSubjectCode.Location = New Point(661, 36)
        cboSubjectCode.Name = "cboSubjectCode"
        cboSubjectCode.Size = New Size(200, 36)
        cboSubjectCode.TabIndex = 3
        ' 
        ' lblSubjectName
        ' 
        lblSubjectName.AutoSize = True
        lblSubjectName.Location = New Point(12, 97)
        lblSubjectName.Name = "lblSubjectName"
        lblSubjectName.Size = New Size(138, 28)
        lblSubjectName.TabIndex = 4
        lblSubjectName.Text = "Subject Name:"
        ' 
        ' txtSubjectName
        ' 
        txtSubjectName.Location = New Point(156, 94)
        txtSubjectName.Name = "txtSubjectName"
        txtSubjectName.ReadOnly = True
        txtSubjectName.Size = New Size(260, 34)
        txtSubjectName.TabIndex = 5
        ' 
        ' lblSemester
        ' 
        lblSemester.AutoSize = True
        lblSemester.Location = New Point(457, 97)
        lblSemester.Name = "lblSemester"
        lblSemester.Size = New Size(96, 28)
        lblSemester.TabIndex = 6
        lblSemester.Text = "Semester:"
        ' 
        ' cboSemester
        ' 
        cboSemester.DropDownStyle = ComboBoxStyle.DropDownList
        cboSemester.Items.AddRange(New Object() {"1st Semester", "2nd Semester", "Summer"})
        cboSemester.Location = New Point(559, 94)
        cboSemester.Name = "cboSemester"
        cboSemester.Size = New Size(194, 36)
        cboSemester.TabIndex = 7
        ' 
        ' lblSchoolYear
        ' 
        lblSchoolYear.AutoSize = True
        lblSchoolYear.Location = New Point(893, 40)
        lblSchoolYear.Name = "lblSchoolYear"
        lblSchoolYear.Size = New Size(117, 28)
        lblSchoolYear.TabIndex = 8
        lblSchoolYear.Text = "School Year:"
        ' 
        ' txtSchoolYear
        ' 
        txtSchoolYear.Location = New Point(1016, 37)
        txtSchoolYear.Name = "txtSchoolYear"
        txtSchoolYear.Size = New Size(214, 34)
        txtSchoolYear.TabIndex = 9
        ' 
        ' btnGenerate
        ' 
        btnGenerate.BackColor = Color.FromArgb(CByte(40), CByte(167), CByte(69))
        btnGenerate.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        btnGenerate.ForeColor = Color.White
        btnGenerate.Location = New Point(1010, 93)
        btnGenerate.Name = "btnGenerate"
        btnGenerate.Size = New Size(117, 37)
        btnGenerate.TabIndex = 10
        btnGenerate.Text = "Generate"
        btnGenerate.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        btnClear.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        btnClear.ForeColor = Color.White
        btnClear.Location = New Point(1133, 93)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(80, 37)
        btnClear.TabIndex = 11
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnPrint
        ' 
        btnPrint.BackColor = Color.FromArgb(CByte(23), CByte(162), CByte(184))
        btnPrint.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        btnPrint.ForeColor = Color.White
        btnPrint.Location = New Point(924, 93)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(80, 36)
        btnPrint.TabIndex = 12
        btnPrint.Text = "Print"
        btnPrint.UseVisualStyleBackColor = False
        ' 
        ' btnExport
        ' 
        btnExport.BackColor = Color.FromArgb(CByte(255), CByte(193), CByte(7))
        btnExport.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        btnExport.ForeColor = Color.Black
        btnExport.Location = New Point(838, 93)
        btnExport.Name = "btnExport"
        btnExport.Size = New Size(80, 36)
        btnExport.TabIndex = 13
        btnExport.Text = "Export"
        btnExport.UseVisualStyleBackColor = False
        ' 
        ' grpReportPreview
        ' 
        grpReportPreview.Controls.Add(dgvReports)
        grpReportPreview.Font = New Font("Segoe UI", 10F)
        grpReportPreview.Location = New Point(28, 263)
        grpReportPreview.Name = "grpReportPreview"
        grpReportPreview.Size = New Size(885, 420)
        grpReportPreview.TabIndex = 2
        grpReportPreview.TabStop = False
        grpReportPreview.Text = "Report Preview"
        ' 
        ' dgvReports
        ' 
        dgvReports.AllowUserToAddRows = False
        dgvReports.AllowUserToDeleteRows = False
        dgvReports.ColumnHeadersHeight = 29
        dgvReports.Dock = DockStyle.Fill
        dgvReports.Location = New Point(3, 26)
        dgvReports.Name = "dgvReports"
        dgvReports.ReadOnly = True
        dgvReports.RowHeadersWidth = 51
        dgvReports.Size = New Size(879, 391)
        dgvReports.TabIndex = 0
        ' 
        ' grpSummary
        ' 
        grpSummary.BackColor = SystemColors.ScrollBar
        grpSummary.Controls.Add(lblTotalRecords)
        grpSummary.Controls.Add(lblTotalStudents)
        grpSummary.Controls.Add(lblSubmittedGrades)
        grpSummary.Controls.Add(lblPendingGrades)
        grpSummary.Controls.Add(lblGeneratedBy)
        grpSummary.Controls.Add(lblGeneratedDate)
        grpSummary.Font = New Font("Segoe UI", 12F)
        grpSummary.Location = New Point(922, 263)
        grpSummary.Name = "grpSummary"
        grpSummary.Size = New Size(322, 220)
        grpSummary.TabIndex = 3
        grpSummary.TabStop = False
        grpSummary.Text = "Summary"
        ' 
        ' lblTotalRecords
        ' 
        lblTotalRecords.AutoSize = True
        lblTotalRecords.Location = New Point(12, 28)
        lblTotalRecords.Name = "lblTotalRecords"
        lblTotalRecords.Size = New Size(148, 28)
        lblTotalRecords.TabIndex = 0
        lblTotalRecords.Text = "Total Records: 0"
        ' 
        ' lblTotalStudents
        ' 
        lblTotalStudents.AutoSize = True
        lblTotalStudents.Location = New Point(12, 56)
        lblTotalStudents.Name = "lblTotalStudents"
        lblTotalStudents.Size = New Size(155, 28)
        lblTotalStudents.TabIndex = 1
        lblTotalStudents.Text = "Total Students: 0"
        ' 
        ' lblSubmittedGrades
        ' 
        lblSubmittedGrades.AutoSize = True
        lblSubmittedGrades.Location = New Point(12, 84)
        lblSubmittedGrades.Name = "lblSubmittedGrades"
        lblSubmittedGrades.Size = New Size(190, 28)
        lblSubmittedGrades.TabIndex = 2
        lblSubmittedGrades.Text = "Submitted Grades: 0"
        ' 
        ' lblPendingGrades
        ' 
        lblPendingGrades.AutoSize = True
        lblPendingGrades.Location = New Point(12, 112)
        lblPendingGrades.Name = "lblPendingGrades"
        lblPendingGrades.Size = New Size(169, 28)
        lblPendingGrades.TabIndex = 3
        lblPendingGrades.Text = "Pending Grades: 0"
        ' 
        ' lblGeneratedBy
        ' 
        lblGeneratedBy.AutoSize = True
        lblGeneratedBy.Location = New Point(12, 150)
        lblGeneratedBy.Name = "lblGeneratedBy"
        lblGeneratedBy.Size = New Size(199, 28)
        lblGeneratedBy.TabIndex = 4
        lblGeneratedBy.Text = "Generated By: Faculty"
        ' 
        ' lblGeneratedDate
        ' 
        lblGeneratedDate.AutoSize = True
        lblGeneratedDate.Location = New Point(12, 178)
        lblGeneratedDate.Name = "lblGeneratedDate"
        lblGeneratedDate.Size = New Size(153, 28)
        lblGeneratedDate.TabIndex = 5
        lblGeneratedDate.Text = "Generated Date:"
        ' 
        ' tmrClock
        ' 
        tmrClock.Enabled = True
        tmrClock.Interval = 1000
        ' 
        ' FacultyReportsFRM
        ' 
        BackColor = SystemColors.ButtonFace
        ClientSize = New Size(1275, 705)
        Controls.Add(pnlHeader)
        Controls.Add(grpFilters)
        Controls.Add(grpReportPreview)
        Controls.Add(grpSummary)
        Name = "FacultyReportsFRM"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Faculty Reports"
        WindowState = FormWindowState.Maximized
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        grpFilters.ResumeLayout(False)
        grpFilters.PerformLayout()
        grpReportPreview.ResumeLayout(False)
        CType(dgvReports, ComponentModel.ISupportInitialize).EndInit()
        grpSummary.ResumeLayout(False)
        grpSummary.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents btnBack As Button

    Friend WithEvents grpFilters As GroupBox
    Friend WithEvents lblReportType As Label
    Friend WithEvents cboReportType As ComboBox
    Friend WithEvents lblSubjectCode As Label
    Friend WithEvents cboSubjectCode As ComboBox
    Friend WithEvents lblSubjectName As Label
    Friend WithEvents txtSubjectName As TextBox
    Friend WithEvents lblSemester As Label
    Friend WithEvents cboSemester As ComboBox
    Friend WithEvents lblSchoolYear As Label
    Friend WithEvents txtSchoolYear As TextBox
    Friend WithEvents btnGenerate As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnPrint As Button
    Friend WithEvents btnExport As Button

    Friend WithEvents grpReportPreview As GroupBox
    Friend WithEvents dgvReports As DataGridView

    Friend WithEvents grpSummary As GroupBox
    Friend WithEvents lblTotalRecords As Label
    Friend WithEvents lblTotalStudents As Label
    Friend WithEvents lblSubmittedGrades As Label
    Friend WithEvents lblPendingGrades As Label
    Friend WithEvents lblGeneratedBy As Label
    Friend WithEvents lblGeneratedDate As Label

    Friend WithEvents tmrClock As Timer
End Class
