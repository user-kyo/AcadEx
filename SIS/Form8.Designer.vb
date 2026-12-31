<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form8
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form8))
        pnlBrand = New Panel()
        Label1 = New Label()
        pcbClose = New PictureBox()
        pnlStudInfo = New Panel()
        btnCancel = New Button()
        pnlTermDrop = New Panel()
        lblS3 = New Label()
        lblS2 = New Label()
        lblS1 = New Label()
        pnlYearLvlDrop = New Panel()
        lblY4 = New Label()
        lblY3 = New Label()
        lblY2 = New Label()
        lblY1 = New Label()
        pnlProgDrop = New Panel()
        lblIT = New Label()
        lblCS = New Label()
        btnSubmit = New Button()
        pnlContactDeets = New Panel()
        pnlAddress = New Panel()
        txtAddress = New TextBox()
        pcbAddress = New PictureBox()
        pnlEmergency = New Panel()
        txtEmergency = New TextBox()
        pcbEmergency = New PictureBox()
        pnlContact = New Panel()
        txtContact = New TextBox()
        pcbContact = New PictureBox()
        Label10 = New Label()
        pnlAcad = New Panel()
        pnlAcadYear = New Panel()
        txtAcadYear2 = New TextBox()
        Label9 = New Label()
        txtAcadYear1 = New TextBox()
        pcbAcadYear = New PictureBox()
        pnlTerm = New Panel()
        pnlTermDropDown = New Panel()
        pcbTermDropDown = New PictureBox()
        lblTerm = New Label()
        pcbTerm = New PictureBox()
        Label7 = New Label()
        pnlEnrollDeets = New Panel()
        pnlStatus = New Panel()
        rdbIrreg = New RadioButton()
        rdbReg = New RadioButton()
        pcbStatus = New PictureBox()
        pnlYearLvl = New Panel()
        pnlYearLvlDropDown = New Panel()
        pcbYearLvlDropDown = New PictureBox()
        lblYearLvl = New Label()
        pcbYearLvl = New PictureBox()
        pnlProg = New Panel()
        pnlProgDropDown = New Panel()
        pcbProgDropDown = New PictureBox()
        lblProg = New Label()
        pcbProg = New PictureBox()
        pnlStudID = New Panel()
        lblStudID = New Label()
        pcbStudID = New PictureBox()
        Label4 = New Label()
        pnlName = New Panel()
        pnlSuffix = New Panel()
        Label3 = New Label()
        txtSuffix = New TextBox()
        pnlLName = New Panel()
        lblLName = New Label()
        pnlMName = New Panel()
        lblMName = New Label()
        pnlFName = New Panel()
        lblFName = New Label()
        pcbName = New PictureBox()
        Label2 = New Label()
        pnlGrades = New Panel()
        pnlBrand.SuspendLayout()
        CType(pcbClose, ComponentModel.ISupportInitialize).BeginInit()
        pnlStudInfo.SuspendLayout()
        pnlTermDrop.SuspendLayout()
        pnlYearLvlDrop.SuspendLayout()
        pnlProgDrop.SuspendLayout()
        pnlContactDeets.SuspendLayout()
        pnlAddress.SuspendLayout()
        CType(pcbAddress, ComponentModel.ISupportInitialize).BeginInit()
        pnlEmergency.SuspendLayout()
        CType(pcbEmergency, ComponentModel.ISupportInitialize).BeginInit()
        pnlContact.SuspendLayout()
        CType(pcbContact, ComponentModel.ISupportInitialize).BeginInit()
        pnlAcad.SuspendLayout()
        pnlAcadYear.SuspendLayout()
        CType(pcbAcadYear, ComponentModel.ISupportInitialize).BeginInit()
        pnlTerm.SuspendLayout()
        pnlTermDropDown.SuspendLayout()
        CType(pcbTermDropDown, ComponentModel.ISupportInitialize).BeginInit()
        CType(pcbTerm, ComponentModel.ISupportInitialize).BeginInit()
        pnlEnrollDeets.SuspendLayout()
        pnlStatus.SuspendLayout()
        CType(pcbStatus, ComponentModel.ISupportInitialize).BeginInit()
        pnlYearLvl.SuspendLayout()
        pnlYearLvlDropDown.SuspendLayout()
        CType(pcbYearLvlDropDown, ComponentModel.ISupportInitialize).BeginInit()
        CType(pcbYearLvl, ComponentModel.ISupportInitialize).BeginInit()
        pnlProg.SuspendLayout()
        pnlProgDropDown.SuspendLayout()
        CType(pcbProgDropDown, ComponentModel.ISupportInitialize).BeginInit()
        CType(pcbProg, ComponentModel.ISupportInitialize).BeginInit()
        pnlStudID.SuspendLayout()
        CType(pcbStudID, ComponentModel.ISupportInitialize).BeginInit()
        pnlName.SuspendLayout()
        pnlSuffix.SuspendLayout()
        pnlLName.SuspendLayout()
        pnlMName.SuspendLayout()
        pnlFName.SuspendLayout()
        CType(pcbName, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlBrand
        ' 
        pnlBrand.BackColor = Color.FromArgb(CByte(29), CByte(38), CByte(52))
        pnlBrand.Controls.Add(Label1)
        pnlBrand.Controls.Add(pcbClose)
        pnlBrand.Location = New Point(0, 0)
        pnlBrand.Name = "pnlBrand"
        pnlBrand.Size = New Size(400, 50)
        pnlBrand.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Poppins", 16F, FontStyle.Bold)
        Label1.ForeColor = Color.White
        Label1.Location = New Point(76, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(247, 39)
        Label1.TabIndex = 1
        Label1.Text = "Student Information"
        ' 
        ' pcbClose
        ' 
        pcbClose.Image = CType(resources.GetObject("pcbClose.Image"), Image)
        pcbClose.Location = New Point(355, 5)
        pcbClose.Name = "pcbClose"
        pcbClose.Size = New Size(40, 40)
        pcbClose.SizeMode = PictureBoxSizeMode.StretchImage
        pcbClose.TabIndex = 2
        pcbClose.TabStop = False
        ' 
        ' pnlStudInfo
        ' 
        pnlStudInfo.AutoScroll = True
        pnlStudInfo.AutoScrollMinSize = New Size(0, 1000)
        pnlStudInfo.Controls.Add(btnCancel)
        pnlStudInfo.Controls.Add(pnlTermDrop)
        pnlStudInfo.Controls.Add(pnlYearLvlDrop)
        pnlStudInfo.Controls.Add(pnlProgDrop)
        pnlStudInfo.Controls.Add(btnSubmit)
        pnlStudInfo.Controls.Add(pnlContactDeets)
        pnlStudInfo.Controls.Add(Label10)
        pnlStudInfo.Controls.Add(pnlAcad)
        pnlStudInfo.Controls.Add(Label7)
        pnlStudInfo.Controls.Add(pnlEnrollDeets)
        pnlStudInfo.Controls.Add(Label4)
        pnlStudInfo.Controls.Add(pnlName)
        pnlStudInfo.Controls.Add(Label2)
        pnlStudInfo.Location = New Point(0, 50)
        pnlStudInfo.Name = "pnlStudInfo"
        pnlStudInfo.Size = New Size(400, 650)
        pnlStudInfo.TabIndex = 1
        ' 
        ' btnCancel
        ' 
        btnCancel.BackColor = Color.FromArgb(CByte(0), CByte(100), CByte(201))
        btnCancel.FlatStyle = FlatStyle.Popup
        btnCancel.ForeColor = Color.White
        btnCancel.Location = New Point(45, 940)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(145, 40)
        btnCancel.TabIndex = 15
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = False
        ' 
        ' pnlTermDrop
        ' 
        pnlTermDrop.Controls.Add(lblS3)
        pnlTermDrop.Controls.Add(lblS2)
        pnlTermDrop.Controls.Add(lblS1)
        pnlTermDrop.Location = New Point(96, 632)
        pnlTermDrop.Name = "pnlTermDrop"
        pnlTermDrop.Size = New Size(244, 72)
        pnlTermDrop.TabIndex = 14
        ' 
        ' lblS3
        ' 
        lblS3.AutoSize = True
        lblS3.Font = New Font("Poppins", 12F)
        lblS3.ForeColor = Color.White
        lblS3.Location = New Point(0, 48)
        lblS3.Name = "lblS3"
        lblS3.Size = New Size(79, 28)
        lblS3.TabIndex = 15
        lblS3.Text = "Summer"
        ' 
        ' lblS2
        ' 
        lblS2.AutoSize = True
        lblS2.Font = New Font("Poppins", 12F)
        lblS2.ForeColor = Color.White
        lblS2.Location = New Point(0, 24)
        lblS2.Name = "lblS2"
        lblS2.Size = New Size(121, 28)
        lblS2.TabIndex = 14
        lblS2.Text = "2nd Semester"
        ' 
        ' lblS1
        ' 
        lblS1.AutoSize = True
        lblS1.Font = New Font("Poppins", 12F)
        lblS1.ForeColor = Color.White
        lblS1.Location = New Point(0, 0)
        lblS1.Name = "lblS1"
        lblS1.Size = New Size(110, 28)
        lblS1.TabIndex = 13
        lblS1.Text = "1st Semester"
        ' 
        ' pnlYearLvlDrop
        ' 
        pnlYearLvlDrop.Controls.Add(lblY4)
        pnlYearLvlDrop.Controls.Add(lblY3)
        pnlYearLvlDrop.Controls.Add(lblY2)
        pnlYearLvlDrop.Controls.Add(lblY1)
        pnlYearLvlDrop.Location = New Point(96, 471)
        pnlYearLvlDrop.Name = "pnlYearLvlDrop"
        pnlYearLvlDrop.Size = New Size(244, 96)
        pnlYearLvlDrop.TabIndex = 13
        ' 
        ' lblY4
        ' 
        lblY4.AutoSize = True
        lblY4.Font = New Font("Poppins", 12F)
        lblY4.ForeColor = Color.White
        lblY4.Location = New Point(0, 72)
        lblY4.Name = "lblY4"
        lblY4.Size = New Size(102, 28)
        lblY4.TabIndex = 16
        lblY4.Text = "Fourth Year"
        ' 
        ' lblY3
        ' 
        lblY3.AutoSize = True
        lblY3.Font = New Font("Poppins", 12F)
        lblY3.ForeColor = Color.White
        lblY3.Location = New Point(0, 48)
        lblY3.Name = "lblY3"
        lblY3.Size = New Size(92, 28)
        lblY3.TabIndex = 15
        lblY3.Text = "Third Year"
        ' 
        ' lblY2
        ' 
        lblY2.AutoSize = True
        lblY2.Font = New Font("Poppins", 12F)
        lblY2.ForeColor = Color.White
        lblY2.Location = New Point(0, 24)
        lblY2.Name = "lblY2"
        lblY2.Size = New Size(112, 28)
        lblY2.TabIndex = 14
        lblY2.Text = "Second Year"
        ' 
        ' lblY1
        ' 
        lblY1.AutoSize = True
        lblY1.Font = New Font("Poppins", 12F)
        lblY1.ForeColor = Color.White
        lblY1.Location = New Point(0, 0)
        lblY1.Name = "lblY1"
        lblY1.Size = New Size(84, 28)
        lblY1.TabIndex = 13
        lblY1.Text = "First Year"
        ' 
        ' pnlProgDrop
        ' 
        pnlProgDrop.Controls.Add(lblIT)
        pnlProgDrop.Controls.Add(lblCS)
        pnlProgDrop.Location = New Point(96, 415)
        pnlProgDrop.Name = "pnlProgDrop"
        pnlProgDrop.Size = New Size(244, 48)
        pnlProgDrop.TabIndex = 12
        ' 
        ' lblIT
        ' 
        lblIT.AutoSize = True
        lblIT.Font = New Font("Poppins", 12F)
        lblIT.ForeColor = Color.White
        lblIT.Location = New Point(0, 24)
        lblIT.Name = "lblIT"
        lblIT.Size = New Size(201, 28)
        lblIT.TabIndex = 14
        lblIT.Text = "Information Technology"
        ' 
        ' lblCS
        ' 
        lblCS.AutoSize = True
        lblCS.Font = New Font("Poppins", 12F)
        lblCS.ForeColor = Color.White
        lblCS.Location = New Point(0, 0)
        lblCS.Name = "lblCS"
        lblCS.Size = New Size(160, 28)
        lblCS.TabIndex = 13
        lblCS.Text = "Computer Science"
        ' 
        ' btnSubmit
        ' 
        btnSubmit.BackColor = Color.FromArgb(CByte(247), CByte(147), CByte(32))
        btnSubmit.FlatStyle = FlatStyle.Popup
        btnSubmit.Font = New Font("Poppins", 14F)
        btnSubmit.ForeColor = Color.White
        btnSubmit.Location = New Point(200, 939)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(145, 40)
        btnSubmit.TabIndex = 10
        btnSubmit.Text = "Submit"
        btnSubmit.UseVisualStyleBackColor = False
        ' 
        ' pnlContactDeets
        ' 
        pnlContactDeets.Controls.Add(pnlAddress)
        pnlContactDeets.Controls.Add(pnlEmergency)
        pnlContactDeets.Controls.Add(pnlContact)
        pnlContactDeets.Location = New Point(45, 756)
        pnlContactDeets.Name = "pnlContactDeets"
        pnlContactDeets.Size = New Size(300, 162)
        pnlContactDeets.TabIndex = 9
        ' 
        ' pnlAddress
        ' 
        pnlAddress.Controls.Add(txtAddress)
        pnlAddress.Controls.Add(pcbAddress)
        pnlAddress.Location = New Point(0, 112)
        pnlAddress.Name = "pnlAddress"
        pnlAddress.Size = New Size(300, 50)
        pnlAddress.TabIndex = 7
        ' 
        ' txtAddress
        ' 
        txtAddress.BackColor = Color.FromArgb(CByte(38), CByte(48), CByte(67))
        txtAddress.BorderStyle = BorderStyle.None
        txtAddress.ForeColor = Color.White
        txtAddress.Location = New Point(51, 13)
        txtAddress.Name = "txtAddress"
        txtAddress.Size = New Size(244, 24)
        txtAddress.TabIndex = 4
        ' 
        ' pcbAddress
        ' 
        pcbAddress.Image = CType(resources.GetObject("pcbAddress.Image"), Image)
        pcbAddress.Location = New Point(5, 5)
        pcbAddress.Name = "pcbAddress"
        pcbAddress.Size = New Size(40, 40)
        pcbAddress.SizeMode = PictureBoxSizeMode.StretchImage
        pcbAddress.TabIndex = 3
        pcbAddress.TabStop = False
        ' 
        ' pnlEmergency
        ' 
        pnlEmergency.Controls.Add(txtEmergency)
        pnlEmergency.Controls.Add(pcbEmergency)
        pnlEmergency.Location = New Point(0, 56)
        pnlEmergency.Name = "pnlEmergency"
        pnlEmergency.Size = New Size(300, 50)
        pnlEmergency.TabIndex = 6
        ' 
        ' txtEmergency
        ' 
        txtEmergency.BackColor = Color.FromArgb(CByte(38), CByte(48), CByte(67))
        txtEmergency.BorderStyle = BorderStyle.None
        txtEmergency.ForeColor = Color.White
        txtEmergency.Location = New Point(51, 13)
        txtEmergency.Name = "txtEmergency"
        txtEmergency.Size = New Size(244, 24)
        txtEmergency.TabIndex = 4
        ' 
        ' pcbEmergency
        ' 
        pcbEmergency.Image = CType(resources.GetObject("pcbEmergency.Image"), Image)
        pcbEmergency.Location = New Point(5, 5)
        pcbEmergency.Name = "pcbEmergency"
        pcbEmergency.Size = New Size(40, 40)
        pcbEmergency.SizeMode = PictureBoxSizeMode.StretchImage
        pcbEmergency.TabIndex = 3
        pcbEmergency.TabStop = False
        ' 
        ' pnlContact
        ' 
        pnlContact.Controls.Add(txtContact)
        pnlContact.Controls.Add(pcbContact)
        pnlContact.Location = New Point(0, 0)
        pnlContact.Name = "pnlContact"
        pnlContact.Size = New Size(300, 50)
        pnlContact.TabIndex = 5
        ' 
        ' txtContact
        ' 
        txtContact.BackColor = Color.FromArgb(CByte(38), CByte(48), CByte(67))
        txtContact.BorderStyle = BorderStyle.None
        txtContact.ForeColor = Color.White
        txtContact.Location = New Point(51, 13)
        txtContact.Name = "txtContact"
        txtContact.Size = New Size(244, 24)
        txtContact.TabIndex = 4
        ' 
        ' pcbContact
        ' 
        pcbContact.Image = CType(resources.GetObject("pcbContact.Image"), Image)
        pcbContact.Location = New Point(5, 5)
        pcbContact.Name = "pcbContact"
        pcbContact.Size = New Size(40, 40)
        pcbContact.SizeMode = PictureBoxSizeMode.StretchImage
        pcbContact.TabIndex = 3
        pcbContact.TabStop = False
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Poppins", 14F, FontStyle.Bold)
        Label10.ForeColor = Color.White
        Label10.Location = New Point(12, 719)
        Label10.Name = "Label10"
        Label10.Size = New Size(271, 34)
        Label10.TabIndex = 8
        Label10.Text = "Contact and Other Details"
        ' 
        ' pnlAcad
        ' 
        pnlAcad.Controls.Add(pnlAcadYear)
        pnlAcad.Controls.Add(pnlTerm)
        pnlAcad.Location = New Point(45, 595)
        pnlAcad.Name = "pnlAcad"
        pnlAcad.Size = New Size(300, 106)
        pnlAcad.TabIndex = 7
        ' 
        ' pnlAcadYear
        ' 
        pnlAcadYear.Controls.Add(txtAcadYear2)
        pnlAcadYear.Controls.Add(Label9)
        pnlAcadYear.Controls.Add(txtAcadYear1)
        pnlAcadYear.Controls.Add(pcbAcadYear)
        pnlAcadYear.Location = New Point(0, 56)
        pnlAcadYear.Name = "pnlAcadYear"
        pnlAcadYear.Size = New Size(300, 50)
        pnlAcadYear.TabIndex = 9
        ' 
        ' txtAcadYear2
        ' 
        txtAcadYear2.BackColor = Color.FromArgb(CByte(38), CByte(48), CByte(67))
        txtAcadYear2.BorderStyle = BorderStyle.None
        txtAcadYear2.ForeColor = Color.White
        txtAcadYear2.Location = New Point(136, 13)
        txtAcadYear2.Name = "txtAcadYear2"
        txtAcadYear2.Size = New Size(50, 24)
        txtAcadYear2.TabIndex = 11
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Poppins", 12F)
        Label9.ForeColor = Color.White
        Label9.Location = New Point(107, 11)
        Label9.Name = "Label9"
        Label9.Size = New Size(21, 28)
        Label9.TabIndex = 10
        Label9.Text = "-"
        ' 
        ' txtAcadYear1
        ' 
        txtAcadYear1.BackColor = Color.FromArgb(CByte(38), CByte(48), CByte(67))
        txtAcadYear1.BorderStyle = BorderStyle.None
        txtAcadYear1.ForeColor = Color.White
        txtAcadYear1.Location = New Point(51, 13)
        txtAcadYear1.Name = "txtAcadYear1"
        txtAcadYear1.Size = New Size(50, 24)
        txtAcadYear1.TabIndex = 4
        ' 
        ' pcbAcadYear
        ' 
        pcbAcadYear.Image = CType(resources.GetObject("pcbAcadYear.Image"), Image)
        pcbAcadYear.Location = New Point(5, 5)
        pcbAcadYear.Name = "pcbAcadYear"
        pcbAcadYear.Size = New Size(40, 40)
        pcbAcadYear.SizeMode = PictureBoxSizeMode.StretchImage
        pcbAcadYear.TabIndex = 3
        pcbAcadYear.TabStop = False
        ' 
        ' pnlTerm
        ' 
        pnlTerm.Controls.Add(pnlTermDropDown)
        pnlTerm.Controls.Add(pcbTerm)
        pnlTerm.Location = New Point(0, 0)
        pnlTerm.Name = "pnlTerm"
        pnlTerm.Size = New Size(300, 50)
        pnlTerm.TabIndex = 8
        ' 
        ' pnlTermDropDown
        ' 
        pnlTermDropDown.Controls.Add(pcbTermDropDown)
        pnlTermDropDown.Controls.Add(lblTerm)
        pnlTermDropDown.Location = New Point(51, 13)
        pnlTermDropDown.Name = "pnlTermDropDown"
        pnlTermDropDown.Size = New Size(244, 24)
        pnlTermDropDown.TabIndex = 13
        ' 
        ' pcbTermDropDown
        ' 
        pcbTermDropDown.Image = CType(resources.GetObject("pcbTermDropDown.Image"), Image)
        pcbTermDropDown.Location = New Point(220, 0)
        pcbTermDropDown.Name = "pcbTermDropDown"
        pcbTermDropDown.Size = New Size(24, 24)
        pcbTermDropDown.SizeMode = PictureBoxSizeMode.StretchImage
        pcbTermDropDown.TabIndex = 12
        pcbTermDropDown.TabStop = False
        ' 
        ' lblTerm
        ' 
        lblTerm.AutoSize = True
        lblTerm.Font = New Font("Poppins", 12F)
        lblTerm.ForeColor = Color.DarkGray
        lblTerm.Location = New Point(0, 0)
        lblTerm.Name = "lblTerm"
        lblTerm.Size = New Size(190, 28)
        lblTerm.TabIndex = 14
        lblTerm.Text = "Select academic term"
        ' 
        ' pcbTerm
        ' 
        pcbTerm.Image = CType(resources.GetObject("pcbTerm.Image"), Image)
        pcbTerm.Location = New Point(5, 5)
        pcbTerm.Name = "pcbTerm"
        pcbTerm.Size = New Size(40, 40)
        pcbTerm.SizeMode = PictureBoxSizeMode.StretchImage
        pcbTerm.TabIndex = 3
        pcbTerm.TabStop = False
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Poppins", 14F, FontStyle.Bold)
        Label7.ForeColor = Color.White
        Label7.Location = New Point(12, 558)
        Label7.Name = "Label7"
        Label7.Size = New Size(157, 34)
        Label7.TabIndex = 6
        Label7.Text = "Academic Info"
        ' 
        ' pnlEnrollDeets
        ' 
        pnlEnrollDeets.Controls.Add(pnlStatus)
        pnlEnrollDeets.Controls.Add(pnlYearLvl)
        pnlEnrollDeets.Controls.Add(pnlProg)
        pnlEnrollDeets.Controls.Add(pnlStudID)
        pnlEnrollDeets.Location = New Point(45, 322)
        pnlEnrollDeets.Name = "pnlEnrollDeets"
        pnlEnrollDeets.Size = New Size(300, 218)
        pnlEnrollDeets.TabIndex = 5
        ' 
        ' pnlStatus
        ' 
        pnlStatus.Controls.Add(rdbIrreg)
        pnlStatus.Controls.Add(rdbReg)
        pnlStatus.Controls.Add(pcbStatus)
        pnlStatus.Location = New Point(0, 168)
        pnlStatus.Name = "pnlStatus"
        pnlStatus.Size = New Size(300, 50)
        pnlStatus.TabIndex = 7
        ' 
        ' rdbIrreg
        ' 
        rdbIrreg.AutoSize = True
        rdbIrreg.ForeColor = Color.White
        rdbIrreg.Location = New Point(175, 11)
        rdbIrreg.Name = "rdbIrreg"
        rdbIrreg.Size = New Size(98, 32)
        rdbIrreg.TabIndex = 5
        rdbIrreg.TabStop = True
        rdbIrreg.Text = "Irregular"
        rdbIrreg.UseVisualStyleBackColor = True
        ' 
        ' rdbReg
        ' 
        rdbReg.AutoSize = True
        rdbReg.ForeColor = Color.White
        rdbReg.Location = New Point(61, 11)
        rdbReg.Name = "rdbReg"
        rdbReg.Size = New Size(92, 32)
        rdbReg.TabIndex = 4
        rdbReg.TabStop = True
        rdbReg.Text = "Regular"
        rdbReg.UseVisualStyleBackColor = True
        ' 
        ' pcbStatus
        ' 
        pcbStatus.Image = CType(resources.GetObject("pcbStatus.Image"), Image)
        pcbStatus.Location = New Point(5, 5)
        pcbStatus.Name = "pcbStatus"
        pcbStatus.Size = New Size(40, 40)
        pcbStatus.SizeMode = PictureBoxSizeMode.StretchImage
        pcbStatus.TabIndex = 3
        pcbStatus.TabStop = False
        ' 
        ' pnlYearLvl
        ' 
        pnlYearLvl.Controls.Add(pnlYearLvlDropDown)
        pnlYearLvl.Controls.Add(pcbYearLvl)
        pnlYearLvl.Location = New Point(0, 112)
        pnlYearLvl.Name = "pnlYearLvl"
        pnlYearLvl.Size = New Size(300, 50)
        pnlYearLvl.TabIndex = 6
        ' 
        ' pnlYearLvlDropDown
        ' 
        pnlYearLvlDropDown.Controls.Add(pcbYearLvlDropDown)
        pnlYearLvlDropDown.Controls.Add(lblYearLvl)
        pnlYearLvlDropDown.Location = New Point(51, 13)
        pnlYearLvlDropDown.Name = "pnlYearLvlDropDown"
        pnlYearLvlDropDown.Size = New Size(244, 24)
        pnlYearLvlDropDown.TabIndex = 12
        ' 
        ' pcbYearLvlDropDown
        ' 
        pcbYearLvlDropDown.Image = CType(resources.GetObject("pcbYearLvlDropDown.Image"), Image)
        pcbYearLvlDropDown.Location = New Point(220, 0)
        pcbYearLvlDropDown.Name = "pcbYearLvlDropDown"
        pcbYearLvlDropDown.Size = New Size(24, 24)
        pcbYearLvlDropDown.SizeMode = PictureBoxSizeMode.StretchImage
        pcbYearLvlDropDown.TabIndex = 12
        pcbYearLvlDropDown.TabStop = False
        ' 
        ' lblYearLvl
        ' 
        lblYearLvl.AutoSize = True
        lblYearLvl.Font = New Font("Poppins", 12F)
        lblYearLvl.ForeColor = Color.DarkGray
        lblYearLvl.Location = New Point(0, 0)
        lblYearLvl.Name = "lblYearLvl"
        lblYearLvl.Size = New Size(142, 28)
        lblYearLvl.TabIndex = 13
        lblYearLvl.Text = "Select year level"
        ' 
        ' pcbYearLvl
        ' 
        pcbYearLvl.Image = CType(resources.GetObject("pcbYearLvl.Image"), Image)
        pcbYearLvl.Location = New Point(5, 5)
        pcbYearLvl.Name = "pcbYearLvl"
        pcbYearLvl.Size = New Size(40, 40)
        pcbYearLvl.SizeMode = PictureBoxSizeMode.StretchImage
        pcbYearLvl.TabIndex = 3
        pcbYearLvl.TabStop = False
        ' 
        ' pnlProg
        ' 
        pnlProg.Controls.Add(pnlProgDropDown)
        pnlProg.Controls.Add(pcbProg)
        pnlProg.Location = New Point(0, 56)
        pnlProg.Name = "pnlProg"
        pnlProg.Size = New Size(300, 50)
        pnlProg.TabIndex = 5
        ' 
        ' pnlProgDropDown
        ' 
        pnlProgDropDown.Controls.Add(pcbProgDropDown)
        pnlProgDropDown.Controls.Add(lblProg)
        pnlProgDropDown.Location = New Point(51, 13)
        pnlProgDropDown.Name = "pnlProgDropDown"
        pnlProgDropDown.Size = New Size(244, 24)
        pnlProgDropDown.TabIndex = 11
        ' 
        ' pcbProgDropDown
        ' 
        pcbProgDropDown.Image = CType(resources.GetObject("pcbProgDropDown.Image"), Image)
        pcbProgDropDown.Location = New Point(220, 0)
        pcbProgDropDown.Name = "pcbProgDropDown"
        pcbProgDropDown.Size = New Size(24, 24)
        pcbProgDropDown.SizeMode = PictureBoxSizeMode.StretchImage
        pcbProgDropDown.TabIndex = 11
        pcbProgDropDown.TabStop = False
        ' 
        ' lblProg
        ' 
        lblProg.AutoSize = True
        lblProg.Font = New Font("Poppins", 12F)
        lblProg.ForeColor = Color.DarkGray
        lblProg.Location = New Point(0, 0)
        lblProg.Name = "lblProg"
        lblProg.Size = New Size(136, 28)
        lblProg.TabIndex = 12
        lblProg.Text = "Select program"
        ' 
        ' pcbProg
        ' 
        pcbProg.Image = CType(resources.GetObject("pcbProg.Image"), Image)
        pcbProg.Location = New Point(5, 5)
        pcbProg.Name = "pcbProg"
        pcbProg.Size = New Size(40, 40)
        pcbProg.SizeMode = PictureBoxSizeMode.StretchImage
        pcbProg.TabIndex = 3
        pcbProg.TabStop = False
        ' 
        ' pnlStudID
        ' 
        pnlStudID.Controls.Add(lblStudID)
        pnlStudID.Controls.Add(pcbStudID)
        pnlStudID.Location = New Point(0, 0)
        pnlStudID.Name = "pnlStudID"
        pnlStudID.Size = New Size(300, 50)
        pnlStudID.TabIndex = 4
        ' 
        ' lblStudID
        ' 
        lblStudID.AutoSize = True
        lblStudID.Font = New Font("Poppins", 12F)
        lblStudID.ForeColor = Color.DarkGray
        lblStudID.Location = New Point(51, 11)
        lblStudID.Name = "lblStudID"
        lblStudID.Size = New Size(113, 28)
        lblStudID.TabIndex = 9
        lblStudID.Text = "[STUDENT ID]"
        ' 
        ' pcbStudID
        ' 
        pcbStudID.Image = CType(resources.GetObject("pcbStudID.Image"), Image)
        pcbStudID.Location = New Point(5, 5)
        pcbStudID.Name = "pcbStudID"
        pcbStudID.Size = New Size(40, 40)
        pcbStudID.SizeMode = PictureBoxSizeMode.StretchImage
        pcbStudID.TabIndex = 3
        pcbStudID.TabStop = False
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Poppins", 14F, FontStyle.Bold)
        Label4.ForeColor = Color.White
        Label4.Location = New Point(12, 285)
        Label4.Name = "Label4"
        Label4.Size = New Size(197, 34)
        Label4.TabIndex = 4
        Label4.Text = "Enrollment Details"
        ' 
        ' pnlName
        ' 
        pnlName.Controls.Add(pnlSuffix)
        pnlName.Controls.Add(pnlLName)
        pnlName.Controls.Add(pnlMName)
        pnlName.Controls.Add(pnlFName)
        pnlName.Location = New Point(45, 49)
        pnlName.Name = "pnlName"
        pnlName.Size = New Size(300, 218)
        pnlName.TabIndex = 3
        ' 
        ' pnlSuffix
        ' 
        pnlSuffix.Controls.Add(Label3)
        pnlSuffix.Controls.Add(txtSuffix)
        pnlSuffix.Location = New Point(0, 168)
        pnlSuffix.Name = "pnlSuffix"
        pnlSuffix.Size = New Size(300, 50)
        pnlSuffix.TabIndex = 7
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Poppins", 12F)
        Label3.ForeColor = Color.White
        Label3.Location = New Point(157, 11)
        Label3.Name = "Label3"
        Label3.Size = New Size(133, 28)
        Label3.TabIndex = 8
        Label3.Text = "(e.g., N/A, Jr., III)"
        ' 
        ' txtSuffix
        ' 
        txtSuffix.BackColor = Color.FromArgb(CByte(38), CByte(48), CByte(67))
        txtSuffix.BorderStyle = BorderStyle.None
        txtSuffix.ForeColor = Color.White
        txtSuffix.Location = New Point(51, 13)
        txtSuffix.Name = "txtSuffix"
        txtSuffix.Size = New Size(100, 24)
        txtSuffix.TabIndex = 4
        ' 
        ' pnlLName
        ' 
        pnlLName.Controls.Add(lblLName)
        pnlLName.Location = New Point(0, 112)
        pnlLName.Name = "pnlLName"
        pnlLName.Size = New Size(300, 50)
        pnlLName.TabIndex = 6
        ' 
        ' lblLName
        ' 
        lblLName.AutoSize = True
        lblLName.Font = New Font("Poppins", 12F)
        lblLName.ForeColor = Color.White
        lblLName.Location = New Point(51, 11)
        lblLName.Name = "lblLName"
        lblLName.Size = New Size(110, 28)
        lblLName.TabIndex = 11
        lblLName.Text = "[LAST NAME]"
        ' 
        ' pnlMName
        ' 
        pnlMName.Controls.Add(lblMName)
        pnlMName.Location = New Point(0, 56)
        pnlMName.Name = "pnlMName"
        pnlMName.Size = New Size(300, 50)
        pnlMName.TabIndex = 5
        ' 
        ' lblMName
        ' 
        lblMName.AutoSize = True
        lblMName.Font = New Font("Poppins", 12F)
        lblMName.ForeColor = Color.White
        lblMName.Location = New Point(51, 11)
        lblMName.Name = "lblMName"
        lblMName.Size = New Size(129, 28)
        lblMName.TabIndex = 11
        lblMName.Text = "[MIDDLE NAME]"
        ' 
        ' pnlFName
        ' 
        pnlFName.Controls.Add(lblFName)
        pnlFName.Controls.Add(pcbName)
        pnlFName.Location = New Point(0, 0)
        pnlFName.Name = "pnlFName"
        pnlFName.Size = New Size(300, 50)
        pnlFName.TabIndex = 4
        ' 
        ' lblFName
        ' 
        lblFName.AutoSize = True
        lblFName.Font = New Font("Poppins", 12F)
        lblFName.ForeColor = Color.White
        lblFName.Location = New Point(51, 11)
        lblFName.Name = "lblFName"
        lblFName.Size = New Size(114, 28)
        lblFName.TabIndex = 10
        lblFName.Text = "[FIRST NAME]"
        ' 
        ' pcbName
        ' 
        pcbName.Image = CType(resources.GetObject("pcbName.Image"), Image)
        pcbName.Location = New Point(5, 5)
        pcbName.Name = "pcbName"
        pcbName.Size = New Size(40, 40)
        pcbName.SizeMode = PictureBoxSizeMode.StretchImage
        pcbName.TabIndex = 3
        pcbName.TabStop = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Poppins", 14F, FontStyle.Bold)
        Label2.ForeColor = Color.White
        Label2.Location = New Point(12, 12)
        Label2.Name = "Label2"
        Label2.Size = New Size(274, 34)
        Label2.TabIndex = 2
        Label2.Text = "Basic Student Information"
        ' 
        ' pnlGrades
        ' 
        pnlGrades.Location = New Point(0, 50)
        pnlGrades.Name = "pnlGrades"
        pnlGrades.Size = New Size(400, 650)
        pnlGrades.TabIndex = 2
        ' 
        ' Form8
        ' 
        AutoScaleDimensions = New SizeF(10F, 28F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(38), CByte(48), CByte(67))
        ClientSize = New Size(400, 700)
        Controls.Add(pnlGrades)
        Controls.Add(pnlStudInfo)
        Controls.Add(pnlBrand)
        Font = New Font("Poppins", 12F)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(4, 6, 4, 6)
        Name = "Form8"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form8"
        pnlBrand.ResumeLayout(False)
        pnlBrand.PerformLayout()
        CType(pcbClose, ComponentModel.ISupportInitialize).EndInit()
        pnlStudInfo.ResumeLayout(False)
        pnlStudInfo.PerformLayout()
        pnlTermDrop.ResumeLayout(False)
        pnlTermDrop.PerformLayout()
        pnlYearLvlDrop.ResumeLayout(False)
        pnlYearLvlDrop.PerformLayout()
        pnlProgDrop.ResumeLayout(False)
        pnlProgDrop.PerformLayout()
        pnlContactDeets.ResumeLayout(False)
        pnlAddress.ResumeLayout(False)
        pnlAddress.PerformLayout()
        CType(pcbAddress, ComponentModel.ISupportInitialize).EndInit()
        pnlEmergency.ResumeLayout(False)
        pnlEmergency.PerformLayout()
        CType(pcbEmergency, ComponentModel.ISupportInitialize).EndInit()
        pnlContact.ResumeLayout(False)
        pnlContact.PerformLayout()
        CType(pcbContact, ComponentModel.ISupportInitialize).EndInit()
        pnlAcad.ResumeLayout(False)
        pnlAcadYear.ResumeLayout(False)
        pnlAcadYear.PerformLayout()
        CType(pcbAcadYear, ComponentModel.ISupportInitialize).EndInit()
        pnlTerm.ResumeLayout(False)
        pnlTermDropDown.ResumeLayout(False)
        pnlTermDropDown.PerformLayout()
        CType(pcbTermDropDown, ComponentModel.ISupportInitialize).EndInit()
        CType(pcbTerm, ComponentModel.ISupportInitialize).EndInit()
        pnlEnrollDeets.ResumeLayout(False)
        pnlStatus.ResumeLayout(False)
        pnlStatus.PerformLayout()
        CType(pcbStatus, ComponentModel.ISupportInitialize).EndInit()
        pnlYearLvl.ResumeLayout(False)
        pnlYearLvlDropDown.ResumeLayout(False)
        pnlYearLvlDropDown.PerformLayout()
        CType(pcbYearLvlDropDown, ComponentModel.ISupportInitialize).EndInit()
        CType(pcbYearLvl, ComponentModel.ISupportInitialize).EndInit()
        pnlProg.ResumeLayout(False)
        pnlProgDropDown.ResumeLayout(False)
        pnlProgDropDown.PerformLayout()
        CType(pcbProgDropDown, ComponentModel.ISupportInitialize).EndInit()
        CType(pcbProg, ComponentModel.ISupportInitialize).EndInit()
        pnlStudID.ResumeLayout(False)
        pnlStudID.PerformLayout()
        CType(pcbStudID, ComponentModel.ISupportInitialize).EndInit()
        pnlName.ResumeLayout(False)
        pnlSuffix.ResumeLayout(False)
        pnlSuffix.PerformLayout()
        pnlLName.ResumeLayout(False)
        pnlLName.PerformLayout()
        pnlMName.ResumeLayout(False)
        pnlMName.PerformLayout()
        pnlFName.ResumeLayout(False)
        pnlFName.PerformLayout()
        CType(pcbName, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlBrand As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents pcbClose As PictureBox
    Friend WithEvents pnlStudInfo As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents pnlName As Panel
    Friend WithEvents pnlFName As Panel
    Friend WithEvents pcbName As PictureBox
    Friend WithEvents pnlSuffix As Panel
    Friend WithEvents txtSuffix As TextBox
    Friend WithEvents pnlLName As Panel
    Friend WithEvents pnlMName As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents pnlEnrollDeets As Panel
    Friend WithEvents pnlStudID As Panel
    Friend WithEvents pcbStudID As PictureBox
    Friend WithEvents lblStudID As Label
    Friend WithEvents pnlProg As Panel
    Friend WithEvents pcbProg As PictureBox
    Friend WithEvents pnlStatus As Panel
    Friend WithEvents pcbStatus As PictureBox
    Friend WithEvents pnlYearLvl As Panel
    Friend WithEvents pcbYearLvl As PictureBox
    Friend WithEvents pnlAcad As Panel
    Friend WithEvents Label7 As Label
    Friend WithEvents pnlAcadYear As Panel
    Friend WithEvents txtAcadYear1 As TextBox
    Friend WithEvents pcbAcadYear As PictureBox
    Friend WithEvents pnlTerm As Panel
    Friend WithEvents pcbTerm As PictureBox
    Friend WithEvents pnlProgDropDown As Panel
    Friend WithEvents pnlYearLvlDropDown As Panel
    Friend WithEvents rdbReg As RadioButton
    Friend WithEvents rdbIrreg As RadioButton
    Friend WithEvents Label9 As Label
    Friend WithEvents pnlTermDropDown As Panel
    Friend WithEvents txtAcadYear2 As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents pnlContactDeets As Panel
    Friend WithEvents pnlAddress As Panel
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents pcbAddress As PictureBox
    Friend WithEvents pnlEmergency As Panel
    Friend WithEvents txtEmergency As TextBox
    Friend WithEvents pcbEmergency As PictureBox
    Friend WithEvents pnlContact As Panel
    Friend WithEvents txtContact As TextBox
    Friend WithEvents pcbContact As PictureBox
    Friend WithEvents btnSubmit As Button
    Friend WithEvents pcbProgDropDown As PictureBox
    Friend WithEvents pcbTermDropDown As PictureBox
    Friend WithEvents pcbYearLvlDropDown As PictureBox
    Friend WithEvents lblProg As Label
    Friend WithEvents lblYearLvl As Label
    Friend WithEvents lblTerm As Label
    Friend WithEvents lblLName As Label
    Friend WithEvents lblMName As Label
    Friend WithEvents lblFName As Label
    Friend WithEvents pnlProgDrop As Panel
    Friend WithEvents lblIT As Label
    Friend WithEvents lblCS As Label
    Friend WithEvents pnlYearLvlDrop As Panel
    Friend WithEvents lblY2 As Label
    Friend WithEvents lblY1 As Label
    Friend WithEvents lblY4 As Label
    Friend WithEvents lblY3 As Label
    Friend WithEvents pnlTermDrop As Panel
    Friend WithEvents lblS2 As Label
    Friend WithEvents lblS1 As Label
    Friend WithEvents lblS3 As Label
    Friend WithEvents btnCancel As Button
    Friend WithEvents pnlGrades As Panel
End Class
