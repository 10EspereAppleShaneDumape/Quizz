Imports QuizSystem.Models

Public Class RegistrationForm
        Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
            ' Validate inputs
            If String.IsNullOrWhiteSpace(txtFirstName.Text) Or
           String.IsNullOrWhiteSpace(txtLastName.Text) Or
           String.IsNullOrWhiteSpace(txtEmail.Text) Or
           String.IsNullOrWhiteSpace(txtPhone.Text) Or
           String.IsNullOrWhiteSpace(txtPassword.Text) Or
           String.IsNullOrWhiteSpace(txtConfirmPassword.Text) Or
           cboGender.SelectedIndex = -1 Then
                MessageBox.Show("Please fill in all fields!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Validate date of birth
            If dtpDateOfBirth.Value >= DateTime.Now Then
                MessageBox.Show("Please enter a valid date of birth!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Validate password match
            If txtPassword.Text <> txtConfirmPassword.Text Then
                MessageBox.Show("Passwords do not match!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Validate email format
            If Not txtEmail.Text.Contains("@") Then
                MessageBox.Show("Please enter a valid email address!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Save user data
            Dim user As New User With {
            .FirstName = txtFirstName.Text,
            .LastName = txtLastName.Text,
            .Email = txtEmail.Text,
            .Phone = txtPhone.Text,
            .DateOfBirth = dtpDateOfBirth.Value,
            .Gender = cboGender.SelectedItem.ToString(),
            .Password = txtPassword.Text
        }

            UserManager.AddUser(user)

            MessageBox.Show("Registration successful! You can now login.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' Open login form
        Dim LoginForm As New LoginForm()
        LoginForm.Show()

    End Sub

        Private Sub RegistrationForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            ' Initialize gender combo box
            cboGender.Items.AddRange(New String() {"Male", "Female", "Other"})
            dtpDateOfBirth.Format = DateTimePickerFormat.Custom
            dtpDateOfBirth.CustomFormat = "MM/dd/yyyy"

            ' Set password char
            txtPassword.UseSystemPasswordChar = True
            txtConfirmPassword.UseSystemPasswordChar = True
        End Sub

        Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Dim LoginForm As New LoginForm()
        LoginForm.Show()
        Me.Close()

    End Sub
    End Class

