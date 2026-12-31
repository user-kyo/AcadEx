Public Class Form6
    Private Sub Form6_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label1.Select()
        Verify.InitializeForm()
    End Sub

    Private Sub pcbClose_Click(sender As Object, e As EventArgs) Handles pcbClose.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure want to close the program?", "CLose Program", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then Application.Exit()
    End Sub

    Private Sub btnSkip_Click(sender As Object, e As EventArgs) Handles btnSkip.Click
        Me.Close()
    End Sub

    Private Sub btnVerifyNow_Click(sender As Object, e As EventArgs) Handles btnVerifyNow.Click
        OTPMailer.SendOTP(UserLog.email, AddressOf OTPMailer.VerifyEmail)

        Verify.ToggleVerify()
    End Sub

    Private Sub pcbShowMail_Click(sender As Object, e As EventArgs) Handles pcbShowMail.Click
        Verify.ToggleShowMail()
    End Sub

    Private Sub lnkResend_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkResend.LinkClicked
        OTPMailer.SendOTP(UserLog.email, AddressOf OTPMailer.ResetPass)
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub

    Private Sub btnVerify_Click(sender As Object, e As EventArgs) Handles btnVerify.Click
        If Not Verify.IsInputValid Then
            MessageBox.Show("Please enter a valid code.", "Invalid Code", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim email = UserLog.email
        Dim code = txtCode.Text

        If Not OTPMailer.VerifyOTP(code) Then Exit Sub

        Database.VerifyEmail(UserLog.email)

        Student.UpdateUI()

        Form2.Show() : Me.Hide()
        Verify.ResetForm()
    End Sub

    Private Sub pnlVerify2_Paint(sender As Object, e As PaintEventArgs) Handles pnlVerify2.Paint

    End Sub
End Class