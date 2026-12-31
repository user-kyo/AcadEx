<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form2))
        pnlBrand = New Panel()
        Label2 = New Label()
        Label1 = New Label()
        pcbLogo = New PictureBox()
        pnlLogin = New Panel()
        lnkSignUp = New LinkLabel()
        Label5 = New Label()
        btnSignIn = New Button()
        lnkForgotPass = New LinkLabel()
        pnlAcc = New Panel()
        pnlPass = New Panel()
        pcbShowPass = New PictureBox()
        txtPass = New TextBox()
        pcbPass = New PictureBox()
        pnlUser = New Panel()
        txtUser = New TextBox()
        pcbUser = New PictureBox()
        Label4 = New Label()
        Label3 = New Label()
        pcbClose = New PictureBox()
        pnlBrand.SuspendLayout()
        CType(pcbLogo, ComponentModel.ISupportInitialize).BeginInit()
        pnlLogin.SuspendLayout()
        pnlAcc.SuspendLayout()
        pnlPass.SuspendLayout()
        CType(pcbShowPass, ComponentModel.ISupportInitialize).BeginInit()
        CType(pcbPass, ComponentModel.ISupportInitialize).BeginInit()
        pnlUser.SuspendLayout()
        CType(pcbUser, ComponentModel.ISupportInitialize).BeginInit()
        CType(pcbClose, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlBrand
        ' 
        pnlBrand.Controls.Add(Label2)
        pnlBrand.Controls.Add(Label1)
        pnlBrand.Controls.Add(pcbLogo)
        pnlBrand.Location = New Point(0, 0)
        pnlBrand.Name = "pnlBrand"
        pnlBrand.Size = New Size(300, 600)
        pnlBrand.TabIndex = 0
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Poppins", 16F)
        Label2.ForeColor = Color.White
        Label2.Location = New Point(70, 348)
        Label2.Name = "Label2"
        Label2.Size = New Size(159, 39)
        Label2.TabIndex = 3
        Label2.Text = "School Portal"
        Label2.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Poppins", 24F, FontStyle.Bold)
        Label1.ForeColor = Color.White
        Label1.Location = New Point(76, 298)
        Label1.Name = "Label1"
        Label1.Size = New Size(147, 56)
        Label1.TabIndex = 2
        Label1.Text = "AcadEx"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' pcbLogo
        ' 
        pcbLogo.BackColor = Color.FromArgb(CByte(29), CByte(38), CByte(52))
        pcbLogo.Image = CType(resources.GetObject("pcbLogo.Image"), Image)
        pcbLogo.Location = New Point(100, 213)
        pcbLogo.Name = "pcbLogo"
        pcbLogo.Size = New Size(100, 100)
        pcbLogo.SizeMode = PictureBoxSizeMode.Zoom
        pcbLogo.TabIndex = 1
        pcbLogo.TabStop = False
        ' 
        ' pnlLogin
        ' 
        pnlLogin.BackColor = Color.FromArgb(CByte(38), CByte(48), CByte(67))
        pnlLogin.Controls.Add(lnkSignUp)
        pnlLogin.Controls.Add(Label5)
        pnlLogin.Controls.Add(btnSignIn)
        pnlLogin.Controls.Add(lnkForgotPass)
        pnlLogin.Controls.Add(pnlAcc)
        pnlLogin.Controls.Add(Label4)
        pnlLogin.Controls.Add(Label3)
        pnlLogin.Controls.Add(pcbClose)
        pnlLogin.Location = New Point(300, 0)
        pnlLogin.Name = "pnlLogin"
        pnlLogin.Size = New Size(500, 600)
        pnlLogin.TabIndex = 1
        ' 
        ' lnkSignUp
        ' 
        lnkSignUp.AutoSize = True
        lnkSignUp.LinkBehavior = LinkBehavior.NeverUnderline
        lnkSignUp.LinkColor = Color.FromArgb(CByte(247), CByte(147), CByte(32))
        lnkSignUp.Location = New Point(311, 545)
        lnkSignUp.Name = "lnkSignUp"
        lnkSignUp.Size = New Size(72, 28)
        lnkSignUp.TabIndex = 6
        lnkSignUp.TabStop = True
        lnkSignUp.Text = "Sign Up"
        lnkSignUp.VisitedLinkColor = Color.FromArgb(CByte(247), CByte(147), CByte(32))
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.ForeColor = Color.White
        Label5.Location = New Point(116, 545)
        Label5.Name = "Label5"
        Label5.Size = New Size(200, 28)
        Label5.TabIndex = 5
        Label5.Text = "Don't have an account?"
        ' 
        ' btnSignIn
        ' 
        btnSignIn.BackColor = Color.FromArgb(CByte(247), CByte(147), CByte(32))
        btnSignIn.FlatStyle = FlatStyle.Popup
        btnSignIn.ForeColor = Color.White
        btnSignIn.Location = New Point(175, 450)
        btnSignIn.Name = "btnSignIn"
        btnSignIn.Size = New Size(150, 40)
        btnSignIn.TabIndex = 4
        btnSignIn.Text = "Sign In"
        btnSignIn.UseVisualStyleBackColor = False
        ' 
        ' lnkForgotPass
        ' 
        lnkForgotPass.AutoSize = True
        lnkForgotPass.LinkBehavior = LinkBehavior.NeverUnderline
        lnkForgotPass.LinkColor = Color.FromArgb(CByte(247), CByte(147), CByte(32))
        lnkForgotPass.Location = New Point(249, 361)
        lnkForgotPass.Name = "lnkForgotPass"
        lnkForgotPass.Size = New Size(151, 28)
        lnkForgotPass.TabIndex = 3
        lnkForgotPass.TabStop = True
        lnkForgotPass.Text = "Forgot Password?"
        lnkForgotPass.VisitedLinkColor = Color.FromArgb(CByte(247), CByte(147), CByte(32))
        ' 
        ' pnlAcc
        ' 
        pnlAcc.Controls.Add(pnlPass)
        pnlAcc.Controls.Add(pnlUser)
        pnlAcc.Location = New Point(100, 247)
        pnlAcc.Name = "pnlAcc"
        pnlAcc.Size = New Size(300, 106)
        pnlAcc.TabIndex = 2
        ' 
        ' pnlPass
        ' 
        pnlPass.Controls.Add(pcbShowPass)
        pnlPass.Controls.Add(txtPass)
        pnlPass.Controls.Add(pcbPass)
        pnlPass.Location = New Point(0, 56)
        pnlPass.Name = "pnlPass"
        pnlPass.Size = New Size(300, 50)
        pnlPass.TabIndex = 1
        ' 
        ' pcbShowPass
        ' 
        pcbShowPass.Image = CType(resources.GetObject("pcbShowPass.Image"), Image)
        pcbShowPass.Location = New Point(270, 12)
        pcbShowPass.Name = "pcbShowPass"
        pcbShowPass.Size = New Size(25, 25)
        pcbShowPass.SizeMode = PictureBoxSizeMode.StretchImage
        pcbShowPass.TabIndex = 4
        pcbShowPass.TabStop = False
        ' 
        ' txtPass
        ' 
        txtPass.BackColor = Color.FromArgb(CByte(38), CByte(48), CByte(67))
        txtPass.BorderStyle = BorderStyle.None
        txtPass.ForeColor = Color.White
        txtPass.Location = New Point(51, 13)
        txtPass.Name = "txtPass"
        txtPass.Size = New Size(213, 24)
        txtPass.TabIndex = 3
        ' 
        ' pcbPass
        ' 
        pcbPass.Image = CType(resources.GetObject("pcbPass.Image"), Image)
        pcbPass.Location = New Point(5, 5)
        pcbPass.Name = "pcbPass"
        pcbPass.Size = New Size(40, 40)
        pcbPass.SizeMode = PictureBoxSizeMode.StretchImage
        pcbPass.TabIndex = 2
        pcbPass.TabStop = False
        ' 
        ' pnlUser
        ' 
        pnlUser.Controls.Add(txtUser)
        pnlUser.Controls.Add(pcbUser)
        pnlUser.Location = New Point(0, 0)
        pnlUser.Name = "pnlUser"
        pnlUser.Size = New Size(300, 50)
        pnlUser.TabIndex = 0
        ' 
        ' txtUser
        ' 
        txtUser.BackColor = Color.FromArgb(CByte(38), CByte(48), CByte(67))
        txtUser.BorderStyle = BorderStyle.None
        txtUser.ForeColor = Color.White
        txtUser.Location = New Point(51, 13)
        txtUser.Name = "txtUser"
        txtUser.Size = New Size(244, 24)
        txtUser.TabIndex = 3
        ' 
        ' pcbUser
        ' 
        pcbUser.Image = CType(resources.GetObject("pcbUser.Image"), Image)
        pcbUser.Location = New Point(5, 5)
        pcbUser.Name = "pcbUser"
        pcbUser.Size = New Size(40, 40)
        pcbUser.SizeMode = PictureBoxSizeMode.StretchImage
        pcbUser.TabIndex = 2
        pcbUser.TabStop = False
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Poppins", 16F)
        Label4.ForeColor = Color.White
        Label4.Location = New Point(28, 123)
        Label4.Name = "Label4"
        Label4.Size = New Size(444, 39)
        Label4.TabIndex = 1
        Label4.Text = "Please sign in with your school account"
        Label4.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Poppins", 20F, FontStyle.Bold)
        Label3.ForeColor = Color.White
        Label3.Location = New Point(131, 75)
        Label3.Name = "Label3"
        Label3.Size = New Size(238, 48)
        Label3.TabIndex = 0
        Label3.Text = "Welcome Back!"
        Label3.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' pcbClose
        ' 
        pcbClose.Image = CType(resources.GetObject("pcbClose.Image"), Image)
        pcbClose.Location = New Point(448, 12)
        pcbClose.Name = "pcbClose"
        pcbClose.Size = New Size(40, 40)
        pcbClose.SizeMode = PictureBoxSizeMode.StretchImage
        pcbClose.TabIndex = 7
        pcbClose.TabStop = False
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(10F, 28F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(29), CByte(38), CByte(52))
        ClientSize = New Size(800, 600)
        Controls.Add(pnlLogin)
        Controls.Add(pnlBrand)
        Font = New Font("Poppins", 12F)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(4, 6, 4, 6)
        Name = "Form2"
        StartPosition = FormStartPosition.CenterScreen
        Text = "LOGIN SCREEN"
        pnlBrand.ResumeLayout(False)
        pnlBrand.PerformLayout()
        CType(pcbLogo, ComponentModel.ISupportInitialize).EndInit()
        pnlLogin.ResumeLayout(False)
        pnlLogin.PerformLayout()
        pnlAcc.ResumeLayout(False)
        pnlPass.ResumeLayout(False)
        pnlPass.PerformLayout()
        CType(pcbShowPass, ComponentModel.ISupportInitialize).EndInit()
        CType(pcbPass, ComponentModel.ISupportInitialize).EndInit()
        pnlUser.ResumeLayout(False)
        pnlUser.PerformLayout()
        CType(pcbUser, ComponentModel.ISupportInitialize).EndInit()
        CType(pcbClose, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlBrand As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents pcbLogo As PictureBox
    Friend WithEvents pnlLogin As Panel
    Friend WithEvents lnkSignUp As LinkLabel
    Friend WithEvents Label5 As Label
    Friend WithEvents btnSignIn As Button
    Friend WithEvents lnkForgotPass As LinkLabel
    Friend WithEvents pnlAcc As Panel
    Friend WithEvents pnlPass As Panel
    Friend WithEvents pcbShowPass As PictureBox
    Friend WithEvents txtPass As TextBox
    Friend WithEvents pcbPass As PictureBox
    Friend WithEvents pnlUser As Panel
    Friend WithEvents txtUser As TextBox
    Friend WithEvents pcbUser As PictureBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents pcbClose As PictureBox
End Class
