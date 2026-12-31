<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form9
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form9))
        pnlBrand = New Panel()
        pcbClose = New PictureBox()
        Label1 = New Label()
        pcbLogo = New PictureBox()
        Label7 = New Label()
        Label10 = New Label()
        Label11 = New Label()
        lnkResend = New LinkLabel()
        btnVerify = New Button()
        pnlCode = New Panel()
        txtCode = New TextBox()
        pcbCode = New PictureBox()
        btnCancel1 = New Button()
        pnlDelete1 = New Panel()
        pnlDelete2 = New Panel()
        PictureBox1 = New PictureBox()
        btnCancel2 = New Button()
        btnDelete = New Button()
        Label3 = New Label()
        Label4 = New Label()
        pnlBrand.SuspendLayout()
        CType(pcbClose, ComponentModel.ISupportInitialize).BeginInit()
        CType(pcbLogo, ComponentModel.ISupportInitialize).BeginInit()
        pnlCode.SuspendLayout()
        CType(pcbCode, ComponentModel.ISupportInitialize).BeginInit()
        pnlDelete1.SuspendLayout()
        pnlDelete2.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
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
        pnlBrand.TabIndex = 1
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
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Poppins", 20F, FontStyle.Bold)
        Label7.ForeColor = Color.White
        Label7.Location = New Point(171, 50)
        Label7.Name = "Label7"
        Label7.Size = New Size(258, 48)
        Label7.TabIndex = 3
        Label7.Text = "Account Deletion"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Poppins", 14F)
        Label10.ForeColor = Color.White
        Label10.Location = New Point(61, 98)
        Label10.Name = "Label10"
        Label10.Size = New Size(478, 34)
        Label10.TabIndex = 7
        Label10.Text = "Please enter the code below to complete action:"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Poppins", 12F)
        Label11.ForeColor = Color.White
        Label11.Location = New Point(142, 255)
        Label11.Name = "Label11"
        Label11.Size = New Size(203, 28)
        Label11.TabIndex = 9
        Label11.Text = "Didn't receive the code?"
        ' 
        ' lnkResend
        ' 
        lnkResend.AutoSize = True
        lnkResend.LinkBehavior = LinkBehavior.NeverUnderline
        lnkResend.LinkColor = Color.FromArgb(CByte(247), CByte(147), CByte(32))
        lnkResend.Location = New Point(340, 255)
        lnkResend.Name = "lnkResend"
        lnkResend.Size = New Size(118, 28)
        lnkResend.TabIndex = 10
        lnkResend.TabStop = True
        lnkResend.Text = "Resend Code"
        lnkResend.VisitedLinkColor = Color.FromArgb(CByte(247), CByte(147), CByte(32))
        ' 
        ' btnVerify
        ' 
        btnVerify.BackColor = Color.FromArgb(CByte(247), CByte(147), CByte(32))
        btnVerify.FlatStyle = FlatStyle.Popup
        btnVerify.ForeColor = Color.White
        btnVerify.Location = New Point(300, 325)
        btnVerify.Name = "btnVerify"
        btnVerify.Size = New Size(150, 40)
        btnVerify.TabIndex = 11
        btnVerify.Text = "Verify Code"
        btnVerify.UseVisualStyleBackColor = False
        ' 
        ' pnlCode
        ' 
        pnlCode.Controls.Add(txtCode)
        pnlCode.Controls.Add(pcbCode)
        pnlCode.Location = New Point(150, 175)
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
        ' btnCancel1
        ' 
        btnCancel1.BackColor = Color.FromArgb(CByte(0), CByte(100), CByte(201))
        btnCancel1.FlatStyle = FlatStyle.Popup
        btnCancel1.ForeColor = Color.White
        btnCancel1.Location = New Point(150, 325)
        btnCancel1.Name = "btnCancel1"
        btnCancel1.Size = New Size(145, 40)
        btnCancel1.TabIndex = 16
        btnCancel1.Text = "Cancel"
        btnCancel1.UseVisualStyleBackColor = False
        ' 
        ' pnlDelete1
        ' 
        pnlDelete1.BackColor = Color.FromArgb(CByte(38), CByte(48), CByte(67))
        pnlDelete1.Controls.Add(btnCancel1)
        pnlDelete1.Controls.Add(pnlCode)
        pnlDelete1.Controls.Add(btnVerify)
        pnlDelete1.Controls.Add(lnkResend)
        pnlDelete1.Controls.Add(Label11)
        pnlDelete1.Controls.Add(Label10)
        pnlDelete1.Controls.Add(Label7)
        pnlDelete1.Location = New Point(0, 50)
        pnlDelete1.Name = "pnlDelete1"
        pnlDelete1.Size = New Size(600, 400)
        pnlDelete1.TabIndex = 3
        ' 
        ' pnlDelete2
        ' 
        pnlDelete2.BackColor = Color.FromArgb(CByte(38), CByte(48), CByte(67))
        pnlDelete2.Controls.Add(PictureBox1)
        pnlDelete2.Controls.Add(btnCancel2)
        pnlDelete2.Controls.Add(btnDelete)
        pnlDelete2.Controls.Add(Label3)
        pnlDelete2.Controls.Add(Label4)
        pnlDelete2.Location = New Point(0, 50)
        pnlDelete2.Name = "pnlDelete2"
        pnlDelete2.Size = New Size(600, 400)
        pnlDelete2.TabIndex = 17
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(250, 50)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(100, 100)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 17
        PictureBox1.TabStop = False
        ' 
        ' btnCancel2
        ' 
        btnCancel2.BackColor = Color.FromArgb(CByte(0), CByte(100), CByte(201))
        btnCancel2.FlatStyle = FlatStyle.Popup
        btnCancel2.ForeColor = Color.White
        btnCancel2.Location = New Point(150, 325)
        btnCancel2.Name = "btnCancel2"
        btnCancel2.Size = New Size(145, 40)
        btnCancel2.TabIndex = 16
        btnCancel2.Text = "Cancel"
        btnCancel2.UseVisualStyleBackColor = False
        ' 
        ' btnDelete
        ' 
        btnDelete.BackColor = Color.FromArgb(CByte(247), CByte(147), CByte(32))
        btnDelete.FlatStyle = FlatStyle.Popup
        btnDelete.ForeColor = Color.White
        btnDelete.Location = New Point(300, 325)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(150, 40)
        btnDelete.TabIndex = 11
        btnDelete.Text = "Delete"
        btnDelete.UseVisualStyleBackColor = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Poppins", 14F)
        Label3.ForeColor = Color.White
        Label3.Location = New Point(77, 212)
        Label3.Name = "Label3"
        Label3.Size = New Size(445, 68)
        Label3.TabIndex = 7
        Label3.Text = "Are you sure you want to permanently delete" & vbCrLf & "your account? This action cannot be undone."
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Poppins", 20F, FontStyle.Bold)
        Label4.ForeColor = Color.White
        Label4.Location = New Point(171, 164)
        Label4.Name = "Label4"
        Label4.Size = New Size(232, 48)
        Label4.TabIndex = 3
        Label4.Text = "Delete Account"
        ' 
        ' Form9
        ' 
        AutoScaleDimensions = New SizeF(10F, 28F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(29), CByte(38), CByte(52))
        ClientSize = New Size(600, 450)
        Controls.Add(pnlDelete2)
        Controls.Add(pnlDelete1)
        Controls.Add(pnlBrand)
        Font = New Font("Poppins", 12F)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(4, 6, 4, 6)
        Name = "Form9"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form9"
        pnlBrand.ResumeLayout(False)
        pnlBrand.PerformLayout()
        CType(pcbClose, ComponentModel.ISupportInitialize).EndInit()
        CType(pcbLogo, ComponentModel.ISupportInitialize).EndInit()
        pnlCode.ResumeLayout(False)
        pnlCode.PerformLayout()
        CType(pcbCode, ComponentModel.ISupportInitialize).EndInit()
        pnlDelete1.ResumeLayout(False)
        pnlDelete1.PerformLayout()
        pnlDelete2.ResumeLayout(False)
        pnlDelete2.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlBrand As Panel
    Friend WithEvents pcbClose As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents pcbLogo As PictureBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents lnkResend As LinkLabel
    Friend WithEvents btnVerify As Button
    Friend WithEvents pnlCode As Panel
    Friend WithEvents txtCode As TextBox
    Friend WithEvents pcbCode As PictureBox
    Friend WithEvents btnCancel1 As Button
    Friend WithEvents pnlDelete1 As Panel
    Friend WithEvents pnlDelete2 As Panel
    Friend WithEvents btnCancel2 As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents PictureBox1 As PictureBox
End Class
