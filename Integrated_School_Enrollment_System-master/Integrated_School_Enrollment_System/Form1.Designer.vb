<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        lblTitle = New Label()
        lblUserLogin = New Label()
        Panel1 = New Panel()
        chkShowPassword = New CheckBox()
        btnClear = New Button()
        btnLogin = New Button()
        txtPassword = New TextBox()
        txtUsername = New TextBox()
        Label2 = New Label()
        lblUsername = New Label()
        Panel2 = New Panel()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.BackColor = Color.Transparent
        lblTitle.Font = New Font("Lucida Bright", 24.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.ForeColor = Color.DimGray
        lblTitle.Location = New Point(225, 9)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(765, 45)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Integrated School Enrollment System"
        ' 
        ' lblUserLogin
        ' 
        lblUserLogin.AutoSize = True
        lblUserLogin.Font = New Font("Segoe UI Semibold", 18.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblUserLogin.ForeColor = SystemColors.ButtonHighlight
        lblUserLogin.Location = New Point(246, 61)
        lblUserLogin.Name = "lblUserLogin"
        lblUserLogin.Size = New Size(164, 41)
        lblUserLogin.TabIndex = 1
        lblUserLogin.Text = "User Login"
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(64))
        Panel1.BorderStyle = BorderStyle.FixedSingle
        Panel1.Controls.Add(chkShowPassword)
        Panel1.Controls.Add(btnClear)
        Panel1.Controls.Add(btnLogin)
        Panel1.Controls.Add(txtPassword)
        Panel1.Controls.Add(txtUsername)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(lblUsername)
        Panel1.Controls.Add(lblUserLogin)
        Panel1.Location = New Point(265, 177)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(664, 456)
        Panel1.TabIndex = 2
        ' 
        ' chkShowPassword
        ' 
        chkShowPassword.AutoSize = True
        chkShowPassword.Font = New Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        chkShowPassword.ForeColor = SystemColors.ButtonHighlight
        chkShowPassword.Location = New Point(407, 261)
        chkShowPassword.Name = "chkShowPassword"
        chkShowPassword.Size = New Size(121, 21)
        chkShowPassword.TabIndex = 12
        chkShowPassword.Text = "Show Password"
        chkShowPassword.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.DimGray
        btnClear.FlatStyle = FlatStyle.Popup
        btnClear.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnClear.ForeColor = SystemColors.ButtonHighlight
        btnClear.Location = New Point(370, 349)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(144, 44)
        btnClear.TabIndex = 9
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.DarkCyan
        btnLogin.FlatStyle = FlatStyle.Popup
        btnLogin.Font = New Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLogin.ForeColor = SystemColors.ButtonHighlight
        btnLogin.Location = New Point(177, 349)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(144, 44)
        btnLogin.TabIndex = 8
        btnLogin.Text = "Login"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' txtPassword
        ' 
        txtPassword.Font = New Font("Segoe UI", 13.8F)
        txtPassword.ForeColor = SystemColors.ActiveCaptionText
        txtPassword.Location = New Point(263, 217)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(265, 38)
        txtPassword.TabIndex = 5
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' txtUsername
        ' 
        txtUsername.Font = New Font("Segoe UI", 13.8F)
        txtUsername.ForeColor = SystemColors.ActiveCaptionText
        txtUsername.Location = New Point(263, 163)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(265, 38)
        txtUsername.TabIndex = 4
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 13.8F)
        Label2.ForeColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(135, 220)
        Label2.Name = "Label2"
        Label2.Size = New Size(115, 31)
        Label2.TabIndex = 3
        Label2.Text = "Password:"
        ' 
        ' lblUsername
        ' 
        lblUsername.AutoSize = True
        lblUsername.Font = New Font("Segoe UI", 13.8F)
        lblUsername.ForeColor = SystemColors.ButtonHighlight
        lblUsername.Location = New Point(135, 163)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(122, 31)
        lblUsername.TabIndex = 2
        lblUsername.Text = "Username:"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Panel2.BorderStyle = BorderStyle.FixedSingle
        Panel2.Location = New Point(265, 177)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(664, 24)
        Panel2.TabIndex = 13
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.None
        ClientSize = New Size(1193, 791)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Controls.Add(lblTitle)
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form1"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblUserLogin As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents lblUsername As Label
    Friend WithEvents chkShowPassword As CheckBox
    Friend WithEvents Button3 As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnLogin As Button
    Friend WithEvents Panel2 As Panel

End Class
