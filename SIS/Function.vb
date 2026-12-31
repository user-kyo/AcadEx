Imports System.Drawing.Printing
Imports System.IO
Imports System.Net
Imports System.Net.Mail
Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.Json
Imports System.Text.RegularExpressions
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel
Imports Microsoft.VisualBasic.Devices

Module Ui
    Public Sub HoverEnter(sender As Object, e As EventArgs)
        Dim ctrl As Control = DirectCast(sender, Control)

        ctrl.Cursor = Cursors.Hand
    End Sub

    Public Sub HoverLeave(sender As Object, e As EventArgs)
        Dim ctrl As Control = DirectCast(sender, Control)

        ctrl.Cursor = Cursors.Default
    End Sub
End Module

Module Launch
    Private ctrl As Control() = {Form1.pcbClose, Form1.btnLogin}

    Public Sub InitializeForm()
        For Each e In ctrl
            AddHandler e.MouseEnter, AddressOf Ui.HoverEnter
            AddHandler e.MouseLeave, AddressOf Ui.HoverLeave
        Next
    End Sub
End Module

Public Class UserLog
    Public Shared Property accID As String
    Public Shared Property user As String
    Public Shared Property email As String
    Public Shared Property isEmailVer As Boolean
    Public Shared Property role As String
    Public Shared Property isAccAct As Boolean

    Public Shared Property fName As String
    Public Shared Property mName As String
    Public Shared Property lName As String
    Public Shared Property suffix As String

    Public Shared Property isProfComp As Boolean
    Public Shared Property studID As String
    Public Shared Property prog As String
    Public Shared Property yearLvl As String
    Public Shared Property status As String
    Public Shared Property term As String
    Public Shared Property ay As String

    Public Shared Property subjects As New List(Of UserSubjects)

    Public Shared Property contact As String
    Public Shared Property emergency As String
    Public Shared Property address As String

    Public Shared Sub FetchData(userName As String)
        Dim users = LoadUsers()

        Dim user = users.FirstOrDefault(Function(u) u.Account.Username.Equals(userName, StringComparison.OrdinalIgnoreCase))

        If user Is Nothing Then Exit Sub

        accID = user.Account.AccountID
        email = user.Account.Email
        isEmailVer = user.Account.IsEmailVerified
        role = user.Account.Role
        isAccAct = user.Account.IsAccountActivated

        fName = user.Name.FirstName
        mName = user.Name.MiddleName
        lName = user.Name.LastName
        suffix = user.Name.Suffix

        isProfComp = user.Profile.IsProfileComplete
        studID = user.Profile.StudentID
        prog = user.Profile.Program
        yearLvl = user.Profile.YearLevel
        status = user.Profile.Status
        term = user.Profile.Term
        ay = user.Profile.AcademicYear

        subjects = New List(Of UserSubjects)
        If user.Grades.Subjects IsNot Nothing Then
            For Each s In user.Grades.Subjects
                subjects.Add(New UserSubjects With {
                    .subCode = s.SubjectCode,
                    .subName = s.SubjectName,
                    .Units = s.Units,
                    .sem = s.Semester,
                    .yearLvl = s.YearLevel,
                    .grade = s.Grade,
                    .remark = s.Remarks
                })
            Next
        End If

        contact = user.Contacts.ContactNumber
        emergency = user.Contacts.EmergencyContact
        address = user.Contacts.Address
    End Sub
End Class

Public Class UserSubjects
    Public Property subCode As String
    Public Property subName As String
    Public Property Units As Integer
    Public Property sem As String
    Public Property yearLvl As String
    Public Property grade As Double
    Public Property remark As String
End Class

Module Login
    Private ctrl As Control() = {Form2.pcbClose, Form2.pcbShowPass, Form2.btnSignIn}

    Private txtBox As TextBox() = {Form2.txtUser, Form2.txtPass}
    Private text As String() = {"Username/Email", "Password"}

    Private showPass As Boolean = False

    Private pic As PictureBox = Form2.pcbShowPass
    Private icon As Image() = {My.Resources.eye_closed_w, My.Resources.eye_open_w}

    Public Sub InitializeForm()
        ResetForm()

        For Each e In ctrl
            AddHandler e.MouseEnter, AddressOf Ui.HoverEnter
            AddHandler e.MouseLeave, AddressOf Ui.HoverLeave
        Next

        For Each txt In txtBox
            AddHandler txt.GotFocus, AddressOf GotFocus
            AddHandler txt.LostFocus, AddressOf LostFocus
        Next
    End Sub

    Public Sub ResetForm()
        For i = 0 To txtBox.Length - 1
            txtBox(i).Text = text(i)
            txtBox(i).ForeColor = Color.DarkGray
        Next

        txtBox(1).PasswordChar = ControlChars.NullChar
    End Sub

    Private Sub GotFocus(sender As Object, e As EventArgs)
        Dim txt As TextBox = DirectCast(sender, TextBox)
        Dim i As Integer = Array.IndexOf(txtBox, txt)

        If txt.Text <> text(i) Then Exit Sub

        txt.Clear()
        txt.ForeColor = Color.White

        If text(i) = "Password" AndAlso Not showPass Then
            txt.PasswordChar = "•"c
        End If
    End Sub

    Private Sub LostFocus(sender As Object, e As EventArgs)
        Dim txt As TextBox = DirectCast(sender, TextBox)
        Dim i As Integer = Array.IndexOf(txtBox, txt)

        If Not String.IsNullOrWhiteSpace(txt.Text) Then Exit Sub

        txt.Text = text(i)
        txt.ForeColor = Color.DarkGray

        If text(i) = "Password" Then
            txt.PasswordChar = ControlChars.NullChar
        End If
    End Sub

    Public Sub ToggleShowPass(txt As TextBox, pic As PictureBox)
        showPass = Not showPass

        Dim mask = If(showPass, ControlChars.NullChar, "•"c)
        txt.PasswordChar = If(txt.Text = "Password", ControlChars.NullChar, mask)

        pic.Image = If(showPass, icon(1), icon(0))
    End Sub

    Public Function IsInputValid() As Boolean
        For Each txt In txtBox
            If String.IsNullOrWhiteSpace(txt.Text) OrElse text.Contains(txt.Text) Then
                Return False
            End If
        Next

        Return True
    End Function
End Module

Module Create
    Private ctrl As Control() = {Form3.pcbClose1, Form3.btnNext, Form3.pcbClose2, Form3.pcbShowPass, Form3.btnSignUp, Form3.pcbTnCBack, Form3.pcbPPBack}

    Private pnl As Panel() = {Form3.pnlCreate1, Form3.pnlCreate2, Form3.pnlNotice, Form3.pnlTnC, Form3.pnlPP}
    Private txtBox As TextBox() = {Form3.txtFName, Form3.txtMName, Form3.txtLName, Form3.txtUser, Form3.txtEmail, Form3.txtPass, Form3.txtConPass}
    Private text As String() = {"First Name", "Middle Name", "Last Name", "Username", "Email", "Password", "Confirm Password"}

    Private showPass As Boolean = False

    Private pic As PictureBox = Form3.pcbShowPass
    Private icon As Image() = {My.Resources.eye_closed_w, My.Resources.eye_open_w}

    Public Sub InitializeForm()
        ResetForm()

        For Each e In ctrl
            AddHandler e.MouseEnter, AddressOf Ui.HoverEnter
            AddHandler e.MouseLeave, AddressOf Ui.HoverLeave
        Next

        For Each txt As TextBox In txtBox
            AddHandler txt.GotFocus, AddressOf GotFocus
            AddHandler txt.LostFocus, AddressOf LostFocus
        Next
    End Sub

    Public Sub ResetForm()
        UserLog.FetchData(UserLog.user)

        For i = 0 To txtBox.Length - 1
            txtBox(i).Text = text(i)
            txtBox(i).ForeColor = Color.DarkGray
        Next

        For i = 5 To 6
            txtBox(i).PasswordChar = ControlChars.NullChar
        Next

        ToggleName()
    End Sub

    Private Sub GotFocus(sender As Object, e As EventArgs)
        Dim txt As TextBox = DirectCast(sender, TextBox)
        Dim i As Integer = Array.IndexOf(txtBox, txt)

        If txt.Text <> text(i) Then Exit Sub

        txt.Clear()
        txt.ForeColor = Color.White

        If (text(i) = "Password" OrElse text(i) = "Confirm Password") AndAlso Not showPass Then
            txt.PasswordChar = "•"c
        End If
    End Sub

    Private Sub LostFocus(sender As Object, e As EventArgs)
        Dim txt As TextBox = DirectCast(sender, TextBox)
        Dim i As Integer = Array.IndexOf(txtBox, txt)

        If Not String.IsNullOrWhiteSpace(txt.Text) Then Exit Sub

        txt.Text = text(i)
        txt.ForeColor = Color.DarkGray

        If text(i) = "Password" OrElse text(i) = "Confirm Password" Then
            txt.PasswordChar = ControlChars.NullChar
        End If
    End Sub

    Public Sub ToggleShowPass(txt As TextBox, txt2 As TextBox, pic As PictureBox)
        showPass = Not showPass

        Dim mask = If(showPass, ControlChars.NullChar, "•"c)
        txt.PasswordChar = If(txt.Text = "Password", ControlChars.NullChar, mask)
        txt2.PasswordChar = If(txt2.Text = "Confirm Password", ControlChars.NullChar, mask)

        pic.Image = If(showPass, icon(1), icon(0))
    End Sub

    Public Sub ToggleName()
        For i = 0 To pnl.Length - 1
            pnl(i).Visible = (i = 0)
        Next
    End Sub

    Public Sub ToggleAcc()
        For i = 0 To pnl.Length - 1
            pnl(i).Visible = (i = 1)
        Next
    End Sub

    Public Sub ToggleNotice()
        For i = 0 To pnl.Length - 1
            pnl(i).Visible = (i = 2)
        Next
    End Sub

    Public Sub ToggleTnC()
        For i = 0 To pnl.Length - 1
            pnl(i).Visible = (i = 3)
            pnl(i).AutoScrollPosition = New Point(0, 0)
        Next
    End Sub

    Public Sub TogglePP()
        For i = 0 To pnl.Length - 1
            pnl(i).Visible = (i = 4)
            pnl(i).AutoScrollPosition = New Point(0, 0)
        Next
    End Sub

    Public Function IsNameValid() As Boolean
        For i = 0 To 2
            If String.IsNullOrWhiteSpace(txtBox(i).Text) OrElse text.Contains(txtBox(i).Text) Then
                Return False
            End If
        Next

        Return True
    End Function

    Public Function IsInputValid() As Boolean
        For i = 3 To txtBox.Length - 1
            If String.IsNullOrWhiteSpace(txtBox(i).Text) OrElse text.Contains(txtBox(i).Text) Then
                Return False
            End If
        Next

        Return True
    End Function

    Public Function IsRoleSelected(rdb As RadioButton, rdb2 As RadioButton) As Boolean
        Return rdb.Checked OrElse rdb2.Checked
    End Function

    Public Function IsAgree(chk As CheckBox) As Boolean
        Return chk.Checked
    End Function
End Module

