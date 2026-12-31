<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form6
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form6))
        pnlBrand = New Panel()
        pcbClose = New PictureBox()
        Label1 = New Label()
        pcbLogo = New PictureBox()
        pnlVerify1 = New Panel()
        btnSkip = New Button()
        btnVerifyNow = New Button()
        Label6 = New Label()
        Label5 = New Label()
        pcbPass2 = New PictureBox()
        Label4 = New Label()
        pcbPass = New PictureBox()
        Label3 = New Label()
        Label2 = New Label()
        pcbWarning = New PictureBox()
        pnlVerify2 = New Panel()
        btnCancel = New Button()
        pcbShowMail = New PictureBox()
        pnlCode = New Panel()
        txtCode = New TextBox()
        pcbCode = New PictureBox()
        btnVerify = New Button()
        lnkResend = New LinkLabel()
        Label11 = New Label()
        pnlEmail = New Panel()
        lblEmail = New Label()
        pcbEmail = New PictureBox()
        Label10 = New Label()
        Label8 = New Label()
        Label7 = New Label()
        pnlBrand.SuspendLayout()
        CType(pcbClose, ComponentModel.ISupportInitialize).BeginInit()
        CType(pcbLogo, ComponentModel.ISupportInitialize).BeginInit()
        pnlVerify1.SuspendLayout()
        CType(pcbPass2, ComponentModel.ISupportInitialize).BeginInit()
        CType(pcbPass, ComponentModel.ISupportInitialize).BeginInit()
        CType(pcbWarning, ComponentModel.ISupportInitialize).BeginInit()
        pnlVerify2.SuspendLayout()
        CType(pcbShowMail, ComponentModel.ISupportInitialize).BeginInit()
        pnlCode.SuspendLayout()
        CType(pcbCode, ComponentModel.ISupportInitialize).BeginInit()
        pnlEmail.SuspendLayout()
        CType(pcbEmail, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlBrand
        ' 
        pnlBrand.Controls.Add(pcbClose)
        pnlBrand.Controls.Add(Label1)
        pnlBrand.Controls.Add(pcbLogo)
        pnlBrand.Location = New Point(0, 0)
        pnlBrand.Name = "pnlBrand"
        pnlBrand.Size = New Size(600, 50)
        pnlBrand.TabIndex = 0
        ' 
        ' pcbClose
        ' 
        pcbClose.Image = CType(resources.GetObject("pcbClose.Image"), Image)
        pcbClose.Location = New Point(555, 5)
        pcbClose.Name = "pcbClose"
        pcbClose.Size = New Size(40, 40)
        pcbClose.SizeMode = PictureBoxSizeMode.StretchImage
        pcbClose.TabIndex = 1
        pcbClose.TabStop = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Poppins", 16F, FontStyle.Bold)
        Label1.ForeColor = Color.White
        Label1.Location = New Point(51, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(101, 39)
        Label1.TabIndex = 0
        Label1.Text = "AcadEx"
        ' 
        ' pcbLogo
        ' 
        pcbLogo.Image = CType(resources.GetObject("pcbLogo.Image"), Image)
        pcbLogo.Location = New Point(5, 5)
        pcbLogo.Name = "pcbLogo"
        pcbLogo.Size = New Size(40, 40)
        pcbLogo.SizeMode = PictureBoxSizeMode.Zoom
        pcbLogo.TabIndex = 0
        pcbLogo.TabStop = False
        ' 
        ' pnlVerify1
        ' 
        pnlVerify1.BackColor = Color.FromArgb(CByte(38), CByte(48), CByte(67))
        pnlVerify1.Controls.Add(btnSkip)
        pnlVerify1.Controls.Add(btnVerifyNow)
        pnlVerify1.Controls.Add(Label6)
        pnlVerify1.Controls.Add(Label5)
        pnlVerify1.Controls.Add(pcbPass2)
        pnlVerify1.Controls.Add(Label4)
        pnlVerify1.Controls.Add(pcbPass)
        pnlVerify1.Controls.Add(Label3)
        pnlVerify1.Controls.Add(Label2)
        pnlVerify1.Controls.Add(pcbWarning)
        pnlVerify1.Location = New Point(0, 50)
        pnlVerify1.Name = "pnlVerify1"
        pnlVerify1.Size = New Size(600, 400)
        pnlVerify1.TabIndex = 1
        ' 
        ' btnSkip
        ' 
        btnSkip.BackColor = Color.FromArgb(CByte(0), CByte(100), CByte(201))
        btnSkip.FlatStyle = FlatStyle.Popup
        btnSkip.ForeColor = Color.White
        btnSkip.Location = New Point(275, 335)
        btnSkip.Name = "btnSkip"
        btnSkip.Size = New Size(150, 40)
        btnSkip.TabIndex = 10
        btnSkip.Text = "Skip for Later"
        btnSkip.UseVisualStyleBackColor = False
        ' 
        ' btnVerifyNow
        ' 
        btnVerifyNow.BackColor = Color.FromArgb(CByte(247), CByte(147), CByte(32))
        btnVerifyNow.FlatStyle = FlatStyle.Popup
        btnVerifyNow.ForeColor = Color.White
        btnVerifyNow.Location = New Point(431, 335)
        btnVerifyNow.Name = "btnVerifyNow"
        btnVerifyNow.Size = New Size(150, 40)
        btnVerifyNow.TabIndex = 9
        btnVerifyNow.Text = "Verify Now"
        btnVerifyNow.UseVisualStyleBackColor = False
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Poppins", 14F)
        Label6.ForeColor = Color.White
        Label6.Location = New Point(25, 210)
        Label6.Name = "Label6"
        Label6.Size = New Size(456, 34)
        Label6.TabIndex = 8
        Label6.Text = "Please verify your email to access all features."
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Poppins", 14F)
        Label5.ForeColor = Color.White
        Label5.Location = New Point(56, 166)
        Label5.Name = "Label5"
        Label5.Size = New Size(251, 34)
        Label5.TabIndex = 7
        Label5.Text = "Edit Account Information"
        ' 
        ' pcbPass2
        ' 
        pcbPass2.Image = CType(resources.GetObject("pcbPass2.Image"), Image)
        pcbPass2.Location = New Point(25, 169)
        pcbPass2.Name = "pcbPass2"
        pcbPass2.Size = New Size(25, 25)
        pcbPass2.SizeMode = PictureBoxSizeMode.StretchImage
        pcbPass2.TabIndex = 6
        pcbPass2.TabStop = False
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Poppins", 14F)
        Label4.ForeColor = Color.White
        Label4.Location = New Point(56, 132)
        Label4.Name = "Label4"
        Label4.Size = New Size(173, 34)
        Label4.TabIndex = 5
        Label4.Text = "Forgot Password"
        ' 
        ' pcbPass
        ' 
        pcbPass.Image = CType(resources.GetObject("pcbPass.Image"), Image)
        pcbPass.Location = New Point(25, 135)
        pcbPass.Name = "pcbPass"
        pcbPass.Size = New Size(25, 25)
        pcbPass.SizeMode = PictureBoxSizeMode.StretchImage
        pcbPass.TabIndex = 4
        pcbPass.TabStop = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Poppins", 14F)
        Label3.ForeColor = Color.White
        Label3.Location = New Point(25, 88)
        Label3.Name = "Label3"
        Label3.Size = New Size(505, 34)
        Label3.TabIndex = 3
        Label3.Text = "Some features are currently locked for you security:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Poppins", 20F, FontStyle.Bold)
        Label2.ForeColor = Color.White
        Label2.Location = New Point(71, 23)
        Label2.Name = "Label2"
        Label2.Size = New Size(420, 48)
        Label2.TabIndex = 2
        Label2.Text = "Your Email Is Not Yet Verified"
        ' 
        ' pcbWarning
        ' 
        pcbWarning.Image = CType(resources.GetObject("pcbWarning.Image"), Image)
        pcbWarning.Location = New Point(25, 25)
        pcbWarning.Name = "pcbWarning"
        pcbWarning.Size = New Size(40, 40)
        pcbWarning.SizeMode = PictureBoxSizeMode.StretchImage
        pcbWarning.TabIndex = 1
        pcbWarning.TabStop = False
        ' 
        ' pnlVerify2
        ' 
        pnlVerify2.BackColor = Color.FromArgb(CByte(38), CByte(48), CByte(67))
        pnlVerify2.Controls.Add(btnCancel)
        pnlVerify2.Controls.Add(pcbShowMail)
        pnlVerify2.Controls.Add(pnlCode)
        pnlVerify2.Controls.Add(btnVerify)
        pnlVerify2.Controls.Add(lnkResend)
        pnlVerify2.Controls.Add(Label11)
        pnlVerify2.Controls.Add(pnlEmail)
        pnlVerify2.Controls.Add(Label10)
        pnlVerify2.Controls.Add(Label8)
        pnlVerify2.Controls.Add(Label7)
        pnlVerify2.Location = New Point(0, 50)
        pnlVerify2.Name = "pnlVerify2"
        pnlVerify2.Size = New Size(600, 400)
        pnlVerify2.TabIndex = 2
        ' 
        ' btnCancel
        ' 
        btnCancel.BackColor = Color.FromArgb(CByte(0), CByte(100), CByte(201))
        btnCancel.FlatStyle = FlatStyle.Popup
        btnCancel.ForeColor = Color.White
        btnCancel.Location = New Point(150, 335)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(145, 40)
        btnCancel.TabIndex = 16
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = False
        ' 
        ' pcbShowMail
        ' 
        pcbShowMail.Image = CType(resources.GetObject("pcbShowMail.Image"), Image)
        pcbShowMail.Location = New Point(456, 111)
        pcbShowMail.Name = "pcbShowMail"
        pcbShowMail.Size = New Size(25, 25)
        pcbShowMail.SizeMode = PictureBoxSizeMode.StretchImage
        pcbShowMail.TabIndex = 13
        pcbShowMail.TabStop = False
        ' 
        ' pnlCode
        ' 
        pnlCode.Controls.Add(txtCode)
        pnlCode.Controls.Add(pcbCode)
        pnlCode.Location = New Point(150, 203)
        pnlCode.Name = "pnlCode"
        pnlCode.Size = New Size(300, 50)
        pnlCode.TabIndex = 12
        ' 
        ' txtCode
        ' 
        txtCode.BackColor = Color.FromArgb(CByte(38), CByte(48), CByte(67))
        txtCode.BorderStyle = BorderStyle.None
        txtCode.ForeColor = Color.White
        txtCode.Location = New Point(51, 13)
        txtCode.Name = "txtCode"
        txtCode.Size = New Size(244, 24)
        txtCode.TabIndex = 7
        ' 
        ' pcbCode
        ' 
        pcbCode.Image = CType(resources.GetObject("pcbCode.Image"), Image)
        pcbCode.Location = New Point(5, 5)
        pcbCode.Name = "pcbCode"
        pcbCode.Size = New Size(40, 40)
        pcbCode.SizeMode = PictureBoxSizeMode.StretchImage
        pcbCode.TabIndex = 6
        pcbCode.TabStop = False
        ' 
        ' btnVerify
        ' 
        btnVerify.BackColor = Color.FromArgb(CByte(247), CByte(147), CByte(32))
        btnVerify.FlatStyle = FlatStyle.Popup
        btnVerify.ForeColor = Color.White
        btnVerify.Location = New Point(300, 335)
        btnVerify.Name = "btnVerify"
        btnVerify.Size = New Size(150, 40)
        btnVerify.TabIndex = 11
        btnVerify.Text = "Verify Code"
        btnVerify.UseVisualStyleBackColor = False
        ' 
        ' lnkResend
        ' 
        lnkResend.AutoSize = True
        lnkResend.LinkBehavior = LinkBehavior.NeverUnderline
        lnkResend.LinkColor = Color.FromArgb(CByte(247), CByte(147), CByte(32))
        lnkResend.Location = New Point(340, 276)
        lnkResend.Name = "lnkResend"
        lnkResend.Size = New Size(118, 28)
        lnkResend.TabIndex = 10
        lnkResend.TabStop = True
        lnkResend.Text = "Resend Code"
        lnkResend.VisitedLinkColor = Color.FromArgb(CByte(247), CByte(147), CByte(32))
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Poppins", 12F)
        Label11.ForeColor = Color.White
        Label11.Location = New Point(142, 276)
        Label11.Name = "Label11"
        Label11.Size = New Size(203, 28)
        Label11.TabIndex = 9
        Label11.Text = "Didn't receive the code?"
        ' 
        ' pnlEmail
        ' 
        pnlEmail.Controls.Add(lblEmail)
        pnlEmail.Controls.Add(pcbEmail)
        pnlEmail.Location = New Point(150, 99)
        pnlEmail.Name = "pnlEmail"
        pnlEmail.Size = New Size(300, 50)
        pnlEmail.TabIndex = 8
        ' 
        ' lblEmail
        ' 
        lblEmail.AutoSize = True
        lblEmail.Font = New Font("Poppins", 12F)
        lblEmail.ForeColor = Color.White
        lblEmail.Location = New Point(51, 12)
        lblEmail.Name = "lblEmail"
        lblEmail.Size = New Size(143, 28)
        lblEmail.TabIndex = 6
        lblEmail.Text = "[EMAIL ADDRESS]"
        ' 
        ' pcbEmail
        ' 
        pcbEmail.Image = CType(resources.GetObject("pcbEmail.Image"), Image)
        pcbEmail.Location = New Point(5, 5)
        pcbEmail.Name = "pcbEmail"
        pcbEmail.Size = New Size(40, 40)
        pcbEmail.SizeMode = PictureBoxSizeMode.StretchImage
        pcbEmail.TabIndex = 5
        pcbEmail.TabStop = False
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Poppins", 12F)
        Label10.ForeColor = Color.White
        Label10.Location = New Point(91, 162)
        Label10.Name = "Label10"
        Label10.Size = New Size(417, 28)
        Label10.TabIndex = 7
        Label10.Text = "Please enter the code below to verify your account:"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Poppins", 12F)
        Label8.ForeColor = Color.White
        Label8.Location = New Point(89, 58)
        Label8.Name = "Label8"
        Label8.Size = New Size(421, 28)
        Label8.TabIndex = 4
        Label8.Text = "We've sent a 6-digit verification code to your email:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Poppins", 20F, FontStyle.Bold)
        Label7.ForeColor = Color.White
        Label7.Location = New Point(110, 10)
        Label7.Name = "Label7"
        Label7.Size = New Size(380, 48)
        Label7.TabIndex = 3
        Label7.Text = "Verify Your Email Address"
        ' 
        ' Form6
        ' 
        AutoScaleDimensions = New SizeF(10F, 28F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(29), CByte(38), CByte(52))
        ClientSize = New Size(600, 450)
        Controls.Add(pnlVerify2)
        Controls.Add(pnlVerify1)
        Controls.Add(pnlBrand)
        Font = New Font("Poppins", 12F)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(4, 6, 4, 6)
        Name = "Form6"
        StartPosition = FormStartPosition.CenterScreen
        Text = "EMAIL VERIFICATION SCREEN"
        pnlBrand.ResumeLayout(False)
        pnlBrand.PerformLayout()
        CType(pcbClose, ComponentModel.ISupportInitialize).EndInit()
        CType(pcbLogo, ComponentModel.ISupportInitialize).EndInit()
        pnlVerify1.ResumeLayout(False)
        pnlVerify1.PerformLayout()
        CType(pcbPass2, ComponentModel.ISupportInitialize).EndInit()
        CType(pcbPass, ComponentModel.ISupportInitialize).EndInit()
        CType(pcbWarning, ComponentModel.ISupportInitialize).EndInit()
        pnlVerify2.ResumeLayout(False)
        pnlVerify2.PerformLayout()
        CType(pcbShowMail, ComponentModel.ISupportInitialize).EndInit()
        pnlCode.ResumeLayout(False)
        pnlCode.PerformLayout()
        CType(pcbCode, ComponentModel.ISupportInitialize).EndInit()
        pnlEmail.ResumeLayout(False)
        pnlEmail.PerformLayout()
        CType(pcbEmail, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlBrand As Panel
    Friend WithEvents pnlVerify1 As Panel
    Friend WithEvents pcbLogo As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents pcbWarning As PictureBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents pcbPass2 As PictureBox
    Friend WithEvents Label4 As Label
    Friend WithEvents pcbPass As PictureBox
    Friend WithEvents Label6 As Label
    Friend WithEvents btnSkip As Button
    Friend WithEvents btnVerifyNow As Button
    Friend WithEvents pnlVerify2 As Panel
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents pcbEmail As PictureBox
    Friend WithEvents Label10 As Label
    Friend WithEvents pnlEmail As Panel
    Friend WithEvents pcbCode As PictureBox
    Friend WithEvents Label11 As Label
    Friend WithEvents lnkResend As LinkLabel
    Friend WithEvents btnVerify As Button
    Friend WithEvents pcbClose As PictureBox
    Friend WithEvents pnlCode As Panel
    Friend WithEvents txtCode As TextBox
    Friend WithEvents lblEmail As Label
    Friend WithEvents pcbShowMail As PictureBox
    Friend WithEvents btnCancel As Button
End Class
