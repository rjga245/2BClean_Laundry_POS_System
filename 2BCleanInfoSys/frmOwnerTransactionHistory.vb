Imports MySql.Data.MySqlClient

Public Class frmOwnerTransactionHistory

    Private ReadOnly connStr As String = "Server=localhost;Database=db_2bcleanlaundry;Uid=root;Pwd=;"
    Private connection As MySqlConnection

    ' Store transactions for searching & sorting
    Private allTransactions As New List(Of TransactionLogItem)

    Private Sub frmOwnerTransactionHistory_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        connection = New MySqlConnection(connStr)

        ' Setup ListView
        lvTransactionHistory.View = View.Details
        lvTransactionHistory.FullRowSelect = True
        lvTransactionHistory.GridLines = True

        ' Add columns
        lvTransactionHistory.Columns.Add("Transaction ID", 100, HorizontalAlignment.Left)
        lvTransactionHistory.Columns.Add("Staff Name", 150, HorizontalAlignment.Left)
        lvTransactionHistory.Columns.Add("Amount Paid", 100, HorizontalAlignment.Left)
        lvTransactionHistory.Columns.Add("Amount Change", 120, HorizontalAlignment.Left)
        lvTransactionHistory.Columns.Add("Payment Method", 120, HorizontalAlignment.Left)
        lvTransactionHistory.Columns.Add("Transaction Date", 180, HorizontalAlignment.Left)

        ' Filter options
        cmbFilterBy.Items.Clear()
        cmbFilterBy.Items.Add("Staff Name")
        cmbFilterBy.Items.Add("Payment Method")
        cmbFilterBy.Items.Add("Transaction Date")
        cmbFilterBy.SelectedIndex = 0

        radAscending.Checked = True

        LoadTransactionHistory()
    End Sub


    ' 🚀 LOAD TRANSACTION DATA
    Private Sub LoadTransactionHistory()
        lvTransactionHistory.Items.Clear()
        allTransactions.Clear()

        Try
            If connection.State = ConnectionState.Closed Then connection.Open()

            Dim query As String =
                "SELECT t.TransactionID, ui.FullName AS StaffName, t.AmountPaid, " &
                "t.AmountChange, t.PaymentMethod, t.TransactionDate " &
                "FROM tbl_transaction t " &
                "LEFT JOIN tbl_staff_info si ON t.StaffID = si.StaffID " &
                "LEFT JOIN tbl_user_info ui ON si.UserInfoID = ui.UserInfoID " &
                "ORDER BY t.TransactionDate ASC;"

            Using cmd As New MySqlCommand(query, connection)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()

                        Dim tran As New TransactionLogItem With {
                            .TransactionID = reader("TransactionID").ToString(),
                            .StaffName = reader("StaffName").ToString(),
                            .AmountPaid = Convert.ToDecimal(reader("AmountPaid")).ToString("₱#,##0.00"),
                            .AmountChange = Convert.ToDecimal(reader("AmountChange")).ToString("₱#,##0.00"),
                            .PaymentMethod = reader("PaymentMethod").ToString(),
                            .TransactionDate = Convert.ToDateTime(reader("TransactionDate")).ToString("yyyy-MM-dd HH:mm:ss")
                        }

                        allTransactions.Add(tran)

                    End While
                End Using
            End Using

            DisplayTransactions(allTransactions)

        Catch ex As Exception
            MessageBox.Show("Error loading transaction history: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If connection.State = ConnectionState.Open Then connection.Close()
        End Try

    End Sub



    ' 🚀 DISPLAY DATA INTO LISTVIEW
    Private Sub DisplayTransactions(list As List(Of TransactionLogItem))
        lvTransactionHistory.Items.Clear()

        For Each t In list
            Dim row As New ListViewItem(t.TransactionID)
            row.SubItems.Add(t.StaffName)
            row.SubItems.Add(t.AmountPaid)
            row.SubItems.Add(t.AmountChange)
            row.SubItems.Add(t.PaymentMethod)
            row.SubItems.Add(t.TransactionDate)

            lvTransactionHistory.Items.Add(row)
        Next

        For i = 0 To lvTransactionHistory.Columns.Count - 1
            lvTransactionHistory.Columns(i).Width = -2
        Next
    End Sub



    ' 🔍 SEARCH + FILTER + SORT
    Private Sub ApplySearchAndSort()
        Dim keyword As String = txtSearch.Text.Trim().ToLower()
        Dim filtered = allTransactions

        ' --- FILTER ---
        If keyword <> "" Then
            filtered = filtered.Where(Function(t)
                                          Select Case cmbFilterBy.SelectedItem.ToString()

                                              Case "StaffName"
                                                  Return t.StaffName.ToLower().Contains(keyword)

                                              Case "PaymentMethod"
                                                  Return t.PaymentMethod.ToLower().Contains(keyword)

                                              Case "TransactionDate"
                                                  Return t.TransactionDate.ToLower().Contains(keyword)

                                              Case Else
                                                  Return False
                                          End Select
                                      End Function).ToList()
        End If


        ' --- SORT ---
        If radAscending.Checked Then
            filtered = filtered.OrderBy(Function(t)
                                            Select Case cmbFilterBy.SelectedItem.ToString()

                                                Case "StaffName" : Return t.StaffName
                                                Case "PaymentMethod" : Return t.PaymentMethod
                                                Case "TransactionDate" : Return t.TransactionDate

                                                Case Else : Return t.StaffName
                                            End Select
                                        End Function).ToList()

        ElseIf radDescending.Checked Then
            filtered = filtered.OrderByDescending(Function(t)
                                                      Select Case cmbFilterBy.SelectedItem.ToString()

                                                          Case "StaffName" : Return t.StaffName
                                                          Case "PaymentMethod" : Return t.PaymentMethod
                                                          Case "TransactionDate" : Return t.TransactionDate

                                                          Case Else : Return t.StaffName
                                                      End Select
                                                  End Function).ToList()
        End If

        DisplayTransactions(filtered)

    End Sub



    ' --- EVENT HANDLERS ---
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

End Class



' MODEL CLASS
Public Class TransactionLogItem
    Public Property TransactionID As String
    Public Property StaffName As String
    Public Property AmountPaid As String
    Public Property AmountChange As String
    Public Property PaymentMethod As String
    Public Property TransactionDate As String
End Class
