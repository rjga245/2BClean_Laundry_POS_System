Imports MySql.Data.MySqlClient

Public Class frmOwnerAttendanceLogs

    Private ReadOnly connStr As String = "Server=localhost;Database=db_2bcleanlaundry;Uid=root;Pwd=;"
    Private connection As MySqlConnection

    ' Store logs for searching & sorting
    Private allLogs As New List(Of AttendanceLogItem)

    Private Sub frmOwnerAttendanceLogs_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        connection = New MySqlConnection(connStr)

        ' Setup ListView
        lvAttendanceLogs.View = View.Details
        lvAttendanceLogs.FullRowSelect = True
        lvAttendanceLogs.GridLines = True

        ' Add columns
        lvAttendanceLogs.Columns.Add("ID", 60, HorizontalAlignment.Left)
        lvAttendanceLogs.Columns.Add("Full Name", 150, HorizontalAlignment.Left)
        lvAttendanceLogs.Columns.Add("Clock In", 130, HorizontalAlignment.Left)
        lvAttendanceLogs.Columns.Add("Clock Out", 130, HorizontalAlignment.Left)
        lvAttendanceLogs.Columns.Add("Total Time", 80, HorizontalAlignment.Left)

        ' Setup filter options
        cmbFilterBy.Items.Clear()
        cmbFilterBy.Items.Add("Full Name")
        cmbFilterBy.Items.Add("Clock In")
        cmbFilterBy.Items.Add("Clock Out")
        cmbFilterBy.SelectedIndex = 0

        radAscending.Checked = True

        ' Load attendance logs
        LoadAttendanceLogs()
    End Sub


    ' 🚀 LOAD LOGS FROM DATABASE
    Private Sub LoadAttendanceLogs()
        lvAttendanceLogs.Items.Clear()
        allLogs.Clear()

        Try
            If connection.State = ConnectionState.Closed Then connection.Open()

            Dim query As String =
                "SELECT a.AttendanceID, u.FullName, a.ClockIn, a.ClockOut, a.TotalTime " &
                "FROM tbl_attendance a " &
                "INNER JOIN tbl_user_info u ON a.UserInfoID = u.UserInfoID " &
                "ORDER BY a.ClockIn ASC;"

            Using cmd As New MySqlCommand(query, connection)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()

                        Dim log As New AttendanceLogItem With {
                            .AttendanceID = reader("AttendanceID").ToString(),
                            .FullName = reader("FullName").ToString(),
                            .ClockIn = If(IsDBNull(reader("ClockIn")), "", Convert.ToDateTime(reader("ClockIn")).ToString("yyyy-MM-dd HH:mm:ss")),
                            .ClockOut = If(IsDBNull(reader("ClockOut")), "", Convert.ToDateTime(reader("ClockOut")).ToString("yyyy-MM-dd HH:mm:ss")),
                            .TotalTime = If(IsDBNull(reader("TotalTime")), "", reader("TotalTime").ToString())
                        }

                        allLogs.Add(log)
                    End While
                End Using
            End Using

            DisplayLogs(allLogs)

        Catch ex As Exception
            MessageBox.Show("Error loading attendance logs: " & ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If connection.State = ConnectionState.Open Then connection.Close()
        End Try
    End Sub


    ' 🚀 DISPLAY LOGS INTO LISTVIEW
    Private Sub DisplayLogs(logList As List(Of AttendanceLogItem))
        lvAttendanceLogs.Items.Clear()

        For Each log In logList
            Dim item As New ListViewItem(log.AttendanceID)
            item.SubItems.Add(log.FullName)
            item.SubItems.Add(log.ClockIn)
            item.SubItems.Add(log.ClockOut)
            item.SubItems.Add(log.TotalTime)

            lvAttendanceLogs.Items.Add(item)
        Next

        For i As Integer = 0 To lvAttendanceLogs.Columns.Count - 1
            lvAttendanceLogs.Columns(i).Width = -2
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
                                              Case "FullName"
                                                  Return l.FullName.ToLower().Contains(keyword)

                                              Case "ClockIn"
                                                  Return l.ClockIn.ToLower().Contains(keyword)

                                              Case "ClockOut"
                                                  Return l.ClockOut.ToLower().Contains(keyword)

                                              Case Else
                                                  Return False
                                          End Select
                                      End Function).ToList()
        End If

        ' --- Sorting ---
        If radAscending.Checked Then
            filtered = filtered.OrderBy(Function(l)
                                            Select Case cmbFilterBy.SelectedItem.ToString()
                                                Case "FullName" : Return l.FullName
                                                Case "ClockIn" : Return l.ClockIn
                                                Case "ClockOut" : Return l.ClockOut
                                                Case Else : Return l.FullName
                                            End Select
                                        End Function).ToList()

        ElseIf radDescending.Checked Then
            filtered = filtered.OrderByDescending(Function(l)
                                                      Select Case cmbFilterBy.SelectedItem.ToString()
                                                          Case "FullName" : Return l.FullName
                                                          Case "ClockIn" : Return l.ClockIn
                                                          Case "ClockOut" : Return l.ClockOut
                                                          Case Else : Return l.FullName
                                                      End Select
                                                  End Function).ToList()
        End If

        DisplayLogs(filtered)
    End Sub

End Class


' CLASS MODEL FOR ATTENDANCE ITEMS
Public Class AttendanceLogItem
    Public Property AttendanceID As String
    Public Property FullName As String
    Public Property ClockIn As String
    Public Property ClockOut As String
    Public Property TotalTime As String
End Class