Module Forgot
    Private ctrl As Control() = {Form4.pcbClose1, Form4.btnSend, Form4.pcbClose2, Form4.btnResend, Form4.btnVerify, Form4.pcbClose3, Form4.pcbShowPass, Form4.btnReset}

    Private pnl As Panel() = {Form4.pnlForgot1, Form4.pnlForgot2, Form4.pnlForgot3}
    Private txtBox As TextBox() = {Form4.txtEmail, Form4.txtCode, Form4.txtPass, Form4.txtConPass}
    Private text As String() = {"Email", "One-Time Password", "New Password", "Confirm New Password"}

    Private showPass As Boolean = False

    Private pic As PictureBox = Form4.pcbShowPass
    Private icon As Image() = {My.Resources.eye_closed_w, My.Resources.eye_open_w}

    Public Sub InitializeForm()
        ResetForm()

        For Each e In ctrl
            AddHandler e.MouseEnter, AddressOf Ui.HoverEnter
            AddHandler e.MouseLeave, AddressOf Ui.HoverLeave
        Next

        For Each txt In txtBox
            AddHandler txt.GotFocus, AddressOf GotFocus
            AddHandler txt.LostFocus, AddressOf LostFocus
        Next
    End Sub

    Public Sub ResetForm()
        UserLog.FetchData(UserLog.user)

        For i = 0 To txtBox.Length - 1
            txtBox(i).Text = text(i)
            txtBox(i).ForeColor = Color.DarkGray
        Next

        For i = 2 To 3
            txtBox(i).PasswordChar = ControlChars.NullChar
        Next

        ToggleEmail()
    End Sub

    Private Sub GotFocus(sender As Object, e As EventArgs)
        Dim txt As TextBox = DirectCast(sender, TextBox)
        Dim i As Integer = Array.IndexOf(txtBox, txt)

        If txt.Text <> text(i) Then Exit Sub

        txt.Clear()
        txt.ForeColor = Color.White

        If (text(i) = "New Password" OrElse text(i) = "Confirm New Password") AndAlso Not showPass Then
            txt.PasswordChar = "•"c
        End If
    End Sub

    Private Sub LostFocus(sender As Object, e As EventArgs)
        Dim txt As TextBox = DirectCast(sender, TextBox)
        Dim i As Integer = Array.IndexOf(txtBox, txt)

        If Not String.IsNullOrWhiteSpace(txt.Text) Then Exit Sub

        txt.Text = text(i)
        txt.ForeColor = Color.DarkGray

        If text(i) = "New Password" OrElse text(i) = "Confirm New Password" Then
            txt.PasswordChar = ControlChars.NullChar
        End If
    End Sub

    Public Sub ToggleShowPass(txt As TextBox, txt2 As TextBox, pic As PictureBox)
        showPass = Not showPass

        Dim mask = If(showPass, ControlChars.NullChar, "•"c)
        txt.PasswordChar = If(txt.Text = "New Password", ControlChars.NullChar, mask)
        txt2.PasswordChar = If(txt2.Text = "Confirm New Password", ControlChars.NullChar, mask)

        pic.Image = If(showPass, icon(1), icon(0))
    End Sub

    Public Sub ToggleEmail()
        For i = 0 To pnl.Length - 1
            pnl(i).Visible = (i = 0)
        Next
    End Sub

    Public Sub ToggleCode()
        For i = 0 To pnl.Length - 1
            pnl(i).Visible = (i = 1)
        Next
    End Sub

    Public Sub TogglePass()
        For i = 0 To pnl.Length - 1
            pnl(i).Visible = (i = 2)
        Next
    End Sub

    Public Function IsEmailValid() As Boolean
        If String.IsNullOrWhiteSpace(txtBox(0).Text) OrElse text.Contains(txtBox(0).Text) Then
            Return False
        End If

        Return True
    End Function

    Public Function IsCodeValid() As Boolean
        If String.IsNullOrWhiteSpace(txtBox(1).Text) OrElse text.Contains(txtBox(1).Text) Then
            Return False
        End If

        Return True
    End Function

    Public Function IsInputValid() As Boolean
        For i = 2 To 3
            If String.IsNullOrWhiteSpace(txtBox(i).Text) OrElse text.Contains(txtBox(i).Text) Then
                Return False
            End If
        Next

        Return True
    End Function
End Module

Module Edit
    Private ctrl As Control() = {Form5.pcbClose1, Form5.btnFind, Form5.pcbClose2, Form5.btnResend, Form5.btnVerify, Form5.pcbClose3, Form5.btnNext, Form5.pcbClose4, Form5.btnSave}

    Private pnl As Panel() = {Form5.pnlEdit1, Form5.pnlEdit2, Form5.pnlEdit3, Form5.pnlEdit4, Form5.pnlNotice}
    Private txtBox As TextBox() = {Form5.txtInput, Form5.txtCode, Form5.txtFName, Form5.txtMName, Form5.txtLName, Form5.txtUser, Form5.txtEmail}
    Private text As String() = {"Username/Email", "One-Time Password", "First Name", "Middle Name", "Last Name", "Username", "Email"}

    Public Sub InitializeForm()
        ResetForm()

        For Each e In ctrl
            AddHandler e.MouseEnter, AddressOf Ui.HoverEnter
            AddHandler e.MouseLeave, AddressOf Ui.HoverLeave
        Next

        For Each txt In txtBox
            AddHandler txt.GotFocus, AddressOf GotFocus
            AddHandler txt.LostFocus, AddressOf LostFocus
        Next
    End Sub

    Public Sub ResetForm()
        UserLog.FetchData(UserLog.user)

        For i = 0 To txtBox.Length - 1
            txtBox(i).Text = text(i)
            txtBox(i).ForeColor = Color.DarkGray
        Next

        ToggleFind()
    End Sub

    Private Sub GotFocus(sender As Object, e As EventArgs)
        Dim txt As TextBox = DirectCast(sender, TextBox)
        Dim i As Integer = Array.IndexOf(txtBox, txt)

        If txt.Text <> text(i) Then Exit Sub

        txt.Clear()
        txt.ForeColor = Color.White
    End Sub

    Private Sub LostFocus(sender As Object, e As EventArgs)
        Dim txt As TextBox = DirectCast(sender, TextBox)
        Dim i As Integer = Array.IndexOf(txtBox, txt)

        If Not String.IsNullOrWhiteSpace(txt.Text) Then Exit Sub

        txt.Text = text(i)
        txt.ForeColor = Color.DarkGray
    End Sub

    Public Sub ToggleFind()
        For i = 0 To pnl.Length - 1
            pnl(i).Visible = (i = 0)
        Next
    End Sub

    Public Sub ToggleCode()
        For i = 0 To pnl.Length - 1
            pnl(i).Visible = (i = 1)
        Next
    End Sub

    Public Sub ToggleName()
        For i = 0 To pnl.Length - 1
            pnl(i).Visible = (i = 2)
        Next
    End Sub

    Public Sub ToggleAcc()
        For i = 0 To pnl.Length - 1
            pnl(i).Visible = (i = 3)
        Next
    End Sub

    Public Sub ToggleNotice()
        For i = 0 To pnl.Length - 1
            pnl(i).Visible = (i = 4)
        Next
    End Sub

    Public Function IsUserValid() As Boolean
        If String.IsNullOrWhiteSpace(txtBox(0).Text) OrElse text.Contains(txtBox(0).Text) Then
            Return False
        End If

        Return True
    End Function

    Public Function IsCodeValid() As Boolean
        If String.IsNullOrWhiteSpace(txtBox(1).Text) OrElse text.Contains(txtBox(1).Text) Then
            Return False
        End If

        Return True
    End Function

    Public Function IsNameValid() As Boolean
        For i = 2 To 4
            If String.IsNullOrWhiteSpace(txtBox(i).Text) OrElse text.Contains(txtBox(i).Text) Then
                Return False
            End If
        Next

        Return True
    End Function

    Public Function IsInputValid() As Boolean
        For i = 5 To txtBox.Length - 1
            If String.IsNullOrWhiteSpace(txtBox(i).Text) OrElse text.Contains(txtBox(i).Text) Then
                Return False
            End If
        Next

        Return True
    End Function

    Public Function IsRoleSelected(rdb As RadioButton, rdb2 As RadioButton) As Boolean
        Return rdb.Checked OrElse rdb2.Checked
    End Function
End Module

Module Verify
    Private ctrl As Control() = {Form6.pcbClose, Form6.btnVerifyNow, Form6.btnSkip, Form6.pcbShowMail, Form6.btnVerify}

    Private pnl As Panel() = {Form6.pnlVerify1, Form6.pnlVerify2}
    Private txtBox As TextBox() = {Form6.txtCode}
    Private lbl As Label() = {Form6.lblEmail}
    Private text As String() = {"One-Time Password"}

    Private showMail As Boolean = False

    Private pic As PictureBox = Form6.pcbShowMail
    Private icon As Image() = {My.Resources.eye_closed_w, My.Resources.eye_open_w}

    Public Sub InitializeForm()
        ResetForm()

        For Each e In ctrl
            AddHandler e.MouseEnter, AddressOf Ui.HoverEnter
            AddHandler e.MouseLeave, AddressOf Ui.HoverLeave
        Next

        For Each txt In txtBox
            AddHandler txt.GotFocus, AddressOf GotFocus
            AddHandler txt.LostFocus, AddressOf LostFocus
        Next
    End Sub

    Public Sub ResetForm()
        UserLog.FetchData(UserLog.user)

        lbl(0).Text = OTPMailer.MaskMail(UserLog.email)

        For i = 0 To txtBox.Length - 1
            txtBox(i).Text = text(i)
            txtBox(i).ForeColor = Color.DarkGray
        Next

        ToggleNotVerify()
    End Sub

    Private Sub GotFocus(sender As Object, e As EventArgs)
        Dim txt As TextBox = DirectCast(sender, TextBox)
        Dim i As Integer = Array.IndexOf(txtBox, txt)

        If txt.Text <> text(i) Then Exit Sub

        txt.Clear()
        txt.ForeColor = Color.White
    End Sub

    Private Sub LostFocus(sender As Object, e As EventArgs)
        Dim txt As TextBox = DirectCast(sender, TextBox)
        Dim i As Integer = Array.IndexOf(txtBox, txt)

        If Not String.IsNullOrWhiteSpace(txt.Text) Then Exit Sub

        txt.Text = text(i)
        txt.ForeColor = Color.DarkGray
    End Sub

    Public Sub ToggleShowMail()
        showMail = Not showMail
        lbl(0).Text = If(showMail, UserLog.email, OTPMailer.MaskMail(UserLog.email))

        pic.Image = If(showMail, icon(1), icon(0))
    End Sub

    Public Sub ToggleNotVerify()
        For i = 0 To pnl.Length - 1
            pnl(i).Visible = (i = 0)
        Next
    End Sub

    Public Sub ToggleVerify()
        For i = 0 To pnl.Length - 1
            pnl(i).Visible = (i = 1)
        Next
    End Sub

    Public Function IsInputValid() As Boolean
        If String.IsNullOrWhiteSpace(txtBox(0).Text) OrElse text.Contains(txtBox(0).Text) Then
            Return False
        End If

        Return True
    End Function
End Module

