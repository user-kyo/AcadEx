Public Class Form4
    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label1.Select()
        Forgot.InitializeForm()
    End Sub

    Private Sub pcbClose_Click(sender As Object, e As EventArgs) Handles pcbClose1.Click, pcbClose2.Click, pcbClose3.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure want to close the program?", "CLose Program", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then Application.Exit()
    End Sub

    Private Sub btnSend_Click(sender As Object, e As EventArgs) Handles btnSend.Click
        If Not Forgot.IsEmailValid() Then
            MessageBox.Show("Please enter a valid email.", "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim email = txtEmail.Text

        If Not Database.IsEmailTaken(email) Then
            MessageBox.Show("No account is associated with this email address.", "Email Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If Not Database.IsEmailVer(email) Then
            MessageBox.Show("Email has not been verified yet. Please verify your email to proceed.", "Email Not Verified", MessageBoxButtons.OK, MessageBoxIcon.Error)

            UserLog.email = email

            Form6.ShowDialog()
            Exit Sub
        End If

        OTPMailer.SendOTP(email, AddressOf OTPMailer.ResetPass)

        Forgot.ToggleCode()
    End Sub

    Private Sub lnkSignIn_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkSignIn1.LinkClicked, lnkSignIn2.LinkClicked
        Form2.Show() : Me.Hide()
        Forgot.ResetForm()
    End Sub

    Private Sub btnResend_Click(sender As Object, e As EventArgs) Handles btnResend.Click
        Dim email = txtEmail.Text

        OTPMailer.SendOTP(email, AddressOf OTPMailer.ResetPass)
    End Sub

    Private Sub btnVerify_Click(sender As Object, e As EventArgs) Handles btnVerify.Click
        Dim code = txtCode.Text

        If Not Forgot.IsCodeValid() Then
            MessageBox.Show("Please enter a valid code.", "Invalid Code", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If Not OTPMailer.VerifyOTP(code) Then Exit Sub

        Forgot.TogglePass()
    End Sub

    Private Sub lnkForgotPass_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkForgotPass.LinkClicked
        Forgot.ToggleEmail()
    End Sub

    Private Sub pcbShowPass_Click(sender As Object, e As EventArgs) Handles pcbShowPass.Click
        Forgot.ToggleShowPass(txtPass, txtConPass, pcbShowPass)
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        If Not Forgot.IsInputValid() Then
            MessageBox.Show("Please enter a valid password.", "Invalid Password", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim email = txtEmail.Text
        Dim newPass = txtPass.Text
        Dim conPass = txtConPass.Text

        If Not Input.IsPassValid(newPass) Then Exit Sub
        If Not Input.IsPassMatch(newPass, conPass) Then Exit Sub

        Dim hashPass = EncryptPass.HashPass(newPass)

        Database.ResetPass(email, hashPass)

        MessageBox.Show("Password has been successfully reset. You may now log in with your new password.", "Password Reset Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Form2.Show() : Me.Hide()
        Forgot.ResetForm()
    End Sub
End Class