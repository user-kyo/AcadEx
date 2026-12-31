Public Class Form9
    Private Sub Form9_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label1.Select()
        Delete.InitializeForm()
    End Sub

    Private Sub pcbClose_Click(sender As Object, e As EventArgs) Handles pcbClose.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure want to close the program?", "CLose Program", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then Application.Exit()
    End Sub

    Private Sub lnkResend_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkResend.LinkClicked
        OTPMailer.SendOTP(UserLog.email, AddressOf OTPMailer.AccountDeletion)
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel1.Click, btnCancel2.Click
        Select Case UserLog.role
            Case "Student"
                Form7.Show() : Me.Hide()
            Case "Teacher"

        End Select

        Delete.ResetForm()
    End Sub

    Private Sub btnVerify_Click(sender As Object, e As EventArgs) Handles btnVerify.Click
        If Not Delete.IsInputValid Then
            MessageBox.Show("Please enter a valid code.", "Invalid Code", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim code = txtCode.Text

        If Not OTPMailer.VerifyOTP(code) Then Exit Sub

        Student.UpdateUI()

        ToggleDelete2()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Database.DeleteAcc(UserLog.user)

        Form1.Show() : Me.Hide()
        Delete.ResetForm()
    End Sub
End Class