Public Class Form7
    Private Sub Form7_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label1.Select()
        Student.InitializeForm()
    End Sub

    Private Sub pcbClose_Click(sender As Object, e As EventArgs) Handles pcbClose.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure want to close the program?", "CLose Program", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then Application.Exit()
    End Sub

    Private Sub NavDash_Click(sender As Object, e As EventArgs) Handles pnlNavDash.Click, pcbDash.Click, lblDash.Click
        Student.ToggleDash()
    End Sub

    Private Sub btnFillOut_Click(sender As Object, e As EventArgs) Handles btnFillOut.Click
        Form8.ShowDialog()
    End Sub

    Private Sub btnVerifyNow_Click(sender As Object, e As EventArgs) Handles btnVerifyNow.Click
        Form6.ShowDialog()
    End Sub

    Private Sub pcbShowMail_Click(sender As Object, e As EventArgs) Handles pcbShowMail1.Click, pcbShowMail2.Click
        Student.ToggleShowMail()
    End Sub

    Private Sub lnkForgotPass_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkForgotPass.LinkClicked
        Form3.Show() : Hide()
        Student.ResetForm()
    End Sub

    Private Sub NavProf_Click(sender As Object, e As EventArgs) Handles pnlNavProf.Click, pcbProf.Click, lblProf.Click, lnkMoreInfo1.LinkClicked
        Student.ToggleProf()
    End Sub

    Private Sub lnkUpdate1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkUpdate1.LinkClicked
        Form5.Show() : Hide()
        Student.ResetForm()
    End Sub

    Private Sub lnkUpdate_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkUpdate2.LinkClicked, lnkUpdate3.LinkClicked
        Form8.Show() : Me.Hide()
        Student.ResetForm()
    End Sub

    Private Sub NavSched_Click(sender As Object, e As EventArgs) Handles pnlNavSched.Click, pcbSched.Click, lblSched.Click, lnkMoreInfo2.LinkClicked
        Student.ToggleSched()
    End Sub

    Private Sub NavGrade_Click(sender As Object, e As EventArgs) Handles pnlNavGrade.Click, pcbGrade.Click, lblGrade.Click, lnkMoreInfo3.LinkClicked
        Student.ToggleGrades()
    End Sub

    Private Sub lnkSaveCopy_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkSaveCopy.LinkClicked
        Student.SaveCopyToPDF()
    End Sub

    Private Sub NavSettings_Click(sender As Object, e As EventArgs) Handles pnlNavSet.Click, pcbSettings.Click, lblSettings.Click
        Student.ToggleSettings()
    End Sub

    Private Sub NavLogOut_Click(sender As Object, e As EventArgs) Handles pnlNavLog.Click, pcbLogout.Click, lblLogOut.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to log out?", "Log Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then Form1.Show() : Me.Hide()
    End Sub

    Private Sub btnEditAcc_Click(sender As Object, e As EventArgs) Handles btnEditAcc.Click
        Dim email = UserLog.email

        If Not Database.IsEmailVer(email) Then
            MessageBox.Show("Email has not been verified yet. Please verify your email to proceed.", "Email Not Verified", MessageBoxButtons.OK, MessageBoxIcon.Error)

            UserLog.email = email

            Form6.ShowDialog()
            Exit Sub
        End If

        Form5.Show() : Me.Hide()
        Student.ResetForm()
    End Sub

    Private Sub btnUpdateProf_Click(sender As Object, e As EventArgs) Handles btnUpdateProf.Click
        If Not Database.IsProfComp(UserLog.fName, UserLog.lName) Then
            MessageBox.Show("No student profile data found. Please complete your profile to proceed.", "No Data Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)

            Form8.ShowDialog()
            Exit Sub
        End If

        Form8.Show() : Me.Hide()
        Student.ResetForm()
    End Sub

    Private Sub btnChangePass_Click(sender As Object, e As EventArgs) Handles btnChangePass.Click
        Dim email = UserLog.email

        If Not Database.IsEmailVer(email) Then
            MessageBox.Show("Email has not been verified yet. Please verify your email to proceed.", "Email Not Verified", MessageBoxButtons.OK, MessageBoxIcon.Error)

            UserLog.email = email

            Form6.ShowDialog()
            Exit Sub
        End If

        Form4.Show() : Me.Hide()
        Student.ResetForm()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim email = UserLog.email

        If Not Database.IsEmailVer(email) Then
            MessageBox.Show("Email has not been verified yet. Please verify your email to proceed.", "Email Not Verified", MessageBoxButtons.OK, MessageBoxIcon.Error)

            UserLog.email = email

            Form6.ShowDialog()
            Exit Sub
        End If

        OTPMailer.SendOTP(email, AddressOf OTPMailer.AccountDeletion)

        Form9.Show() : Me.Hide()
        Student.ResetForm()
    End Sub
End Class