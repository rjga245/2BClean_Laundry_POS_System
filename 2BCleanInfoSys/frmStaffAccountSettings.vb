Imports MySql.Data.MySqlClient
Imports System.Drawing

Public Class frmStaffAccountSettings
    Private ReadOnly connStr As String = "Server=localhost;Database=db_2bcleanlaundry;Uid=root;Pwd=;"

    Private Sub frmStaffAccountSettings_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Load user details when the form opens
        LoadUserDetails()
    End Sub

    Public Sub LoadUserDetails()
        ' This subroutine is made Public so it can be called again after the update form closes
        ' 1. Check if a user is logged in
        If String.IsNullOrEmpty(Login.LoggedInUsername) Then
            MessageBox.Show("Error: No user is currently logged in.", "Authentication Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
            Return
        End If

        Try
            Using conn As New MySqlConnection(connStr)
                conn.Open()

                ' 2. SQL Query to join user authentication and info tables
                Dim query As String = "
                    SELECT 
                        ua.Username, 
                        ui.FullName, 
                        ui.ContactNumber, 
                        ui.Email, 
                        ui.Address
                    FROM 
                        tbl_user_auth ua
                    INNER JOIN 
                        tbl_user_info ui ON ua.UserInfoID = ui.UserInfoID
                    WHERE 
                        ua.Username = @Username"

                Using cmd As New MySqlCommand(query, conn)
                    ' Use parameter to prevent SQL injection and use the logged-in username
                    cmd.Parameters.AddWithValue("@Username", Login.LoggedInUsername)

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            ' 3. Populate the labels with fetched data
                            lblUsername.Text = reader("Username").ToString()
                            lblFullName.Text = reader("FullName").ToString()
                            lblContactNumber.Text = reader("ContactNumber").ToString()
                            lblEmail.Text = reader("Email").ToString()
                            lblAddress.Text = reader("Address").ToString()

                            ' Password is shown as a placeholder (****) for security
                            lblPassword.Text = "********"
                        Else
                            MessageBox.Show("User information not found in the database.", "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Database Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' -------------------------------------------------------------
    ' 🔗 Handler for Personal Information Update (Button2 - Edit Info)
    ' -------------------------------------------------------------
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ' Check if the user is still logged in before allowing the update form to open
        If String.IsNullOrEmpty(Login.LoggedInUsername) Then
            MessageBox.Show("Your session has expired. Please log in again.", "Session Expired", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.Close()
            Return
        End If

        ' Confirmation message before opening the edit form
        Dim result As DialogResult = MessageBox.Show(
            "You are about to edit your personal account details (Full Name, Contact, Email, Address). " &
            "Your Username and Account Status cannot be changed here. Continue?",
            "Confirm Account Update",
            MessageBoxButtons.OKCancel,
            MessageBoxIcon.Information)

        If result = DialogResult.Cancel Then
            Return ' User canceled the operation
        End If

        Dim frmUpdate As New frmStaffUpdateAccount()

        ' Show the update form as a dialog (modal)
        frmUpdate.ShowDialog()

        ' When frmStaffUpdateAccount is closed, reload the data to reflect any changes.
        LoadUserDetails()

    End Sub

    ' -------------------------------------------------------------
    ' 🔑 Handler for Password Change (Button1 - Change Password)
    ' -------------------------------------------------------------
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnChangePassword.Click
        ' Check if the user is still logged in
        If String.IsNullOrEmpty(Login.LoggedInUsername) Then
            MessageBox.Show("Your session has expired. Please log in again.", "Session Expired", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.Close()
            Return
        End If

        ' No confirmation message needed here, the form handles the fields

        Dim frmChangePass As New frmStaffChangePassword()

        ' Show the password change form as a dialog (modal)
        frmChangePass.ShowDialog()

        ' Note: We do NOT need to call LoadUserDetails() here, 
        ' as the displayed user details (Username, Email, etc.) and the hidden password text 
        ' will not change as a result of a password update.

    End Sub

    ' --- Empty click handlers ---
    Private Sub lblFullName_Click(sender As Object, e As EventArgs) Handles lblFullName.Click
    End Sub

    Private Sub lblUsername_Click(sender As Object, e As EventArgs) Handles lblUsername.Click
    End Sub

    Private Sub lblPassword_Click(sender As Object, e As EventArgs) Handles lblPassword.Click
    End Sub

    Private Sub lblContactNumber_Click(sender As Object, e As EventArgs) Handles lblContactNumber.Click
    End Sub

    Private Sub lblEmail_Click(sender As Object, e As EventArgs) Handles lblEmail.Click
    End Sub

    Private Sub lblAddress_Click(sender As Object, e As EventArgs) Handles lblAddress.Click
    End Sub
End Class