<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AdminReportsFRM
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
        lblSemester = New Label()
        cboSemester = New ComboBox()
        lblSchoolYear = New Label()
        txtSchoolYear = New TextBox()
        lblDateFrom = New Label()
        dtpFrom = New DateTimePicker()
        lblDateTo = New Label()
        dtpTo = New DateTimePicker()
        btnGenerate = New Button()
        btnClear = New Button()
        btnExport = New Button()
        grpReportPreview = New GroupBox()
        dgvReports = New DataGridView()
        grpSummary = New GroupBox()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        lblTotalRecords = New Label()
        lblTotalEnrolled = New Label()
        lblTotalBilling = New Label()
        lblTotalPayments = New Label()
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
        pnlHeader.Size = New Size(1286, 80)
        pnlHeader.TabIndex = 0
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Lucida Bright", 16F, FontStyle.Bold)
        lblTitle.ForeColor = Color.White
        lblTitle.Location = New Point(65, 18)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(216, 31)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Admin Reports"
        ' 
        ' lblSubtitle
        ' 
        lblSubtitle.AutoSize = True
        lblSubtitle.Font = New Font("Segoe UI", 9F)
        lblSubtitle.ForeColor = Color.White
        lblSubtitle.Location = New Point(27, 49)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New Size(293, 20)
        lblSubtitle.TabIndex = 1
        lblSubtitle.Text = "Enrollment and Financial Summary Reports"
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = Color.LightGray
        btnBack.FlatStyle = FlatStyle.Flat
        btnBack.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBack.Location = New Point(1124, 18)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(85, 42)
        btnBack.TabIndex = 2
        btnBack.Text = "Back"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' grpFilters
        ' 
        grpFilters.BackColor = SystemColors.ScrollBar
        grpFilters.Controls.Add(lblReportType)
        grpFilters.Controls.Add(cboReportType)
        grpFilters.Controls.Add(lblSemester)
        grpFilters.Controls.Add(cboSemester)
        grpFilters.Controls.Add(lblSchoolYear)
        grpFilters.Controls.Add(txtSchoolYear)
        grpFilters.Controls.Add(lblDateFrom)
        grpFilters.Controls.Add(dtpFrom)
        grpFilters.Controls.Add(lblDateTo)
        grpFilters.Controls.Add(dtpTo)
        grpFilters.Controls.Add(btnGenerate)
        grpFilters.Controls.Add(btnClear)
        grpFilters.Controls.Add(btnExport)
        grpFilters.Font = New Font("Segoe UI", 12F)
        grpFilters.Location = New Point(16, 96)
        grpFilters.Name = "grpFilters"
        grpFilters.Size = New Size(1258, 158)
        grpFilters.TabIndex = 1
        grpFilters.TabStop = False
        grpFilters.Text = "Report Filters"
        ' 
        ' lblReportType
        ' 
        lblReportType.AutoSize = True
        lblReportType.Location = New Point(11, 45)
        lblReportType.Name = "lblReportType"
        lblReportType.Size = New Size(121, 28)
        lblReportType.TabIndex = 0
        lblReportType.Text = "Report Type:"
        ' 
        ' cboReportType
        ' 
        cboReportType.DropDownStyle = ComboBoxStyle.DropDownList
        cboReportType.Items.AddRange(New Object() {"Enrollment Statistics Report", "Financial Summary Report"})
        cboReportType.Location = New Point(138, 42)
        cboReportType.Name = "cboReportType"
        cboReportType.Size = New Size(362, 36)
        cboReportType.TabIndex = 1
        ' 
        ' lblSemester
        ' 
        lblSemester.AutoSize = True
        lblSemester.Location = New Point(574, 45)
        lblSemester.Name = "lblSemester"
        lblSemester.Size = New Size(96, 28)
        lblSemester.TabIndex = 2
        lblSemester.Text = "Semester:"
        ' 
        ' cboSemester
        ' 
        cboSemester.DropDownStyle = ComboBoxStyle.DropDownList
        cboSemester.Items.AddRange(New Object() {"1st Semester", "2nd Semester", "Summer"})
        cboSemester.Location = New Point(676, 42)
        cboSemester.Name = "cboSemester"
        cboSemester.Size = New Size(150, 36)
        cboSemester.TabIndex = 3
        ' 
        ' lblSchoolYear
        ' 
        lblSchoolYear.AutoSize = True
        lblSchoolYear.Location = New Point(886, 42)
        lblSchoolYear.Name = "lblSchoolYear"
        lblSchoolYear.Size = New Size(117, 28)
        lblSchoolYear.TabIndex = 4
        lblSchoolYear.Text = "School Year:"
        ' 
        ' txtSchoolYear
        ' 
        txtSchoolYear.Location = New Point(1009, 39)
        txtSchoolYear.Name = "txtSchoolYear"
        txtSchoolYear.Size = New Size(203, 34)
        txtSchoolYear.TabIndex = 5
        ' 
        ' lblDateFrom
        ' 
        lblDateFrom.AutoSize = True
        lblDateFrom.Location = New Point(13, 94)
        lblDateFrom.Name = "lblDateFrom"
        lblDateFrom.Size = New Size(108, 28)
        lblDateFrom.TabIndex = 6
        lblDateFrom.Text = "Date From:"
        ' 
        ' dtpFrom
        ' 
        dtpFrom.Format = DateTimePickerFormat.Short
        dtpFrom.Location = New Point(127, 88)
        dtpFrom.Name = "dtpFrom"
        dtpFrom.Size = New Size(149, 34)
        dtpFrom.TabIndex = 7
        ' 
        ' lblDateTo
        ' 
        lblDateTo.AutoSize = True
        lblDateTo.Location = New Point(315, 93)
        lblDateTo.Name = "lblDateTo"
        lblDateTo.Size = New Size(82, 28)
        lblDateTo.TabIndex = 8
        lblDateTo.Text = "Date To:"
        ' 
        ' dtpTo
        ' 
        dtpTo.Format = DateTimePickerFormat.Short
        dtpTo.Location = New Point(403, 89)
        dtpTo.Name = "dtpTo"
        dtpTo.Size = New Size(154, 34)
        dtpTo.TabIndex = 9
        ' 
        ' btnGenerate
        ' 
        btnGenerate.BackColor = Color.FromArgb(CByte(40), CByte(167), CByte(69))
        btnGenerate.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        btnGenerate.ForeColor = Color.White
        btnGenerate.Location = New Point(924, 97)
        btnGenerate.Name = "btnGenerate"
        btnGenerate.Size = New Size(120, 51)
        btnGenerate.TabIndex = 10
        btnGenerate.Text = "Generate"
        btnGenerate.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        btnClear.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        btnClear.ForeColor = Color.White
        btnClear.Location = New Point(1057, 97)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(91, 50)
        btnClear.TabIndex = 11
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnExport
        ' 
        btnExport.BackColor = Color.FromArgb(CByte(255), CByte(193), CByte(7))
        btnExport.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        btnExport.ForeColor = Color.Black
        btnExport.Location = New Point(1156, 96)
        btnExport.Name = "btnExport"
        btnExport.Size = New Size(96, 50)
        btnExport.TabIndex = 13
        btnExport.Text = "Export"
        btnExport.UseVisualStyleBackColor = False
        ' 
        ' grpReportPreview
        ' 
        grpReportPreview.Controls.Add(dgvReports)
        grpReportPreview.Font = New Font("Segoe UI", 10F)
        grpReportPreview.Location = New Point(16, 272)
        grpReportPreview.Name = "grpReportPreview"
        grpReportPreview.Size = New Size(866, 420)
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
        dgvReports.Size = New Size(860, 391)
        dgvReports.TabIndex = 0
        ' 
        ' grpSummary
        ' 
        grpSummary.BackColor = SystemColors.ScrollBar
        grpSummary.Controls.Add(Label6)
        grpSummary.Controls.Add(Label5)
        grpSummary.Controls.Add(Label4)
        grpSummary.Controls.Add(Label3)
        grpSummary.Controls.Add(Label2)
        grpSummary.Controls.Add(Label1)
        grpSummary.Controls.Add(lblTotalRecords)
        grpSummary.Controls.Add(lblTotalEnrolled)
        grpSummary.Controls.Add(lblTotalBilling)
        grpSummary.Controls.Add(lblTotalPayments)
        grpSummary.Controls.Add(lblGeneratedBy)
        grpSummary.Controls.Add(lblGeneratedDate)
        grpSummary.Font = New Font("Segoe UI", 12F)
        grpSummary.Location = New Point(902, 272)
        grpSummary.Name = "grpSummary"
        grpSummary.Size = New Size(372, 227)
        grpSummary.TabIndex = 3
        grpSummary.TabStop = False
        grpSummary.Text = "Summary"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(12, 178)
        Label6.Name = "Label6"
        Label6.Size = New Size(153, 28)
        Label6.TabIndex = 11
        Label6.Text = "Generated Date:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(12, 150)
        Label5.Name = "Label5"
        Label5.Size = New Size(133, 28)
        Label5.TabIndex = 10
        Label5.Text = "Generated By:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(12, 122)
        Label4.Name = "Label4"
        Label4.Size = New Size(146, 28)
        Label4.TabIndex = 9
        Label4.Text = "Total Payments:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(12, 94)
        Label3.Name = "Label3"
        Label3.Size = New Size(117, 28)
        Label3.TabIndex = 8
        Label3.Text = "Total Billing:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(12, 58)
        Label2.Name = "Label2"
        Label2.Size = New Size(135, 28)
        Label2.TabIndex = 7
        Label2.Text = "Total Enrolled:"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(12, 30)
        Label1.Name = "Label1"
        Label1.Size = New Size(132, 28)
        Label1.TabIndex = 6
        Label1.Text = "Total Records:"
        ' 
        ' lblTotalRecords
        ' 
        lblTotalRecords.AutoSize = True
        lblTotalRecords.Location = New Point(153, 30)
        lblTotalRecords.Name = "lblTotalRecords"
        lblTotalRecords.Size = New Size(23, 28)
        lblTotalRecords.TabIndex = 0
        lblTotalRecords.Text = "0"
        ' 
        ' lblTotalEnrolled
        ' 
        lblTotalEnrolled.AutoSize = True
        lblTotalEnrolled.Location = New Point(153, 58)
        lblTotalEnrolled.Name = "lblTotalEnrolled"
        lblTotalEnrolled.Size = New Size(23, 28)
        lblTotalEnrolled.TabIndex = 1
        lblTotalEnrolled.Text = "0"
        ' 
        ' lblTotalBilling
        ' 
        lblTotalBilling.AutoSize = True
        lblTotalBilling.Location = New Point(153, 94)
        lblTotalBilling.Name = "lblTotalBilling"
        lblTotalBilling.Size = New Size(23, 28)
        lblTotalBilling.TabIndex = 2
        lblTotalBilling.Text = "0"
        ' 
        ' lblTotalPayments
        ' 
        lblTotalPayments.AutoSize = True
        lblTotalPayments.Location = New Point(155, 122)
        lblTotalPayments.Name = "lblTotalPayments"
        lblTotalPayments.Size = New Size(23, 28)
        lblTotalPayments.TabIndex = 3
        lblTotalPayments.Text = "0"
        ' 
        ' lblGeneratedBy
        ' 
        lblGeneratedBy.AutoSize = True
        lblGeneratedBy.Location = New Point(153, 150)
        lblGeneratedBy.Name = "lblGeneratedBy"
        lblGeneratedBy.Size = New Size(23, 28)
        lblGeneratedBy.TabIndex = 4
        lblGeneratedBy.Text = "0"
        ' 
        ' lblGeneratedDate
        ' 
        lblGeneratedDate.AutoSize = True
        lblGeneratedDate.Location = New Point(171, 178)
        lblGeneratedDate.Name = "lblGeneratedDate"
        lblGeneratedDate.Size = New Size(20, 28)
        lblGeneratedDate.TabIndex = 5
        lblGeneratedDate.Text = "-"
        ' 
        ' tmrClock
        ' 
        tmrClock.Enabled = True
        tmrClock.Interval = 1000
        ' 
        ' AdminReportsFRM
        ' 
        BackColor = SystemColors.ButtonFace
        ClientSize = New Size(1286, 720)
        Controls.Add(pnlHeader)
        Controls.Add(grpFilters)
        Controls.Add(grpReportPreview)
        Controls.Add(grpSummary)
        Name = "AdminReportsFRM"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Admin Reports"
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
    Friend WithEvents lblSemester As Label
    Friend WithEvents cboSemester As ComboBox
    Friend WithEvents lblSchoolYear As Label
    Friend WithEvents txtSchoolYear As TextBox
    Friend WithEvents lblDateFrom As Label
    Friend WithEvents dtpFrom As DateTimePicker
    Friend WithEvents lblDateTo As Label
    Friend WithEvents dtpTo As DateTimePicker
    Friend WithEvents btnGenerate As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnExport As Button

    Friend WithEvents grpReportPreview As GroupBox
    Friend WithEvents dgvReports As DataGridView

    Friend WithEvents grpSummary As GroupBox
    Friend WithEvents lblTotalRecords As Label
    Friend WithEvents lblTotalEnrolled As Label
    Friend WithEvents lblTotalBilling As Label
    Friend WithEvents lblTotalPayments As Label
    Friend WithEvents lblGeneratedBy As Label
    Friend WithEvents lblGeneratedDate As Label

    Friend WithEvents tmrClock As Timer
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label6 As Label
End Class
