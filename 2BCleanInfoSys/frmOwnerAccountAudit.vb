Imports MySql.Data.MySqlClient

Public Class frmOwnerAccountAudit

    Private ReadOnly connStr As String = "Server=localhost;Database=db_2bcleanlaundry;Uid=root;Pwd=;"
    Private connection As MySqlConnection

    ' Store logs for searching & sorting
    Private allLogs As New List(Of AuditLogItem)

    Private Sub frmOwnerAccountAudit_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        connection = New MySqlConnection(connStr)

        ' Setup ListView
        lvAccountAudit.View = View.Details
        lvAccountAudit.FullRowSelect = True
        lvAccountAudit.GridLines = True

        ' Add columns
        lvAccountAudit.Columns.Add("Log ID", 60, HorizontalAlignment.Left)
        lvAccountAudit.Columns.Add("Creator", 150, HorizontalAlignment.Left)
        lvAccountAudit.Columns.Add("Createe", 150, HorizontalAlignment.Left)
        lvAccountAudit.Columns.Add("Action Type", 100, HorizontalAlignment.Left)
        lvAccountAudit.Columns.Add("Action Time", 130, HorizontalAlignment.Left)

        ' Setup filter options
        cmbFilterBy.Items.Clear()
        cmbFilterBy.Items.Add("Createe")
        cmbFilterBy.Items.Add("Action Type")
        cmbFilterBy.SelectedIndex = 0

        radAscending.Checked = True

        ' Load audit logs
        LoadAccountAuditLogs()
    End Sub


    ' 🚀 LOAD LOGS FROM DATABASE
    Private Sub LoadAccountAuditLogs()
        lvAccountAudit.Items.Clear()
        allLogs.Clear()

        Try
            If connection.State = ConnectionState.Closed Then connection.Open()

            Dim query As String =
                "SELECT l.CreationLogID, uc.FullName AS CreatorName, ue.FullName AS CreateeName, " &
                "l.ActionType, l.ActionTime " &
                "FROM tbl_account_creation_logs l " &
                "INNER JOIN tbl_user_info uc ON l.CreatorID = uc.UserInfoID " &
                "INNER JOIN tbl_user_info ue ON l.CreateeID = ue.UserInfoID " &
                "ORDER BY l.ActionTime ASC;"

            Using cmd As New MySqlCommand(query, connection)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()

                        Dim log As New AuditLogItem With {
                            .LogID = reader("CreationLogID").ToString(),
                            .Creator = reader("CreatorName").ToString(),
                            .Createe = reader("CreateeName").ToString(),
                            .ActionType = reader("ActionType").ToString(),
                            .ActionTime = Convert.ToDateTime(reader("ActionTime"))
                        }

                        allLogs.Add(log)
                    End While
                End Using
            End Using

            DisplayLogs(allLogs)

        Catch ex As Exception
            MessageBox.Show("Error loading account audit logs: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If connection.State = ConnectionState.Open Then connection.Close()
        End Try
    End Sub


    ' 🚀 DISPLAY LOGS INTO LISTVIEW
    Private Sub DisplayLogs(logList As List(Of AuditLogItem))
        lvAccountAudit.Items.Clear()

        For Each log In logList
            Dim item As New ListViewItem(log.LogID)
            item.SubItems.Add(log.Creator)
            item.SubItems.Add(log.Createe)
            item.SubItems.Add(log.ActionType)
            item.SubItems.Add(log.ActionTime.ToString("yyyy-MM-dd HH:mm:ss"))

            lvAccountAudit.Items.Add(item)
        Next

        For i As Integer = 0 To lvAccountAudit.Columns.Count - 1
            lvAccountAudit.Columns(i).Width = -2
        Next
    End Sub


    ' 🔍 SEARCH BOX
    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        ApplySearchAndSort()
    End Sub

    Private Sub cmbFilterBy_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterBy.SelectedIndexChanged
        ApplySearchAndSort()
    End Sub

    Private Sub radAscending_CheckedChanged(sender As Object, e As EventArgs) Handles radAscending.CheckedChanged
        ApplySearchAndSort()
    End Sub

    Private Sub radDescending_CheckedChanged(sender As Object, e As EventArgs) Handles radDescending.CheckedChanged
        ApplySearchAndSort()
    End Sub


    ' 💡 CORE FILTER + SORT LOGIC
    Private Sub ApplySearchAndSort()
        Dim keyword As String = txtSearch.Text.Trim().ToLower()
        Dim filtered = allLogs

        ' --- Filtering ---
        If keyword <> "" Then
            filtered = filtered.Where(Function(l)
                                          Select Case cmbFilterBy.SelectedItem.ToString()
                                              Case "Createe"
                                                  Return l.Createe.ToLower().Contains(keyword)

                                              Case "ActionType"
                                                  Return l.ActionType.ToLower().Contains(keyword)

                                              Case Else
                                                  Return False
                                          End Select
                                      End Function).ToList()
        End If

        ' --- Sorting ---
        If radAscending.Checked Then
            filtered = filtered.OrderBy(Function(l)
                                            Select Case cmbFilterBy.SelectedItem.ToString()
                                                Case "Createe" : Return l.Createe
                                                Case "ActionType" : Return l.ActionType
                                                Case Else : Return l.Createe
                                            End Select
                                        End Function).ToList()

        ElseIf radDescending.Checked Then
            filtered = filtered.OrderByDescending(Function(l)
                                                      Select Case cmbFilterBy.SelectedItem.ToString()
                                                          Case "Createe" : Return l.Createe
                                                          Case "ActionType" : Return l.ActionType
                                                          Case Else : Return l.Createe
                                                      End Select
                                                  End Function).ToList()
        End If

        DisplayLogs(filtered)
    End Sub

End Class


' CLASS MODEL FOR LOG ITEMS
Public Class AuditLogItem
    Public Property LogID As String
    Public Property Creator As String
    Public Property Createe As String
    Public Property ActionType As String
    Public Property ActionTime As DateTime
End Class
