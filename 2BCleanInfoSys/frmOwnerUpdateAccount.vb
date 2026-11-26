Imports MySql.Data.MySqlClient
Imports System.Net.Mail
Imports System.Net
Imports System.Text.RegularExpressions

Public Class frmOwnerUpdateAccount

    Public SelectedUsername As String = String.Empty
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
    Private Sub frmOwnerUpdateAccount_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If String.IsNullOrEmpty(SelectedUsername) Then
            MessageBox.Show("Please select a staff record first before updating.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.Close()
            Return
        End If
        LoadAccountDetails()
    End Sub

    ' 🔍 Load account details
    Private Sub LoadAccountDetails()
        Using conn As New MySqlConnection(connStr)
            Try
                conn.Open()
                Dim query As String = "
                    SELECT ua.Username, ui.FullName, ui.ContactNumber, ui.Email, ui.Address, ua.AccStatus
                    FROM tbl_user_auth ua
                    INNER JOIN tbl_user_info ui ON ua.UserInfoID = ui.UserInfoID
                    WHERE ua.Username = @Username;"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Username", SelectedUsername)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            txtUsername.Text = reader("Username").ToString()
                            txtFullName.Text = reader("FullName").ToString()
                            txtContactNo.Text = reader("ContactNumber").ToString()
                            txtEmail.Text = reader("Email").ToString()
                            txtAddress.Text = reader("Address").ToString()
                            cmbStatus.Text = reader("AccStatus").ToString()
                        End If
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Error loading account: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    ' ✉️ Send email to OLD email, show NEW email
    Private Sub SendAccountUpdatedEmail(oldEmail As String, newEmail As String, staffName As String, username As String, newStatus As String, contactNo As String, address As String)
        ' ❗No Try-Catch here — let exception bubble up for rollback
        Dim smtp As New SmtpClient("smtp.gmail.com")
        smtp.Port = 587
        smtp.Credentials = New NetworkCredential("meinvwfjewn1@gmail.com", "mozn qgar jekp tgzs") ' Gmail App Password
        smtp.EnableSsl = True

        Dim mail As New MailMessage()
        mail.From = New MailAddress("meinvwfjewn1@gmail.com", "2B Clean Laundry Management")
        mail.To.Add(oldEmail)
        mail.Subject = "Account Update Notice — 2B Clean Laundry Management System"

        Dim dateNow As String = DateTime.Now.ToString("MMMM dd, yyyy hh:mm tt")

        mail.Body =
            "Hello " & staffName & "," & vbCrLf & vbCrLf &
            "This email confirms that your staff account details for the 𝟮𝗕 𝗖𝗹𝗲𝗮𝗻 𝗟𝗮𝘂𝗻𝗱𝗿𝘆 𝗠𝗮𝗻𝗮𝗴𝗲𝗺𝗲𝗻𝘁 𝗦𝘆𝘀𝘁𝗲𝗺 have been updated by the Owner/Administrator on " & dateNow & "." & vbCrLf & vbCrLf &
            "Please review the revised account information below:" & vbCrLf & vbCrLf &
            "👤 𝗨𝗽𝗱𝗮𝘁𝗲𝗱 𝗔𝗰𝗰𝗼𝘂𝗻𝘁 𝗖𝗿𝗲𝗱𝗲𝗻𝘁𝗶𝗮𝗹𝘀" & vbCrLf &
            "• Username: " & username & vbCrLf &
            "• Email: " & newEmail & vbCrLf &
            "• Account Status: " & newStatus & vbCrLf & vbCrLf &
            "📞 𝗨𝗽𝗱𝗮𝘁𝗲𝗱 𝗖𝗼𝗻𝘁𝗮𝗰𝘁 𝗜𝗻𝗳𝗼𝗿𝗺𝗮𝘁𝗶𝗼𝗻" & vbCrLf &
            "• Full Name: " & staffName & vbCrLf &
            "• Contact #: " & contactNo & vbCrLf &
            "• Address: " & address & vbCrLf & vbCrLf &
            "🚨 𝗔𝗰𝘁𝗶𝗼𝗻 𝗥𝗲𝗾𝘂𝗶𝗿𝗲𝗱:" & vbCrLf &
            "If any of these changes are incorrect, or if you did not authorize them, please contact the system administrator immediately." & vbCrLf & vbCrLf &
            "𝗡𝗼𝘁𝗲: If your password was reset during this update, you should receive a separate email containing your new temporary password." & vbCrLf & vbCrLf &
            "Thank you," & vbCrLf &
            "— 2B Clean Laundry Management Team"

        mail.IsBodyHtml = False
        smtp.Send(mail)
    End Sub

    ' 💾 Update button
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        ' ✅ Validation checks
        If String.IsNullOrWhiteSpace(txtUsername.Text) OrElse
       String.IsNullOrWhiteSpace(txtFullName.Text) OrElse
       String.IsNullOrWhiteSpace(txtContactNo.Text) OrElse
       String.IsNullOrWhiteSpace(txtEmail.Text) OrElse
       String.IsNullOrWhiteSpace(txtAddress.Text) OrElse
       String.IsNullOrWhiteSpace(cmbStatus.Text) Then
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

        ' 🧾 Get old email
        Dim oldEmail As String = ""
        Using conn As New MySqlConnection(connStr)
            conn.Open()
            Using cmdOld As New MySqlCommand("
            SELECT ui.Email FROM tbl_user_info ui
            INNER JOIN tbl_user_auth ua ON ui.UserInfoID = ua.UserInfoID
            WHERE ua.Username=@Username;", conn)
                cmdOld.Parameters.AddWithValue("@Username", SelectedUsername)
                oldEmail = Convert.ToString(cmdOld.ExecuteScalar())
            End Using
        End Using

        ' 🧾 Duplicate checks
        Using conn As New MySqlConnection(connStr)
            conn.Open()

            Dim duplicateQuery As String = "
            SELECT 
                SUM(CASE WHEN ua.Username=@Username AND ua.Username<>@OldUsername THEN 1 ELSE 0 END) AS UsernameDup,
                SUM(CASE WHEN ui.FullName=@FullName AND ua.Username<>@OldUsername THEN 1 ELSE 0 END) AS FullNameDup,
                SUM(CASE WHEN ui.Email=@Email AND ua.Username<>@OldUsername THEN 1 ELSE 0 END) AS EmailDup
            FROM tbl_user_auth ua
            INNER JOIN tbl_user_info ui ON ua.UserInfoID = ui.UserInfoID;"

            Using cmdCheck As New MySqlCommand(duplicateQuery, conn)
                cmdCheck.Parameters.AddWithValue("@Username", txtUsername.Text)
                cmdCheck.Parameters.AddWithValue("@FullName", txtFullName.Text)
                cmdCheck.Parameters.AddWithValue("@Email", txtEmail.Text)
                cmdCheck.Parameters.AddWithValue("@OldUsername", SelectedUsername)

                Using reader As MySqlDataReader = cmdCheck.ExecuteReader()
                    If reader.Read() Then
                        If Convert.ToInt32(reader("UsernameDup")) > 0 Then
                            MessageBox.Show("The username '" & txtUsername.Text & "' is already taken.", "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Return
                        End If
                        If Convert.ToInt32(reader("FullNameDup")) > 0 Then
                            MessageBox.Show("The full name '" & txtFullName.Text & "' already exists.", "Duplicate Full Name", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Return
                        End If
                        If Convert.ToInt32(reader("EmailDup")) > 0 Then
                            MessageBox.Show("The email '" & txtEmail.Text & "' is already used.", "Duplicate Email", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Return
                        End If
                    End If
                End Using
            End Using
        End Using

        ' ✅ Proceed with update transaction
        Using conn As New MySqlConnection(connStr)
            conn.Open()
            Dim transaction = conn.BeginTransaction()
            Try
                ' Get UserInfoID
                Dim userInfoID As Integer
                Using cmdGet As New MySqlCommand("SELECT UserInfoID FROM tbl_user_auth WHERE Username=@Username;", conn, transaction)
                    cmdGet.Parameters.AddWithValue("@Username", SelectedUsername)
                    userInfoID = Convert.ToInt32(cmdGet.ExecuteScalar())
                End Using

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

                ' Update tbl_user_auth
                Using cmdAuth As New MySqlCommand("
                UPDATE tbl_user_auth 
                SET Username=@Username, AccStatus=@AccStatus 
                WHERE UserInfoID=@UserInfoID;", conn, transaction)
                    cmdAuth.Parameters.AddWithValue("@Username", txtUsername.Text)
                    cmdAuth.Parameters.AddWithValue("@AccStatus", cmbStatus.Text)
                    cmdAuth.Parameters.AddWithValue("@UserInfoID", userInfoID)
                    cmdAuth.ExecuteNonQuery()
                End Using

                ' ✉️ Try send email — rollback if it fails
                Try
                    SendAccountUpdatedEmail(
                    oldEmail,
                    txtEmail.Text,
                    txtFullName.Text,
                    txtUsername.Text,
                    cmbStatus.Text,
                    txtContactNo.Text,
                    txtAddress.Text
                )

                    ' 🧾 Insert log entry (AFTER successful email)
                    Using cmdLog As New MySqlCommand("
                    INSERT INTO tbl_account_creation_logs (CreatorID, CreateeID, ActionType)
                    VALUES (@CreatorID, @CreateeID, 'UPDATE');", conn, transaction)
                        cmdLog.Parameters.AddWithValue("@CreatorID", Login.LoggedInUserId)
                        cmdLog.Parameters.AddWithValue("@CreateeID", userInfoID)
                        cmdLog.ExecuteNonQuery()
                    End Using

                    ' ✅ Commit if email and logging succeed
                    transaction.Commit()
                    MessageBox.Show("✅ Staff account updated successfully! Notification email sent.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Catch mailEx As Exception
                    transaction.Rollback()
                    MessageBox.Show("❌ Update cancelled. Failed to send email: " & mailEx.Message, "Email Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End Try

                ' 🔄 Refresh list
                Dim parentForm = Application.OpenForms().OfType(Of frmOwnerStaffManagement).FirstOrDefault()
                If parentForm IsNot Nothing Then
                    parentForm.LoadStaffAccounts()
                End If

                Me.Close()

            Catch ex As Exception
                transaction.Rollback()
                MessageBox.Show("❌ Error updating account: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

End Class