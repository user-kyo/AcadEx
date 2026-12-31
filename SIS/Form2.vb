Public Class Form2
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label1.Select()
        Login.InitializeForm()
    End Sub

    Private Sub pcbClose_Click(sender As Object, e As EventArgs) Handles pcbClose.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure want to close the program?", "CLose Program", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then Application.Exit()
    End Sub

    Private Sub pcbShowPass_Click(sender As Object, e As EventArgs) Handles pcbShowPass.Click
        Login.ToggleShowPass(txtPass, pcbShowPass)
    End Sub

    Private Sub lnkForgotPass_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkForgotPass.LinkClicked
        Form4.Show() : Me.Hide()
        Login.ResetForm()
    End Sub

    Private Sub btnSignIn_Click(sender As Object, e As EventArgs) Handles btnSignIn.Click
        Dim input = txtUser.Text
        Dim pass = txtPass.Text

        If Not Login.IsInputValid OrElse Not Database.VerifyUser(input, pass) Then
            MessageBox.Show("Invalid username/email or password. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If Not Database.IsAccAct(input) Then
            MessageBox.Show("Your account is not yet activated. Please contact support or wait for approval.", "Account Inactive", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim info = Database.GetUserInfo(input)
        UserLog.user = info.user

        UserLog.FetchData(info.user)

        MessageBox.Show($"Login successful. Welcome, {input}!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Select Case UserLog.role
            Case "Student"
                Form7.Show() : Me.Hide()
            Case "Teacher"
                ' teacher form
            Case "Admin"
                ' admin form
        End Select

        Login.ResetForm()
    End Sub

    Private Sub lnkSignUp_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkSignUp.LinkClicked
        Form3.Show() : Me.Hide()
        Login.ResetForm()
    End Sub
End Class