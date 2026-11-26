Imports MySql.Data.MySqlClient
Imports System.Text.RegularExpressions
' Imports for email/network are not needed for staff self-update
' Imports System.Net.Mail
' Imports System.Net 

Public Class frmStaffUpdateAccount

    Private ReadOnly connStr As String = "Server=localhost;Database=db_2bcleanlaundry;Uid=root;Pwd=;"

    ' ✅ Validate email domain
    Private Function IsValidEmail(email As String) As Boolean
        Dim pattern As String = "^[\w\.-]+@(gmail\.com|hotmail\.com|yahoo\.com|outlook\.com)$"
        Return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase)
    End Function

    ' ✅ Validate contact number (11 digits only)
    Private Function IsValidContactNumber(number As String) As Boolean
        Return Regex.IsMatch(number, "^\d{11}$")
    End Function

    ' 📋 Load form
    Private Sub frmStaffUpdateAccount_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If String.IsNullOrEmpty(Login.LoggedInUsername) Then
            MessageBox.Show("Login session expired. Please log in again.", "Session Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
            Return
        End If
        ' NOTE: Ensure txtUsername and cmbStatus are ReadOnly or Hidden in the designer.
        LoadAccountDetails()
    End Sub

    ' 🔍 Load OWN account details
    Private Sub LoadAccountDetails()
        Using conn As New MySqlConnection(connStr)
            Try
                conn.Open()
                ' Query to fetch details using the logged-in username
                Dim query As String = "
                    SELECT ua.Username, ui.FullName, ui.ContactNumber, ui.Email, ui.Address, ua.AccStatus, ui.UserInfoID
                    FROM tbl_user_auth ua
                    INNER JOIN tbl_user_info ui ON ua.UserInfoID = ui.UserInfoID
                    WHERE ua.Username = @Username;"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Username", Login.LoggedInUsername)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            txtUsername.Text = reader("Username").ToString()
                            txtFullName.Text = reader("FullName").ToString()
                            txtContactNo.Text = reader("ContactNumber").ToString()
                            txtEmail.Text = reader("Email").ToString()
                            txtAddress.Text = reader("Address").ToString()
                            ' This field is only for display/read-only access by the staff member
                            ' Assuming you still want to display it in a ComboBox or TextBox named cmbStatus
                            If Me.Controls.ContainsKey("cmbStatus") Then
                                Me.Controls("cmbStatus").Text = reader("AccStatus").ToString()
                            End If
                            ' Store UserInfoID for the update query
                            Me.Tag = reader("UserInfoID").ToString()
                        End If
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Error loading account: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    ' 💾 Update button
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        ' Check required fields
        If String.IsNullOrWhiteSpace(txtFullName.Text) OrElse
           String.IsNullOrWhiteSpace(txtContactNo.Text) OrElse
           String.IsNullOrWhiteSpace(txtEmail.Text) OrElse
           String.IsNullOrWhiteSpace(txtAddress.Text) Then
            MessageBox.Show("Please fill in all fields before updating.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not IsValidContactNumber(txtContactNo.Text) Then
            MessageBox.Show("Contact number must be exactly 11 digits.", "Invalid Contact", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not IsValidEmail(txtEmail.Text) Then
            MessageBox.Show("Please enter a valid email (e.g., @gmail.com, @hotmail.com, @yahoo.com, @outlook.com).", "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Check if we successfully loaded the UserInfoID
        If Me.Tag Is Nothing OrElse Not IsNumeric(Me.Tag) Then
            MessageBox.Show("Error: User ID could not be retrieved. Please reload the form.", "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim userInfoID As Integer = Convert.ToInt32(Me.Tag)

        ' 🧾 Duplicate check for Email only (must ensure new email is not used by any OTHER user)
        Using conn As New MySqlConnection(connStr)
            Try
                conn.Open()

                ' Check if the new email is already used by a DIFFERENT account
                Dim emailCheckQuery As String = "
                    SELECT COUNT(*) 
                    FROM tbl_user_info 
                    WHERE Email = @Email AND UserInfoID <> @UserInfoID;"

                Using cmdCheck As New MySqlCommand(emailCheckQuery, conn)
                    cmdCheck.Parameters.AddWithValue("@Email", txtEmail.Text)
                    cmdCheck.Parameters.AddWithValue("@UserInfoID", userInfoID) ' Exclude own account

                    If Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0 Then
                        MessageBox.Show("The email '" & txtEmail.Text & "' is already used by another user.", "Duplicate Email", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End Using

            Catch ex As Exception
                MessageBox.Show("Error during duplicate check: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End Try
        End Using

        ' ✅ Proceed with update transaction for tbl_user_info only
        Using conn As New MySqlConnection(connStr)
            conn.Open()
            Dim transaction = conn.BeginTransaction()

            Try
                ' Update tbl_user_info
                Using cmdInfo As New MySqlCommand("
                    UPDATE tbl_user_info 
                    SET FullName=@FullName, ContactNumber=@ContactNumber, Email=@Email, Address=@Address 
                    WHERE UserInfoID=@UserInfoID;", conn, transaction)

                    cmdInfo.Parameters.AddWithValue("@FullName", txtFullName.Text)
                    cmdInfo.Parameters.AddWithValue("@ContactNumber", txtContactNo.Text)
                    cmdInfo.Parameters.AddWithValue("@Email", txtEmail.Text)
                    cmdInfo.Parameters.AddWithValue("@Address", txtAddress.Text)
                    cmdInfo.Parameters.AddWithValue("@UserInfoID", userInfoID)
                    cmdInfo.ExecuteNonQuery()
                End Using

                ' Note: tbl_user_auth is NOT updated (Username, AccStatus remain unchanged)

                ' ✅ Commit changes
                transaction.Commit()
                MessageBox.Show("✅ Your account details have been updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Me.Close()

            Catch ex As Exception
                transaction.Rollback()
                MessageBox.Show("❌ Error updating account: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

End Class