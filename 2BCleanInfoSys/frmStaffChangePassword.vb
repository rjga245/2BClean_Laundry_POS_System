Imports MySql.Data.MySqlClient
Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.RegularExpressions ' Included for potential password policy checks

Public Class frmStaffChangePassword

    Private ReadOnly connStr As String = "Server=localhost;Database=db_2bcleanlaundry;Uid=root;Pwd=;"

    ' 🔑 Hash password using SHA256 (copied from your owner form)
    Private Function HashPassword(password As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = sha256.ComputeHash(Encoding.UTF8.GetBytes(password))
            Dim builder As New StringBuilder()
            For Each b In bytes
                builder.Append(b.ToString("x2"))
            Next
            Return builder.ToString()
        End Using
    End Function

    ' 🔄 Generate random secure password (letters, numbers, specials) - Not used for changing, but good to keep
    Private Function GenerateRandomPassword(length As Integer) As String
        Const chars As String = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789@$!%*?&"
        Dim random As New Random()
        Dim result As New StringBuilder()
        For i As Integer = 1 To length
            result.Append(chars(random.Next(chars.Length)))
        Next
        Return result.ToString()
    End Function

    ' 🔍 Step 1: Check Current Password against Database Hash
    Private Function VerifyCurrentPassword(currentPassword As String) As Boolean
        Dim loggedInUsername As String = Login.LoggedInUsername
        If String.IsNullOrEmpty(loggedInUsername) Then Return False

        Dim success As Boolean = False
        Dim currentPasswordHash As String = HashPassword(currentPassword)

        Using conn As New MySqlConnection(connStr)
            Try
                conn.Open()
                Dim query As String = "SELECT COUNT(*) FROM tbl_user_auth WHERE Username = @Username AND PasswordHash = @PasswordHash;"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Username", loggedInUsername)
                    cmd.Parameters.AddWithValue("@PasswordHash", currentPasswordHash)

                    If Convert.ToInt32(cmd.ExecuteScalar()) > 0 Then
                        success = True
                    End If
                End Using
            Catch ex As Exception
                MessageBox.Show("Database error during password verification: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using

        Return success
    End Function

    ' 💾 Step 3: Update Password in Database
    Private Function UpdateNewPassword(newPassword As String) As Boolean
        Dim loggedInUsername As String = Login.LoggedInUsername
        If String.IsNullOrEmpty(loggedInUsername) Then Return False

        Dim newPasswordHash As String = HashPassword(newPassword)

        Using conn As New MySqlConnection(connStr)
            Try
                conn.Open()
                Dim query As String = "UPDATE tbl_user_auth SET PasswordHash = @NewPasswordHash WHERE Username = @Username;"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@NewPasswordHash", newPasswordHash)
                    cmd.Parameters.AddWithValue("@Username", loggedInUsername)

                    Return cmd.ExecuteNonQuery() > 0 ' Returns True if at least one row was affected
                End Using
            Catch ex As Exception
                MessageBox.Show("Database error during password update: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            End Try
        End Using
    End Function

    ' 🔒 Password Change Logic
    Private Sub btnConfirm_Click(sender As Object, e As EventArgs) Handles btnConfirm.Click

        ' 1. Basic Empty Checks
        If String.IsNullOrWhiteSpace(txtCurrentPassword.Text) OrElse
           String.IsNullOrWhiteSpace(txtNewPassword.Text) OrElse
           String.IsNullOrWhiteSpace(txtConfirmPassword.Text) Then
            MessageBox.Show("All password fields must be filled.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' 2. Check New Password vs. Confirmation
        If txtNewPassword.Text <> txtConfirmPassword.Text Then
            MessageBox.Show("New password and confirmation password do not match.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Optional: Check if new password is too short (simple example)
        If txtNewPassword.Text.Length < 8 Then
            MessageBox.Show("New password must be at least 8 characters long.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Optional: Prevent using the same password
        If txtCurrentPassword.Text = txtNewPassword.Text Then
            MessageBox.Show("The new password cannot be the same as the current password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' 3. Verify Current Password against database
        If Not VerifyCurrentPassword(txtCurrentPassword.Text) Then
            MessageBox.Show("The current password you entered is incorrect.", "Authentication Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ' Clear the current password field for security
            txtCurrentPassword.Clear()
            Return
        End If

        ' 4. Update Password
        If UpdateNewPassword(txtNewPassword.Text) Then
            MessageBox.Show("✅ Password changed successfully! Please remember your new password.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Clear all fields and close
            txtCurrentPassword.Clear()
            txtNewPassword.Clear()
            txtConfirmPassword.Clear()
            Me.Close()
        Else
            MessageBox.Show("❌ Failed to update password due to a database error. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    ' --- Empty handlers left as per original ---
    Private Sub txtConfirmPassword_TextChanged(sender As Object, e As EventArgs) Handles txtConfirmPassword.TextChanged
    End Sub

    Private Sub txtNewPassword_TextChanged(sender As Object, e As EventArgs) Handles txtNewPassword.TextChanged
    End Sub

    Private Sub txtCurrentPassword_TextChanged(sender As Object, e As EventArgs) Handles txtCurrentPassword.TextChanged
    End Sub
End Class