Module Student
    Private ctrl As Control() = {Form7.pcbClose, Form7.pnlNavDash, Form7.pcbDash, Form7.lblDash, Form7.btnFillOut, Form7.btnVerifyNow, Form7.pcbShowMail1, Form7.lnkMoreInfo1, Form7.lnkMoreInfo2, Form7.lnkMoreInfo3, Form7.pnlNavProf, Form7.pcbProf, Form7.lblProf, Form7.lnkUpdate1, Form7.lnkUpdate3, Form7.pcbShowMail2, Form7.lnkUpdate3, Form7.pnlNavSched, Form7.pcbSched, Form7.lblSched, Form7.pnlNavGrade, Form7.pcbGrade, Form7.lblGrade, Form7.lnkSaveCopy, Form7.btnEditAcc, Form7.btnUpdateProf, Form7.btnChangePass, Form7.btnDelete}

    Private nav As Panel() = {Form7.pnlNavDash, Form7.pnlNavProf, Form7.pnlNavSched, Form7.pnlNavGrade, Form7.pnlNavSet}
    Private screen As Panel() = {Form7.pnlDashboard, Form7.pnlProfile, Form7.pnlSchedule, Form7.pnlGrades, Form7.pnlSettings}

    Private pnl As Panel() = {Form7.pnlNotice1, Form7.pnlNotice2, Form7.pnlDash, Form7.pnlDashClass, Form7.pnlDashCourse, Form7.pnlSched, Form7.pnlGrade}
    Private lbl As Label() = {Form7.lblFullName, Form7.lblDate, Form7.lblProfNotif, Form7.lblEmailNotif, Form7.lblSchedInfo, Form7.lblGradesInfo}

    Private tblDash As TableLayoutPanel() = {Form7.tblDashAccInfo, Form7.tblDashStud, Form7.tblDashSched, Form7.tblDashCourse}
    Private tblProf As TableLayoutPanel() = {Form7.tblProfAccInfo, Form7.tblProfStud, Form7.tblProfContact}
    Private tblSched As TableLayoutPanel() = {Form7.tblSchedClass}
    Private tblGrade As TableLayoutPanel() = {Form7.tblGradeTran}

    Private showMail As Boolean = False

    Private pic As PictureBox = Form7.pcbShowMail1
    Private icon As Image() = {My.Resources.eye_closed_w, My.Resources.eye_open_w}

    Public Sub InitializeForm()
        ResetForm()

        For Each e In ctrl
            AddHandler e.MouseEnter, AddressOf Ui.HoverEnter
            AddHandler e.MouseLeave, AddressOf Ui.HoverLeave
        Next
    End Sub

    Public Sub ResetForm()
        UserLog.FetchData(UserLog.user)

        Dim users = LoadUsers()
        Dim user = users.FirstOrDefault(Function(u) u.Account.Username = UserLog.user)

        If user IsNot Nothing Then
            UserLog.subjects = New List(Of UserSubjects)
            For Each s In user.Grades.Subjects
                UserLog.subjects.Add(New UserSubjects With {
                    .subCode = s.SubjectCode,
                    .subName = s.SubjectName,
                    .Units = s.Units,
                    .sem = s.Semester,
                    .yearLvl = s.YearLevel,
                    .grade = s.Grade,
                    .remark = s.Remarks
                })
            Next
        End If

        lbl(0).Text = $"Welcome, {UserLog.fName} {UserLog.lName}"
        lbl(1).Text = GetDate()

        ToggleDash()

        DashAddAccInfo(tblDash(0))
        DashAddStudProf(tblDash(1))
        DashAddClassSched(tblDash(2))
        DashAddEnCourses(tblDash(3))

        ProfAddAccInfo(tblProf(0))
        ProfAddStudProf(tblProf(1))
        ProfAddContact(tblProf(2))

        ' DEBUG - AYUSIN M 'YAN PUTAENA K
        DashAddClassSched(tblSched(0))

        GradesAddTran(tblGrade(0))

        UpdateUI()
    End Sub

    Public Sub ToggleShowMail()
        showMail = Not showMail
        lbl(6).Text = If(showMail, UserLog.email, OTPMailer.MaskMail(UserLog.email))
        lbl(7).Text = If(showMail, UserLog.email, OTPMailer.MaskMail(UserLog.email))

        pic.Image = If(showMail, icon(1), icon(0))
    End Sub

    Private Function GetDate() As String
        Return DateTime.Now.ToString("dddd, MMMM dd, yyyy")
    End Function

    Public Sub ToggleDash()
        For i = 0 To screen.Length - 1
            nav(i).BackColor = If(i = 0, Color.FromArgb(38, 48, 67), Color.FromArgb(29, 38, 52))
            screen(i).Visible = (i = 0)
        Next
    End Sub

    Public Property showNotice1 As Boolean
    Public Property showNotice2 As Boolean

    Private Sub ToggleNotice1()
        showNotice1 = Not UserLog.isProfComp
        pnl(0).Visible = showNotice1
    End Sub

    Private Sub ToggleNotice2()
        showNotice2 = Not UserLog.isEmailVer
        pnl(1).Visible = showNotice2
    End Sub

    Private subCount As Integer
    Private gradeCount As Integer

    Public Sub UpdateUI()
        UserLog.FetchData(UserLog.user)

        ToggleNotice1()
        ToggleNotice2()

        showNotice1 = Not UserLog.isProfComp
        showNotice2 = Not UserLog.isEmailVer

        Dim yr As String = ""
        Select Case UserLog.yearLvl
            Case "First Year"
                yr = "1st Year"
            Case "Second Year"
                yr = "2nd Year"
            Case "Third Year"
                yr = "3rd Year"
            Case "Fourth Year"
                yr = "4th Year"
        End Select

        If Not showNotice1 AndAlso showNotice2 Then
            pnl(1).Location = New Point(26, 0)

            lbl(2).Text = "• Email is unverified - restricted access in place"
            lbl(3).Text = ""

            lbl(4).Text = $"Class Schedule — {yr}, {UserLog.term} | Bachelor of Science in {UserLog.prog} | A.Y. {UserLog.ay}"
            pnl(5).Size = New Size(1199, subCount * 31 + 66)
            tblSched(0).Size = New Size(1175, subCount * 31)

            lbl(5).Text = $"Academic Transcript | Bachelor of Science in {UserLog.prog} | A.Y. {UserLog.ay}"
            pnl(6).Size = New Size(1199, gradeCount * 31 + 66)
            tblGrade(0).Size = New Size(1175, gradeCount * 31)
            tblGrade(0).AutoScrollMinSize = New Size(0, gradeCount * 31)
        End If

        If showNotice1 AndAlso Not showNotice2 Then
            lbl(2).Text = "• Your profile is incomplete - some features disabled"
            lbl(3).Text = ""
        End If

        If Not showNotice1 AndAlso Not showNotice2 Then
            pnl(2).Location = New Point(26, 0)

            lbl(2).Text = "• No notifications at the moment"
            lbl(3).Text = ""

            pnl(3).Size = New Size(587, subCount * 31 + 66)
            tblDash(2).Size = New Size(563, subCount * 31)

            pnl(4).Size = New Size(587, subCount * 31 + 66)
            tblDash(3).Size = New Size(563, subCount * 31)
        End If

        If (Not showNotice1 AndAlso showNotice2) OrElse (Not showNotice1 AndAlso Not showNotice2) Then
            lbl(4).Text = $"Class Schedule — {yr}, {UserLog.term} | Bachelor of Science in {UserLog.prog} | A.Y. {UserLog.ay}"
            pnl(5).Size = New Size(1199, subCount * 31 + 66)
            tblSched(0).Size = New Size(1175, subCount * 31)

            lbl(5).Text = $"Academic Transcript | Bachelor of Science in {UserLog.prog} | A.Y. {UserLog.ay}"
            pnl(6).Size = New Size(1199, gradeCount * 31 + 66)
            tblGrade(0).Size = New Size(1175, gradeCount * 31)
            tblGrade(0).AutoScrollMinSize = New Size(0, gradeCount * 31)
        End If
    End Sub

    Private Sub DashAddAccInfo(tbl As TableLayoutPanel)
        tbl.Controls.Clear()
        tbl.RowStyles.Clear()
        tbl.ColumnStyles.Clear()
        tbl.RowCount = 0
        tbl.ColumnCount = 2

        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40))
        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 60))

        Dim info As New Dictionary(Of String, String) From {
            {"Username", UserLog.user},
            {"Email", OTPMailer.MaskMail(UserLog.email)}
        }

        For Each kvp In info
            tbl.RowCount += 1
            tbl.RowStyles.Add(New RowStyle(SizeType.Absolute, 31))

            Dim lblKey As New Label() With {
                .Text = kvp.Key,
                .Font = New Font("Poppins", 14.0F, FontStyle.Regular),
                .ForeColor = Color.White,
                .Dock = DockStyle.Fill,
                .TextAlign = ContentAlignment.MiddleLeft,
                .AutoSize = False
            }

            Dim lblValue As New Label() With {
                .Text = kvp.Value,
                .Font = New Font("Poppins", 14.0F, FontStyle.Regular),
                .ForeColor = Color.White,
                .Dock = DockStyle.Fill,
                .TextAlign = ContentAlignment.MiddleLeft,
                .AutoSize = False
            }

            If kvp.Key = "Email" Then
                Dim lblList As New List(Of Label)(lbl)
                lblList.Add(lblValue)
                lbl = lblList.ToArray
            End If

            tbl.Controls.Add(lblKey, 0, tbl.RowCount - 1)
            tbl.Controls.Add(lblValue, 1, tbl.RowCount - 1)
        Next
    End Sub

    Private Sub DashAddStudProf(tbl As TableLayoutPanel)
        tbl.Controls.Clear()
        tbl.RowStyles.Clear()
        tbl.ColumnStyles.Clear()
        tbl.RowCount = 0
        tbl.ColumnCount = 2

        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40))
        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 60))

        Dim info As New Dictionary(Of String, String) From {
            {"Student ID", UserLog.studID},
            {"Program", UserLog.prog},
            {"Year Level", UserLog.yearLvl},
            {"Status", $"Enrolled | {UserLog.status}"},
            {"Academic Year", $"{UserLog.ay} | {UserLog.term}"}
        }

        Dim hasData As Boolean = UserLog.isProfComp

        If Not hasData Then
            tbl.RowCount = 1
            tbl.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

            Dim lblNoData As New Label() With {
                .Text = "No data yet",
                .Font = New Font("Poppins", 16.0F, FontStyle.Regular),
                .ForeColor = Color.White,
                .Dock = DockStyle.Fill,
                .AutoSize = False,
                .TextAlign = ContentAlignment.MiddleCenter
            }

            tbl.Controls.Add(lblNoData, 0, 0)
            tbl.SetColumnSpan(lblNoData, 2)
            Return
        End If

        For Each kvp In info
            tbl.RowCount += 1
            tbl.RowStyles.Add(New RowStyle(SizeType.Absolute, 31))

            Dim lblKey As New Label() With {
                .Text = kvp.Key,
                .Font = New Font("Poppins", 14.0F, FontStyle.Regular),
                .ForeColor = Color.White,
                .Dock = DockStyle.Fill,
                .TextAlign = ContentAlignment.MiddleLeft,
                .AutoSize = False
            }

            Dim lblValue As New Label() With {
                .Text = kvp.Value,
                .Font = New Font("Poppins", 14.0F, FontStyle.Regular),
                .ForeColor = Color.White,
                .Dock = DockStyle.Fill,
                .TextAlign = ContentAlignment.MiddleLeft,
                .AutoSize = False
            }

            tbl.Controls.Add(lblKey, 0, tbl.RowCount - 1)
            tbl.Controls.Add(lblValue, 1, tbl.RowCount - 1)
        Next
    End Sub

    Private Sub DashAddClassSched(tbl As TableLayoutPanel)
        tbl.Controls.Clear()
        tbl.RowStyles.Clear()
        tbl.ColumnStyles.Clear()
        tbl.RowCount = 0
        tbl.ColumnCount = 4

        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25))
        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40))
        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25))

        Dim hasData As Boolean = UserLog.isProfComp
        Dim inProgressSubjects = UserLog.subjects.Where(Function(s) s.remark.Equals("In Progress", StringComparison.OrdinalIgnoreCase)).ToList()

        If Not hasData OrElse inProgressSubjects.Count = 0 Then
            tbl.RowCount = 1
            tbl.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

            Dim lblNoData As New Label() With {
                .Text = "No data yet",
                .Font = New Font("Poppins", 16.0F, FontStyle.Regular),
                .ForeColor = Color.White,
                .Dock = DockStyle.Fill,
                .AutoSize = False,
                .TextAlign = ContentAlignment.MiddleCenter
            }

            tbl.Controls.Add(lblNoData, 0, 0)
            tbl.SetColumnSpan(lblNoData, 4)
            Return
        End If

        tbl.RowCount += 1
        tbl.RowStyles.Add(New RowStyle(SizeType.Absolute, 35))

        Dim headers = {"Course Code", "Time", "Room"}
        For i = 0 To headers.Length - 1
            Dim lblHeader As New Label() With {
                .Text = headers(i),
                .Font = New Font("Poppins", 14.0F, FontStyle.Bold),
                .ForeColor = Color.White,
                .Dock = DockStyle.Fill,
                .TextAlign = ContentAlignment.MiddleCenter,
                .AutoSize = False
            }
            tbl.Controls.Add(lblHeader, i, tbl.RowCount - 1)
        Next

        Dim rnd As New Random()

        Dim classTimes As New List(Of String) From {"7:00 AM - 8:00 AM", "8:00 AM - 9:00 AM", "9:00 AM - 10:00 AM", "10:00 AM - 11:00 AM", "11:00 AM - 12:00 PM", "1:00 PM - 2:00 PM", "2:00 PM - 3:00 PM", "3:00 PM - 4:00 PM", "4:00 PM - 5:00 PM", "5:00 PM - 6:00 PM"}
        Dim classRooms As New List(Of String) From {"Room 101", "Room 102", "Room 103", "Room 104", "Room 105", "Lab A", "Lab B", "Lab C", "Lab D", "Auditorium"}

        classTimes = classTimes.OrderBy(Function(x) rnd.Next()).ToList()
        classRooms = classRooms.OrderBy(Function(x) rnd.Next()).ToList()

        Dim scheduleList = New List(Of Object)

        For i As Integer = 0 To inProgressSubjects.Count - 1
            scheduleList.Add(New With {
                .Subject = inProgressSubjects(i),
                .Time = classTimes(i),
                .Room = classRooms(i)
            })
        Next

        scheduleList = scheduleList.OrderBy(Function(x) x.Time).ToList()

        For Each entry In scheduleList
            tbl.RowCount += 1
            tbl.RowStyles.Add(New RowStyle(SizeType.Absolute, 31))

            Dim lblCode As New Label() With {
                .Text = entry.Subject.subCode,
                .Font = New Font("Poppins", 14.0F, FontStyle.Regular),
                .ForeColor = Color.White,
                .Dock = DockStyle.Fill,
                .AutoSize = False,
                .TextAlign = ContentAlignment.MiddleCenter
            }

            Dim lblTime As New Label() With {
                .Text = entry.Time,
                .Font = New Font("Poppins", 14.0F, FontStyle.Regular),
                .ForeColor = Color.White,
                .Dock = DockStyle.Fill,
                .AutoSize = False,
                .TextAlign = ContentAlignment.MiddleCenter
            }

            Dim lblRoom As New Label() With {
                .Text = entry.Room,
                .Font = New Font("Poppins", 14.0F, FontStyle.Regular),
                .ForeColor = Color.White,
                .Dock = DockStyle.Fill,
                .AutoSize = False,
                .TextAlign = ContentAlignment.MiddleCenter
            }

            tbl.Controls.Add(lblCode, 0, tbl.RowCount - 1)
            tbl.Controls.Add(lblTime, 1, tbl.RowCount - 1)
            tbl.Controls.Add(lblRoom, 2, tbl.RowCount - 1)
        Next
    End Sub

    Private Sub DashAddEnCourses(tbl As TableLayoutPanel)
        tbl.Controls.Clear()
        tbl.RowStyles.Clear()
        tbl.ColumnStyles.Clear()
        tbl.RowCount = 0
        tbl.ColumnCount = 2

        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40))
        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 60))

        Dim hasData As Boolean = UserLog.isProfComp
        Dim inProgressSubjects = UserLog.subjects.Where(Function(s) s.remark.Equals("In Progress", StringComparison.OrdinalIgnoreCase)).ToList()

        If Not hasData OrElse inProgressSubjects.Count = 0 Then
            tbl.RowCount = 1
            tbl.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

            Dim lblNoData As New Label() With {
                .Text = "No data yet",
                .Font = New Font("Poppins", 16.0F, FontStyle.Regular),
                .ForeColor = Color.White,
                .Dock = DockStyle.Fill,
                .AutoSize = False,
                .TextAlign = ContentAlignment.MiddleCenter
            }

            tbl.Controls.Add(lblNoData, 0, 0)
            tbl.SetColumnSpan(lblNoData, 2)
            Return
        End If

        subCount = inProgressSubjects.Count

        For Each subj In inProgressSubjects
            tbl.RowCount += 1
            tbl.RowStyles.Add(New RowStyle(SizeType.Absolute, 31))

            Dim lblCode As New Label() With {
                .Text = subj.subCode,
                .Font = New Font("Poppins", 14.0F, FontStyle.Regular),
                .ForeColor = Color.White,
                .Dock = DockStyle.Fill,
                .AutoSize = False,
                .TextAlign = ContentAlignment.MiddleLeft
            }

            Dim lblTitle As New Label() With {
                .Text = subj.subName,
                .Font = New Font("Poppins", 14.0F, FontStyle.Regular),
                .ForeColor = Color.White,
                .Dock = DockStyle.Fill,
                .AutoSize = False,
                .TextAlign = ContentAlignment.MiddleLeft
            }

            tbl.Controls.Add(lblCode, 0, tbl.RowCount - 1)
            tbl.Controls.Add(lblTitle, 1, tbl.RowCount - 1)
        Next
    End Sub

    Public Sub ToggleProf()
        For i = 0 To screen.Length - 1
            nav(i).BackColor = If(i = 1, Color.FromArgb(38, 48, 67), Color.FromArgb(29, 38, 52))
            screen(i).Visible = (i = 1)
        Next
    End Sub

    Private Sub ProfAddAccInfo(tbl As TableLayoutPanel)
        tbl.Controls.Clear()
        tbl.RowStyles.Clear()
        tbl.ColumnStyles.Clear()
        tbl.RowCount = 0
        tbl.ColumnCount = 2

        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40))
        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 60))

        Dim info As New Dictionary(Of String, String) From {
            {"Account ID", UserLog.accID},
            {"Username", UserLog.user},
            {"Email", OTPMailer.MaskMail(UserLog.email)}
        }

        For Each kvp In info
            tbl.RowCount += 1
            tbl.RowStyles.Add(New RowStyle(SizeType.Absolute, 31))

            Dim lblKey As New Label() With {
                .Text = kvp.Key,
                .Font = New Font("Poppins", 14.0F, FontStyle.Regular),
                .ForeColor = Color.White,
                .Dock = DockStyle.Fill,
                .TextAlign = ContentAlignment.MiddleLeft,
                .AutoSize = False
            }

            Dim lblValue As New Label() With {
                .Text = kvp.Value,
                .Font = New Font("Poppins", 14.0F, FontStyle.Regular),
                .ForeColor = Color.White,
                .Dock = DockStyle.Fill,
                .TextAlign = ContentAlignment.MiddleLeft,
                .AutoSize = False
            }

            If kvp.Key = "Email" Then
                Dim lblList As New List(Of Label)(lbl)
                lblList.Add(lblValue)
                lbl = lblList.ToArray
            End If

            tbl.Controls.Add(lblKey, 0, tbl.RowCount - 1)
            tbl.Controls.Add(lblValue, 1, tbl.RowCount - 1)
        Next
    End Sub

    Private Sub ProfAddStudProf(tbl As TableLayoutPanel)
        tbl.Controls.Clear()
        tbl.RowStyles.Clear()
        tbl.ColumnStyles.Clear()
        tbl.RowCount = 0
        tbl.ColumnCount = 2

        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40))
        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 60))

        Dim info As New Dictionary(Of String, String) From {
            {"Name", $"{UserLog.lName}, {UserLog.fName} {UserLog.mName}"},
            {"Student ID", UserLog.studID},
            {"Program", UserLog.prog},
            {"Year Level", UserLog.yearLvl},
            {"Status", $"Enrolled | {UserLog.status}"},
            {"Academic Year", $"{UserLog.ay} | {UserLog.term}"}
        }

        Dim hasData As Boolean = UserLog.isProfComp

        If Not hasData Then
            tbl.RowCount = 1
            tbl.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

            Dim lblNoData As New Label() With {
                .Text = "No data yet",
                .Font = New Font("Poppins", 16.0F, FontStyle.Regular),
                .ForeColor = Color.White,
                .Dock = DockStyle.Fill,
                .AutoSize = False,
                .TextAlign = ContentAlignment.MiddleCenter
            }

            tbl.Controls.Add(lblNoData, 0, 0)
            tbl.SetColumnSpan(lblNoData, 2)
            Return
        End If

        For Each kvp In info
            tbl.RowCount += 1
            tbl.RowStyles.Add(New RowStyle(SizeType.Absolute, 31))

            Dim lblKey As New Label() With {
                .Text = kvp.Key,
                .Font = New Font("Poppins", 14.0F, FontStyle.Regular),
                .ForeColor = Color.White,
                .Dock = DockStyle.Fill,
                .TextAlign = ContentAlignment.MiddleLeft,
                .AutoSize = False
            }

            Dim lblValue As New Label() With {
                .Text = kvp.Value,
                .Font = New Font("Poppins", 14.0F, FontStyle.Regular),
                .ForeColor = Color.White,
                .Dock = DockStyle.Fill,
                .TextAlign = ContentAlignment.MiddleLeft,
                .AutoSize = False
            }

            tbl.Controls.Add(lblKey, 0, tbl.RowCount - 1)
            tbl.Controls.Add(lblValue, 1, tbl.RowCount - 1)
        Next
    End Sub

    Private Sub ProfAddContact(tbl As TableLayoutPanel)
        tbl.Controls.Clear()
        tbl.RowStyles.Clear()
        tbl.ColumnStyles.Clear()
        tbl.RowCount = 0
        tbl.ColumnCount = 2

        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40))
        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 60))

        Dim info As New Dictionary(Of String, String) From {
            {"Contact Number", UserLog.contact},
            {"Emergency Contact Number", UserLog.emergency},
            {"Address", UserLog.address}
        }

        Dim hasData As Boolean = UserLog.isProfComp

        If Not hasData Then
            tbl.RowCount = 1
            tbl.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

            Dim lblNoData As New Label() With {
                .Text = "No data yet",
                .Font = New Font("Poppins", 16.0F, FontStyle.Regular),
                .ForeColor = Color.White,
                .Dock = DockStyle.Fill,
                .AutoSize = False,
                .TextAlign = ContentAlignment.MiddleCenter
            }

            tbl.Controls.Add(lblNoData, 0, 0)
            tbl.SetColumnSpan(lblNoData, 2)
            Return
        End If

        For Each kvp In info
            tbl.RowCount += 1
            tbl.RowStyles.Add(New RowStyle(SizeType.Absolute, 31))

            Dim lblKey As New Label() With {
                .Text = kvp.Key,
                .Font = New Font("Poppins", 14.0F, FontStyle.Regular),
                .ForeColor = Color.White,
                .Dock = DockStyle.Fill,
                .TextAlign = ContentAlignment.MiddleLeft,
                .AutoSize = False
            }

            Dim lblValue As New Label() With {
                .Text = kvp.Value,
                .Font = New Font("Poppins", 14.0F, FontStyle.Regular),
                .ForeColor = Color.White,
                .Dock = DockStyle.Fill,
                .TextAlign = ContentAlignment.MiddleLeft,
                .AutoSize = False
            }

            tbl.Controls.Add(lblKey, 0, tbl.RowCount - 1)
            tbl.Controls.Add(lblValue, 1, tbl.RowCount - 1)
        Next
    End Sub

    Public Sub ToggleSched()
        For i = 0 To screen.Length - 1
            nav(i).BackColor = If(i = 2, Color.FromArgb(38, 48, 67), Color.FromArgb(29, 38, 52))
            screen(i).Visible = (i = 2)
        Next
    End Sub

    Public Sub ToggleGrades()
        For i = 0 To screen.Length - 1
            nav(i).BackColor = If(i = 3, Color.FromArgb(38, 48, 67), Color.FromArgb(29, 38, 52))
            screen(i).Visible = (i = 3)
        Next
    End Sub

    Private Sub GradesAddTran(tbl As TableLayoutPanel)
        tbl.Controls.Clear()
        tbl.RowStyles.Clear()
        tbl.ColumnStyles.Clear()
        tbl.RowCount = 0
        tbl.ColumnCount = 6

        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 10))
        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 30))
        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 15))
        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 15))
        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 15))
        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 15))

        Dim allSubjects = UserLog.subjects
        Dim hasData As Boolean = UserLog.isProfComp

        If Not hasData Then
            tbl.RowCount = 1
            tbl.RowStyles.Add(New RowStyle(SizeType.Percent, 100))

            Dim lblNoData As New Label() With {
            .Text = "No grade data available.",
            .Font = New Font("Poppins", 14.0F, FontStyle.Regular),
            .ForeColor = Color.White,
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.MiddleCenter,
            .AutoSize = False
        }

            tbl.Controls.Add(lblNoData, 0, 0)
            tbl.SetColumnSpan(lblNoData, tbl.ColumnCount)
            Return
        End If

        gradeCount = allSubjects.Count

        tbl.RowCount += 1
        tbl.RowStyles.Add(New RowStyle(SizeType.Absolute, 35))

        Dim headers = {"Subject Code", "Course Title", "Year Level", "Semester", "Final Grade", "Remarks"}
        For i = 0 To headers.Length - 1
            Dim lbl As New Label() With {
            .Text = headers(i),
            .Font = New Font("Poppins", 14.0F, FontStyle.Bold),
            .ForeColor = Color.White,
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.MiddleCenter,
            .AutoSize = False
        }
            tbl.Controls.Add(lbl, i, 0)
        Next

        For r As Integer = 0 To allSubjects.Count - 1
            tbl.RowCount += 1
            tbl.RowStyles.Add(New RowStyle(SizeType.Absolute, 31))

            Dim subj = allSubjects(r)
            Dim values = {
                subj.subCode,
                subj.subName,
                subj.yearLvl,
                subj.sem,
                If(subj.grade = 0, "-", subj.grade.ToString()),
                subj.remark
            }

            For c = 0 To values.Length - 1
                Dim lbl As New Label() With {
                .Text = values(c),
                .Font = New Font("Poppins", 13.0F, FontStyle.Regular),
                .ForeColor = Color.White,
                .Dock = DockStyle.Fill,
                .TextAlign = ContentAlignment.MiddleCenter,
                .AutoSize = False
            }
                tbl.Controls.Add(lbl, c, r + 1)
            Next
        Next
    End Sub

    Private gradePrintPage As Integer = 0
    Private gradePageFont As New Font("Poppins", 12)
    Private gradeHeaderFont As New Font("Poppins", 14, FontStyle.Bold)
    Private gradeFooterFont As New Font("Poppins", 10, FontStyle.Italic)

    Public Sub SaveCopyToPDF()
        Using sfd As New SaveFileDialog With {
            .Filter = "PDF files (*.pdf)|*.pdf",
            .Title = "Save Grade Report As PDF",
            .FileName = $"Grade Report - {UserLog.lName} | Bachelor of Science in {UserLog.prog}.pdf"
        }
            If sfd.ShowDialog() = DialogResult.OK Then
                Dim printDoc As New PrintDocument With {
                    .DefaultPageSettings = New PageSettings With {.Landscape = True}
                }

                printDoc.DefaultPageSettings.Margins = New Margins(50, 50, 70, 70)
                printDoc.PrinterSettings.PrinterName = "Microsoft Print to PDF"
                printDoc.PrinterSettings.PrintToFile = True
                printDoc.PrinterSettings.PrintFileName = sfd.FileName

                AddHandler printDoc.PrintPage, AddressOf PrintGradesPage

                gradePrintPage = 0
                printDoc.Print()
            End If
        End Using
    End Sub

    Private Sub PrintGradesPage(sender As Object, e As PrintPageEventArgs)
        Dim subjects = UserLog.subjects
        Dim leftMargin = e.MarginBounds.Left
        Dim rightMargin = e.MarginBounds.Right
        Dim topMargin = e.MarginBounds.Top
        Dim bottomMargin = e.MarginBounds.Bottom

        Dim totalWidth = rightMargin - leftMargin
        Dim lineHeight = gradePageFont.Height + 12
        Dim y = topMargin

        Dim colPercents = {0.19F, 0.38F, 0.1F, 0.1F, 0.08F, 0.15F}
        Dim colWidths(colPercents.Length - 1) As Single
        For i = 0 To colPercents.Length - 1
            colWidths(i) = totalWidth * colPercents(i)
        Next

        Dim fullName = $"{UserLog.lName}, {UserLog.fName} {UserLog.mName} - Grade Report"
        e.Graphics.DrawString(fullName, gradeHeaderFont, Brushes.Black, leftMargin, y - 50)
        e.Graphics.DrawLine(Pens.Black, leftMargin, y - 20, rightMargin, y - 20)

        Dim headers = {"Subject Code", "Course Title", "Year", "Sem", "Grade", "Remarks"}
        Dim x = leftMargin
        For i = 0 To headers.Length - 1
            Dim rect As New RectangleF(x, y, colWidths(i), lineHeight)
            e.Graphics.FillRectangle(Brushes.LightGray, rect)
            e.Graphics.DrawRectangle(Pens.Black, rect.X, rect.Y, rect.Width, rect.Height)
            e.Graphics.DrawString(headers(i), gradeHeaderFont, Brushes.Black, rect, New StringFormat With {
            .Alignment = StringAlignment.Center,
            .LineAlignment = StringAlignment.Center
        })
            x += colWidths(i)
        Next
        y += lineHeight

        Dim subjectsPerPage = Math.Floor((bottomMargin - y - 60) / lineHeight)
        Dim start = gradePrintPage * subjectsPerPage
        Dim endAt = Math.Min(start + subjectsPerPage, subjects.Count)

        For i = start To endAt - 1
            Dim subj = subjects(i)
            Dim values = {
            subj.subCode,
            subj.subName,
            subj.yearLvl.Split(" "c)(0),
            subj.sem.Split(" "c)(0),
            If(subj.grade = 0, "-", subj.grade.ToString()),
            subj.remark
        }

            x = leftMargin
            For j = 0 To values.Length - 1
                Dim rect As New RectangleF(x, y, colWidths(j), lineHeight)
                e.Graphics.DrawRectangle(Pens.Black, rect.X, rect.Y, rect.Width, rect.Height)

                Dim align As StringAlignment = If(j = 0 Or j >= 2, StringAlignment.Center, StringAlignment.Near)

                Dim drawRect = If(j = 1,
                              New RectangleF(rect.X + 8, rect.Y, rect.Width - 8, rect.Height),
                              rect)

                e.Graphics.DrawString(values(j), gradePageFont, Brushes.Black, drawRect, New StringFormat With {
                    .Alignment = align,
                    .LineAlignment = StringAlignment.Center
                })

                x += colWidths(j)
            Next
            y += lineHeight
        Next

        e.Graphics.DrawLine(Pens.Black, leftMargin, bottomMargin, rightMargin, bottomMargin)
        e.Graphics.DrawString("Generated on: " & DateTime.Now.ToString("MMMM dd, yyyy hh:mm tt"),
                          gradeFooterFont, Brushes.Gray, leftMargin, bottomMargin + 5)
        e.Graphics.DrawString("Page " & (gradePrintPage + 1),
                          gradeFooterFont, Brushes.Gray, rightMargin - 80, bottomMargin + 5)

        gradePrintPage += 1
        e.HasMorePages = (endAt < subjects.Count)
    End Sub

    Public Sub ToggleSettings()
        For i = 0 To screen.Length - 1
            nav(i).BackColor = If(i = 4, Color.FromArgb(38, 48, 67), Color.FromArgb(29, 38, 52))
            screen(i).Visible = (i = 4)
        Next
    End Sub
