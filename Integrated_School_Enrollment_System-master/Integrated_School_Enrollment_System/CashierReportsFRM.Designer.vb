<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CashierReportsFRM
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
        lblDateFrom = New Label()
        dtpFrom = New DateTimePicker()
        lblDateTo = New Label()
        dtpTo = New DateTimePicker()
        lblStudent = New Label()
        cboStudent = New ComboBox()
        btnGenerate = New Button()
        btnClear = New Button()
        btnPrint = New Button()
        btnExport = New Button()
        grpReportView = New GroupBox()
        dgvReports = New DataGridView()
        grpSummary = New GroupBox()
        lblTotalRecords = New Label()
        lblTotalAmount = New Label()
        lblGeneratedBy = New Label()
        lblGeneratedDate = New Label()
        tmrClock = New Timer(components)
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        pnlHeader.SuspendLayout()
        grpFilters.SuspendLayout()
        grpReportView.SuspendLayout()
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
        pnlHeader.Size = New Size(1196, 84)
        pnlHeader.TabIndex = 0
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Lucida Bright", 18F, FontStyle.Bold)
        lblTitle.ForeColor = Color.White
        lblTitle.Location = New Point(16, 20)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(256, 34)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Cashier Reports"
        ' 
        ' lblSubtitle
        ' 
        lblSubtitle.AutoSize = True
        lblSubtitle.Font = New Font("Segoe UI", 9F)
        lblSubtitle.ForeColor = Color.White
        lblSubtitle.Location = New Point(41, 54)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New Size(195, 20)
        lblSubtitle.TabIndex = 1
        lblSubtitle.Text = "Billing and Payment Reports"
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = Color.LightGray
        btnBack.FlatStyle = FlatStyle.Flat
        btnBack.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBack.ForeColor = Color.Black
        btnBack.Location = New Point(1076, 20)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(96, 40)
        btnBack.TabIndex = 2
        btnBack.Text = "Back"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' grpFilters
        ' 
        grpFilters.BackColor = SystemColors.ScrollBar
        grpFilters.Controls.Add(lblReportType)
        grpFilters.Controls.Add(cboReportType)
        grpFilters.Controls.Add(lblDateFrom)
        grpFilters.Controls.Add(dtpFrom)
        grpFilters.Controls.Add(lblDateTo)
        grpFilters.Controls.Add(dtpTo)
        grpFilters.Controls.Add(lblStudent)
        grpFilters.Controls.Add(cboStudent)
        grpFilters.Controls.Add(btnGenerate)
        grpFilters.Controls.Add(btnClear)
        grpFilters.Controls.Add(btnPrint)
        grpFilters.Controls.Add(btnExport)
        grpFilters.Font = New Font("Segoe UI", 12F)
        grpFilters.Location = New Point(16, 115)
        grpFilters.Name = "grpFilters"
        grpFilters.Size = New Size(1168, 158)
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
        cboReportType.Items.AddRange(New Object() {"Student Billing Statement", "Daily Payment Collection"})
        cboReportType.Location = New Point(139, 41)
        cboReportType.Name = "cboReportType"
        cboReportType.Size = New Size(220, 36)
        cboReportType.TabIndex = 1
        ' 
        ' lblDateFrom
        ' 
        lblDateFrom.AutoSize = True
        lblDateFrom.Location = New Point(452, 44)
        lblDateFrom.Name = "lblDateFrom"
        lblDateFrom.Size = New Size(108, 28)
        lblDateFrom.TabIndex = 2
        lblDateFrom.Text = "Date From:"
        ' 
        ' dtpFrom
        ' 
        dtpFrom.Format = DateTimePickerFormat.Short
        dtpFrom.Location = New Point(566, 39)
        dtpFrom.Name = "dtpFrom"
        dtpFrom.Size = New Size(150, 34)
        dtpFrom.TabIndex = 3
        ' 
        ' lblDateTo
        ' 
        lblDateTo.AutoSize = True
        lblDateTo.Location = New Point(452, 95)
        lblDateTo.Name = "lblDateTo"
        lblDateTo.Size = New Size(82, 28)
        lblDateTo.TabIndex = 4
        lblDateTo.Text = "Date To:"
        ' 
        ' dtpTo
        ' 
        dtpTo.Format = DateTimePickerFormat.Short
        dtpTo.Location = New Point(576, 90)
        dtpTo.Name = "dtpTo"
        dtpTo.Size = New Size(150, 34)
        dtpTo.TabIndex = 5
        ' 
        ' lblStudent
        ' 
        lblStudent.AutoSize = True
        lblStudent.Location = New Point(15, 95)
        lblStudent.Name = "lblStudent"
        lblStudent.Size = New Size(84, 28)
        lblStudent.TabIndex = 6
        lblStudent.Text = "Student:"
        ' 
        ' cboStudent
        ' 
        cboStudent.DropDownStyle = ComboBoxStyle.DropDownList
        cboStudent.Items.AddRange(New Object() {""})
        cboStudent.Location = New Point(105, 92)
        cboStudent.Name = "cboStudent"
        cboStudent.Size = New Size(320, 36)
        cboStudent.TabIndex = 7
        ' 
        ' btnGenerate
        ' 
        btnGenerate.BackColor = Color.FromArgb(CByte(40), CByte(167), CByte(69))
        btnGenerate.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        btnGenerate.ForeColor = Color.White
        btnGenerate.Location = New Point(832, 87)
        btnGenerate.Name = "btnGenerate"
        btnGenerate.Size = New Size(200, 44)
        btnGenerate.TabIndex = 8
        btnGenerate.Text = "Generate Report"
        btnGenerate.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.FromArgb(CByte(108), CByte(117), CByte(125))
        btnClear.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        btnClear.ForeColor = Color.White
        btnClear.Location = New Point(1050, 87)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(93, 44)
        btnClear.TabIndex = 9
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnPrint
        ' 
        btnPrint.BackColor = Color.FromArgb(CByte(23), CByte(162), CByte(184))
        btnPrint.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        btnPrint.ForeColor = Color.White
        btnPrint.Location = New Point(926, 33)
        btnPrint.Name = "btnPrint"
        btnPrint.Size = New Size(92, 44)
        btnPrint.TabIndex = 10
        btnPrint.Text = "Print"
        btnPrint.UseVisualStyleBackColor = False
        ' 
        ' btnExport
        ' 
        btnExport.BackColor = Color.FromArgb(CByte(255), CByte(193), CByte(7))
        btnExport.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        btnExport.ForeColor = Color.Black
        btnExport.Location = New Point(1037, 33)
        btnExport.Name = "btnExport"
        btnExport.Size = New Size(106, 44)
        btnExport.TabIndex = 11
        btnExport.Text = "Export"
        btnExport.UseVisualStyleBackColor = False
        ' 
        ' grpReportView
        ' 
        grpReportView.Controls.Add(dgvReports)
        grpReportView.Location = New Point(28, 279)
        grpReportView.Name = "grpReportView"
        grpReportView.Size = New Size(810, 420)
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
        dgvReports.Location = New Point(3, 23)
        dgvReports.Name = "dgvReports"
        dgvReports.ReadOnly = True
        dgvReports.RowHeadersWidth = 51
        dgvReports.Size = New Size(804, 394)
        dgvReports.TabIndex = 0
        ' 
        ' grpSummary
        ' 
        grpSummary.BackColor = SystemColors.ScrollBar
        grpSummary.Controls.Add(Label4)
        grpSummary.Controls.Add(Label3)
        grpSummary.Controls.Add(Label2)
        grpSummary.Controls.Add(Label1)
        grpSummary.Controls.Add(lblGeneratedDate)
        grpSummary.Controls.Add(lblGeneratedBy)
        grpSummary.Controls.Add(lblTotalRecords)
        grpSummary.Controls.Add(lblTotalAmount)
        grpSummary.Font = New Font("Segoe UI", 12F)
        grpSummary.Location = New Point(859, 288)
        grpSummary.Name = "grpSummary"
        grpSummary.Size = New Size(313, 173)
        grpSummary.TabIndex = 3
        grpSummary.TabStop = False
        grpSummary.Text = "Report Summary"
        ' 
        ' lblTotalRecords
        ' 
        lblTotalRecords.AutoSize = True
        lblTotalRecords.Location = New Point(150, 39)
        lblTotalRecords.Name = "lblTotalRecords"
        lblTotalRecords.Size = New Size(20, 28)
        lblTotalRecords.TabIndex = 0
        lblTotalRecords.Text = "-"
        ' 
        ' lblTotalAmount
        ' 
        lblTotalAmount.AutoSize = True
        lblTotalAmount.Location = New Point(150, 67)
        lblTotalAmount.Name = "lblTotalAmount"
        lblTotalAmount.Size = New Size(20, 28)
        lblTotalAmount.TabIndex = 1
        lblTotalAmount.Text = "-"
        ' 
        ' lblGeneratedBy
        ' 
        lblGeneratedBy.AutoSize = True
        lblGeneratedBy.Location = New Point(150, 95)
        lblGeneratedBy.Name = "lblGeneratedBy"
        lblGeneratedBy.Size = New Size(20, 28)
        lblGeneratedBy.TabIndex = 2
        lblGeneratedBy.Text = "-"
        ' 
        ' lblGeneratedDate
        ' 
        lblGeneratedDate.AutoSize = True
        lblGeneratedDate.Location = New Point(169, 123)
        lblGeneratedDate.Name = "lblGeneratedDate"
        lblGeneratedDate.Size = New Size(20, 28)
        lblGeneratedDate.TabIndex = 3
        lblGeneratedDate.Text = "-"
        ' 
        ' tmrClock
        ' 
        tmrClock.Enabled = True
        tmrClock.Interval = 1000
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(12, 39)
        Label1.Name = "Label1"
        Label1.Size = New Size(132, 28)
        Label1.TabIndex = 4
        Label1.Text = "Total Records:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(12, 67)
        Label2.Name = "Label2"
        Label2.Size = New Size(134, 28)
        Label2.TabIndex = 5
        Label2.Text = "Total Amount:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(12, 95)
        Label3.Name = "Label3"
        Label3.Size = New Size(133, 28)
        Label3.TabIndex = 6
        Label3.Text = "Generated By:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(12, 123)
        Label4.Name = "Label4"
        Label4.Size = New Size(153, 28)
        Label4.TabIndex = 7
        Label4.Text = "Generated Date:"
        ' 
        ' CashierReportsFRM
        ' 
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(1196, 715)
        Controls.Add(pnlHeader)
        Controls.Add(grpFilters)
        Controls.Add(grpReportView)
        Controls.Add(grpSummary)
        Name = "CashierReportsFRM"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Cashier Reports"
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
    Friend WithEvents lblDateFrom As Label
    Friend WithEvents dtpFrom As DateTimePicker
    Friend WithEvents lblDateTo As Label
    Friend WithEvents dtpTo As DateTimePicker
    Friend WithEvents lblStudent As Label
    Friend WithEvents cboStudent As ComboBox
    Friend WithEvents btnGenerate As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnPrint As Button
    Friend WithEvents btnExport As Button

    Friend WithEvents grpReportView As GroupBox
    Friend WithEvents dgvReports As DataGridView

    Friend WithEvents grpSummary As GroupBox
    Friend WithEvents lblTotalRecords As Label
    Friend WithEvents lblTotalAmount As Label
    Friend WithEvents lblGeneratedBy As Label
    Friend WithEvents lblGeneratedDate As Label

    Friend WithEvents tmrClock As Timer
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
End Class
