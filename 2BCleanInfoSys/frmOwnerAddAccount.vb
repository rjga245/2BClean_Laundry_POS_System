Imports MySql.Data.MySqlClient
Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Net
Imports System.Net.Mail

Public Class frmOwnerAddAccount

    ' 🔑 Hash password using SHA256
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

    ' 🔄 Generate random secure password (letters, numbers, specials)
    Private Function GenerateRandomPassword(length As Integer) As String
        Const chars As String = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789@$!%*?&"
        Dim random As New Random()
        Dim result As New StringBuilder()
        For i As Integer = 1 To length
            result.Append(chars(random.Next(chars.Length)))
        Next
        Return result.ToString()
    End Function

    ' 🧩 Validate email domain (gmail, hotmail, yahoo, outlook)
    Private Function IsValidEmail(email As String) As Boolean
        Dim pattern As String = "^[\w\.-]+@(gmail\.com|hotmail\.com|yahoo\.com|outlook\.com)$"
        Return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase)
    End Function

    ' 🧩 Validate contact number: 11 digits only
    Private Function IsValidContactNumber(number As String) As Boolean
        Return Regex.IsMatch(number, "^\d{11}$")
    End Function

    ' 🧩 Check if username or fullname already exists
    Private Function ExistsInDatabase(conn As MySqlConnection, field As String, value As String, table As String) As Boolean
        Dim query As String = $"SELECT COUNT(*) FROM {table} WHERE {field} = @value"
        Using cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@value", value)
            Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
        End Using
    End Function

    ' ✉️ Send Email Notification with credentials
    Private Sub SendAccountCreatedEmail(staffEmail As String, staffName As String, username As String, password As String)
        Dim smtp As New SmtpClient("smtp.gmail.com")
        smtp.Port = 587
        smtp.Credentials = New NetworkCredential("meinvwfjewn1@gmail.com", "mozn qgar jekp tgzs") ' 🔒 Gmail App Password
        smtp.EnableSsl = True

        Dim mail As New MailMessage()
        mail.From = New MailAddress("meinvwfjewn1@gmail.com", "2B Clean Laundry Management")
        mail.To.Add(staffEmail)
        mail.Subject = "Welcome to 2B Clean Laundry — Your Staff Account Details"

        mail.Body =
        "Hello " & staffName & "," & vbCrLf & vbCrLf &
        "We’re happy to inform you that your staff account for 𝟮𝗕 𝗖𝗹𝗲𝗮𝗻 𝗟𝗮𝘂𝗻𝗱𝗿𝘆 𝗠𝗮𝗻𝗮𝗴𝗲𝗺𝗲𝗻𝘁 𝗦𝘆𝘀𝘁𝗲𝗺 has been successfully created." & vbCrLf & vbCrLf &
        "🧾 𝗔𝗰𝗰𝗼𝘂𝗻𝘁 𝗜𝗻𝗳𝗼𝗿𝗺𝗮𝘁𝗶𝗼𝗻:" & vbCrLf &
        "👤 Username: " & username & vbCrLf &
        "🔑 Password: " & password & vbCrLf & vbCrLf &
        "You can now log in to the system using your credentials. For your security, please change your password after your first login." & vbCrLf & vbCrLf &
        "If you encounter any issues signing in, feel free to contact the system administrator." & vbCrLf & vbCrLf &
        "Welcome aboard!" & vbCrLf &
        "— 2B Clean Laundry Management Team"

        mail.IsBodyHtml = False
        smtp.Send(mail)
    End Sub


    Private Sub btnCreate_Click(sender As Object, e As EventArgs) Handles btnCreate.Click
        ' ✅ 1. Basic empty check
        If String.IsNullOrWhiteSpace(txtFullName.Text) OrElse
       String.IsNullOrWhiteSpace(txtContactNo.Text) OrElse
       String.IsNullOrWhiteSpace(txtEmail.Text) OrElse
       String.IsNullOrWhiteSpace(txtAddress.Text) OrElse
       String.IsNullOrWhiteSpace(txtUsername.Text) Then
            MessageBox.Show("Please fill in all fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' ✅ 2. Field-specific validation
        If Not IsValidContactNumber(txtContactNo.Text) Then
            MessageBox.Show("Contact number must be exactly 11 digits.", "Invalid Contact", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not IsValidEmail(txtEmail.Text) Then
            MessageBox.Show("Please enter a valid email (e.g., @gmail.com, @hotmail.com, @yahoo.com, @outlook.com).", "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' ✅ 3. Database connection and duplicate check
        Dim connStr As String = "Server=localhost;Database=db_2bcleanlaundry;Uid=root;Pwd=;"
        Using conn As New MySqlConnection(connStr)
            conn.Open()

            ' Check duplicate FullName
            If ExistsInDatabase(conn, "FullName", txtFullName.Text, "tbl_user_info") Then
                MessageBox.Show("Full name already exists. Please use another.", "Duplicate FullName", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Check duplicate Email
            If ExistsInDatabase(conn, "Email", txtEmail.Text, "tbl_user_info") Then
                MessageBox.Show("Email already exists. Please use another.", "Duplicate Email", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Check duplicate Username
            If ExistsInDatabase(conn, "Username", txtUsername.Text, "tbl_user_auth") Then
                MessageBox.Show("Username already exists. Please choose another.", "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' ✅ 4. Begin Transaction
            Dim transaction As MySqlTransaction = conn.BeginTransaction()
            Try
                ' 🔒 Generate secure random password
                Dim generatedPassword As String = GenerateRandomPassword(10)

                ' 🧩 Step 1: Insert into tbl_user_info
                Dim query1 As String = "
                INSERT INTO tbl_user_info (FullName, ContactNumber, Email, Address, CreatedAt)
                VALUES (@FullName, @ContactNumber, @Email, @Address, NOW());
                SELECT LAST_INSERT_ID();"
                Dim cmd1 As New MySqlCommand(query1, conn, transaction)
                cmd1.Parameters.AddWithValue("@FullName", txtFullName.Text)
                cmd1.Parameters.AddWithValue("@ContactNumber", txtContactNo.Text)
                cmd1.Parameters.AddWithValue("@Email", txtEmail.Text)
                cmd1.Parameters.AddWithValue("@Address", txtAddress.Text)

                Dim userInfoID As Integer = Convert.ToInt32(cmd1.ExecuteScalar())

                ' 🧩 Step 2: Insert into tbl_staff_info
                Dim query2 As String = "INSERT INTO tbl_staff_info (UserInfoID) VALUES (@UserInfoID);"
                Dim cmd2 As New MySqlCommand(query2, conn, transaction)
                cmd2.Parameters.AddWithValue("@UserInfoID", userInfoID)
                cmd2.ExecuteNonQuery()

                ' 🧩 Step 3: Insert into tbl_user_auth
                Dim query3 As String = "
                INSERT INTO tbl_user_auth (UserInfoID, Username, PasswordHash, Role, AccStatus)
                VALUES (@UserInfoID, @Username, @PasswordHash, 'STAFF', 'ACTIVE');"
                Dim cmd3 As New MySqlCommand(query3, conn, transaction)
                cmd3.Parameters.AddWithValue("@UserInfoID", userInfoID)
                cmd3.Parameters.AddWithValue("@Username", txtUsername.Text)
                cmd3.Parameters.AddWithValue("@PasswordHash", HashPassword(generatedPassword))
                cmd3.ExecuteNonQuery()

                ' 🧩 Step 4: Log account creation in tbl_account_creation_logs
                Dim logQuery As String = "
                INSERT INTO tbl_account_creation_logs (CreatorID, CreateeID, ActionType, ActionTime)
                VALUES (@CreatorID, @CreateeID, 'CREATE', NOW());"
                Dim logCmd As New MySqlCommand(logQuery, conn, transaction)
                logCmd.Parameters.AddWithValue("@CreatorID", Login.LoggedInUserId)
                logCmd.Parameters.AddWithValue("@CreateeID", userInfoID)
                logCmd.ExecuteNonQuery()

                ' ✉️ Try sending email BEFORE committing
                Try
                    SendAccountCreatedEmail(txtEmail.Text, txtFullName.Text, txtUsername.Text, generatedPassword)

                    ' ✅ Commit all DB changes
                    transaction.Commit()
                    MessageBox.Show("✅ Staff account created successfully, email sent, and creation log recorded!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    ' 🧹 Clear fields
                    txtFullName.Clear()
                    txtContactNo.Clear()
                    txtEmail.Clear()
                    txtAddress.Clear()
                    txtUsername.Clear()
                    Me.Close()

                Catch mailEx As Exception
                    ' ❌ Email failed → rollback
                    transaction.Rollback()
                    MessageBox.Show("❌ Failed to send email. Account creation cancelled: " & mailEx.Message, "Email Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try

            Catch ex As Exception
                transaction.Rollback()
                MessageBox.Show("❌ Error creating account: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

End Class