End Module

Module StudentInfo
    Private ctrl As Control() = {Form8.pcbClose, Form8.pnlProgDropDown, Form8.lblProg, Form8.pcbProgDropDown, Form8.pnlYearLvlDropDown, Form8.lblYearLvl, Form8.pcbYearLvlDropDown, Form8.pnlTermDropDown, Form8.lblTerm, Form8.pcbTermDropDown, Form8.btnSubmit}

    Private pnlDropDown As Panel() = {Form8.pnlProgDrop, Form8.pnlYearLvlDrop, Form8.pnlTermDrop}
    Private lblDropDown As Label() = {Form8.lblProg, Form8.lblYearLvl, Form8.lblTerm}
    Private options As Label() = {Form8.lblCS, Form8.lblIT, Form8.lblY1, Form8.lblY2, Form8.lblY3, Form8.lblY4, Form8.lblS1, Form8.lblS2, Form8.lblS3}

    Private pnl As Panel() = {Form8.pnlStudInfo, Form8.pnlGrades}

    Private pic As PictureBox() = {Form8.pcbProgDropDown, Form8.pcbYearLvlDropDown, Form8.pcbTermDropDown}
    Private icon As Image() = {My.Resources.drop_down, My.Resources.drop_up}

    Private txtBox As TextBox() = {Form8.txtSuffix, Form8.txtAcadYear1, Form8.txtAcadYear2, Form8.txtContact, Form8.txtEmergency, Form8.txtAddress}
    Private lbl As Label() = {Form8.lblFName, Form8.lblMName, Form8.lblLName, Form8.lblStudID, Form8.lblProg, Form8.lblYearLvl, Form8.lblTerm}

    Private rdb As RadioButton() = {Form8.rdbReg, Form8.rdbIrreg}
    Private text As String() = {"Suffix", "A.Y.", "A.Y.", "Contact Number", "Emergency Contact", "Address"}
    Private text2 As String() = {"Select program", "Select year level", "Select academic term"}

    Public Sub InitializeForm()
        ResetForm()

        For Each e In ctrl
            AddHandler e.MouseEnter, AddressOf Ui.HoverEnter
            AddHandler e.MouseLeave, AddressOf Ui.HoverLeave
        Next

        For Each txt In txtBox
            AddHandler txt.GotFocus, AddressOf GotFocus
            AddHandler txt.LostFocus, AddressOf LostFocus
        Next

        For i = 0 To 1
            AddHandler options(i).Click, AddressOf SelectProgram_Click
        Next

        For i = 2 To 5
            AddHandler options(i).Click, AddressOf SelectYearLvl_Click
        Next

        For i = 6 To options.Length - 1
            AddHandler options(i).Click, AddressOf SelectTerm_Click
        Next
    End Sub

    Public Sub ResetForm()
        UserLog.FetchData(UserLog.user)

        lbl(0).Text = UserLog.fName
        lbl(1).Text = UserLog.mName
        lbl(2).Text = UserLog.lName

        For i = 0 To txtBox.Length - 1
            txtBox(i).Text = text(i)
            txtBox(i).ForeColor = Color.DarkGray
        Next

        HasData()

        ToggleInfo()

        HideDropDown()
    End Sub

    Private Sub GotFocus(sender As Object, e As EventArgs)
        Dim txt As TextBox = DirectCast(sender, TextBox)
        Dim i As Integer = Array.IndexOf(txtBox, txt)

        If txt.Text <> text(i) Then Exit Sub

        txt.Clear()
        txt.ForeColor = Color.White
    End Sub

    Private Sub LostFocus(sender As Object, e As EventArgs)
        Dim txt As TextBox = DirectCast(sender, TextBox)
        Dim i As Integer = Array.IndexOf(txtBox, txt)

        If Not String.IsNullOrWhiteSpace(txt.Text) Then Exit Sub

        txt.Text = text(i)
        txt.ForeColor = Color.DarkGray
    End Sub

    Private Sub HasData()
        Dim hasData As Boolean = UserLog.isProfComp

        If Not hasData Then Exit Sub

        lbl(0).Text = UserLog.fName
        lbl(1).Text = UserLog.mName
        lbl(2).Text = UserLog.lName
        txtBox(0).Text = UserLog.suffix

        lbl(3).Text = UserLog.studID
        lbl(4).Text = UserLog.prog
        lbl(5).Text = UserLog.yearLvl

        lbl(6).Text = UserLog.term
        Select Case UserLog.status
            Case "Regular"
                rdb(0).Checked = True
            Case "Irregular"
                rdb(1).Checked = True
        End Select

        Dim ayParts() As String = UserLog.ay.Split("-"c)
        txtBox(1).Text = ayParts(0)
        txtBox(2).Text = ayParts(1)

        txtBox(3).Text = UserLog.contact
        txtBox(4).Text = UserLog.emergency
        txtBox(5).Text = UserLog.address

        For i = 0 To lbl.Length - 1
            lbl(i).ForeColor = Color.White
        Next

        For i = 0 To txtBox.Length - 1
            txtBox(i).ForeColor = Color.White
        Next
    End Sub

    Public Sub ToggleInfo()
        For i = 0 To pnl.Length - 1
            pnl(i).Visible = (i = 0)
        Next
    End Sub

    Public Sub ToggleGrades()
        For i = 0 To pnl.Length - 1
            pnl(i).Visible = (i = 1)
        Next
    End Sub

    Public Sub HideDropDown()
        For i = 0 To pnlDropDown.Length - 1
            pnlDropDown(i).Visible = False
        Next
    End Sub

    Public Sub ToggleProgram()
        pnlDropDown(0).Visible = Not pnlDropDown(0).Visible
        pic(0).Image = If(pnlDropDown(0).Visible, icon(1), icon(0))
    End Sub

    Private selectedProg As String
    Private selectedYear As String

    Private Sub SelectProgram_Click(sender As Object, e As EventArgs)
        Dim label As Label = DirectCast(sender, Label)

        lblDropDown(0).Text = label.Text
        lblDropDown(0).ForeColor = Color.White

        selectedProg = label.Text

        If Not String.IsNullOrEmpty(selectedYear) Then
            lbl(3).Text = Database.GetStudID(UserLog.fName, UserLog.lName, selectedProg, selectedYear)
            lbl(3).ForeColor = Color.White
        End If

        ToggleProgram()
    End Sub

    Public Sub ToggleYearLvl()
        pnlDropDown(1).Visible = Not pnlDropDown(1).Visible
        pic(1).Image = If(pnlDropDown(1).Visible, icon(1), icon(0))
    End Sub

    Private Sub SelectYearLvl_Click(sender As Object, e As EventArgs)
        Dim label As Label = DirectCast(sender, Label)

        lblDropDown(1).Text = label.Text
        lblDropDown(1).ForeColor = Color.White

        selectedYear = label.Text

        If Not String.IsNullOrEmpty(selectedProg) Then
            lbl(3).Text = Database.GetStudID(UserLog.fName, UserLog.lName, selectedProg, selectedYear)
            lbl(3).ForeColor = Color.White
        End If

        ToggleYearLvl()
    End Sub

    Public Sub ToggleTerm()
        pnlDropDown(2).Visible = Not pnlDropDown(2).Visible
        pic(2).Image = If(pnlDropDown(2).Visible, icon(1), icon(0))
    End Sub

    Private Sub SelectTerm_Click(sender As Object, e As EventArgs)
        Dim label As Label = DirectCast(sender, Label)

        lblDropDown(2).Text = label.Text
        lblDropDown(2).ForeColor = Color.White

        ToggleTerm()
    End Sub

    Public Function IsStatusSelected(rdb As RadioButton, rdb2 As RadioButton) As Boolean
        Return rdb.Checked OrElse rdb2.Checked
    End Function

    Public Function IsYearValid() As Boolean
        For i = 1 To 2
            Dim year = txtBox(i).Text

            If year.Length <> 4 Then
                Return False
            End If

            If Not year.All(AddressOf Char.IsDigit) Then
                Return False
            End If
        Next

        Dim year1 = Integer.Parse(txtBox(1).Text)
        Dim year2 = Integer.Parse(txtBox(2).Text)

        Dim currentYear = Date.Now.Year
        If year1 < currentYear Then
            Return False
        End If

        If year2 <> year1 + 1 Then
            Return False
        End If

        Return True
    End Function

    Public Function IsContactValid() As Boolean
        For i = 3 To 4
            Dim contact = txtBox(i).Text

            If contact.Length <> 11 Then
                Return False
            End If

            If Not contact.StartsWith("09") Then
                Return False
            End If

            If Not contact.All(AddressOf Char.IsDigit) Then
                Return False
            End If
        Next

        Dim con1 = txtBox(3).Text
        Dim con2 = txtBox(4).Text

        If con1 = con2 Then
            Return False
        End If

        Return True
    End Function

    Public Function IsInputValid() As Boolean
        For Each txt In txtBox
            If String.IsNullOrWhiteSpace(txt.Text) OrElse text.Contains(txt.Text) Then
                Return False
            End If
        Next

        For i = 0 To lblDropDown.Length - 1
            If lblDropDown(i).Text = text2(i) Then
                Return False
            End If
        Next

        Return True
    End Function
