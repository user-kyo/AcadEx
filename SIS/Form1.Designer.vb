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
        pcbLogo = New PictureBox()
        Label1 = New Label()
        Label2 = New Label()
        btnLogin = New Button()
        pcbClose = New PictureBox()
        CType(pcbLogo, ComponentModel.ISupportInitialize).BeginInit()
        CType(pcbClose, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pcbLogo
        ' 
        pcbLogo.Image = CType(resources.GetObject("pcbLogo.Image"), Image)
        pcbLogo.Location = New Point(275, 50)
        pcbLogo.Name = "pcbLogo"
        pcbLogo.Size = New Size(250, 250)
        pcbLogo.SizeMode = PictureBoxSizeMode.Zoom
        pcbLogo.TabIndex = 0
        pcbLogo.TabStop = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Poppins", 28F, FontStyle.Bold)
        Label1.ForeColor = Color.White
        Label1.Location = New Point(124, 275)
        Label1.Name = "Label1"
        Label1.Size = New Size(552, 67)
        Label1.TabIndex = 1
        Label1.Text = "Welcome — AcadEx Awaits"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Poppins", 20F)
        Label2.ForeColor = Color.White
        Label2.Location = New Point(95, 342)
        Label2.Name = "Label2"
        Label2.Size = New Size(610, 48)
        Label2.TabIndex = 2
        Label2.Text = "Empowering Education Through Technology"
        Label2.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.FromArgb(CByte(247), CByte(147), CByte(32))
        btnLogin.FlatStyle = FlatStyle.Popup
        btnLogin.Font = New Font("Poppins", 14F)
        btnLogin.ForeColor = Color.White
        btnLogin.Location = New Point(300, 450)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(200, 50)
        btnLogin.TabIndex = 3
        btnLogin.Text = "Continue"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' pcbClose
        ' 
        pcbClose.Image = CType(resources.GetObject("pcbClose.Image"), Image)
        pcbClose.Location = New Point(748, 12)
        pcbClose.Name = "pcbClose"
        pcbClose.Size = New Size(40, 40)
        pcbClose.SizeMode = PictureBoxSizeMode.StretchImage
        pcbClose.TabIndex = 5
        pcbClose.TabStop = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 28F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(29), CByte(38), CByte(52))
        ClientSize = New Size(800, 600)
        Controls.Add(btnLogin)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(pcbLogo)
        Controls.Add(pcbClose)
        Font = New Font("Poppins", 12F)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(4, 6, 4, 6)
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "LAUNCH SCREEN"
        CType(pcbLogo, ComponentModel.ISupportInitialize).EndInit()
        CType(pcbClose, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents pcbLogo As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btnLogin As Button
    Friend WithEvents pcbClose As PictureBox

End Class
