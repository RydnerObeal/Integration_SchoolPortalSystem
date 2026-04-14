Partial Class DASHBOARDCASHIERfrm
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        pnlHeader = New Panel()
        lblDateTimee = New Label()
        lblTitle = New Label()
        lblWelcome = New Label()
        lblDateTime = New Label()
        btnLogoutTop = New Button()
        pnlSidebar = New Panel()
        btnLogout = New Button()
        btnReports = New Button()
        btnPayments = New Button()
        btnBilling = New Button()
        pnlMain = New Panel()
        cardBilling = New Panel()
        lblBillingTitle = New Label()
        lblBillingDesc = New Label()
        cardPayments = New Panel()
        lblPaymentTitle = New Label()
        lblPaymentDesc = New Label()
        cardReports = New Panel()
        lblReportCardTitle = New Label()
        grpSummary = New GroupBox()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        lblTotalStudents = New Label()
        lblTotalBilling = New Label()
        lblTotalPayments = New Label()
        lblTodayCollection = New Label()
        grpTransactions = New GroupBox()
        dgvTransactions = New DataGridView()
        tmrClock = New Timer(components)
        pnlHeader.SuspendLayout()
        pnlSidebar.SuspendLayout()
        pnlMain.SuspendLayout()
        cardBilling.SuspendLayout()
        cardPayments.SuspendLayout()
        cardReports.SuspendLayout()
        grpSummary.SuspendLayout()
        grpTransactions.SuspendLayout()
        CType(dgvTransactions, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        pnlHeader.Controls.Add(lblDateTimee)
        pnlHeader.Controls.Add(lblTitle)
        pnlHeader.Controls.Add(lblWelcome)
        pnlHeader.Controls.Add(lblDateTime)
        pnlHeader.Controls.Add(btnLogoutTop)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(200, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(1088, 70)
        pnlHeader.TabIndex = 0
        ' 
        ' lblDateTimee
        ' 
        lblDateTimee.AutoSize = True
        lblDateTimee.Font = New Font("Segoe UI", 9F)
        lblDateTimee.ForeColor = Color.White
        lblDateTimee.Location = New Point(772, 36)
        lblDateTimee.Name = "lblDateTimee"
        lblDateTimee.Size = New Size(74, 20)
        lblDateTimee.TabIndex = 5
        lblDateTimee.Text = "DateTime"
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Lucida Bright", 18F, FontStyle.Bold)
        lblTitle.ForeColor = Color.White
        lblTitle.Location = New Point(24, 15)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(304, 34)
        lblTitle.TabIndex = 1
        lblTitle.Text = "Cashier Dashboard"
        ' 
        ' lblWelcome
        ' 
        lblWelcome.AutoSize = True
        lblWelcome.Font = New Font("Segoe UI", 9F)
        lblWelcome.ForeColor = Color.White
        lblWelcome.Location = New Point(772, 12)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(126, 20)
        lblWelcome.TabIndex = 2
        lblWelcome.Text = "Welcome, Cashier"
        ' 
        ' lblDateTime
        ' 
        lblDateTime.AutoSize = True
        lblDateTime.Font = New Font("Segoe UI", 9F)
        lblDateTime.ForeColor = Color.White
        lblDateTime.Location = New Point(862, 39)
        lblDateTime.Name = "lblDateTime"
        lblDateTime.Size = New Size(0, 20)
        lblDateTime.TabIndex = 3
        ' 
        ' btnLogoutTop
        ' 
        btnLogoutTop.BackColor = Color.Maroon
        btnLogoutTop.FlatStyle = FlatStyle.Flat
        btnLogoutTop.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLogoutTop.ForeColor = Color.White
        btnLogoutTop.Location = New Point(952, 12)
        btnLogoutTop.Name = "btnLogoutTop"
        btnLogoutTop.Size = New Size(107, 44)
        btnLogoutTop.TabIndex = 4
        btnLogoutTop.Text = "Logout"
        btnLogoutTop.UseVisualStyleBackColor = False
        ' 
        ' pnlSidebar
        ' 
        pnlSidebar.BackColor = Color.FromArgb(CByte(0), CByte(90), CByte(0))
        pnlSidebar.Controls.Add(btnLogout)
        pnlSidebar.Controls.Add(btnReports)
        pnlSidebar.Controls.Add(btnPayments)
        pnlSidebar.Controls.Add(btnBilling)
        pnlSidebar.Dock = DockStyle.Left
        pnlSidebar.Location = New Point(0, 0)
        pnlSidebar.Name = "pnlSidebar"
        pnlSidebar.Size = New Size(200, 804)
        pnlSidebar.TabIndex = 1
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.Transparent
        btnLogout.Dock = DockStyle.Top
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        btnLogout.ForeColor = Color.White
        btnLogout.Location = New Point(0, 198)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(200, 66)
        btnLogout.TabIndex = 0
        btnLogout.Text = "Logout"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' btnReports
        ' 
        btnReports.BackColor = Color.Transparent
        btnReports.Dock = DockStyle.Top
        btnReports.FlatStyle = FlatStyle.Flat
        btnReports.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        btnReports.ForeColor = Color.White
        btnReports.Location = New Point(0, 132)
        btnReports.Name = "btnReports"
        btnReports.Size = New Size(200, 66)
        btnReports.TabIndex = 1
        btnReports.Text = "Reports"
        btnReports.UseVisualStyleBackColor = False
        ' 
        ' btnPayments
        ' 
        btnPayments.BackColor = Color.Transparent
        btnPayments.Dock = DockStyle.Top
        btnPayments.FlatStyle = FlatStyle.Flat
        btnPayments.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        btnPayments.ForeColor = Color.White
        btnPayments.Location = New Point(0, 66)
        btnPayments.Name = "btnPayments"
        btnPayments.Size = New Size(200, 66)
        btnPayments.TabIndex = 2
        btnPayments.Text = "Payments"
        btnPayments.UseVisualStyleBackColor = False
        ' 
        ' btnBilling
        ' 
        btnBilling.BackColor = Color.Transparent
        btnBilling.Dock = DockStyle.Top
        btnBilling.FlatStyle = FlatStyle.Flat
        btnBilling.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        btnBilling.ForeColor = Color.White
        btnBilling.Location = New Point(0, 0)
        btnBilling.Name = "btnBilling"
        btnBilling.Size = New Size(200, 66)
        btnBilling.TabIndex = 3
        btnBilling.Text = "Billing & Assessment"
        btnBilling.UseVisualStyleBackColor = False
        ' 
        ' pnlMain
        ' 
        pnlMain.BackColor = Color.WhiteSmoke
        pnlMain.Controls.Add(cardBilling)
        pnlMain.Controls.Add(cardPayments)
        pnlMain.Controls.Add(cardReports)
        pnlMain.Controls.Add(grpSummary)
        pnlMain.Controls.Add(grpTransactions)
        pnlMain.Dock = DockStyle.Fill
        pnlMain.Location = New Point(0, 0)
        pnlMain.Name = "pnlMain"
        pnlMain.Size = New Size(1288, 804)
        pnlMain.TabIndex = 2
        ' 
        ' cardBilling
        ' 
        cardBilling.BackColor = Color.LightGreen
        cardBilling.Controls.Add(lblBillingTitle)
        cardBilling.Controls.Add(lblBillingDesc)
        cardBilling.Font = New Font("Segoe UI", 12F)
        cardBilling.Location = New Point(243, 98)
        cardBilling.Name = "cardBilling"
        cardBilling.Size = New Size(250, 150)
        cardBilling.TabIndex = 0
        ' 
        ' lblBillingTitle
        ' 
        lblBillingTitle.AutoSize = True
        lblBillingTitle.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        lblBillingTitle.Location = New Point(12, 12)
        lblBillingTitle.Name = "lblBillingTitle"
        lblBillingTitle.Size = New Size(163, 23)
        lblBillingTitle.TabIndex = 0
        lblBillingTitle.Text = "Billing & Assessment"
        ' 
        ' lblBillingDesc
        ' 
        lblBillingDesc.AutoSize = True
        lblBillingDesc.Font = New Font("Segoe UI", 9F)
        lblBillingDesc.Location = New Point(12, 36)
        lblBillingDesc.Name = "lblBillingDesc"
        lblBillingDesc.Size = New Size(177, 20)
        lblBillingDesc.TabIndex = 1
        lblBillingDesc.Text = "Compute tuition and fees"
        ' 
        ' cardPayments
        ' 
        cardPayments.BackColor = Color.LightCyan
        cardPayments.Controls.Add(lblPaymentTitle)
        cardPayments.Controls.Add(lblPaymentDesc)
        cardPayments.Font = New Font("Segoe UI", 12F)
        cardPayments.Location = New Point(523, 98)
        cardPayments.Name = "cardPayments"
        cardPayments.Size = New Size(250, 150)
        cardPayments.TabIndex = 1
        ' 
        ' lblPaymentTitle
        ' 
        lblPaymentTitle.AutoSize = True
        lblPaymentTitle.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        lblPaymentTitle.Location = New Point(12, 12)
        lblPaymentTitle.Name = "lblPaymentTitle"
        lblPaymentTitle.Size = New Size(87, 23)
        lblPaymentTitle.TabIndex = 0
        lblPaymentTitle.Text = "Payments"
        ' 
        ' lblPaymentDesc
        ' 
        lblPaymentDesc.AutoSize = True
        lblPaymentDesc.Font = New Font("Segoe UI", 9F)
        lblPaymentDesc.Location = New Point(12, 36)
        lblPaymentDesc.Name = "lblPaymentDesc"
        lblPaymentDesc.Size = New Size(177, 20)
        lblPaymentDesc.TabIndex = 1
        lblPaymentDesc.Text = "Record student payments"
        ' 
        ' cardReports
        ' 
        cardReports.BackColor = Color.LightYellow
        cardReports.Controls.Add(lblReportCardTitle)
        cardReports.Font = New Font("Segoe UI", 12F)
        cardReports.Location = New Point(803, 98)
        cardReports.Name = "cardReports"
        cardReports.Size = New Size(250, 150)
        cardReports.TabIndex = 2
        ' 
        ' lblReportCardTitle
        ' 
        lblReportCardTitle.AutoSize = True
        lblReportCardTitle.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        lblReportCardTitle.Location = New Point(12, 12)
        lblReportCardTitle.Name = "lblReportCardTitle"
        lblReportCardTitle.Size = New Size(72, 23)
        lblReportCardTitle.TabIndex = 0
        lblReportCardTitle.Text = "Reports"
        ' 
        ' grpSummary
        ' 
        grpSummary.Controls.Add(Label4)
        grpSummary.Controls.Add(Label3)
        grpSummary.Controls.Add(Label2)
        grpSummary.Controls.Add(Label1)
        grpSummary.Controls.Add(lblTotalStudents)
        grpSummary.Controls.Add(lblTotalBilling)
        grpSummary.Controls.Add(lblTotalPayments)
        grpSummary.Controls.Add(lblTodayCollection)
        grpSummary.Font = New Font("Segoe UI", 12F)
        grpSummary.Location = New Point(243, 287)
        grpSummary.Name = "grpSummary"
        grpSummary.Size = New Size(520, 158)
        grpSummary.TabIndex = 3
        grpSummary.TabStop = False
        grpSummary.Text = "Cashier Summary"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(22, 121)
        Label4.Name = "Label4"
        Label4.Size = New Size(156, 28)
        Label4.TabIndex = 7
        Label4.Text = "Payments Today:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(22, 93)
        Label3.Name = "Label3"
        Label3.Size = New Size(146, 28)
        Label3.TabIndex = 6
        Label3.Text = "Total Payments:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(22, 65)
        Label2.Name = "Label2"
        Label2.Size = New Size(117, 28)
        Label2.TabIndex = 5
        Label2.Text = "Total Billing:"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(22, 30)
        Label1.Name = "Label1"
        Label1.Size = New Size(139, 28)
        Label1.TabIndex = 4
        Label1.Text = "Total Students:"
        ' 
        ' lblTotalStudents
        ' 
        lblTotalStudents.AutoSize = True
        lblTotalStudents.Location = New Point(167, 30)
        lblTotalStudents.Name = "lblTotalStudents"
        lblTotalStudents.Size = New Size(23, 28)
        lblTotalStudents.TabIndex = 0
        lblTotalStudents.Text = "0"
        ' 
        ' lblTotalBilling
        ' 
        lblTotalBilling.AutoSize = True
        lblTotalBilling.Location = New Point(167, 65)
        lblTotalBilling.Name = "lblTotalBilling"
        lblTotalBilling.Size = New Size(23, 28)
        lblTotalBilling.TabIndex = 1
        lblTotalBilling.Text = "0"
        ' 
        ' lblTotalPayments
        ' 
        lblTotalPayments.AutoSize = True
        lblTotalPayments.Location = New Point(184, 93)
        lblTotalPayments.Name = "lblTotalPayments"
        lblTotalPayments.Size = New Size(23, 28)
        lblTotalPayments.TabIndex = 2
        lblTotalPayments.Text = "0"
        ' 
        ' lblTodayCollection
        ' 
        lblTodayCollection.AutoSize = True
        lblTodayCollection.Location = New Point(184, 121)
        lblTodayCollection.Name = "lblTodayCollection"
        lblTodayCollection.Size = New Size(23, 28)
        lblTodayCollection.TabIndex = 3
        lblTodayCollection.Text = "0"
        ' 
        ' grpTransactions
        ' 
        grpTransactions.Controls.Add(dgvTransactions)
        grpTransactions.Font = New Font("Segoe UI", 10F)
        grpTransactions.Location = New Point(240, 461)
        grpTransactions.Name = "grpTransactions"
        grpTransactions.Size = New Size(1019, 320)
        grpTransactions.TabIndex = 4
        grpTransactions.TabStop = False
        grpTransactions.Text = "Recent Payments"
        ' 
        ' dgvTransactions
        ' 
        dgvTransactions.AllowUserToAddRows = False
        dgvTransactions.AllowUserToDeleteRows = False
        dgvTransactions.ColumnHeadersHeight = 29
        dgvTransactions.Dock = DockStyle.Fill
        dgvTransactions.Location = New Point(3, 26)
        dgvTransactions.Name = "dgvTransactions"
        dgvTransactions.ReadOnly = True
        dgvTransactions.RowHeadersVisible = False
        dgvTransactions.RowHeadersWidth = 51
        dgvTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvTransactions.Size = New Size(1013, 291)
        dgvTransactions.TabIndex = 0
        ' 
        ' tmrClock
        ' 
        tmrClock.Interval = 1000
        ' 
        ' DashboardCashierFRM
        ' 
        BackColor = Color.White
        ClientSize = New Size(1288, 804)
        Controls.Add(pnlHeader)
        Controls.Add(pnlSidebar)
        Controls.Add(pnlMain)
        Name = "DashboardCashierFRM"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Cashier Dashboard"
        WindowState = FormWindowState.Maximized
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        pnlSidebar.ResumeLayout(False)
        pnlMain.ResumeLayout(False)
        cardBilling.ResumeLayout(False)
        cardBilling.PerformLayout()
        cardPayments.ResumeLayout(False)
        cardPayments.PerformLayout()
        cardReports.ResumeLayout(False)
        cardReports.PerformLayout()
        grpSummary.ResumeLayout(False)
        grpSummary.PerformLayout()
        grpTransactions.ResumeLayout(False)
        CType(dgvTransactions, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblWelcome As Label
    Friend WithEvents lblDateTime As Label
    Friend WithEvents btnLogoutTop As Button

    Friend WithEvents pnlSidebar As Panel
    Friend WithEvents btnBilling As Button
    Friend WithEvents btnPayments As Button
    Friend WithEvents btnReports As Button
    Friend WithEvents btnLogout As Button

    Friend WithEvents pnlMain As Panel
    Friend WithEvents cardBilling As Panel
    Friend WithEvents lblBillingTitle As Label
    Friend WithEvents lblBillingDesc As Label

    Friend WithEvents cardPayments As Panel
    Friend WithEvents lblPaymentTitle As Label
    Friend WithEvents lblPaymentDesc As Label

    Friend WithEvents cardReports As Panel
    Friend WithEvents lblReportCardTitle As Label

    Friend WithEvents grpSummary As GroupBox
    Friend WithEvents lblTotalStudents As Label
    Friend WithEvents lblTotalBilling As Label
    Friend WithEvents lblTotalPayments As Label
    Friend WithEvents lblTodayCollection As Label

    Friend WithEvents grpTransactions As GroupBox
    Friend WithEvents dgvTransactions As DataGridView

    Friend WithEvents tmrClock As Timer
    Friend WithEvents lblDateTimee As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
End Class