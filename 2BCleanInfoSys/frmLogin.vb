Imports System.Drawing.Drawing2D
Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.RegularExpressions
Imports MySql.Data.MySqlClient
Imports System.Net.Mail
Imports System.Net

Public Class frmLogin

    Private connectionString As String = "Server=localhost;Database=db_2bcleanlaundry;Uid=root;Pwd=;" ' 🔧 Update this

    Private currentOtp As String
    Private otpGeneratedAt As DateTime

    Public Sub New()
        'Gradient Form Background
        InitializeComponent()
        Me.DoubleBuffered = True
        Me.SetStyle(ControlStyles.ResizeRedraw, True)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Using gradientBrush As New LinearGradientBrush(Me.ClientRectangle,
                                                     Color.Aquamarine,
                                                     Color.LightSteelBlue,
                                                     LinearGradientMode.Vertical)
            e.Graphics.FillRectangle(gradientBrush, Me.ClientRectangle)
        End Using
    End Sub

    Private Sub RecordLoginAttendance(userId As Integer)
        Try
            Using conn As New MySqlConnection(connectionString)
                conn.Open()

                Dim query As String = "
                INSERT INTO tbl_attendance (UserInfoID, ClockIn, ClockOut, TotalTime)
                VALUES (@UserInfoID, @ClockIn, NULL, NULL)
            "

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@UserInfoID", userId)
                    cmd.Parameters.AddWithValue("@ClockIn", DateTime.Now)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Failed to record attendance: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub frmLoginLoad(sender As Object, e As EventArgs) Handles MyBase.Load
        DesignHelper.RoundFormEdges(Me, 30)
        DesignHelper.ApplyGradientButtonStyle(btn_Login, Color.LightSteelBlue, Color.Aquamarine, Color.WhiteSmoke, 2, 25)
        DesignHelper.ApplyGradientButtonStyle(btnExit, Color.IndianRed, Color.FloralWhite, Color.MistyRose, 2, 25)
        DesignHelper.MakePanelRounded(pnl_Username, 20)
        DesignHelper.MakePanelRounded(pnl_Password, 20)
    End Sub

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

    ' ✉️ Send OTP Email professionally
    Private Sub SendOtpEmail(recipientEmail As String, username As String, otpCode As String)
        Try
            Dim smtp As New SmtpClient("smtp.gmail.com")
            smtp.Port = 587
            smtp.Credentials = New NetworkCredential("meinvwfjewn1@gmail.com", "mozn qgar jekp tgzs") ' ⚠️ Gmail App Password
            smtp.EnableSsl = True

            Dim mail As New MailMessage()
            mail.From = New MailAddress("meinvwfjewn1@gmail.com", "2B Clean Laundry Security")
            mail.To.Add(recipientEmail)
            mail.Subject = "🔐 2B Clean Laundry — Your One-Time Verification Code"

            mail.Body =
                "Hello " & username & "," & vbCrLf & vbCrLf &
                "We detected a login attempt to your 𝟮𝗕 𝗖𝗹𝗲𝗮𝗻 𝗟𝗮𝘂𝗻𝗱𝗿𝘆 𝗠𝗮𝗻𝗮𝗴𝗲𝗺𝗲𝗻𝘁 𝗦𝘆𝘀𝘁𝗲𝗺 account." & vbCrLf &
                "To confirm it’s really you, please enter the following verification code:" & vbCrLf & vbCrLf &
                "🔢 𝗬𝗼𝘂𝗿 𝗢𝗡𝗘-𝗧𝗜𝗠𝗘 𝗣𝗔𝗦𝗦𝗖𝗢𝗗𝗘:  " & otpCode & vbCrLf & vbCrLf &
                "This code will expire in 5 minutes for your security." & vbCrLf & vbCrLf &
                "If this login wasn’t initiated by you, please ignore this email or contact the system administrator immediately." & vbCrLf & vbCrLf &
                "Stay secure," & vbCrLf &
                "— 2B Clean Laundry Security Team"

            mail.IsBodyHtml = False
            smtp.Send(mail)

        Catch ex As Exception
            MessageBox.Show("Failed to send OTP email: " & ex.Message, "Email Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' 🚪 Login Button Click
    Private Sub btn_Login_Click(sender As Object, e As EventArgs) Handles btn_Login.Click
        Dim username = txt_Username.Text.Trim
        Dim password = txt_Password.Text.Trim

        If username = "" OrElse password = "" Then
            MessageBox.Show("Please enter both username and password.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim hashedPassword = HashPassword(password)

        Try
            Using conn As New MySqlConnection(connectionString)
                conn.Open()

                ' 🧩 Join to get user email for OTP
                Dim query =
                    "SELECT a.UserInfoID, a.Username, a.PasswordHash, a.Role, a.AccStatus, i.Email " &
                    "FROM tbl_user_auth a " &
                    "INNER JOIN tbl_user_info i ON a.UserInfoID = i.UserInfoID " &
                    "WHERE a.Username = @username"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@username", username)

                    Using reader = cmd.ExecuteReader
                        If reader.Read Then
                            Dim storedHash = reader("PasswordHash").ToString
                            Dim role = reader("Role").ToString
                            Dim status = reader("AccStatus").ToString.ToUpper
                            Dim userId = Convert.ToInt32(reader("UserInfoID"))
                            Dim dbUsername = reader("Username").ToString
                            Dim userEmail = reader("Email").ToString

                            If status = "INACTIVE" Then
                                MessageBox.Show("Your account is currently inactive. Please contact the administrator.",
                                "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                                Return
                            End If

                            If storedHash = hashedPassword Then
                                ' ✅ Save login info
                                LoggedInUserId = userId
                                LoggedInUsername = dbUsername
                                LoggedInRole = role

                                ' 🔒 Generate and send OTP
                                currentOtp = New Random().Next(100000, 999999).ToString
                                otpGeneratedAt = Date.Now
                                SendOtpEmail(userEmail, dbUsername, currentOtp)

                                ' 💬 Ask for OTP input
                                ' 💬 Ask for OTP input
                                Dim inputOtp = ""
                                Dim otpAttempts = 0
                                Const maxOtpAttempts = 3

                                While otpAttempts < maxOtpAttempts
                                    inputOtp = InputBox("A verification code has been sent to your registered email. Please enter it below:", "Two-Factor Authentication")

                                    ' ⚙️ Detect Cancel vs OK properly
                                    If inputOtp = "" Then
                                        Dim userPressedCancel =
                                            MessageBox.Show("Did you click Cancel on the OTP box?", "Confirm Action",
                                                            MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes

                                        If userPressedCancel Then
                                            MessageBox.Show("OTP entry cancelled. Login aborted.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                            Return ' 🔚 Stop login if cancelled
                                        Else
                                            MessageBox.Show("Please enter your OTP.", "Missing OTP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                            otpAttempts += 1
                                            Continue While
                                        End If
                                    End If

                                    ' 🕒 Check expiry (5 minutes)
                                    Dim otpAge = Date.Now - otpGeneratedAt
                                    If otpAge.TotalMinutes > 5 Then
                                        MessageBox.Show("Your OTP has expired. Please log in again to request a new one.", "Expired OTP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                        Return
                                    End If

                                    ' ✅ Validate OTP
                                    If inputOtp = currentOtp Then

                                        RecordLoginAttendance(userId)

                                        MessageBox.Show("Login successful! Welcome, " & dbUsername, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                                        txt_Username.Clear()
                                        txt_Password.Clear()

                                        Hide()

                                        Select Case role
                                            Case "OWNER"
                                                Dim ownerDash As New frmOwnerDashboard
                                                ownerDash.Show()
                                            Case "STAFF"
                                                Dim staffDash As New frmStaffDashboard
                                                staffDash.Show()
                                            Case Else
                                                MessageBox.Show("Unknown role: " & role, "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                                Show()
                                        End Select
                                        Return
                                    Else
                                        otpAttempts += 1
                                        If otpAttempts < maxOtpAttempts Then
                                            MessageBox.Show("Invalid OTP. You have " & maxOtpAttempts - otpAttempts & " attempt(s) left.", "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                        End If
                                    End If
                                End While

                                ' 🚫 After 3 failed attempts
                                MessageBox.Show("You have exceeded the maximum OTP attempts. Login aborted.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                                Return


                            Else
                                MessageBox.Show("Incorrect password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            End If
                        Else
                            MessageBox.Show("Username not found.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Database connection error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ✅ Function to validate email format
    Private Function IsValidEmail(email As String) As Boolean
        If String.IsNullOrWhiteSpace(email) Then Return False
        Try
            Dim pattern As String = "^[A-Za-z0-9._%+-]+@(gmail\.com|yahoo\.com|hotmail\.com|outlook\.com)$"
            Return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase)
        Catch
            Return False
        End Try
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


    Private Sub lnkForgotPassword_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkForgotPassword.LinkClicked
        ' Ask user for email
        Dim userEmail As String = InputBox("Please enter your registered email address:", "Forgot Password")

        ' Check if email is empty
        If String.IsNullOrWhiteSpace(userEmail) Then
            MessageBox.Show("Email is required.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' ✅ Validate email format
        If Not IsValidEmail(userEmail) Then
            MessageBox.Show("Please enter a valid email (e.g., @gmail.com, @hotmail.com, @yahoo.com, @outlook.com).", "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As New MySqlConnection(connectionString)
                conn.Open()

                ' ✅ Get user info using email
                Dim checkQuery As String = "
                SELECT ui.UserInfoID, ua.Username
                FROM tbl_user_info ui
                INNER JOIN tbl_user_auth ua ON ui.UserInfoID = ua.UserInfoID
                WHERE ui.Email = @Email"

                Using checkCmd As New MySqlCommand(checkQuery, conn)
                    checkCmd.Parameters.AddWithValue("@Email", userEmail)

                    Using reader As MySqlDataReader = checkCmd.ExecuteReader()
                        If reader.Read() Then
                            Dim userId As Integer = Convert.ToInt32(reader("UserInfoID"))
                            Dim username As String = reader("Username").ToString()
                            reader.Close() ' Close before next SQL commands

                            ' 🔑 Generate and hash temporary password
                            Dim tempPassword As String = GenerateRandomPassword(10)
                            Dim hashedTempPassword As String = HashPassword(tempPassword)

                            Try
                                ' ✉️ Send temporary password to email
                                Dim smtp As New SmtpClient("smtp.gmail.com")
                                smtp.Port = 587
                                smtp.Credentials = New NetworkCredential("meinvwfjewn1@gmail.com", "mozn qgar jekp tgzs") ' App password
                                smtp.EnableSsl = True

                                Dim mail As New MailMessage()
                                mail.From = New MailAddress("meinvwfjewn1@gmail.com", "2B Clean Laundry Security")
                                mail.To.Add(userEmail)
                                mail.Subject = "🔑 2B Clean Laundry — Temporary Password"
                                mail.Body =
                                    "Hello " & username & "," & vbCrLf & vbCrLf &
                                    "You requested to reset your password. Here is your temporary password:" & vbCrLf & vbCrLf &
                                    "🔐 Temporary Password: " & tempPassword & vbCrLf & vbCrLf &
                                    "Please log in using this password and change it immediately." & vbCrLf & vbCrLf &
                                    "Stay secure," & vbCrLf &
                                    "— 2B Clean Laundry Security Team"

                                mail.IsBodyHtml = False
                                smtp.Send(mail)

                                ' ✅ Update password in database only after successful email
                                Dim updateQuery As String = "UPDATE tbl_user_auth SET PasswordHash = @PasswordHash WHERE UserInfoID = @UserInfoID"
                                Using updateCmd As New MySqlCommand(updateQuery, conn)
                                    updateCmd.Parameters.AddWithValue("@PasswordHash", hashedTempPassword)
                                    updateCmd.Parameters.AddWithValue("@UserInfoID", userId)
                                    updateCmd.ExecuteNonQuery()
                                End Using

                                ' ✅ Log this action in tbl_account_creation_logs
                                Dim logQuery As String = "
                                INSERT INTO tbl_account_creation_logs (CreatorID, CreateeID, ActionType, ActionTime)
                                VALUES (@CreatorID, @CreateeID, 'UPDATE', NOW())"
                                Using logCmd As New MySqlCommand(logQuery, conn)
                                    logCmd.Parameters.AddWithValue("@CreatorID", userId)
                                    logCmd.Parameters.AddWithValue("@CreateeID", userId)
                                    logCmd.ExecuteNonQuery()
                                End Using

                                MessageBox.Show("A temporary password has been sent to your email.", "Email Sent", MessageBoxButtons.OK, MessageBoxIcon.Information)

                            Catch ex As Exception
                                MessageBox.Show("Failed to send email. Temporary password was NOT created." & vbCrLf & ex.Message, "Email Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            End Try

                        Else
                            MessageBox.Show("Email not found in the system.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Database error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles cbShowPass.CheckedChanged
        If cbShowPass.Checked Then
            txt_Password.UseSystemPasswordChar = False ' Show password
        Else
            txt_Password.UseSystemPasswordChar = True ' Hide password
        End If
    End Sub

    Private Sub txt_Password_TextChanged(sender As Object, e As EventArgs) Handles txt_Password.TextChanged
        If Not cbShowPass.Checked Then
            txt_Password.UseSystemPasswordChar = True
        End If
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

End Class