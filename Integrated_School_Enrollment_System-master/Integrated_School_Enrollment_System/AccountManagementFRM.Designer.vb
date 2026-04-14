<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AccountManagementFRM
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
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Label1 = New Label()
        pnlMain = New Panel()
        dgvUsers = New DataGridView()
        ColUserId = New DataGridViewTextBoxColumn()
        ColFullName = New DataGridViewTextBoxColumn()
        ColUsername = New DataGridViewTextBoxColumn()
        ColPassword = New DataGridViewTextBoxColumn()
        ColRole = New DataGridViewTextBoxColumn()
        ColStatus = New DataGridViewTextBoxColumn()
        pnlInputs = New Panel()
        btnReports = New Button()
        btnClear = New Button()
        btnDelete = New Button()
        btnUpdate = New Button()
        btnAdd = New Button()
        cmbStatus = New ComboBox()
        cmbRole = New ComboBox()
        txtFullName = New TextBox()
        txtUsername = New TextBox()
        txtPassword = New TextBox()
        txtUserID = New TextBox()
        Label7 = New Label()
        lblStatus = New Label()
        lblRole = New Label()
        lblUsername = New Label()
        lblFullName = New Label()
        lblPassword = New Label()
        lblUserID = New Label()
        Panel2 = New Panel()
        pnlMain.SuspendLayout()
        CType(dgvUsers, ComponentModel.ISupportInitialize).BeginInit()
        pnlInputs.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Lucida Bright", 24F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(321, 30)
        Label1.Name = "Label1"
        Label1.Size = New Size(645, 45)
        Label1.TabIndex = 0
        Label1.Text = "User and Account Management" & vbCrLf
        ' 
        ' pnlMain
        ' 
        pnlMain.BackColor = SystemColors.ControlLight
        pnlMain.Controls.Add(dgvUsers)
        pnlMain.Controls.Add(pnlInputs)
        pnlMain.Location = New Point(25, 86)
        pnlMain.Name = "pnlMain"
        pnlMain.Size = New Size(1146, 615)
        pnlMain.TabIndex = 1
        ' 
        ' dgvUsers
        ' 
        dgvUsers.AllowUserToAddRows = False
        dgvUsers.AllowUserToDeleteRows = False
        dgvUsers.BackgroundColor = SystemColors.ScrollBar
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle1.BackColor = SystemColors.Control
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle1.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        dgvUsers.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvUsers.Columns.AddRange(New DataGridViewColumn() {ColUserId, ColFullName, ColUsername, ColPassword, ColRole, ColStatus})
        dgvUsers.Location = New Point(467, 15)
        dgvUsers.MultiSelect = False
        dgvUsers.Name = "dgvUsers"
        dgvUsers.ReadOnly = True
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle2.BackColor = SystemColors.Control
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle2.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.True
        dgvUsers.RowHeadersDefaultCellStyle = DataGridViewCellStyle2
        dgvUsers.RowHeadersVisible = False
        dgvUsers.RowHeadersWidth = 51
        dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvUsers.Size = New Size(676, 586)
        dgvUsers.TabIndex = 2
        ' 
        ' ColUserId
        ' 
        ColUserId.HeaderText = "User ID"
        ColUserId.MinimumWidth = 6
        ColUserId.Name = "ColUserId"
        ColUserId.ReadOnly = True
        ColUserId.Width = 86
        ' 
        ' ColFullName
        ' 
        ColFullName.HeaderText = "Full Name"
        ColFullName.MinimumWidth = 6
        ColFullName.Name = "ColFullName"
        ColFullName.ReadOnly = True
        ColFullName.Width = 200
        ' 
        ' ColUsername
        ' 
        ColUsername.HeaderText = "Username"
        ColUsername.MinimumWidth = 6
        ColUsername.Name = "ColUsername"
        ColUsername.ReadOnly = True
        ColUsername.Width = 135
        ' 
        ' ColPassword
        ' 
        ColPassword.HeaderText = "Password"
        ColPassword.MinimumWidth = 6
        ColPassword.Name = "ColPassword"
        ColPassword.ReadOnly = True
        ColPassword.Width = 125
        ' 
        ' ColRole
        ' 
        ColRole.HeaderText = "Role"
        ColRole.MinimumWidth = 6
        ColRole.Name = "ColRole"
        ColRole.ReadOnly = True
        ColRole.Width = 125
        ' 
        ' ColStatus
        ' 
        ColStatus.HeaderText = "Status"
        ColStatus.MinimumWidth = 6
        ColStatus.Name = "ColStatus"
        ColStatus.ReadOnly = True
        ColStatus.Width = 110
        ' 
        ' pnlInputs
        ' 
        pnlInputs.BackColor = SystemColors.ScrollBar
        pnlInputs.Controls.Add(btnReports)
        pnlInputs.Controls.Add(btnClear)
        pnlInputs.Controls.Add(btnDelete)
        pnlInputs.Controls.Add(btnUpdate)
        pnlInputs.Controls.Add(btnAdd)
        pnlInputs.Controls.Add(cmbStatus)
        pnlInputs.Controls.Add(cmbRole)
        pnlInputs.Controls.Add(txtFullName)
        pnlInputs.Controls.Add(txtUsername)
        pnlInputs.Controls.Add(txtPassword)
        pnlInputs.Controls.Add(txtUserID)
        pnlInputs.Controls.Add(Label7)
        pnlInputs.Controls.Add(lblStatus)
        pnlInputs.Controls.Add(lblRole)
        pnlInputs.Controls.Add(lblUsername)
        pnlInputs.Controls.Add(lblFullName)
        pnlInputs.Controls.Add(lblPassword)
        pnlInputs.Controls.Add(lblUserID)
        pnlInputs.Location = New Point(20, 15)
        pnlInputs.Name = "pnlInputs"
        pnlInputs.Size = New Size(425, 586)
        pnlInputs.TabIndex = 0
        ' 
        ' btnReports
        ' 
        btnReports.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(128))
        btnReports.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnReports.Location = New Point(139, 513)
        btnReports.Name = "btnReports"
        btnReports.Size = New Size(140, 50)
        btnReports.TabIndex = 3
        btnReports.Text = "Reports"
        btnReports.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.Gray
        btnClear.FlatStyle = FlatStyle.Flat
        btnClear.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnClear.ForeColor = SystemColors.ButtonHighlight
        btnClear.Location = New Point(218, 443)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(103, 48)
        btnClear.TabIndex = 16
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnDelete
        ' 
        btnDelete.BackColor = Color.Maroon
        btnDelete.FlatStyle = FlatStyle.Flat
        btnDelete.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnDelete.ForeColor = SystemColors.ButtonHighlight
        btnDelete.Location = New Point(73, 443)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(125, 48)
        btnDelete.TabIndex = 15
        btnDelete.Text = "Delete"
        btnDelete.UseVisualStyleBackColor = False
        ' 
        ' btnUpdate
        ' 
        btnUpdate.BackColor = Color.Blue
        btnUpdate.FlatStyle = FlatStyle.Flat
        btnUpdate.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnUpdate.ForeColor = SystemColors.ButtonHighlight
        btnUpdate.Location = New Point(204, 377)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(127, 48)
        btnUpdate.TabIndex = 14
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = False
        ' 
        ' btnAdd
        ' 
        btnAdd.BackColor = Color.Green
        btnAdd.FlatStyle = FlatStyle.Flat
        btnAdd.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnAdd.ForeColor = SystemColors.ButtonHighlight
        btnAdd.Location = New Point(73, 377)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(110, 48)
        btnAdd.TabIndex = 13
        btnAdd.Text = "Add"
        btnAdd.UseVisualStyleBackColor = False
        ' 
        ' cmbStatus
        ' 
        cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStatus.Font = New Font("Segoe UI", 12F)
        cmbStatus.FormattingEnabled = True
        cmbStatus.Items.AddRange(New Object() {"PENDING", "VERIFIED"})
        cmbStatus.Location = New Point(115, 302)
        cmbStatus.Name = "cmbStatus"
        cmbStatus.Size = New Size(240, 36)
        cmbStatus.TabIndex = 12
        ' 
        ' cmbRole
        ' 
        cmbRole.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRole.Font = New Font("Segoe UI", 12F)
        cmbRole.FormattingEnabled = True
        cmbRole.Items.AddRange(New Object() {"Admin", "Student", "Registrar", "Cashier", "Faculty"})
        cmbRole.Location = New Point(114, 252)
        cmbRole.Name = "cmbRole"
        cmbRole.Size = New Size(240, 36)
        cmbRole.TabIndex = 11
        ' 
        ' txtFullName
        ' 
        txtFullName.Font = New Font("Segoe UI", 12F)
        txtFullName.Location = New Point(139, 81)
        txtFullName.Name = "txtFullName"
        txtFullName.Size = New Size(246, 34)
        txtFullName.TabIndex = 10
        ' 
        ' txtUsername
        ' 
        txtUsername.Font = New Font("Segoe UI", 12F)
        txtUsername.Location = New Point(139, 128)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(246, 34)
        txtUsername.TabIndex = 9
        ' 
        ' txtPassword
        ' 
        txtPassword.Font = New Font("Segoe UI", 12F)
        txtPassword.Location = New Point(139, 172)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(246, 34)
        txtPassword.TabIndex = 8
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' txtUserID
        ' 
        txtUserID.Font = New Font("Segoe UI", 12F)
        txtUserID.Location = New Point(139, 36)
        txtUserID.Name = "txtUserID"
        txtUserID.Size = New Size(246, 34)
        txtUserID.TabIndex = 7
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        Label7.ForeColor = SystemColors.ButtonHighlight
        Label7.Location = New Point(227, 409)
        Label7.Name = "Label7"
        Label7.Size = New Size(0, 31)
        Label7.TabIndex = 6
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Font = New Font("Segoe UI", 12F)
        lblStatus.Location = New Point(33, 305)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(69, 28)
        lblStatus.TabIndex = 5
        lblStatus.Text = "Status:"
        ' 
        ' lblRole
        ' 
        lblRole.AutoSize = True
        lblRole.Font = New Font("Segoe UI", 12F)
        lblRole.Location = New Point(33, 255)
        lblRole.Name = "lblRole"
        lblRole.Size = New Size(54, 28)
        lblRole.TabIndex = 4
        lblRole.Text = "Role:"
        ' 
        ' lblUsername
        ' 
        lblUsername.AutoSize = True
        lblUsername.Font = New Font("Segoe UI", 12F)
        lblUsername.Location = New Point(26, 131)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(103, 28)
        lblUsername.TabIndex = 3
        lblUsername.Text = "Username:"
        ' 
        ' lblFullName
        ' 
        lblFullName.AutoSize = True
        lblFullName.Font = New Font("Segoe UI", 12F)
        lblFullName.Location = New Point(26, 87)
        lblFullName.Name = "lblFullName"
        lblFullName.Size = New Size(104, 28)
        lblFullName.TabIndex = 2
        lblFullName.Text = "Full Name:"
        ' 
        ' lblPassword
        ' 
        lblPassword.AutoSize = True
        lblPassword.Font = New Font("Segoe UI", 12F)
        lblPassword.Location = New Point(26, 175)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(97, 28)
        lblPassword.TabIndex = 1
        lblPassword.Text = "Password:"
        ' 
        ' lblUserID
        ' 
        lblUserID.AutoSize = True
        lblUserID.Font = New Font("Segoe UI", 12F)
        lblUserID.Location = New Point(26, 42)
        lblUserID.Name = "lblUserID"
        lblUserID.Size = New Size(79, 28)
        lblUserID.TabIndex = 0
        lblUserID.Text = "User ID:"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Panel2.Location = New Point(-3, -1)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1214, 28)
        Panel2.TabIndex = 7
        ' 
        ' AccountManagementFRM
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1195, 713)
        Controls.Add(Panel2)
        Controls.Add(pnlMain)
        Controls.Add(Label1)
        Name = "AccountManagementFRM"
        StartPosition = FormStartPosition.CenterScreen
        Text = "User & Account Management "
        WindowState = FormWindowState.Maximized
        pnlMain.ResumeLayout(False)
        CType(dgvUsers, ComponentModel.ISupportInitialize).EndInit()
        pnlInputs.ResumeLayout(False)
        pnlInputs.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents pnlMain As Panel
    Friend WithEvents pnlInputs As Panel
    Friend WithEvents txtFullName As TextBox
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents txtUserID As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents lblRole As Label
    Friend WithEvents lblUsername As Label
    Friend WithEvents lblFullName As Label
    Friend WithEvents lblPassword As Label
    Friend WithEvents lblUserID As Label
    Friend WithEvents cmbRole As ComboBox
    Friend WithEvents btnClear As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnAdd As Button
    Friend WithEvents cmbStatus As ComboBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents dgvUsers As DataGridView
    Friend WithEvents btnReports As Button
    Friend WithEvents ColUserId As DataGridViewTextBoxColumn
    Friend WithEvents ColFullName As DataGridViewTextBoxColumn
    Friend WithEvents ColUsername As DataGridViewTextBoxColumn
    Friend WithEvents ColPassword As DataGridViewTextBoxColumn
    Friend WithEvents ColRole As DataGridViewTextBoxColumn
    Friend WithEvents ColStatus As DataGridViewTextBoxColumn
End Class