End Module

Module Delete
    Private ctrl As Control() = {Form9.pcbClose, Form9.lnkResend, Form9.btnCancel1, Form9.btnVerify, Form9.btnCancel2, Form9.btnVerify}

    Private pnl As Panel() = {Form9.pnlDelete1, Form9.pnlDelete2}
    Private txtBox As TextBox() = {Form9.txtCode}
    Private text As String() = {"One-Time Password"}

    Public Sub InitializeForm()
        ResetForm()

        For Each e In ctrl
            AddHandler e.MouseEnter, AddressOf Ui.HoverEnter
            AddHandler e.MouseLeave, AddressOf Ui.HoverLeave
        Next

        For Each txt In txtBox
            AddHandler txt.GotFocus, AddressOf GotFocus
            AddHandler txt.LostFocus, AddressOf LostFocus
        Next
    End Sub

    Public Sub ResetForm()
        For i = 0 To txtBox.Length - 1
            txtBox(i).Text = text(i)
            txtBox(i).ForeColor = Color.DarkGray
        Next

        ToggleDelete1()
    End Sub

    Private Sub GotFocus(sender As Object, e As EventArgs)
        Dim txt As TextBox = DirectCast(sender, TextBox)
        Dim i As Integer = Array.IndexOf(txtBox, txt)

        If txt.Text <> text(i) Then Exit Sub

        txt.Clear()
        txt.ForeColor = Color.White
    End Sub

    Private Sub LostFocus(sender As Object, e As EventArgs)
        Dim txt As TextBox = DirectCast(sender, TextBox)
        Dim i As Integer = Array.IndexOf(txtBox, txt)

        If Not String.IsNullOrWhiteSpace(txt.Text) Then Exit Sub

        txt.Text = text(i)
        txt.ForeColor = Color.DarkGray
    End Sub

    Public Sub ToggleDelete1()
        For i = 0 To pnl.Length - 1
            pnl(i).Visible = (i = 0)
        Next
    End Sub

    Public Sub ToggleDelete2()
        For i = 0 To pnl.Length - 1
            pnl(i).Visible = (i = 1)
        Next
    End Sub

    Public Function IsInputValid() As Boolean
        For Each txt In txtBox
            If String.IsNullOrWhiteSpace(txt.Text) OrElse text.Contains(txt.Text) Then
                Return False
            End If
        Next

        Return True
    End Function
