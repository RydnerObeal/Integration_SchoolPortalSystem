<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class RegistrarReportsFRM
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
        pnlHeader = New Panel()
        lblTitle = New Label()
        lblSubtitle = New Label()
        btnBack = New Button()
        grpFilters = New GroupBox()
        lblReportType = New Label()
        cboReportType = New ComboBox()
        lblSemester = New Label()
        cboSemester = New ComboBox()
        lblSchoolYear = New Label()
        txtSchoolYear = New TextBox()
        lblCourse = New Label()
        cboCourse = New ComboBox()
        lblSubject = New Label()
        cboSubject = New ComboBox()
        btnGenerate = New Button()
        btnClear = New Button()
        btnPrint = New Button()
        btnExport = New Button()
        grpReportView = New GroupBox()
        dgvReports = New DataGridView()
        grpSummary = New GroupBox()
        lblTotalRecords = New Label()
        lblGeneratedBy = New Label()
        lblGeneratedDate = New Label()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        pnlHeader.SuspendLayout()
        grpFilters.SuspendLayout()
        grpReportView.SuspendLayout()
        CType(dgvReports, ComponentModel.ISupportInitialize).BeginInit()
        grpSummary.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.Blue
        pnlHeader.Controls.Add(lblTitle)
        pnlHeader.Controls.Add(lblSubtitle)
        pnlHeader.Controls.Add(btnBack)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(1222, 92)
        pnlHeader.TabIndex = 0
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Lucida Bright", 18.0F, FontStyle.Bold)
        lblTitle.ForeColor = SystemColors.ButtonHighlight
        lblTitle.Location = New Point(46, 21)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(282, 34)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Registrar Reports"
        ' 
        ' lblSubtitle
        ' 
        lblSubtitle.AutoSize = True
        lblSubtitle.Font = New Font("Segoe UI", 9.0F)
        lblSubtitle.ForeColor = SystemColors.ButtonHighlight
        lblSubtitle.Location = New Point(19, 55)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New Size(340, 20)
        lblSubtitle.TabIndex = 1
        lblSubtitle.Text = "Generate enrollment and subject summary reports"
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = Color.FromArgb(CByte(220), CByte(53), CByte(69))
        btnBack.FlatStyle = FlatStyle.Flat
        btnBack.Font = New Font("Segoe UI Semibold", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBack.ForeColor = Color.White
        btnBack.Location = New Point(1099, 26)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(91, 40)
        btnBack.TabIndex = 2
        btnBack.Text = "Back"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' grpFilters
        ' 
        grpFilters.BackColor = SystemColors.ControlLight
        grpFilters.Controls.Add(lblReportType)
        grpFilters.Controls.Add(cboReportType)
        grpFilters.Controls.Add(lblSemester)
        grpFilters.Controls.Add(cboSemester)
        grpFilters.Controls.Add(lblSchoolYear)
        grpFilters.Controls.Add(txtSchoolYear)
        grpFilters.Controls.Add(lblCourse)
        grpFilters.Controls.Add(cboCourse)
        grpFilters.Controls.Add(lblSubject)
        grpFilters.Controls.Add(cboSubject)
        grpFilters.Controls.Add(btnGenerate)
        grpFilters.Controls.Add(btnClear)
        grpFilters.Controls.Add(btnPrint)
        grpFilters.Controls.Add(btnExport)
        grpFilters.Font = New Font("Segoe UI", 12.0F)
        grpFilters.Location = New Point(16, 98)
        grpFilters.Name = "grpFilters"
        grpFilters.Size = New Size(1174, 200)
        grpFilters.TabIndex = 1
        grpFilters.TabStop = False
        grpFilters.Text = "Report Filters"
        ' 
        ' lblReportType
        ' 
        lblReportType.Location = New Point(15, 40)
        lblReportType.Name = "lblReportType"
        lblReportType.Size = New Size(121, 33)
        lblReportType.TabIndex = 0
        lblReportType.Text = "Report Type:"
        ' 
        ' cboReportType
        ' 
        cboReportType.DropDownStyle = ComboBoxStyle.DropDownList
        cboReportType.Items.AddRange(New Object() {"Official Enrollment List", "Subject Enrollment Summary"})
        cboReportType.Location = New Point(139, 37)
        cboReportType.Name = "cboReportType"
        cboReportType.Size = New Size(327, 36)
        cboReportType.TabIndex = 1
        ' 
        ' lblSemester
        ' 
        lblSemester.Location = New Point(15, 142)
        lblSemester.Name = "lblSemester"
        lblSemester.Size = New Size(100, 23)
        lblSemester.TabIndex = 2
        lblSemester.Text = "Semester:"
        ' 
        ' cboSemester
        ' 
        cboSemester.DropDownStyle = ComboBoxStyle.DropDownList
        cboSemester.Items.AddRange(New Object() {"1st Semester", "2nd Semester", "Summer"})
        cboSemester.Location = New Point(139, 139)
        cboSemester.Name = "cboSemester"
        cboSemester.Size = New Size(265, 36)
        cboSemester.TabIndex = 3
        ' 
        ' lblSchoolYear
        ' 
        lblSchoolYear.Location = New Point(464, 92)
        lblSchoolYear.Name = "lblSchoolYear"
        lblSchoolYear.Size = New Size(117, 40)
        lblSchoolYear.TabIndex = 4
        lblSchoolYear.Text = "School Year:"
        ' 
        ' txtSchoolYear
        ' 
        txtSchoolYear.Location = New Point(587, 89)
        txtSchoolYear.Name = "txtSchoolYear"
        txtSchoolYear.PlaceholderText = "2025-2026"
        txtSchoolYear.Size = New Size(164, 34)
        txtSchoolYear.TabIndex = 5
        ' 
        ' lblCourse
        ' 
        lblCourse.Location = New Point(15, 92)
        lblCourse.Name = "lblCourse"
        lblCourse.Size = New Size(100, 23)
        lblCourse.TabIndex = 6
        lblCourse.Text = "Course:"
        ' 
        ' cboCourse
        ' 
        cboCourse.DropDownStyle = ComboBoxStyle.DropDownList
        cboCourse.Location = New Point(139, 89)
        cboCourse.Name = "cboCourse"
        cboCourse.Size = New Size(265, 36)
        cboCourse.TabIndex = 7
        ' 
        ' lblSubject
        ' 
        lblSubject.Location = New Point(464, 142)
        lblSubject.Name = "lblSubject"
        lblSubject.Size = New Size(100, 23)
        lblSubject.TabIndex = 8
        lblSubject.Text = "Subject:"
        ' 
        ' cboSubject
        ' 
        cboSubject.DropDownStyle = ComboBoxStyle.DropDownList
        cboSubject.Location = New Point(587, 139)
        cboSubject.Name = "cboSubject"
        cboSubject.Size = New Size(220, 36)
        cboSubject.TabIndex = 9
        ' 
        ' btnGenerate
        ' 
        btnGenerate.BackColor = Color.FromArgb(CByte(40), CByte(167), CByte(69))
        btnGenerate.FlatStyle = FlatStyle.Flat
        btnGenerate.Font = New Font("Segoe UI Semibold", 12.0F, FontStyle.Bold)
        btnGenerate.ForeColor = Color.White
        btnGenerate.Location = New Point(1026, 85)
        btnGenerate.Name = "btnGenerate"
        btnGenerate.Size = New Size(130, 38)
        btnGenerate.TabIndex = 10
        btnGenerate.Text = "Generate Report"
        btnGenerate.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        btnClear.FlatStyle = FlatStyle.Flat
        btnClear.Font = New Font("Segoe UI Semibold", 12.0F, FontStyle.Bold)
        btnClear.ForeColor = Color.White
        btnClear.Location = New Point(953, 139)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(80, 38)
        btnClear.TabIndex = 11
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnPrint
        ' 
        btnPrint.BackColor = Color.FromArgb(CByte(23), CByte(162), CByte(184))
        btnPrint.FlatStyle = FlatStyle.Flat
        btnPrint.Font = New Font("Segoe UI Semibold", 12.0F, FontStyle.Bold)
        btnPrint.ForeColor = Color.White
        btnPrint.Location = New Point(1052, 139)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(80, 38)
        btnPrint.TabIndex = 12
        btnPrint.Text = "Print"
        btnPrint.UseVisualStyleBackColor = False
        ' 
        ' btnExport
        ' 
        btnExport.BackColor = Color.FromArgb(CByte(255), CByte(193), CByte(7))
        btnExport.FlatStyle = FlatStyle.Flat
        btnExport.Font = New Font("Segoe UI Semibold", 12.0F, FontStyle.Bold)
        btnExport.ForeColor = Color.Black
        btnExport.Location = New Point(915, 86)
        btnExport.Name = "btnExport"
        btnExport.Size = New Size(93, 36)
        btnExport.TabIndex = 13
        btnExport.Text = "Export"
        btnExport.UseVisualStyleBackColor = False
        ' 
        ' grpReportView
        ' 
        grpReportView.Controls.Add(dgvReports)
        grpReportView.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        grpReportView.Location = New Point(31, 315)
        grpReportView.Name = "grpReportView"
        grpReportView.Size = New Size(1159, 420)
        grpReportView.TabIndex = 2
        grpReportView.TabStop = False
        grpReportView.Text = "Report Preview"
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
        dgvReports.Size = New Size(1153, 391)
        dgvReports.TabIndex = 0
        ' 
        ' grpSummary
        ' 
        grpSummary.BackColor = SystemColors.ControlLight
        grpSummary.Controls.Add(Label3)
        grpSummary.Controls.Add(Label2)
        grpSummary.Controls.Add(Label1)
        grpSummary.Controls.Add(lblTotalRecords)
        grpSummary.Controls.Add(lblGeneratedBy)
        grpSummary.Controls.Add(lblGeneratedDate)
        grpSummary.Font = New Font("Segoe UI", 12.0F)
        grpSummary.Location = New Point(34, 754)
        grpSummary.Name = "grpSummary"
        grpSummary.Size = New Size(355, 163)
        grpSummary.TabIndex = 3
        grpSummary.TabStop = False
        grpSummary.Text = "Report Summary"
        ' 
        ' lblTotalRecords
        ' 
        lblTotalRecords.AutoSize = True
        lblTotalRecords.Location = New Point(145, 30)
        lblTotalRecords.Name = "lblTotalRecords"
        lblTotalRecords.Size = New Size(20, 28)
        lblTotalRecords.TabIndex = 0
        lblTotalRecords.Text = "-"
        ' 
        ' lblGeneratedBy
        ' 
        lblGeneratedBy.AutoSize = True
        lblGeneratedBy.Location = New Point(145, 71)
        lblGeneratedBy.Name = "lblGeneratedBy"
        lblGeneratedBy.Size = New Size(20, 28)
        lblGeneratedBy.TabIndex = 1
        lblGeneratedBy.Text = "-"
        ' 
        ' lblGeneratedDate
        ' 
        lblGeneratedDate.AutoSize = True
        lblGeneratedDate.Location = New Point(171, 111)
        lblGeneratedDate.Name = "lblGeneratedDate"
        lblGeneratedDate.Size = New Size(20, 28)
        lblGeneratedDate.TabIndex = 2
        lblGeneratedDate.Text = "-"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(12, 30)
        Label1.Name = "Label1"
        Label1.Size = New Size(132, 28)
        Label1.TabIndex = 3
        Label1.Text = "Total Records:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(12, 71)
        Label2.Name = "Label2"
        Label2.Size = New Size(133, 28)
        Label2.TabIndex = 4
        Label2.Text = "Generated By:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(12, 111)
        Label3.Name = "Label3"
        Label3.Size = New Size(153, 28)
        Label3.TabIndex = 5
        Label3.Text = "Generated Date:"
        ' 
        ' RegistrarReportsFRM
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.Control
        ClientSize = New Size(1222, 943)
        Controls.Add(pnlHeader)
        Controls.Add(grpFilters)
        Controls.Add(grpReportView)
        Controls.Add(grpSummary)
        Name = "RegistrarReportsFRM"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Registrar Reports"
        WindowState = FormWindowState.Maximized
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        grpFilters.ResumeLayout(False)
        grpFilters.PerformLayout()
        grpReportView.ResumeLayout(False)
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
    Friend WithEvents lblSemester As Label
    Friend WithEvents cboSemester As ComboBox
    Friend WithEvents lblSchoolYear As Label
    Friend WithEvents txtSchoolYear As TextBox
    Friend WithEvents lblCourse As Label
    Friend WithEvents cboCourse As ComboBox
    Friend WithEvents lblSubject As Label
    Friend WithEvents cboSubject As ComboBox
    Friend WithEvents btnGenerate As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnPrint As Button
    Friend WithEvents btnExport As Button

    Friend WithEvents grpReportView As GroupBox
    Friend WithEvents dgvReports As DataGridView

    Friend WithEvents grpSummary As GroupBox
    Friend WithEvents lblTotalRecords As Label
    Friend WithEvents lblGeneratedBy As Label
    Friend WithEvents lblGeneratedDate As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
End Class
