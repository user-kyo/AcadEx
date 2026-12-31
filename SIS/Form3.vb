Public Class Form3
    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label1.Select()
        Create.InitializeForm()
    End Sub

    Private Sub pcbClose_Click(sender As Object, e As EventArgs) Handles pcbClose1.Click, pcbClose2.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure want to close the program?", "CLose Program", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then Application.Exit()
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        Dim fName = txtFName.Text
        Dim mName = txtMName.Text
        Dim lName = txtLName.Text

        If Not Create.IsNameValid() Then
            MessageBox.Show("Please enter a valid name.", "Invalid Name", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If Database.IsNameTaken(fName, mName, lName) Then
            MessageBox.Show("An account with this name already exists. Please enter a different name.", "Name Already Registered", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Create.ToggleAcc()
    End Sub

    Private Sub lnkSignIn_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkSignIn1.LinkClicked, lnkSignIn2.LinkClicked
        Form2.Show() : Me.Hide()
        Create.ResetForm()
    End Sub

    Private Sub pcbShowPass_Click(sender As Object, e As EventArgs) Handles pcbShowPass.Click
        Create.ToggleShowPass(txtPass, txtConPass, pcbShowPass)
    End Sub

    Private Sub lnkTnC_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkTnC.LinkClicked
        Create.ToggleTnC()
    End Sub

    Private Sub lnkPP_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkPP.LinkClicked
        Create.TogglePP()
    End Sub

    Private Sub lnkEmail_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkTnCEmail.LinkClicked, lnlPPEmail.LinkClicked
        Process.Start(New ProcessStartInfo("https://mail.google.com/mail/?view=cm&fs=1&to=acadexperience.team@gmail.com") With {.UseShellExecute = True})
    End Sub

    Private Sub pcbBack_Click(sender As Object, e As EventArgs) Handles pcbTnCBack.Click, pcbPPBack.Click
        Create.ToggleAcc()
    End Sub

    Private Sub btnSignUp_Click(sender As Object, e As EventArgs) Handles btnSignUp.Click
        Dim user = txtUser.Text
        Dim pass = txtPass.Text
        Dim conPass = txtConPass.Text
        Dim email = txtEmail.Text

        If Not Create.IsInputValid Then
            MessageBox.Show("Please enter a valid information.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If Not Input.IsUserValid(user) Then Exit Sub
        If Database.IsUserTaken(user) Then
            MessageBox.Show("Username is already taken. Please choose a different one", "Username Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If Not Input.IsEmailValid(email) Then Exit Sub
        If Database.IsEmailTaken(email) Then
            MessageBox.Show("An account with this email address already exits. Please use another email", "Email Already Registereed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If Not Input.IsPassValid(pass) Then Exit Sub
        If Not Input.IsPassMatch(pass, conPass) Then Exit Sub

        If Not Create.IsRoleSelected(rdbStud, rdbTeach) Then
            MessageBox.Show("Please select a role", "Role Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If Not Create.IsAgree(chkAgree) Then
            MessageBox.Show("You must agree to the Terms and Conditions and Privacy Policy.", "Agreement Required", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim role = If(rdbStud.Checked, "Student", "Teacher")

        Dim accId = Database.GetNextID(role)
        Dim hashPass = EncryptPass.HashPass(pass)
        Dim isAccAct = If(rdbStud.Checked, True, False)

        Dim fName = Database.Capitalize(txtFName.Text)
        Dim mName = Database.Capitalize(txtMName.Text)
        Dim lName = Database.Capitalize(txtLName.Text)

        Dim newUser As New User With {
            .Account = New AccountInfo() With {
                .AccountID = accId,
                .Username = user,
                .Password = hashPass,
                .Email = email,
                .IsEmailVerified = False,
                .Role = role,
                .IsAccountActivated = isAccAct
            },
            .Name = New NameInfo() With {
                .FirstName = fName,
                .MiddleName = mName,
                .LastName = lName,
                .Suffix = ""
            },
            .Profile = New ProfileInfo() With {
                .IsProfileComplete = False,
                .StudentID = "",
                .Program = "",
                .YearLevel = "",
                .Status = "",
                .Term = "",
                .AcademicYear = ""
            },
            .Grades = New GradesInfo() With {
                .Subjects = New List(Of SubjectGrade)()
            },
            .Contacts = New ContactsInfo() With {
                .ContactNumber = "",
                .EmergencyContact = "",
                .Address = ""
            }
        }

        Database.AddNewUser(newUser)

        Select Case role
            Case "Student"
                UserLog.email = email

                Form6.ShowDialog()
                MessageBox.Show("Your account has been successfully created and registered. You may now proceed to log in.", "Registration Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Form2.Show() : Me.Hide()
                Login.ResetForm()
            Case "Teacher"
                Create.ToggleNotice()
        End Select
    End Sub

    Private Sub lnkCreateBack_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkCreateBack.LinkClicked
        Create.ToggleName()
    End Sub
End Class