End Module

Module Input
    Public Function IsUserValid(user As String) As Boolean
        If user.Length < 5 Then
            MessageBox.Show("Username must be at least 5 characters long.", "Invalid Username", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If

        If Not user.Any(AddressOf Char.IsDigit) Then
            MessageBox.Show("Username must contain at least 1 number.", "Invalid Username", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If

        If user.Contains(" ") Then
            MessageBox.Show("Username must not contain spaces.", "Invalid Username", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If

        Return True
    End Function

    Public Function IsEmailValid(email As String) As Boolean
        Dim pattern As String = "^[a-zA-Z0-9._%+-]+@gmail\.com$"

        If Not Regex.IsMatch(email, pattern) Then
            MessageBox.Show("Please enter a valid email address.", "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If

        Return True
    End Function

    Public Function IsPassValid(pass As String) As Boolean
        If pass.Length < 6 Then
            MessageBox.Show("Password must be at least 6 characters long.", "Invalid Password", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If

        If Not pass.Any(AddressOf Char.IsUpper) Then
            MessageBox.Show("Password must contain at least 1 uppercase letter.", "Invalid Password", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If

        If Not pass.Any(AddressOf Char.IsDigit) Then
            MessageBox.Show("Password must contain at least 1 number.", "Invalid Password", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If

        Return True
    End Function

    Public Function IsPassMatch(pass As String, conPass As String) As Boolean
        If Not pass = conPass Then
            MessageBox.Show("Passwords do not match.", "Password Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If

        Return True
    End Function
End Module

Module EncryptPass
    Public Function HashPass(pass As String) As String
        Dim saltBytes(5) As Byte

        Using rng = RandomNumberGenerator.Create
            rng.GetBytes(saltBytes)
        End Using

        Dim salt = Convert.ToBase64String(saltBytes)
        Dim hash = CompSHA(salt & pass)

        Return $"{salt}:{hash}"
    End Function

    Public Function VerifyPass(pass As String, stored As String) As Boolean
        Dim parts = stored.Split(":"c)

        If parts.Length <> 2 Then Return False

        Dim salt = parts(0)
        Dim hash = parts(1)

        Return CompSHA(salt & pass) = hash
    End Function

    Private Function CompSHA(input As String) As String
        Using sha = SHA256.Create
            Dim bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input))

            Return Convert.ToBase64String(bytes)
        End Using
    End Function
End Module

Module OTPMailer
    Private otpCode As String
    Private rand As New Random()

    Private Function GenerateOTP() As String
        otpCode = rand.Next(100000, 999999).ToString()

        Return otpCode
    End Function

    Public Function MaskMail(email As String) As String
        Dim i = email.IndexOf("@"c)

        Dim name = email.Substring(0, i)
        Dim dom = email.Substring(i + 1)

        Dim maskedName As String
        Select Case name.Length
            Case 1
                maskedName = name
            Case 2
                maskedName = $"{name(0)}•"
            Case Else
                maskedName = $"{name(0)}{New String("•"c, name.Length - 1)}"
        End Select

        Return $"{maskedName}@{dom}"
    End Function

    Public Sub SendOTP(email As String, mailFunc As Func(Of String, MailMessage))
        If cd > 0 Then
            MessageBox.Show($"Too many requests. Please wait {cd} seconds before trying again.", "Request Blocked Temporarily", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        otpCode = GenerateOTP()

        Dim smtp As New SmtpClient("smtp.gmail.com", 587) With {
            .Credentials = New NetworkCredential("acadexperience.team@gmail.com ", "onkh jnkh lsio hfca"),
            .EnableSsl = True
        }

        smtp.Send(mailFunc(email))
        MessageBox.Show($"A verification code has been sent to your email address:{vbCrLf}{MaskMail(email)}", "Verification Email Sent", MessageBoxButtons.OK, MessageBoxIcon.Information)

        cd = 60
        AddHandler tmr.Tick, AddressOf ResendCD
        tmr.Start()
    End Sub

    Private cd As Integer
    Private tmr As New Timer With {.Interval = 1000}

    Public Sub ResendCD(sender As Object, e As EventArgs)
        cd -= 1

        If cd <= 0 Then
            tmr.Stop()
            RemoveHandler tmr.Tick, AddressOf ResendCD
        End If
    End Sub

    Public Function VerifyOTP(code As String) As Boolean
        If code = otpCode Then
            MessageBox.Show("OTP verified successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return True
        Else
            MessageBox.Show("Invalid OTP. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End If
    End Function

    Public Function VerifyEmail(email As String) As MailMessage
        Dim mail As New MailMessage With {
            .From = New MailAddress("acadexperience.team@gmail.com"),
            .Subject = "Reset Your Acadex Password",
            .Body = $"Hi, there, {vbCrLf}Thank you for creating an account with AcadEx! {vbCrLf}We received a request to verify your email address for your Acadex account. {vbCrLf}To complete your registration, please verify email address by using the code below:{vbCrLf}{vbCrLf}Verification Code: {otpCode} {vbCrLf}{vbCrLf}If you did not sign up for an Acadex account, please ignore this email. {vbCrLf}{vbCrLf}— The AcadEx Team"
        }

        mail.To.Add(email)

        Return mail
    End Function

    Public Function ResetPass(email As String) As MailMessage
        Dim mail As New MailMessage With {
            .From = New MailAddress("acadexperience.team@gmail.com"),
            .Subject = "Reset Your Acadex Password",
            .Body = $"Hi, there, {vbCrLf}We received a request to reset the password for your Acadex account. {vbCrLf}Use the code below to proceed with resetting your password: {vbCrLf}{vbCrLf}Reset Code: {otpCode} {vbCrLf}{vbCrLf}If you didn't request a password reset, you can ignore this email. {vbCrLf}{vbCrLf}— The AcadEx Team"
        }

        mail.To.Add(email)

        Return mail
    End Function

    Public Function EditAcc(email As String) As MailMessage
        Dim mail As New MailMessage With {
            .From = New MailAddress("acadexperience.team@gmail.com"),
            .Subject = "Reset Your Acadex Password",
            .Body = $"Hi, there, {vbCrLf}We received a request to update your AcadEx account information. {vbCrLf}To proceed with this change, please verify your identity by entering the verification code below: {vbCrLf}{vbCrLf}Verification Code: {otpCode} {vbCrLf}{vbCrLf}If you did not make this request, you can ignore this email. {vbCrLf}{vbCrLf}— The AcadEx Team"
        }

        mail.To.Add(email)

        Return mail
    End Function

    Public Function AccountDeletion(email As String) As MailMessage
        Dim mail As New MailMessage With {
            .From = New MailAddress("acadexperience.team@gmail.com"),
            .Subject = "Confirm Your AcadEx Account Deletion",
            .Body = $"Hi, there, {vbCrLf}We received a request to delete your AcadEx account associated with this email address. {vbCrLf}If you initiated this request, please confirm the deletion by using the code below: {vbCrLf}{vbCrLf}Confirmation Code: {otpCode} {vbCrLf}{vbCrLf}If you did not request to delete your account, please ignore this message or contact our support team immediately. {vbCrLf}{vbCrLf}— The AcadEx Team"
        }

        mail.To.Add(email)

        Return mail
    End Function
End Module

Public Class User
    Public Property Account As AccountInfo
    Public Property Name As NameInfo
    Public Property Profile As ProfileInfo
    Public Property Grades As GradesInfo
    Public Property Contacts As ContactsInfo

    Public Sub New(acc As AccountInfo, name As NameInfo, prof As ProfileInfo, grades As GradesInfo, contacts As ContactsInfo)
        Me.Account = acc
        Me.Name = name
        Me.Profile = prof
        Me.Grades = grades
        Me.Contacts = contacts
    End Sub

    Public Sub New()

    End Sub
End Class

Public Class AccountInfo
    Public Property AccountID As String
    Public Property Username As String
    Public Property Password As String
    Public Property Email As String
    Public Property IsEmailVerified As Boolean
    Public Property Role As String
    Public Property IsAccountActivated As Boolean

    Public Sub New(accId As String, user As String, pass As String, email As String, isEmailVer As Boolean, role As String, isAccAct As Boolean)
        Me.AccountID = accId
        Me.Username = user
        Me.Password = pass
        Me.Email = email
        Me.IsEmailVerified = isEmailVer
        Me.Role = role
        Me.IsAccountActivated = isAccAct
    End Sub

    Public Sub New()
        AccountID = 0
        Username = String.Empty
        Password = String.Empty
        Email = String.Empty
        IsEmailVerified = False
        Role = String.Empty
        IsAccountActivated = False
    End Sub
End Class

Public Class NameInfo
    Public Property FirstName As String
    Public Property MiddleName As String
    Public Property LastName As String
    Public Property Suffix As String

    Public Sub New(fName As String, mName As String, lName As String, suffix As String)
        Me.FirstName = fName
        Me.MiddleName = mName
        Me.LastName = lName
        Me.Suffix = suffix
    End Sub

    Public Sub New()
        FirstName = String.Empty
        MiddleName = String.Empty
        LastName = String.Empty
        Suffix = String.Empty
    End Sub
End Class

Public Class ProfileInfo
    Public Property IsProfileComplete As Boolean
    Public Property StudentID As String
    Public Property Program As String
    Public Property YearLevel As String
    Public Property Status As String
    Public Property Term As String
    Public Property AcademicYear As String

    Public Sub New(isProfComp As Boolean, studID As String, prog As String, yearLvl As String, status As String, term As String, ay As String)
        Me.IsProfileComplete = isProfComp
        Me.StudentID = studID
        Me.Program = prog
        Me.YearLevel = yearLvl
        Me.Status = status
        Me.Term = term
        Me.AcademicYear = ay
    End Sub

    Public Sub New()
        IsProfileComplete = False
        StudentID = String.Empty
        Program = String.Empty
        YearLevel = String.Empty
        Status = String.Empty
        Term = String.Empty
        AcademicYear = String.Empty
    End Sub
End Class

Public Class GradesInfo
    Public Property Subjects As List(Of SubjectGrade)

    Public Sub New(subjects As List(Of SubjectGrade))
        Me.Subjects = subjects
    End Sub

    Public Sub New()
        Subjects = New List(Of SubjectGrade)
    End Sub
End Class

Public Class SubjectGrade
    Public Property SubjectCode As String
    Public Property SubjectName As String
    Public Property Units As Double
    Public Property Semester As String
    Public Property YearLevel As String
    Public Property Grade As Double
    Public Property Remarks As String

    Public Sub New(subCode As String, subName As String, unit As Double, sem As String, yearLvl As String, grade As Double, remarks As String)
        Me.SubjectCode = subCode
        Me.SubjectName = subName
        Me.Units = unit
        Me.Semester = sem
        Me.YearLevel = yearLvl
        Me.Grade = grade
        Me.Remarks = remarks
    End Sub

    Public Sub New()
        SubjectCode = String.Empty
        SubjectName = String.Empty
        Units = 0
        Semester = String.Empty
        YearLevel = String.Empty
        Grade = 0
        Remarks = String.Empty
    End Sub
End Class

Public Class ContactsInfo
    Public Property ContactNumber As String
    Public Property EmergencyContact As String
    Public Property Address As String

    Public Sub New(contact As String, emergency As String, address As String)
        Me.ContactNumber = contact
        Me.EmergencyContact = emergency
        Me.Address = address
    End Sub

    Public Sub New()
        ContactNumber = String.Empty
        EmergencyContact = String.Empty
        Address = String.Empty
    End Sub
End Class

Module Database
    Private filePath As String = "users.json"
    Private jsonOpt As New JsonSerializerOptions With {
        .WriteIndented = True
    }

    Private Sub CreateFile()
        If Not File.Exists(filePath) OrElse New FileInfo(filePath).Length = 0 Then
            File.WriteAllText(filePath, "[]")
        End If
    End Sub

    Public Function GetNextID(role As String) As String
        Dim users = LoadUsers()

        Dim prefix As String = ""
        Select Case role
            Case "Student"
                prefix = "STU"
            Case "Teacher"
                prefix = "TEA"
            Case "Admin"
                prefix = "ADM"
        End Select

        If users Is Nothing OrElse users.Count = 0 Then
            Return $"{prefix}-001"
        End If

        Dim maxID = users.Where(Function(u) u.Account IsNot Nothing AndAlso u.Account.Role.Equals(role, StringComparison.OrdinalIgnoreCase) AndAlso u.Account.AccountID IsNot Nothing AndAlso u.Account.AccountID.StartsWith(prefix & "-", StringComparison.OrdinalIgnoreCase)).
            Select(Function(u)
                       Dim parts = u.Account.AccountID.Split("-"c)
                       Dim num As Integer
                       If parts.Length = 2 AndAlso Integer.TryParse(parts(1), num) Then Return num Else Return 0
                   End Function).DefaultIfEmpty(0).Max()
        Return $"{prefix}-{(maxID + 1).ToString("D3")}"
    End Function

    Public Function GetUserInfo(input As String) As (user As String, email As String, role As String)
        Dim users = LoadUsers()

        Dim user = users.FirstOrDefault(Function(u) u.Account IsNot Nothing AndAlso (u.Account.Username.Equals(input, StringComparison.OrdinalIgnoreCase) OrElse u.Account.Email.Equals(input, StringComparison.OrdinalIgnoreCase)))

        If user IsNot Nothing AndAlso user.Account IsNot Nothing AndAlso user.Account.Username IsNot Nothing Then
            Return (user.Account.Username, user.Account.Email, user.Account.Role)
        End If

        Return (String.Empty, String.Empty, String.Empty)
    End Function

    Public Function IsNameTaken(oldFName As String, oldMName As String, oldLName As String, Optional newFName As String = "", Optional newMName As String = "", Optional newLName As String = "") As Boolean
        If Not String.IsNullOrWhiteSpace(newFName) AndAlso Not String.IsNullOrWhiteSpace(newMName) AndAlso Not String.IsNullOrWhiteSpace(newLName) AndAlso oldFName.Equals(newFName, StringComparison.OrdinalIgnoreCase) AndAlso oldMName.Equals(newMName, StringComparison.OrdinalIgnoreCase) AndAlso oldLName.Equals(newLName, StringComparison.OrdinalIgnoreCase) Then
            Return False
        End If

        Dim users = LoadUsers()

        Dim targetFName = If(String.IsNullOrWhiteSpace(newFName), oldFName, newFName)
        Dim targetMName = If(String.IsNullOrWhiteSpace(newMName), oldMName, newMName)
        Dim targetLName = If(String.IsNullOrWhiteSpace(newLName), oldLName, newLName)

        Return users.Any(Function(u) u.Name IsNot Nothing AndAlso u.Name.FirstName.Equals(targetFName, StringComparison.OrdinalIgnoreCase) AndAlso u.Name.MiddleName.Equals(targetMName, StringComparison.OrdinalIgnoreCase) AndAlso u.Name.LastName.Equals(targetLName, StringComparison.OrdinalIgnoreCase))
    End Function

    Public Function IsUserTaken(oldUser As String, Optional newUser As String = "") As Boolean
        If Not String.IsNullOrWhiteSpace(newUser) AndAlso oldUser.Equals(newUser, StringComparison.OrdinalIgnoreCase) Then
            Return False
        End If

        Dim users = LoadUsers()

        Dim targetUser = If(String.IsNullOrWhiteSpace(newUser), oldUser, newUser)

        Return users.Any(Function(u) u.Account IsNot Nothing AndAlso u.Account.Username.Equals(targetUser, StringComparison.OrdinalIgnoreCase))
    End Function

    Public Function IsEmailTaken(oldEmail As String, Optional newEmail As String = "") As Boolean
        If Not String.IsNullOrWhiteSpace(newEmail) AndAlso oldEmail.Equals(newEmail, StringComparison.OrdinalIgnoreCase) Then
            Return False
        End If

        Dim users = LoadUsers()

        Dim targetEmail = If(String.IsNullOrWhiteSpace(newEmail), oldEmail, newEmail)

        Return users.Any(Function(u) u.Account IsNot Nothing AndAlso u.Account.Email.Equals(targetEmail, StringComparison.OrdinalIgnoreCase))
    End Function

    Public Function EmailChanged(oldEmail As String, newEmail As String) As Boolean
        Return Not newEmail.Equals(oldEmail, StringComparison.OrdinalIgnoreCase)
    End Function

    Public Function IsEmailVer(email As String) As Boolean
        Dim users = LoadUsers()

        Dim user = users.FirstOrDefault(Function(u) u.Account IsNot Nothing AndAlso u.Account.Email.Equals(email, StringComparison.OrdinalIgnoreCase))

        If user IsNot Nothing Then
            Return user.Account.IsEmailVerified
        End If

        Return False
    End Function

    Public Function IsAccAct(input As String) As Boolean
        Dim users = LoadUsers()

        Dim user = users.FirstOrDefault(Function(u) u.Account IsNot Nothing AndAlso u.Account.Username.Equals(input, StringComparison.OrdinalIgnoreCase) OrElse u.Account.Email.Equals(input, StringComparison.OrdinalIgnoreCase))

        If user IsNot Nothing Then
            Return user.Account.IsAccountActivated
        End If

        Return False
    End Function

    Public Function Capitalize(input As String) As String
        Return Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(input.ToLower())
    End Function

    Public Sub AddNewUser(newUser As User)
        Dim users As List(Of User)

        If File.Exists(filePath) AndAlso Not String.IsNullOrWhiteSpace(File.ReadAllText(filePath)) Then
            users = JsonSerializer.Deserialize(Of List(Of User))(File.ReadAllText(filePath), jsonOpt)
        Else
            users = New List(Of User)
        End If

        users.Add(newUser)

        File.WriteAllText(filePath, JsonSerializer.Serialize(users, jsonOpt))
    End Sub

    Public Function LoadUsers() As List(Of User)
        CreateFile()

        Return JsonSerializer.Deserialize(Of List(Of User))(File.ReadAllText(filePath), jsonOpt)
    End Function

    Public Function VerifyUser(input As String, pass As String) As Boolean
        Dim users = LoadUsers()

        Dim user = users.FirstOrDefault(Function(u) u.Account IsNot Nothing AndAlso u.Account.Username.Equals(input, StringComparison.OrdinalIgnoreCase) OrElse u.Account.Email.Equals(input, StringComparison.OrdinalIgnoreCase))

        If user IsNot Nothing Then
            Return EncryptPass.VerifyPass(pass, user.Account.Password)
        End If

        Return False
    End Function

    Public Sub VerifyEmail(email As String)
        Dim users = LoadUsers()

        Dim user = users.FirstOrDefault(Function(u) u.Account IsNot Nothing AndAlso u.Account.Email.Equals(email, StringComparison.OrdinalIgnoreCase))

        If user IsNot Nothing Then
            user.Account.IsEmailVerified = True
            SaveUser(users)
        End If
    End Sub

    Private Sub SaveUser(users As List(Of User))
        File.WriteAllText(filePath, JsonSerializer.Serialize(users, jsonOpt))
    End Sub

    Public Sub ResetPass(email As String, newPass As String)
        Dim users = LoadUsers()

        Dim user = users.FirstOrDefault(Function(u) u.Account IsNot Nothing AndAlso u.Account.Email.Equals(email, StringComparison.OrdinalIgnoreCase))

        If user IsNot Nothing Then
            user.Account.Password = newPass
            SaveUser(users)
        End If
    End Sub

    Public Sub EditAcc(oldUser As String, newUser As String, newEmail As String, isEmailVer As Boolean, role As String, isAccAct As Boolean, fName As String, mName As String, lName As String)
        Dim users = LoadUsers()

        Dim user = users.FirstOrDefault(Function(u) u.Account.Username.Equals(oldUser, StringComparison.OrdinalIgnoreCase))

        If user IsNot Nothing Then
            With user.Account
                .Username = newUser
                .Email = newEmail
                .IsEmailVerified = isEmailVer
                .Role = role
                .IsAccountActivated = isAccAct
            End With

            With user.Name
                .FirstName = fName
                .MiddleName = mName
                .LastName = lName
            End With

            SaveUser(users)
        End If
    End Sub

    Public Function GetStudID(fName As String, lName As String, code As String, year As String) As String
        Dim users = LoadUsers()

        Dim user = users.FirstOrDefault(Function(u) u.Name.FirstName.Equals(fName, StringComparison.OrdinalIgnoreCase) AndAlso u.Name.LastName.Equals(lName, StringComparison.OrdinalIgnoreCase))

        Dim courseCode = ""
        Select Case code
            Case "Computer Science"
                courseCode = "CS"
            Case "Information Technology"
                courseCode = "IT"
        End Select

        Dim yearCode = ""
        Select Case year
            Case "First Year"
                yearCode = "1Y"
            Case "Second Year"
                yearCode = "2Y"
            Case "Third Year"
                yearCode = "3Y"
            Case "Fourth Year"
                yearCode = "4Y"
        End Select

        Dim prefix As String = $"{courseCode}-{yearCode}"
        Dim maxId = 0

        For Each u In users
            If u.Profile.StudentID IsNot Nothing AndAlso u.Profile.StudentID.StartsWith(prefix) Then
                Dim numPart As String = u.Profile.StudentID.Substring(prefix.Length)
                Dim id As Integer
                If Integer.TryParse(numPart, id) Then
                    maxId = Math.Max(maxId, id)
                End If
            End If
        Next

        Dim nextId = maxId + 1

        Return $"{prefix}{nextId.ToString("D3")}"
    End Function

    Public Sub SaveStudentInfo(isProfComp As Boolean, fName As String, lName As String, suffix As String, studId As String, prog As String, yearLvl As String, status As String, term As String, ay As String, contact As String, emergency As String, address As String)
        Dim users = LoadUsers()

        Dim user = users.FirstOrDefault(Function(u) u.Name.FirstName.Equals(fName, StringComparison.OrdinalIgnoreCase) AndAlso u.Name.LastName.Equals(lName, StringComparison.OrdinalIgnoreCase))

        If user IsNot Nothing Then
            With user.Name
                .Suffix = suffix
            End With

            With user.Profile
                .IsProfileComplete = isProfComp
                .StudentID = studId
                .Program = prog
                .YearLevel = yearLvl
                .Status = status
                .Term = term
                .AcademicYear = ay
            End With

            With user.Contacts
                .ContactNumber = contact
                .EmergencyContact = emergency
                .Address = address
            End With

            SaveUser(users)
        End If
    End Sub

    Private Function GetKey(prog As String, yearLvl As String, term As String) As String
        Dim code = ""
        Select Case prog
            Case "Computer Science"
                code = "CS"
            Case "Information Technology"
                code = "IT"
        End Select

        Dim year = ""
        Select Case yearLvl
            Case "First Year"
                year = "Y1"
            Case "Second Year"
                year = "Y2"
            Case "Third Year"
                year = "Y3"
            Case "Fourth Year"
                year = "Y4"
        End Select

        Dim sem = ""
        Select Case term
            Case "1st Semester"
                sem = "S1"
            Case "2nd Semester"
                sem = "S2"
            Case "Summer"
                sem = "S"
        End Select

        Return $"{code}-{year}-{sem}"
    End Function

    Private subFilePath As String = "subjects.json"

    Public Function AssignSubjects(user As User) As List(Of SubjectGrade)
        Dim users = LoadUsers()
        Dim userToUpdate = users.FirstOrDefault(Function(u) u.Profile.StudentID = user.Profile.StudentID)

        Dim jsonString As String = File.ReadAllText(subFilePath)
        Dim data As Dictionary(Of String, List(Of SubjectGrade)) = JsonSerializer.Deserialize(Of Dictionary(Of String, List(Of SubjectGrade)))(jsonString)

        Dim allSub As New List(Of SubjectGrade)
        Dim preSub As New List(Of SubjectGrade)

        Dim yearsOrdered As New List(Of String) From {"First Year", "Second Year", "Third Year", "Fourth Year"}
        Dim termsOrdered As New List(Of String) From {"1st Semester", "2nd Semester", "Summer"}

        Dim userYearIndex = yearsOrdered.IndexOf(user.Profile.YearLevel)
        Dim userTermIndex = termsOrdered.IndexOf(user.Profile.Term)

        If userYearIndex = -1 Or userTermIndex = -1 Then Return New List(Of SubjectGrade)()

        For y = 0 To yearsOrdered.Count - 1
            For t = 0 To termsOrdered.Count - 1
                Dim currentYear = yearsOrdered(y)
                Dim currentTerm = termsOrdered(t)
                Dim key As String = GetKey(user.Profile.Program, currentYear, currentTerm)

                If data.ContainsKey(key) Then
                    For Each subj In data(key)
                        Dim newSubj As New SubjectGrade With {
                            .SubjectCode = subj.SubjectCode,
                            .SubjectName = subj.SubjectName,
                            .Units = subj.Units,
                            .Semester = currentTerm,
                            .YearLevel = currentYear
                        }

                        If y < userYearIndex Or (y = userYearIndex AndAlso t < userTermIndex) Then
                            newSubj.Remarks = "Needs Grade"
                            preSub.Add(newSubj)

                        ElseIf y = userYearIndex AndAlso t = userTermIndex Then
                            newSubj.Remarks = "In Progress"
                            newSubj.Grade = 0

                        Else
                            newSubj.Remarks = "Not Taking"
                            newSubj.Grade = 0
                        End If

                        allSub.Add(newSubj)
                    Next
                End If
            Next
        Next

        user.Grades.Subjects = allSub
        If userToUpdate IsNot Nothing Then
            userToUpdate.Grades.Subjects = allSub
            SaveUser(users)
        End If

        Return preSub
    End Function

    Public Sub ShowPreSub(subjects As List(Of SubjectGrade))
        Form8.pnlGrades.Controls.Clear()

        Form8.pnlGrades.AutoScroll = True
        Form8.pnlGrades.VerticalScroll.Visible = True

        Dim tbl As New TableLayoutPanel With {
        .Dock = DockStyle.Top,
        .AutoSize = True,
        .ColumnCount = 3,
        .RowCount = subjects.Count + 1,
        .BackColor = Color.Transparent,
        .CellBorderStyle = TableLayoutPanelCellBorderStyle.None,
        .Padding = New Padding(10)
    }

        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20))
        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 60))
        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20))

        For i = 0 To subjects.Count - 1
            Dim subj = subjects(i)

            Dim lblCode As New Label With {
            .Text = subj.SubjectCode,
            .Font = New Font("Poppins", 12.0F, FontStyle.Regular),
            .ForeColor = Color.White,
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.MiddleLeft,
            .AutoSize = False,
            .Margin = New Padding(0, 5, 0, 5)
        }

            Dim lblTitle As New Label With {
            .Text = subj.SubjectName,
            .Font = New Font("Poppins", 12.0F, FontStyle.Regular),
            .ForeColor = Color.White,
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.MiddleLeft,
            .AutoSize = False,
            .Margin = New Padding(0, 5, 0, 5)
        }

            Dim txtGrade As New TextBox With {
            .BorderStyle = BorderStyle.None,
            .Font = New Font("Poppins", 12.0F, FontStyle.Regular),
            .ForeColor = Color.DarkGray,
            .BackColor = Color.FromArgb(38, 48, 67),
            .Dock = DockStyle.Fill,
            .Tag = subj,
            .Margin = New Padding(5),
            .Text = "Grade"
        }

            AddHandler txtGrade.GotFocus, AddressOf GotFocus
            AddHandler txtGrade.LostFocus, AddressOf LostFocus

            tbl.RowStyles.Add(New RowStyle(SizeType.AutoSize))

            tbl.Controls.Add(lblCode, 0, i)
            tbl.Controls.Add(lblTitle, 1, i)
            tbl.Controls.Add(txtGrade, 2, i)
        Next

        Dim btnClose As New Button With {
            .Text = "Close",
            .Font = New Font("Poppins", 12.0F, FontStyle.Regular),
            .BackColor = Color.FromArgb(247, 147, 32),
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Popup,
            .Size = New Size(100, 40),
            .Margin = New Padding(5)
        }

        AddHandler btnClose.Click, Sub() SaveGrades(tbl)

        tbl.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tbl.Controls.Add(New Label() With {.Text = "", .AutoSize = False}, 0, subjects.Count)
        tbl.Controls.Add(New Label() With {.Text = "", .AutoSize = False}, 1, subjects.Count)
        tbl.Controls.Add(btnClose, 2, subjects.Count)

        Form8.pnlGrades.Controls.Add(tbl)
    End Sub

    Private Sub SaveGrades(tbl As TableLayoutPanel)
        Dim users = LoadUsers()
        Dim userToUpdate = users.FirstOrDefault(Function(u) u.Account.Username.Equals(UserLog.user, StringComparison.OrdinalIgnoreCase))

        If userToUpdate Is Nothing Then
            MessageBox.Show("User not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        For Each ctl In tbl.Controls
            If TypeOf ctl Is TextBox Then
                Dim txt = DirectCast(ctl, TextBox)
                Dim val = txt.Text.Trim()
                Dim subj = DirectCast(txt.Tag, SubjectGrade)
                Dim num As Double

                If val = "Grade" OrElse Not Double.TryParse(val, num) OrElse num < 0 OrElse num > 100 Then
                    MessageBox.Show("Please enter all grades correctly (0–100).", "Incomplete Grades", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    txt.Focus()
                    Exit Sub
                End If

                subj.Grade = num
                subj.Remarks = If(num >= 75, "Passed", "Fail")

                Dim subjectToUpdate = UserLog.subjects.FirstOrDefault(Function(s) s.subCode = subj.SubjectCode)
                If subjectToUpdate IsNot Nothing Then
                    subjectToUpdate.grade = num
                    subjectToUpdate.remark = subj.Remarks
                End If
            End If
        Next

        userToUpdate.Grades.Subjects = UserLog.subjects.Select(Function(s) New SubjectGrade With {
            .SubjectCode = s.subCode,
            .SubjectName = s.subName,
            .Units = s.Units,
            .Semester = s.sem,
            .YearLevel = s.yearLvl,
            .Grade = s.grade,
            .Remarks = s.remark
        }).ToList()

        SaveUser(users)
        MessageBox.Show("Grades saved successfully!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Form7.Show() : Form8.Hide()
        StudentInfo.ResetForm()
    End Sub


    Private Sub GotFocus(sender As Object, e As EventArgs)
        Dim txt As TextBox = DirectCast(sender, TextBox)

        If txt.Text = "Grade" Then
            txt.Clear()
            txt.ForeColor = Color.White
        End If
    End Sub

    Private Sub LostFocus(sender As Object, e As EventArgs)
        Dim txt As TextBox = DirectCast(sender, TextBox)

        If Not String.IsNullOrWhiteSpace(txt.Text) Then Exit Sub

        txt.Text = "Grade"
        txt.ForeColor = Color.DarkGray
    End Sub

    Public Function IsProfComp(fName As String, lName As String) As Boolean
        Dim users = LoadUsers()

        Dim user = users.FirstOrDefault(Function(u) u.Name.FirstName.Equals(fName, StringComparison.OrdinalIgnoreCase) AndAlso u.Name.LastName.Equals(lName, StringComparison.OrdinalIgnoreCase))

        If user IsNot Nothing Then
            Return user.Profile.IsProfileComplete
        End If

        Return False
    End Function

    Public Sub DeleteAcc(user As String)
        Dim users = LoadUsers()

        Dim userToRemove = users.FirstOrDefault(Function(u) u.Account.Username.Equals(user, StringComparison.OrdinalIgnoreCase))

        If userToRemove IsNot Nothing Then
            users.Remove(userToRemove)
            SaveUser(users)
            MessageBox.Show("Account deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub
End Module