<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class StudentInformationFRM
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
        BackgroundWorker1 = New ComponentModel.BackgroundWorker()
        Panel4 = New Panel()
        pnlAccountLink = New Panel()
        btnGenerateStudentID = New Button()
        txtStudentID = New TextBox()
        cmbLinkedUser = New ComboBox()
        lblStudentID = New Label()
        lblLinkedUser = New Label()
        lblAccountLinkTitle = New Label()
        pnlAcademicInformation = New Panel()
        cmbYearLevel = New ComboBox()
        cmbStatus = New ComboBox()
        lblStatus = New Label()
        lblYearLevel = New Label()
        cmbCourseProgram = New ComboBox()
        lblCourseProgram = New Label()
        lblAcademicInformationTitle = New Label()
        pnlStudentInformation = New Panel()
        lblStudentName = New Label()
        dtpDateOfBirth = New DateTimePicker()
        txtMiddleName = New TextBox()
        txtEmergencyContact = New TextBox()
        txtRelationship = New TextBox()
        txtGuardianName = New TextBox()
        txtContactInformation = New TextBox()
        cmbGender = New ComboBox()
        lblGuardianName = New Label()
        lblRelationship = New Label()
        txtAge = New TextBox()
        txtStateProvince = New TextBox()
        txtCity = New TextBox()
        lblAge = New Label()
        txtStreetAddress = New TextBox()
        txtLastName = New TextBox()
        txtFirstName = New TextBox()
        lblEmergencyContact = New Label()
        lblAddress = New Label()
        lblDateOfBirth = New Label()
        lblGender = New Label()
        lblContactInformation = New Label()
        Label10 = New Label()
        lblPersonalInformationTitle = New Label()
        pnlStudentRecords = New Panel()
        lblStudentRecordsTitle = New Label()
        dgvStudentRecords = New DataGridView()
        ColStudentID = New DataGridViewTextBoxColumn()
        ColFullName = New DataGridViewTextBoxColumn()
        ColGender = New DataGridViewTextBoxColumn()
        ColCourse = New DataGridViewTextBoxColumn()
        ColYearLevel = New DataGridViewTextBoxColumn()
        colStatus = New DataGridViewTextBoxColumn()
        btnClear = New Button()
        btnDelete = New Button()
        btnUpdate = New Button()
        btnAdd = New Button()
        btnRefresh = New Button()
        BackgroundWorker2 = New ComponentModel.BackgroundWorker()
        pnlAccountLink.SuspendLayout()
        pnlAcademicInformation.SuspendLayout()
        pnlStudentInformation.SuspendLayout()
        pnlStudentRecords.SuspendLayout()
        CType(dgvStudentRecords, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Lucida Bright", 22.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(709, 26)
        Label1.Name = "Label1"
        Label1.Size = New Size(390, 42)
        Label1.TabIndex = 1
        Label1.Text = "Student Information"
        ' 
        ' Panel4
        ' 
        Panel4.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Panel4.Location = New Point(0, -1)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(1801, 24)
        Panel4.TabIndex = 18
        ' 
        ' pnlAccountLink
        ' 
        pnlAccountLink.BackColor = SystemColors.ScrollBar
        pnlAccountLink.Controls.Add(btnGenerateStudentID)
        pnlAccountLink.Controls.Add(txtStudentID)
        pnlAccountLink.Controls.Add(cmbLinkedUser)
        pnlAccountLink.Controls.Add(lblStudentID)
        pnlAccountLink.Controls.Add(lblLinkedUser)
        pnlAccountLink.Controls.Add(lblAccountLinkTitle)
        pnlAccountLink.Location = New Point(277, 100)
        pnlAccountLink.Name = "pnlAccountLink"
        pnlAccountLink.Size = New Size(615, 295)
        pnlAccountLink.TabIndex = 19
        ' 
        ' btnGenerateStudentID
        ' 
        btnGenerateStudentID.BackColor = Color.PowderBlue
        btnGenerateStudentID.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnGenerateStudentID.Location = New Point(284, 219)
        btnGenerateStudentID.Name = "btnGenerateStudentID"
        btnGenerateStudentID.Size = New Size(158, 52)
        btnGenerateStudentID.TabIndex = 66
        btnGenerateStudentID.Text = "Generate ID"
        btnGenerateStudentID.UseVisualStyleBackColor = False
        ' 
        ' txtStudentID
        ' 
        txtStudentID.Font = New Font("Segoe UI", 12F)
        txtStudentID.Location = New Point(245, 151)
        txtStudentID.Name = "txtStudentID"
        txtStudentID.ReadOnly = True
        txtStudentID.Size = New Size(241, 34)
        txtStudentID.TabIndex = 65
        ' 
        ' cmbLinkedUser
        ' 
        cmbLinkedUser.Font = New Font("Segoe UI", 12F)
        cmbLinkedUser.FormattingEnabled = True
        cmbLinkedUser.Location = New Point(245, 91)
        cmbLinkedUser.Name = "cmbLinkedUser"
        cmbLinkedUser.Size = New Size(241, 36)
        cmbLinkedUser.TabIndex = 64
        ' 
        ' lblStudentID
        ' 
        lblStudentID.AutoSize = True
        lblStudentID.Font = New Font("Segoe UI", 12F)
        lblStudentID.Location = New Point(44, 154)
        lblStudentID.Name = "lblStudentID"
        lblStudentID.Size = New Size(108, 28)
        lblStudentID.TabIndex = 63
        lblStudentID.Text = "Student ID:"
        ' 
        ' lblLinkedUser
        ' 
        lblLinkedUser.AutoSize = True
        lblLinkedUser.Font = New Font("Segoe UI", 12F)
        lblLinkedUser.Location = New Point(44, 94)
        lblLinkedUser.Name = "lblLinkedUser"
        lblLinkedUser.Size = New Size(195, 28)
        lblLinkedUser.TabIndex = 62
        lblLinkedUser.Text = "Linked Web Account:"
        ' 
        ' lblAccountLinkTitle
        ' 
        lblAccountLinkTitle.AutoSize = True
        lblAccountLinkTitle.Font = New Font("Lucida Bright", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblAccountLinkTitle.Location = New Point(233, 14)
        lblAccountLinkTitle.Name = "lblAccountLinkTitle"
        lblAccountLinkTitle.Size = New Size(164, 26)
        lblAccountLinkTitle.TabIndex = 61
        lblAccountLinkTitle.Text = "Account Link"
        ' 
        ' pnlAcademicInformation
        ' 
        pnlAcademicInformation.BackColor = SystemColors.ScrollBar
        pnlAcademicInformation.Controls.Add(cmbYearLevel)
        pnlAcademicInformation.Controls.Add(cmbStatus)
        pnlAcademicInformation.Controls.Add(lblStatus)
        pnlAcademicInformation.Controls.Add(lblYearLevel)
        pnlAcademicInformation.Controls.Add(cmbCourseProgram)
        pnlAcademicInformation.Controls.Add(lblCourseProgram)
        pnlAcademicInformation.Controls.Add(lblAcademicInformationTitle)
        pnlAcademicInformation.Location = New Point(912, 100)
        pnlAcademicInformation.Name = "pnlAcademicInformation"
        pnlAcademicInformation.Size = New Size(615, 295)
        pnlAcademicInformation.TabIndex = 20
        ' 
        ' cmbYearLevel
        ' 
        cmbYearLevel.DropDownStyle = ComboBoxStyle.DropDownList
        cmbYearLevel.Font = New Font("Segoe UI", 12F)
        cmbYearLevel.FormattingEnabled = True
        cmbYearLevel.Items.AddRange(New Object() {"1st Year", "2nd Year", "3rd Year", "4th Year"})
        cmbYearLevel.Location = New Point(240, 154)
        cmbYearLevel.Name = "cmbYearLevel"
        cmbYearLevel.Size = New Size(297, 36)
        cmbYearLevel.TabIndex = 129
        ' 
        ' cmbStatus
        ' 
        cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStatus.Font = New Font("Segoe UI", 12F)
        cmbStatus.FormattingEnabled = True
        cmbStatus.Items.AddRange(New Object() {"Active", "Inactive", "Graduated", "Dropped"})
        cmbStatus.Location = New Point(240, 219)
        cmbStatus.Name = "cmbStatus"
        cmbStatus.Size = New Size(297, 36)
        cmbStatus.TabIndex = 128
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Font = New Font("Segoe UI", 12F)
        lblStatus.Location = New Point(48, 220)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(69, 28)
        lblStatus.TabIndex = 127
        lblStatus.Text = "Status:"
        ' 
        ' lblYearLevel
        ' 
        lblYearLevel.AutoSize = True
        lblYearLevel.Font = New Font("Segoe UI", 12F)
        lblYearLevel.Location = New Point(48, 155)
        lblYearLevel.Name = "lblYearLevel"
        lblYearLevel.Size = New Size(101, 28)
        lblYearLevel.TabIndex = 126
        lblYearLevel.Text = "Year Level:"
        ' 
        ' cmbCourseProgram
        ' 
        cmbCourseProgram.DropDownStyle = ComboBoxStyle.DropDownList
        cmbCourseProgram.Font = New Font("Segoe UI", 12F)
        cmbCourseProgram.FormattingEnabled = True
        cmbCourseProgram.Location = New Point(240, 87)
        cmbCourseProgram.Name = "cmbCourseProgram"
        cmbCourseProgram.Size = New Size(297, 36)
        cmbCourseProgram.TabIndex = 125
        ' 
        ' lblCourseProgram
        ' 
        lblCourseProgram.AutoSize = True
        lblCourseProgram.Font = New Font("Segoe UI", 12F)
        lblCourseProgram.Location = New Point(48, 90)
        lblCourseProgram.Name = "lblCourseProgram"
        lblCourseProgram.Size = New Size(160, 28)
        lblCourseProgram.TabIndex = 116
        lblCourseProgram.Text = "Course/Program:"
        ' 
        ' lblAcademicInformationTitle
        ' 
        lblAcademicInformationTitle.AutoSize = True
        lblAcademicInformationTitle.Font = New Font("Lucida Bright", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblAcademicInformationTitle.Location = New Point(165, 14)
        lblAcademicInformationTitle.Name = "lblAcademicInformationTitle"
        lblAcademicInformationTitle.Size = New Size(266, 26)
        lblAcademicInformationTitle.TabIndex = 62
        lblAcademicInformationTitle.Text = "Academic Information"
        ' 
        ' pnlStudentInformation
        ' 
        pnlStudentInformation.BackColor = SystemColors.ScrollBar
        pnlStudentInformation.Controls.Add(lblStudentName)
        pnlStudentInformation.Controls.Add(dtpDateOfBirth)
        pnlStudentInformation.Controls.Add(txtMiddleName)
        pnlStudentInformation.Controls.Add(txtEmergencyContact)
        pnlStudentInformation.Controls.Add(txtRelationship)
        pnlStudentInformation.Controls.Add(txtGuardianName)
        pnlStudentInformation.Controls.Add(txtContactInformation)
        pnlStudentInformation.Controls.Add(cmbGender)
        pnlStudentInformation.Controls.Add(lblGuardianName)
        pnlStudentInformation.Controls.Add(lblRelationship)
        pnlStudentInformation.Controls.Add(txtAge)
        pnlStudentInformation.Controls.Add(txtStateProvince)
        pnlStudentInformation.Controls.Add(txtCity)
        pnlStudentInformation.Controls.Add(lblAge)
        pnlStudentInformation.Controls.Add(txtStreetAddress)
        pnlStudentInformation.Controls.Add(txtLastName)
        pnlStudentInformation.Controls.Add(txtFirstName)
        pnlStudentInformation.Controls.Add(lblEmergencyContact)
        pnlStudentInformation.Controls.Add(lblAddress)
        pnlStudentInformation.Controls.Add(lblDateOfBirth)
        pnlStudentInformation.Controls.Add(lblGender)
        pnlStudentInformation.Controls.Add(lblContactInformation)
        pnlStudentInformation.Controls.Add(Label10)
        pnlStudentInformation.Controls.Add(lblPersonalInformationTitle)
        pnlStudentInformation.Location = New Point(29, 416)
        pnlStudentInformation.Name = "pnlStudentInformation"
        pnlStudentInformation.Size = New Size(760, 612)
        pnlStudentInformation.TabIndex = 21
        ' 
        ' lblStudentName
        ' 
        lblStudentName.AutoSize = True
        lblStudentName.FlatStyle = FlatStyle.System
        lblStudentName.Font = New Font("Segoe UI", 12F)
        lblStudentName.Location = New Point(29, 89)
        lblStudentName.Name = "lblStudentName"
        lblStudentName.Size = New Size(141, 28)
        lblStudentName.TabIndex = 147
        lblStudentName.Text = "Student Name:"
        ' 
        ' dtpDateOfBirth
        ' 
        dtpDateOfBirth.CalendarFont = New Font("Segoe UI", 12F)
        dtpDateOfBirth.Font = New Font("Segoe UI", 12F)
        dtpDateOfBirth.Location = New Point(161, 250)
        dtpDateOfBirth.Name = "dtpDateOfBirth"
        dtpDateOfBirth.Size = New Size(359, 34)
        dtpDateOfBirth.TabIndex = 146
        ' 
        ' txtMiddleName
        ' 
        txtMiddleName.Font = New Font("Segoe UI", 12F)
        txtMiddleName.Location = New Point(481, 86)
        txtMiddleName.Name = "txtMiddleName"
        txtMiddleName.PlaceholderText = "Middle Name"
        txtMiddleName.Size = New Size(209, 34)
        txtMiddleName.TabIndex = 145
        ' 
        ' txtEmergencyContact
        ' 
        txtEmergencyContact.Font = New Font("Segoe UI", 12F)
        txtEmergencyContact.Location = New Point(248, 545)
        txtEmergencyContact.Name = "txtEmergencyContact"
        txtEmergencyContact.Size = New Size(247, 34)
        txtEmergencyContact.TabIndex = 144
        ' 
        ' txtRelationship
        ' 
        txtRelationship.Font = New Font("Segoe UI", 12F)
        txtRelationship.Location = New Point(248, 502)
        txtRelationship.Name = "txtRelationship"
        txtRelationship.Size = New Size(247, 34)
        txtRelationship.TabIndex = 143
        ' 
        ' txtGuardianName
        ' 
        txtGuardianName.Font = New Font("Segoe UI", 12F)
        txtGuardianName.Location = New Point(248, 460)
        txtGuardianName.Name = "txtGuardianName"
        txtGuardianName.Size = New Size(247, 34)
        txtGuardianName.TabIndex = 142
        ' 
        ' txtContactInformation
        ' 
        txtContactInformation.Font = New Font("Segoe UI", 12F)
        txtContactInformation.Location = New Point(248, 418)
        txtContactInformation.Name = "txtContactInformation"
        txtContactInformation.Size = New Size(247, 34)
        txtContactInformation.TabIndex = 141
        ' 
        ' cmbGender
        ' 
        cmbGender.DropDownStyle = ComboBoxStyle.DropDownList
        cmbGender.Font = New Font("Segoe UI", 12F)
        cmbGender.FormattingEnabled = True
        cmbGender.Items.AddRange(New Object() {"Female", "Male"})
        cmbGender.Location = New Point(115, 188)
        cmbGender.Name = "cmbGender"
        cmbGender.Size = New Size(247, 36)
        cmbGender.TabIndex = 140
        ' 
        ' lblGuardianName
        ' 
        lblGuardianName.AutoSize = True
        lblGuardianName.Font = New Font("Segoe UI", 12F)
        lblGuardianName.Location = New Point(26, 463)
        lblGuardianName.Name = "lblGuardianName"
        lblGuardianName.Size = New Size(216, 28)
        lblGuardianName.TabIndex = 129
        lblGuardianName.Text = "Parent/Guardian Name:"
        ' 
        ' lblRelationship
        ' 
        lblRelationship.AutoSize = True
        lblRelationship.Font = New Font("Segoe UI", 12F)
        lblRelationship.Location = New Point(26, 505)
        lblRelationship.Name = "lblRelationship"
        lblRelationship.Size = New Size(123, 28)
        lblRelationship.TabIndex = 130
        lblRelationship.Text = "Relationship:"
        ' 
        ' txtAge
        ' 
        txtAge.Font = New Font("Segoe UI", 12F)
        txtAge.Location = New Point(623, 252)
        txtAge.Name = "txtAge"
        txtAge.ReadOnly = True
        txtAge.Size = New Size(85, 34)
        txtAge.TabIndex = 139
        ' 
        ' txtStateProvince
        ' 
        txtStateProvince.Font = New Font("Segoe UI", 12F)
        txtStateProvince.Location = New Point(121, 354)
        txtStateProvince.Name = "txtStateProvince"
        txtStateProvince.PlaceholderText = "State/Province"
        txtStateProvince.Size = New Size(298, 34)
        txtStateProvince.TabIndex = 138
        ' 
        ' txtCity
        ' 
        txtCity.Font = New Font("Segoe UI", 12F)
        txtCity.Location = New Point(493, 314)
        txtCity.Name = "txtCity"
        txtCity.PlaceholderText = "City"
        txtCity.Size = New Size(229, 34)
        txtCity.TabIndex = 137
        ' 
        ' lblAge
        ' 
        lblAge.AutoSize = True
        lblAge.Font = New Font("Segoe UI", 12F)
        lblAge.Location = New Point(566, 255)
        lblAge.Name = "lblAge"
        lblAge.Size = New Size(51, 28)
        lblAge.TabIndex = 133
        lblAge.Text = "Age:"
        ' 
        ' txtStreetAddress
        ' 
        txtStreetAddress.Font = New Font("Segoe UI", 12F)
        txtStreetAddress.Location = New Point(121, 314)
        txtStreetAddress.Name = "txtStreetAddress"
        txtStreetAddress.PlaceholderText = "Street Address"
        txtStreetAddress.Size = New Size(366, 34)
        txtStreetAddress.TabIndex = 136
        ' 
        ' txtLastName
        ' 
        txtLastName.Font = New Font("Segoe UI", 12F)
        txtLastName.Location = New Point(193, 131)
        txtLastName.Name = "txtLastName"
        txtLastName.PlaceholderText = "Last Name"
        txtLastName.Size = New Size(247, 34)
        txtLastName.TabIndex = 135
        ' 
        ' txtFirstName
        ' 
        txtFirstName.Font = New Font("Segoe UI", 12F)
        txtFirstName.Location = New Point(193, 86)
        txtFirstName.Name = "txtFirstName"
        txtFirstName.PlaceholderText = "First Name"
        txtFirstName.Size = New Size(282, 34)
        txtFirstName.TabIndex = 134
        ' 
        ' lblEmergencyContact
        ' 
        lblEmergencyContact.AutoSize = True
        lblEmergencyContact.Font = New Font("Segoe UI", 12F)
        lblEmergencyContact.Location = New Point(26, 548)
        lblEmergencyContact.Name = "lblEmergencyContact"
        lblEmergencyContact.Size = New Size(185, 28)
        lblEmergencyContact.TabIndex = 131
        lblEmergencyContact.Text = "Emergency Contact:"
        ' 
        ' lblAddress
        ' 
        lblAddress.AutoSize = True
        lblAddress.Font = New Font("Segoe UI", 12F)
        lblAddress.Location = New Point(29, 317)
        lblAddress.Name = "lblAddress"
        lblAddress.Size = New Size(86, 28)
        lblAddress.TabIndex = 132
        lblAddress.Text = "Address:"
        ' 
        ' lblDateOfBirth
        ' 
        lblDateOfBirth.AutoSize = True
        lblDateOfBirth.Font = New Font("Segoe UI", 12F)
        lblDateOfBirth.Location = New Point(29, 255)
        lblDateOfBirth.Name = "lblDateOfBirth"
        lblDateOfBirth.Size = New Size(126, 28)
        lblDateOfBirth.TabIndex = 126
        lblDateOfBirth.Text = "Date of Birth:"
        ' 
        ' lblGender
        ' 
        lblGender.AutoSize = True
        lblGender.Font = New Font("Segoe UI", 12F)
        lblGender.Location = New Point(29, 191)
        lblGender.Name = "lblGender"
        lblGender.Size = New Size(80, 28)
        lblGender.TabIndex = 127
        lblGender.Text = "Gender:"
        ' 
        ' lblContactInformation
        ' 
        lblContactInformation.AutoSize = True
        lblContactInformation.Font = New Font("Segoe UI", 12F)
        lblContactInformation.Location = New Point(26, 421)
        lblContactInformation.Name = "lblContactInformation"
        lblContactInformation.Size = New Size(192, 28)
        lblContactInformation.TabIndex = 128
        lblContactInformation.Text = "Contact Information:"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI", 12F)
        Label10.Location = New Point(356, 123)
        Label10.Name = "Label10"
        Label10.Size = New Size(0, 28)
        Label10.TabIndex = 125
        ' 
        ' lblPersonalInformationTitle
        ' 
        lblPersonalInformationTitle.AutoSize = True
        lblPersonalInformationTitle.Font = New Font("Lucida Bright", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblPersonalInformationTitle.Location = New Point(248, 22)
        lblPersonalInformationTitle.Name = "lblPersonalInformationTitle"
        lblPersonalInformationTitle.Size = New Size(256, 26)
        lblPersonalInformationTitle.TabIndex = 62
        lblPersonalInformationTitle.Text = "Personal Information"
        ' 
        ' pnlStudentRecords
        ' 
        pnlStudentRecords.BackColor = SystemColors.ScrollBar
        pnlStudentRecords.Controls.Add(lblStudentRecordsTitle)
        pnlStudentRecords.Controls.Add(dgvStudentRecords)
        pnlStudentRecords.Location = New Point(795, 416)
        pnlStudentRecords.Name = "pnlStudentRecords"
        pnlStudentRecords.Size = New Size(966, 514)
        pnlStudentRecords.TabIndex = 22
        ' 
        ' lblStudentRecordsTitle
        ' 
        lblStudentRecordsTitle.AutoSize = True
        lblStudentRecordsTitle.Font = New Font("Lucida Bright", 13.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblStudentRecordsTitle.Location = New Point(382, 22)
        lblStudentRecordsTitle.Name = "lblStudentRecordsTitle"
        lblStudentRecordsTitle.Size = New Size(199, 26)
        lblStudentRecordsTitle.TabIndex = 62
        lblStudentRecordsTitle.Text = "Student Records"
        ' 
        ' dgvStudentRecords
        ' 
        dgvStudentRecords.AllowUserToAddRows = False
        dgvStudentRecords.AllowUserToDeleteRows = False
        dgvStudentRecords.AllowUserToResizeRows = False
        DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle1.BackColor = SystemColors.Control
        DataGridViewCellStyle1.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle1.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
        dgvStudentRecords.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        dgvStudentRecords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvStudentRecords.Columns.AddRange(New DataGridViewColumn() {ColStudentID, ColFullName, ColGender, ColCourse, ColYearLevel, colStatus})
        dgvStudentRecords.Location = New Point(22, 86)
        dgvStudentRecords.MultiSelect = False
        dgvStudentRecords.Name = "dgvStudentRecords"
        dgvStudentRecords.ReadOnly = True
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle2.BackColor = SystemColors.Control
        DataGridViewCellStyle2.Font = New Font("Segoe UI", 9F)
        DataGridViewCellStyle2.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.True
        dgvStudentRecords.RowHeadersDefaultCellStyle = DataGridViewCellStyle2
        dgvStudentRecords.RowHeadersVisible = False
        dgvStudentRecords.RowHeadersWidth = 51
        dgvStudentRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvStudentRecords.Size = New Size(925, 408)
        dgvStudentRecords.TabIndex = 3
        ' 
        ' ColStudentID
        ' 
        ColStudentID.HeaderText = "Student ID"
        ColStudentID.MinimumWidth = 6
        ColStudentID.Name = "ColStudentID"
        ColStudentID.ReadOnly = True
        ColStudentID.Width = 120
        ' 
        ' ColFullName
        ' 
        ColFullName.HeaderText = "Full Name"
        ColFullName.MinimumWidth = 6
        ColFullName.Name = "ColFullName"
        ColFullName.ReadOnly = True
        ColFullName.Width = 225
        ' 
        ' ColGender
        ' 
        ColGender.HeaderText = "Gender"
        ColGender.MinimumWidth = 6
        ColGender.Name = "ColGender"
        ColGender.ReadOnly = True
        ColGender.Width = 110
        ' 
        ' ColCourse
        ' 
        ColCourse.HeaderText = "Course"
        ColCourse.MinimumWidth = 6
        ColCourse.Name = "ColCourse"
        ColCourse.ReadOnly = True
        ColCourse.Width = 160
        ' 
        ' ColYearLevel
        ' 
        ColYearLevel.HeaderText = "Year Level"
        ColYearLevel.MinimumWidth = 6
        ColYearLevel.Name = "ColYearLevel"
        ColYearLevel.ReadOnly = True
        ColYearLevel.Width = 153
        ' 
        ' colStatus
        ' 
        colStatus.HeaderText = "Status"
        colStatus.MinimumWidth = 6
        colStatus.Name = "colStatus"
        colStatus.ReadOnly = True
        colStatus.Width = 154
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.Gray
        btnClear.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnClear.ForeColor = Color.White
        btnClear.Location = New Point(1370, 966)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(110, 47)
        btnClear.TabIndex = 109
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnDelete
        ' 
        btnDelete.BackColor = Color.Maroon
        btnDelete.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnDelete.ForeColor = Color.White
        btnDelete.Location = New Point(1255, 966)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(110, 47)
        btnDelete.TabIndex = 107
        btnDelete.Text = "Delete"
        btnDelete.UseVisualStyleBackColor = False
        ' 
        ' btnUpdate
        ' 
        btnUpdate.BackColor = Color.Blue
        btnUpdate.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnUpdate.ForeColor = Color.White
        btnUpdate.Location = New Point(1139, 966)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(110, 47)
        btnUpdate.TabIndex = 108
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = False
        ' 
        ' btnAdd
        ' 
        btnAdd.BackColor = Color.Green
        btnAdd.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnAdd.ForeColor = Color.White
        btnAdd.Location = New Point(1023, 966)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(110, 47)
        btnAdd.TabIndex = 106
        btnAdd.Text = "Add"
        btnAdd.UseVisualStyleBackColor = False
        ' 
        ' btnRefresh
        ' 
        btnRefresh.BackColor = Color.SteelBlue
        btnRefresh.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold)
        btnRefresh.ForeColor = Color.White
        btnRefresh.Location = New Point(1486, 966)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(122, 47)
        btnRefresh.TabIndex = 110
        btnRefresh.Text = "Refresh"
        btnRefresh.UseVisualStyleBackColor = False
        ' 
        ' StudentInformationFRM
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        AutoScroll = True
        ClientSize = New Size(1793, 1055)
        Controls.Add(btnRefresh)
        Controls.Add(btnClear)
        Controls.Add(btnDelete)
        Controls.Add(btnUpdate)
        Controls.Add(btnAdd)
        Controls.Add(pnlStudentRecords)
        Controls.Add(pnlStudentInformation)
        Controls.Add(pnlAcademicInformation)
        Controls.Add(pnlAccountLink)
        Controls.Add(Panel4)
        Controls.Add(Label1)
        Name = "StudentInformationFRM"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Student Information Management"
        WindowState = FormWindowState.Maximized
        pnlAccountLink.ResumeLayout(False)
        pnlAccountLink.PerformLayout()
        pnlAcademicInformation.ResumeLayout(False)
        pnlAcademicInformation.PerformLayout()
        pnlStudentInformation.ResumeLayout(False)
        pnlStudentInformation.PerformLayout()
        pnlStudentRecords.ResumeLayout(False)
        pnlStudentRecords.PerformLayout()
        CType(dgvStudentRecords, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents Panel4 As Panel
    Friend WithEvents pnlAccountLink As Panel
    Friend WithEvents pnlAcademicInformation As Panel
    Friend WithEvents pnlStudentInformation As Panel
    Friend WithEvents pnlStudentRecords As Panel
    Friend WithEvents dgvStudentRecords As DataGridView
    Friend WithEvents btnClear As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnRefresh As Button
    Friend WithEvents cmbYearLevel As ComboBox
    Friend WithEvents cmbStatus As ComboBox
    Friend WithEvents Label18 As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents lblCourseProgram As Label
    Friend WithEvents txtStudentID As TextBox
    Friend WithEvents lblStudentID As Label
    Friend WithEvents lblYearLevel As Label
    Friend WithEvents cmbCourseProgram As ComboBox
    Friend WithEvents lblAccountLinkTitle As Label
    Friend WithEvents lblAcademicInformationTitle As Label
    Friend WithEvents lblPersonalInformationTitle As Label
    Friend WithEvents lblStudentRecordsTitle As Label
    Friend WithEvents BackgroundWorker2 As System.ComponentModel.BackgroundWorker
    Friend WithEvents cmbLinkedUser As ComboBox
    Friend WithEvents lblLinkedUser As Label
    Friend WithEvents btnGenerateStudentID As Button
    Friend WithEvents dtpDateOfBirth As DateTimePicker
    Friend WithEvents txtMiddleName As TextBox
    Friend WithEvents txtEmergencyContact As TextBox
    Friend WithEvents txtRelationship As TextBox
    Friend WithEvents txtGuardianName As TextBox
    Friend WithEvents txtContactInformation As TextBox
    Friend WithEvents cmbGender As ComboBox
    Friend WithEvents lblGuardianName As Label
    Friend WithEvents lblRelationship As Label
    Friend WithEvents txtAge As TextBox
    Friend WithEvents txtStateProvince As TextBox
    Friend WithEvents txtCity As TextBox
    Friend WithEvents lblAge As Label
    Friend WithEvents txtStreetAddress As TextBox
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents lblEmergencyContact As Label
    Friend WithEvents lblAddress As Label
    Friend WithEvents lblDateOfBirth As Label
    Friend WithEvents lblGender As Label
    Friend WithEvents lblContactInformation As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents lblStudentName As Label
    Friend WithEvents ColStudentID As DataGridViewTextBoxColumn
    Friend WithEvents ColFullName As DataGridViewTextBoxColumn
    Friend WithEvents ColGender As DataGridViewTextBoxColumn
    Friend WithEvents ColCourse As DataGridViewTextBoxColumn
    Friend WithEvents ColYearLevel As DataGridViewTextBoxColumn
    Friend WithEvents colStatus As DataGridViewTextBoxColumn
End Class
