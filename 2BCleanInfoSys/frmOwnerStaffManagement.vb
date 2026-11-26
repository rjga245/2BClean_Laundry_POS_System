Imports MySql.Data.MySqlClient

Public Class frmOwnerStaffManagement

    ' ✅ 1. Connection string (edit if needed)
    Private ReadOnly connStr As String = "Server=localhost;Database=db_2bcleanlaundry;Uid=root;Pwd=;"
    Private connection As MySqlConnection

    ' Keep all staff accounts in memory
    Private allStaff As New List(Of StaffAccount)

    Private Sub frmOwnerStaffManagement_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Initialize connection
        connection = New MySqlConnection(connStr)

        ' Setup ListView
        lvStaffManagement.View = View.Details
        lvStaffManagement.FullRowSelect = True
        lvStaffManagement.GridLines = True

        ' Add columns
        AddColumnsToListView()

        ' Setup filter combo
        cmbFilterBy.Items.AddRange(New String() {"Username", "Full Name", "Email"})
        cmbFilterBy.SelectedIndex = 0

        ' ✅ Make Ascending selected by default
        radAscending.Checked = True

        ' Load data
        LoadStaffAccounts()
    End Sub

    Private Sub AddColumnsToListView()
        lvStaffManagement.Columns.Clear()
        lvStaffManagement.Columns.Add("Username", 120, HorizontalAlignment.Left)
        lvStaffManagement.Columns.Add("Password", 100, HorizontalAlignment.Left)
        lvStaffManagement.Columns.Add("Full Name", 150, HorizontalAlignment.Left)
        lvStaffManagement.Columns.Add("Contact #", 100, HorizontalAlignment.Left)
        lvStaffManagement.Columns.Add("Email", 150, HorizontalAlignment.Left)
        lvStaffManagement.Columns.Add("Role", 80, HorizontalAlignment.Left)
        lvStaffManagement.Columns.Add("Address", 200, HorizontalAlignment.Left)
        lvStaffManagement.Columns.Add("Status", 90, HorizontalAlignment.Left)
    End Sub

    Public Sub LoadStaffAccounts()
        lvStaffManagement.Items.Clear()
        allStaff.Clear()

        Try
            If connection.State = ConnectionState.Closed Then connection.Open()

            Dim query As String =
                "SELECT ua.Username, ua.PasswordHash, ui.FullName, ui.ContactNumber, ui.Email, ua.Role, ui.Address, ua.AccStatus " &
                "FROM tbl_user_auth ua " &
                "INNER JOIN tbl_user_info ui ON ua.UserInfoID = ui.UserInfoID " &
                "WHERE ua.Role = 'Staff';"

            Using cmd As New MySqlCommand(query, connection)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        Dim staff As New StaffAccount With {
                            .Username = reader("Username").ToString(),
                            .Password = "******",
                            .FullName = reader("FullName").ToString(),
                            .ContactNo = reader("ContactNumber").ToString(),
                            .Email = reader("Email").ToString(),
                            .Role = reader("Role").ToString(),
                            .Address = reader("Address").ToString(),
                            .Status = reader("AccStatus").ToString()
                        }
                        allStaff.Add(staff)
                    End While
                End Using
            End Using

            DisplayStaff(allStaff)

        Catch ex As Exception
            MessageBox.Show("Error loading staff accounts: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If connection.State = ConnectionState.Open Then connection.Close()
        End Try
    End Sub

    Private Sub DisplayStaff(staffList As List(Of StaffAccount))
        lvStaffManagement.Items.Clear()

        For Each s In staffList
            Dim lvItem As New ListViewItem(s.Username)
            lvItem.SubItems.Add(s.Password)
            lvItem.SubItems.Add(s.FullName)
            lvItem.SubItems.Add(s.ContactNo)
            lvItem.SubItems.Add(s.Email)
            lvItem.SubItems.Add(s.Role)
            lvItem.SubItems.Add(s.Address)
            lvItem.SubItems.Add(s.Status)

            lvStaffManagement.Items.Add(lvItem)
        Next

        ' Auto-resize all columns
        For i As Integer = 0 To lvStaffManagement.Columns.Count - 1
            lvStaffManagement.Columns(i).Width = -2
        Next
    End Sub

    ' 🔄 Refresh button click
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        txtSearch.Clear()
        LoadStaffAccounts()
    End Sub

    ' ➕ Add Account
    Private Sub btnAddAccount_Click(sender As Object, e As EventArgs) Handles btnAddAccount.Click
        Dim addForm As New frmOwnerAddAccount()
        addForm.ShowDialog()
        LoadStaffAccounts()
    End Sub

    ' ✏️ Update Account
    Private Sub btnUpdateAccount_Click(sender As Object, e As EventArgs) Handles btnUpdateAccount.Click
        If lvStaffManagement.SelectedItems.Count = 0 Then
            MessageBox.Show("Please select a staff account to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim selectedUsername As String = lvStaffManagement.SelectedItems(0).SubItems(0).Text
        Dim frm As New frmOwnerUpdateAccount()
        frm.SelectedUsername = selectedUsername
        frm.ShowDialog()
        LoadStaffAccounts()
    End Sub

    ' 🔍 Search + Filter
    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        ApplySearchAndSort()
    End Sub

    Private Sub cmbFilterBy_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterBy.SelectedIndexChanged
        ApplySearchAndSort()
    End Sub

    Private Sub radAscending_CheckedChanged(sender As Object, e As EventArgs) Handles radAscending.CheckedChanged
        If radAscending.Checked Then ApplySearchAndSort()
    End Sub

    Private Sub radDescending_CheckedChanged(sender As Object, e As EventArgs) Handles radDescending.CheckedChanged
        If radDescending.Checked Then ApplySearchAndSort()
    End Sub

    ' ✅ Apply search + sort logic
    Private Sub ApplySearchAndSort()
        Dim keyword As String = txtSearch.Text.Trim().ToLower()
        Dim filterField As String = cmbFilterBy.SelectedItem.ToString()
        Dim result As IEnumerable(Of StaffAccount) = allStaff

        ' Filter
        If keyword <> "" Then
            Select Case filterField
                Case "Username"
                    result = result.Where(Function(s) s.Username.ToLower().Contains(keyword))
                Case "Full Name"
                    result = result.Where(Function(s) s.FullName.ToLower().Contains(keyword))
                Case "Email"
                    result = result.Where(Function(s) s.Email.ToLower().Contains(keyword))
            End Select
        End If

        ' Sort
        If radAscending.Checked Then
            Select Case filterField
                Case "Username"
                    result = result.OrderBy(Function(s) s.Username)
                Case "Full Name"
                    result = result.OrderBy(Function(s) s.FullName)
                Case "Email"
                    result = result.OrderBy(Function(s) s.Email)
            End Select
        ElseIf radDescending.Checked Then
            Select Case filterField
                Case "Username"
                    result = result.OrderByDescending(Function(s) s.Username)
                Case "Full Name"
                    result = result.OrderByDescending(Function(s) s.FullName)
                Case "Email"
                    result = result.OrderByDescending(Function(s) s.Email)
            End Select
        End If

        DisplayStaff(result.ToList())
    End Sub

End Class

' ✅ Class model
Public Class StaffAccount
    Public Property Username As String
    Public Property Password As String
    Public Property FullName As String
    Public Property ContactNo As String
    Public Property Email As String
    Public Property Role As String
    Public Property Address As String
    Public Property Status As String
End Class