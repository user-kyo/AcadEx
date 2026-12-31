Imports System.ComponentModel.DataAnnotations

Public Class Form5
    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label1.Select()
        Edit.InitializeForm()
    End Sub

    Private Sub pcbClose_Click(sender As Object, e As EventArgs) Handles pcbClose1.Click, pcbClose2.Click, pcbClose3.Click, pcbClose4.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure want to close the program?", "CLose Program", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then Application.Exit()
    End Sub

    Private Sub btnFind_Click(sender As Object, e As EventArgs) Handles btnFind.Click
        If Not Edit.IsUserValid Then
            MessageBox.Show("Invalid username/email. Please try again.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim input = txtInput.Text

        If Not Database.IsUserTaken(input) AndAlso Not Database.IsEmailTaken(input) Then
            MessageBox.Show("No account is associated with this username/email address.", "Account Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If Not Database.IsEmailVer(UserLog.email) Then
            MessageBox.Show("Email has not been verified yet. Please verify your email to proceed.", "Email Not Verified", MessageBoxButtons.OK, MessageBoxIcon.Error)

            Form6.ShowDialog()
            Exit Sub
        End If

        OTPMailer.SendOTP(UserLog.email, AddressOf OTPMailer.EditAcc)

        Edit.ToggleCode()
    End Sub

    Private Sub lnkDashboard_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkDashboard1.LinkClicked, lnkDashboard2.LinkClicked
        Form7.Show() : Me.Hide()
        Edit.ResetForm()
    End Sub

    Private Sub btnResend_Click(sender As Object, e As EventArgs) Handles btnResend.Click
        OTPMailer.SendOTP(UserLog.email, AddressOf OTPMailer.EditAcc)
    End Sub

    Private Sub btnVerify_Click(sender As Object, e As EventArgs) Handles btnVerify.Click
        Dim code = txtCode.Text

        If Not Edit.IsCodeValid() Then
            MessageBox.Show("Please enter a valid code.", "Invalid Code", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If Not OTPMailer.VerifyOTP(code) Then Exit Sub

        Edit.ToggleName()
    End Sub

    Private Sub lnkAccLookup_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkAccLookup.LinkClicked
        Edit.ToggleFind()
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        Dim newFName = txtFName.Text
        Dim newMName = txtMName.Text
        Dim newLName = txtLName.Text

        If Not Edit.IsNameValid() Then
            MessageBox.Show("Please enter a valid name.", "Invalid Name", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If Database.IsNameTaken(UserLog.fName, UserLog.mName, UserLog.lName, newFName, newMName, newLName) Then
            MessageBox.Show("An account with this name already exists. Please enter a different name.", "Name Already Registered", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Edit.ToggleAcc()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim newUser = txtUser.Text
        Dim newEmail = txtEmail.Text

        If Not Edit.IsInputValid Then
            MessageBox.Show("Please enter a valid information.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If Not Input.IsUserValid(newUser) Then Exit Sub
        If Database.IsUserTaken(UserLog.user, newUser) Then
            MessageBox.Show("Username is already taken. Please choose a different one", "Username Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If Not Input.IsEmailValid(newEmail) Then Exit Sub
        If Database.IsEmailTaken(UserLog.email, newEmail) Then
            MessageBox.Show("An account with this email address already exits. Please use another email", "Email Already Registereed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim isEmailVer As Boolean = If(EmailChanged(UserLog.email, newEmail), False, True)

        If Not Edit.IsRoleSelected(rdbStud, rdbTeach) Then
            MessageBox.Show("Please select a role", "Role Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim role = If(rdbStud.Checked, "Student", "Teacher")
        Dim isAccAct = If(rdbStud.Checked, True, False)

        Dim fName = Database.Capitalize(txtFName.Text)
        Dim mName = Database.Capitalize(txtMName.Text)
        Dim lName = Database.Capitalize(txtLName.Text)

        Database.EditAcc(UserLog.user, newUser, newEmail, isEmailVer, role, isAccAct, fName, mName, lName)

        If isEmailVer = False Then
            MessageBox.Show("New email address has not been verified yet.", "Email Verification Required", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Form6.ShowDialog()
        End If

        MessageBox.Show("Account information has been successfully updated.", "Update Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Select Case role
            Case "Student"
                Form7.Show() : Me.Hide()
                Edit.ResetForm()
            Case "Teacher"
                Edit.ToggleNotice()
        End Select
    End Sub

    Private Sub lnkAccDeets_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkAccDeets.LinkClicked
        Edit.ToggleName()
    End Sub

    Private Sub lnkSignIn_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkSignIn.LinkClicked
        Form2.Show() : Me.Hide()
        Edit.ResetForm()
    End Sub
End Class