Imports System.IO

Public Class Form8
    Private Sub Form8_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label1.Select()
        StudentInfo.InitializeForm()
    End Sub

    Private Sub pcbClose_Click(sender As Object, e As EventArgs) Handles pcbClose.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure want to close the program?", "CLose Program", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then Application.Exit()
    End Sub

    Private Sub ProgDropDown_Click(sender As Object, e As EventArgs) Handles pnlProgDropDown.Click, lblProg.Click, pcbProgDropDown.Click
        StudentInfo.ToggleProgram()
    End Sub

    Private Sub YearLvlDropDown_Click(sender As Object, e As EventArgs) Handles pnlYearLvlDropDown.Click, lblYearLvl.Click, pcbYearLvlDropDown.Click
        StudentInfo.ToggleYearLvl()
    End Sub

    Private Sub TermDropDown_Click(sender As Object, e As EventArgs) Handles pnlTermDropDown.Click, lblTerm.Click, pcbTermDropDown.Click
        StudentInfo.ToggleTerm()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()

    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If Not StudentInfo.IsInputValid Then
            MessageBox.Show("Please enter a valid information.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If Not StudentInfo.IsStatusSelected(rdbReg, rdbIrreg) Then
            MessageBox.Show("Please select a student status: Regular or Irregular.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If Not StudentInfo.IsYearValid Then
            MessageBox.Show("Academic year must be current or future (e.g., 2025 and 2026).", "Invalid Academic Year", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If Not StudentInfo.IsContactValid() Then
            MessageBox.Show("The contact number must be valid and different from the emergency contact number.", "Invalid Contact Number", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim fName = lblFName.Text
        Dim lName = lblLName.Text
        Dim suffix = txtSuffix.Text.ToLower()

        Dim studID = lblStudID.Text
        Dim prog = lblProg.Text
        Dim yearLvl = lblYearLvl.Text
        Dim status = If(rdbReg.Checked, "Regular", "Irregular")
        Dim term = lblTerm.Text
        Dim ay = $"{txtAcadYear1.Text}-{txtAcadYear2.Text}"

        Dim contact = txtContact.Text
        Dim emergency = txtEmergency.Text
        Dim address = txtAddress.Text

        Database.SaveStudentInfo(True, fName, lName, suffix, studID, prog, yearLvl, status, term, ay, contact, emergency, address)

        Dim users = Database.LoadUsers
        Dim user = users.FirstOrDefault(Function(u) u.Name.FirstName.Equals(fName, StringComparison.OrdinalIgnoreCase) AndAlso u.Name.LastName.Equals(lName, StringComparison.OrdinalIgnoreCase))

        If user IsNot Nothing Then
            Dim preSub = Database.AssignSubjects(user)

            If preSub.Count > 0 Then
                Database.ShowPreSub(preSub)
            End If
        End If

        MessageBox.Show("Student profile has been successfully saved.", "Profile Saved", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Student.UpdateUI()

        StudentInfo.ResetForm()

        StudentInfo.ToggleGrades()
    End Sub
End Class