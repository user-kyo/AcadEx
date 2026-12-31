<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form4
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form4))
        pnlBrand = New Panel()
        Label2 = New Label()
        Label1 = New Label()
        pcbLogo = New PictureBox()
        pnlForgot1 = New Panel()
        lnkSignIn1 = New LinkLabel()
        Label5 = New Label()
        btnSend = New Button()
        pnlEmail = New Panel()
        txtEmail = New TextBox()
        pcbEmail = New PictureBox()
        Label4 = New Label()
        Label3 = New Label()
        pcbClose1 = New PictureBox()
        pnlForgot2 = New Panel()
        lnkForgotPass = New LinkLabel()
        Label7 = New Label()
        btnVerify = New Button()
        btnResend = New Button()
        pnlCode = New Panel()
        txtCode = New TextBox()
        pcbCode = New PictureBox()
        Label6 = New Label()
        pcbClose2 = New PictureBox()
        pnlForgot3 = New Panel()
        lnkSignIn2 = New LinkLabel()
        Label9 = New Label()
        btnReset = New Button()
        pnlNewPass = New Panel()
        pnlConPass = New Panel()
        txtConPass = New TextBox()
        pnlPass = New Panel()
        pcbShowPass = New PictureBox()
        txtPass = New TextBox()
        pcbPass = New PictureBox()
        Label8 = New Label()
        pcbClose3 = New PictureBox()
        pnlBrand.SuspendLayout()
        CType(pcbLogo, ComponentModel.ISupportInitialize).BeginInit()
        pnlForgot1.SuspendLayout()
        pnlEmail.SuspendLayout()
        CType(pcbEmail, ComponentModel.ISupportInitialize).BeginInit()
        CType(pcbClose1, ComponentModel.ISupportInitialize).BeginInit()
        pnlForgot2.SuspendLayout()
        pnlCode.SuspendLayout()
        CType(pcbCode, ComponentModel.ISupportInitialize).BeginInit()
        CType(pcbClose2, ComponentModel.ISupportInitialize).BeginInit()
        pnlForgot3.SuspendLayout()
        pnlNewPass.SuspendLayout()
        pnlConPass.SuspendLayout()
        pnlPass.SuspendLayout()
        CType(pcbShowPass, ComponentModel.ISupportInitialize).BeginInit()
        CType(pcbPass, ComponentModel.ISupportInitialize).BeginInit()
        CType(pcbClose3, ComponentModel.ISupportInitialize).BeginInit()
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
        pnlBrand.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Poppins", 16F)
        Label2.ForeColor = Color.White
        Label2.Location = New Point(70, 348)
        Label2.Name = "Label2"
        Label2.Size = New Size(159, 39)
        Label2.TabIndex = 4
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
        Label1.TabIndex = 3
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
        pcbLogo.TabIndex = 2
        pcbLogo.TabStop = False
        ' 
        ' pnlForgot1
        ' 
        pnlForgot1.BackColor = Color.FromArgb(CByte(38), CByte(48), CByte(67))
        pnlForgot1.Controls.Add(lnkSignIn1)
        pnlForgot1.Controls.Add(Label5)
        pnlForgot1.Controls.Add(btnSend)
        pnlForgot1.Controls.Add(pnlEmail)
        pnlForgot1.Controls.Add(Label4)
        pnlForgot1.Controls.Add(Label3)
        pnlForgot1.Controls.Add(pcbClose1)
        pnlForgot1.Location = New Point(300, 0)
        pnlForgot1.Name = "pnlForgot1"
        pnlForgot1.Size = New Size(500, 600)
        pnlForgot1.TabIndex = 2
        ' 
        ' lnkSignIn1
        ' 
        lnkSignIn1.AutoSize = True
        lnkSignIn1.LinkBehavior = LinkBehavior.NeverUnderline
        lnkSignIn1.LinkColor = Color.FromArgb(CByte(247), CByte(147), CByte(32))
        lnkSignIn1.Location = New Point(260, 545)
        lnkSignIn1.Name = "lnkSignIn1"
        lnkSignIn1.Size = New Size(64, 28)
        lnkSignIn1.TabIndex = 10
        lnkSignIn1.TabStop = True
        lnkSignIn1.Text = "Sign In"
        lnkSignIn1.VisitedLinkColor = Color.FromArgb(CByte(247), CByte(147), CByte(32))
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.ForeColor = Color.White
        Label5.Location = New Point(175, 545)
        Label5.Name = "Label5"
        Label5.Size = New Size(90, 28)
        Label5.TabIndex = 9
        Label5.Text = "← Back to"
        ' 
        ' btnSend
        ' 
        btnSend.BackColor = Color.FromArgb(CByte(247), CByte(147), CByte(32))
        btnSend.FlatStyle = FlatStyle.Popup
        btnSend.ForeColor = Color.White
        btnSend.Location = New Point(175, 450)
        btnSend.Name = "btnSend"
        btnSend.Size = New Size(150, 40)
        btnSend.TabIndex = 8
        btnSend.Text = "Send OTP"
        btnSend.UseVisualStyleBackColor = False
        ' 
        ' pnlEmail
        ' 
        pnlEmail.Controls.Add(txtEmail)
        pnlEmail.Controls.Add(pcbEmail)
        pnlEmail.Location = New Point(100, 275)
        pnlEmail.Name = "pnlEmail"
        pnlEmail.Size = New Size(300, 50)
        pnlEmail.TabIndex = 4
        ' 
        ' txtEmail
        ' 
        txtEmail.BackColor = Color.FromArgb(CByte(38), CByte(48), CByte(67))
        txtEmail.BorderStyle = BorderStyle.None
        txtEmail.ForeColor = Color.White
        txtEmail.Location = New Point(51, 13)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(244, 24)
        txtEmail.TabIndex = 3
        ' 
        ' pcbEmail
        ' 
        pcbEmail.Image = CType(resources.GetObject("pcbEmail.Image"), Image)
        pcbEmail.Location = New Point(5, 5)
        pcbEmail.Name = "pcbEmail"
        pcbEmail.Size = New Size(40, 40)
        pcbEmail.SizeMode = PictureBoxSizeMode.StretchImage
        pcbEmail.TabIndex = 2
        pcbEmail.TabStop = False
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Poppins", 16F)
        Label4.ForeColor = Color.White
        Label4.Location = New Point(87, 123)
        Label4.Name = "Label4"
        Label4.Size = New Size(326, 39)
        Label4.TabIndex = 3
        Label4.Text = "Don't worry — we've got you!"
        Label4.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Poppins", 20F, FontStyle.Bold)
        Label3.ForeColor = Color.White
        Label3.Location = New Point(81, 75)
        Label3.Name = "Label3"
        Label3.Size = New Size(337, 48)
        Label3.TabIndex = 2
        Label3.Text = "Forgot Your Password?"
        Label3.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' pcbClose1
        ' 
        pcbClose1.Image = CType(resources.GetObject("pcbClose1.Image"), Image)
        pcbClose1.Location = New Point(460, 5)
        pcbClose1.Name = "pcbClose1"
        pcbClose1.Size = New Size(35, 35)
        pcbClose1.SizeMode = PictureBoxSizeMode.StretchImage
        pcbClose1.TabIndex = 15
        pcbClose1.TabStop = False
        ' 
        ' pnlForgot2
        ' 
        pnlForgot2.BackColor = Color.FromArgb(CByte(38), CByte(48), CByte(67))
        pnlForgot2.Controls.Add(lnkForgotPass)
        pnlForgot2.Controls.Add(Label7)
        pnlForgot2.Controls.Add(btnVerify)
        pnlForgot2.Controls.Add(btnResend)
        pnlForgot2.Controls.Add(pnlCode)
        pnlForgot2.Controls.Add(Label6)
        pnlForgot2.Controls.Add(pcbClose2)
        pnlForgot2.Location = New Point(300, 0)
        pnlForgot2.Name = "pnlForgot2"
        pnlForgot2.Size = New Size(500, 600)
        pnlForgot2.TabIndex = 3
        ' 
        ' lnkForgotPass
        ' 
        lnkForgotPass.AutoSize = True
        lnkForgotPass.LinkBehavior = LinkBehavior.NeverUnderline
        lnkForgotPass.LinkColor = Color.FromArgb(CByte(247), CByte(147), CByte(32))
        lnkForgotPass.Location = New Point(221, 545)
        lnkForgotPass.Name = "lnkForgotPass"
        lnkForgotPass.Size = New Size(143, 28)
        lnkForgotPass.TabIndex = 12
        lnkForgotPass.TabStop = True
        lnkForgotPass.Text = "Forgot Password"
        lnkForgotPass.VisitedLinkColor = Color.FromArgb(CByte(247), CByte(147), CByte(32))
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.ForeColor = Color.White
        Label7.Location = New Point(136, 545)
        Label7.Name = "Label7"
        Label7.Size = New Size(90, 28)
        Label7.TabIndex = 11
        Label7.Text = "← Back to"
        ' 
        ' btnVerify
        ' 
        btnVerify.BackColor = Color.FromArgb(CByte(247), CByte(147), CByte(32))
        btnVerify.FlatStyle = FlatStyle.Popup
        btnVerify.ForeColor = Color.White
        btnVerify.Location = New Point(255, 450)
        btnVerify.Name = "btnVerify"
        btnVerify.Size = New Size(145, 40)
        btnVerify.TabIndex = 10
        btnVerify.Text = "Verify Code"
        btnVerify.UseVisualStyleBackColor = False
        ' 
        ' btnResend
        ' 
        btnResend.BackColor = Color.FromArgb(CByte(0), CByte(100), CByte(201))
        btnResend.FlatStyle = FlatStyle.Popup
        btnResend.ForeColor = Color.White
        btnResend.Location = New Point(100, 450)
        btnResend.Name = "btnResend"
        btnResend.Size = New Size(145, 40)
        btnResend.TabIndex = 9
        btnResend.Text = "Resend OTP"
        btnResend.UseVisualStyleBackColor = False
        ' 
        ' pnlCode
        ' 
        pnlCode.Controls.Add(txtCode)
        pnlCode.Controls.Add(pcbCode)
        pnlCode.Location = New Point(100, 275)
        pnlCode.Name = "pnlCode"
        pnlCode.Size = New Size(300, 50)
        pnlCode.TabIndex = 5
        ' 
        ' txtCode
        ' 
        txtCode.BackColor = Color.FromArgb(CByte(38), CByte(48), CByte(67))
        txtCode.BorderStyle = BorderStyle.None
        txtCode.ForeColor = Color.White
        txtCode.Location = New Point(51, 13)
        txtCode.Name = "txtCode"
        txtCode.Size = New Size(244, 24)
        txtCode.TabIndex = 3
        ' 
        ' pcbCode
        ' 
        pcbCode.Image = CType(resources.GetObject("pcbCode.Image"), Image)
        pcbCode.Location = New Point(5, 5)
        pcbCode.Name = "pcbCode"
        pcbCode.Size = New Size(40, 40)
        pcbCode.SizeMode = PictureBoxSizeMode.StretchImage
        pcbCode.TabIndex = 2
        pcbCode.TabStop = False
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Poppins", 16F)
        Label6.ForeColor = Color.White
        Label6.Location = New Point(108, 103)
        Label6.Name = "Label6"
        Label6.Size = New Size(283, 78)
        Label6.TabIndex = 4
        Label6.Text = "A 6-digit code has been" & vbCrLf & "sent to your email" & vbCrLf
        Label6.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' pcbClose2
        ' 
        pcbClose2.Image = CType(resources.GetObject("pcbClose2.Image"), Image)
        pcbClose2.Location = New Point(460, 5)
        pcbClose2.Name = "pcbClose2"
        pcbClose2.Size = New Size(35, 35)
        pcbClose2.SizeMode = PictureBoxSizeMode.StretchImage
        pcbClose2.TabIndex = 16
        pcbClose2.TabStop = False
        ' 
        ' pnlForgot3
        ' 
        pnlForgot3.BackColor = Color.FromArgb(CByte(38), CByte(48), CByte(67))
        pnlForgot3.Controls.Add(lnkSignIn2)
        pnlForgot3.Controls.Add(Label9)
        pnlForgot3.Controls.Add(btnReset)
        pnlForgot3.Controls.Add(pnlNewPass)
        pnlForgot3.Controls.Add(Label8)
        pnlForgot3.Controls.Add(pcbClose3)
        pnlForgot3.Location = New Point(300, 0)
        pnlForgot3.Name = "pnlForgot3"
        pnlForgot3.Size = New Size(500, 600)
        pnlForgot3.TabIndex = 4
        ' 
        ' lnkSignIn2
        ' 
        lnkSignIn2.AutoSize = True
        lnkSignIn2.LinkBehavior = LinkBehavior.NeverUnderline
        lnkSignIn2.LinkColor = Color.FromArgb(CByte(247), CByte(147), CByte(32))
        lnkSignIn2.Location = New Point(280, 545)
        lnkSignIn2.Name = "lnkSignIn2"
        lnkSignIn2.Size = New Size(64, 28)
        lnkSignIn2.TabIndex = 13
        lnkSignIn2.TabStop = True
        lnkSignIn2.Text = "Sign In"
        lnkSignIn2.VisitedLinkColor = Color.FromArgb(CByte(247), CByte(147), CByte(32))
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.ForeColor = Color.White
        Label9.Location = New Point(155, 545)
        Label9.Name = "Label9"
        Label9.Size = New Size(130, 28)
        Label9.TabIndex = 12
        Label9.Text = "Remembered?"
        ' 
        ' btnReset
        ' 
        btnReset.BackColor = Color.FromArgb(CByte(247), CByte(147), CByte(32))
        btnReset.FlatStyle = FlatStyle.Popup
        btnReset.ForeColor = Color.White
        btnReset.Location = New Point(175, 450)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(150, 40)
        btnReset.TabIndex = 9
        btnReset.Text = "Reset Password"
        btnReset.UseVisualStyleBackColor = False
        ' 
        ' pnlNewPass
        ' 
        pnlNewPass.Controls.Add(pnlConPass)
        pnlNewPass.Controls.Add(pnlPass)
        pnlNewPass.Location = New Point(100, 247)
        pnlNewPass.Name = "pnlNewPass"
        pnlNewPass.Size = New Size(300, 106)
        pnlNewPass.TabIndex = 6
        ' 
        ' pnlConPass
        ' 
        pnlConPass.Controls.Add(txtConPass)
        pnlConPass.Location = New Point(0, 56)
        pnlConPass.Name = "pnlConPass"
        pnlConPass.Size = New Size(300, 50)
        pnlConPass.TabIndex = 5
        ' 
        ' txtConPass
        ' 
        txtConPass.BackColor = Color.FromArgb(CByte(38), CByte(48), CByte(67))
        txtConPass.BorderStyle = BorderStyle.None
        txtConPass.ForeColor = Color.White
        txtConPass.Location = New Point(51, 13)
        txtConPass.Name = "txtConPass"
        txtConPass.Size = New Size(213, 24)
        txtConPass.TabIndex = 3
        ' 
        ' pnlPass
        ' 
        pnlPass.Controls.Add(pcbShowPass)
        pnlPass.Controls.Add(txtPass)
        pnlPass.Controls.Add(pcbPass)
        pnlPass.Location = New Point(0, 0)
        pnlPass.Name = "pnlPass"
        pnlPass.Size = New Size(300, 50)
        pnlPass.TabIndex = 4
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
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Poppins", 16F)
        Label8.ForeColor = Color.White
        Label8.Location = New Point(78, 103)
        Label8.Name = "Label8"
        Label8.Size = New Size(343, 78)
        Label8.TabIndex = 5
        Label8.Text = "Set your new password below" & vbCrLf & "to complete the reset"
        Label8.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' pcbClose3
        ' 
        pcbClose3.Image = CType(resources.GetObject("pcbClose3.Image"), Image)
        pcbClose3.Location = New Point(460, 5)
        pcbClose3.Name = "pcbClose3"
        pcbClose3.Size = New Size(35, 35)
        pcbClose3.SizeMode = PictureBoxSizeMode.StretchImage
        pcbClose3.TabIndex = 17
        pcbClose3.TabStop = False
        ' 
        ' Form4
        ' 
        AutoScaleDimensions = New SizeF(10F, 28F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(29), CByte(38), CByte(52))
        ClientSize = New Size(800, 600)
        Controls.Add(pnlForgot3)
        Controls.Add(pnlForgot2)
        Controls.Add(pnlForgot1)
        Controls.Add(pnlBrand)
        Font = New Font("Poppins", 12F)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(4, 6, 4, 6)
        Name = "Form4"
        StartPosition = FormStartPosition.CenterScreen
        Text = "FORGOT PASSWORD SCREEN"
        pnlBrand.ResumeLayout(False)
        pnlBrand.PerformLayout()
        CType(pcbLogo, ComponentModel.ISupportInitialize).EndInit()
        pnlForgot1.ResumeLayout(False)
        pnlForgot1.PerformLayout()
        pnlEmail.ResumeLayout(False)
        pnlEmail.PerformLayout()
        CType(pcbEmail, ComponentModel.ISupportInitialize).EndInit()
        CType(pcbClose1, ComponentModel.ISupportInitialize).EndInit()
        pnlForgot2.ResumeLayout(False)
        pnlForgot2.PerformLayout()
        pnlCode.ResumeLayout(False)
        pnlCode.PerformLayout()
        CType(pcbCode, ComponentModel.ISupportInitialize).EndInit()
        CType(pcbClose2, ComponentModel.ISupportInitialize).EndInit()
        pnlForgot3.ResumeLayout(False)
        pnlForgot3.PerformLayout()
        pnlNewPass.ResumeLayout(False)
        pnlConPass.ResumeLayout(False)
        pnlConPass.PerformLayout()
        pnlPass.ResumeLayout(False)
        pnlPass.PerformLayout()
        CType(pcbShowPass, ComponentModel.ISupportInitialize).EndInit()
        CType(pcbPass, ComponentModel.ISupportInitialize).EndInit()
        CType(pcbClose3, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlBrand As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents pcbLogo As PictureBox
    Friend WithEvents pnlForgot1 As Panel
    Friend WithEvents pnlForgot2 As Panel
    Friend WithEvents pnlForgot3 As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents pnlEmail As Panel
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents pcbEmail As PictureBox
    Friend WithEvents lnkSignIn1 As LinkLabel
    Friend WithEvents Label5 As Label
    Friend WithEvents btnSend As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents btnResend As Button
    Friend WithEvents pnlCode As Panel
    Friend WithEvents txtCode As TextBox
    Friend WithEvents pcbCode As PictureBox
    Friend WithEvents btnVerify As Button
    Friend WithEvents lnkForgotPass As LinkLabel
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents pnlNewPass As Panel
    Friend WithEvents pnlPass As Panel
    Friend WithEvents pcbShowPass As PictureBox
    Friend WithEvents txtPass As TextBox
    Friend WithEvents pcbPass As PictureBox
    Friend WithEvents pnlConPass As Panel
    Friend WithEvents txtConPass As TextBox
    Friend WithEvents btnReset As Button
    Friend WithEvents lnkSignIn2 As LinkLabel
    Friend WithEvents Label9 As Label
    Friend WithEvents pcbClose1 As PictureBox
    Friend WithEvents pcbClose2 As PictureBox
    Friend WithEvents pcbClose3 As PictureBox
End Class
