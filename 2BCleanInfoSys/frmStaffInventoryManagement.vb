Imports MySql.Data.MySqlClient

Public Class frmStaffInventoryManagement

    Private ReadOnly connStr As String = "Server=localhost;Database=db_2bcleanlaundry;Uid=root;Pwd=;"
    Private connection As MySqlConnection

    ' ✅ Store all inventory items
    Private allProducts As New List(Of InventoryItem)

    Private Sub frmStaffInventoryManagement_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Initialize connection
        connection = New MySqlConnection(connStr)

        ' Setup ListView
        lvInventoryManagement.View = View.Details
        lvInventoryManagement.FullRowSelect = True
        lvInventoryManagement.GridLines = True

        ' Add columns
        AddColumnsToListView()

        ' Setup filter options
        cmbFilterBy.Items.Clear()
        cmbFilterBy.Items.Add("Unit Price")
        cmbFilterBy.Items.Add("Product Name")
        cmbFilterBy.Items.Add("Stock")
        cmbFilterBy.SelectedIndex = 0

        radAscending.Checked = True

        ' Load data
        LoadInventory()
    End Sub

    Private Sub AddColumnsToListView()
        lvInventoryManagement.Columns.Clear()
        lvInventoryManagement.Columns.Add("Product ID", 120, HorizontalAlignment.Left)
        lvInventoryManagement.Columns.Add("Product Name", 150, HorizontalAlignment.Left)
        lvInventoryManagement.Columns.Add("Unit", 100, HorizontalAlignment.Left)
        lvInventoryManagement.Columns.Add("Unit Price", 100, HorizontalAlignment.Left)
        lvInventoryManagement.Columns.Add("Stock", 80, HorizontalAlignment.Left)
    End Sub

    Public Sub LoadInventory()
        lvInventoryManagement.Items.Clear()
        allProducts.Clear()

        Try
            If connection.State = ConnectionState.Closed Then connection.Open()

            Dim query As String = "SELECT ProductID, ProductName, Unit, UnitPrice, Stock FROM tbl_inventory;"

            Using cmd As New MySqlCommand(query, connection)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        Dim product As New InventoryItem With {
                            .ProductID = reader("ProductID").ToString(),
                            .ProductName = reader("ProductName").ToString(),
                            .Unit = reader("Unit").ToString(),
                            .UnitPrice = Convert.ToDecimal(reader("UnitPrice")),
                            .Stock = Convert.ToInt32(reader("Stock"))
                        }
                        allProducts.Add(product)
                    End While
                End Using
            End Using

            DisplayInventory(allProducts)

        Catch ex As Exception
            MessageBox.Show("Error loading inventory: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If connection.State = ConnectionState.Open Then connection.Close()
        End Try
    End Sub

    Private Sub DisplayInventory(productList As List(Of InventoryItem))
        lvInventoryManagement.Items.Clear()

        For Each p In productList
            Dim lvItem As New ListViewItem(p.ProductID)
            lvItem.SubItems.Add(p.ProductName)
            lvItem.SubItems.Add(p.Unit)
            lvItem.SubItems.Add("₱" & p.UnitPrice.ToString("N2"))

            ' ✅ Show custom stock status
            If p.Stock <= 0 Then
                lvItem.SubItems.Add("Out of Stock")
            ElseIf p.Stock <= 10 Then
                lvItem.SubItems.Add("Low Stock")
            Else
                lvItem.SubItems.Add(p.Stock.ToString())
            End If

            lvInventoryManagement.Items.Add(lvItem)
        Next

        ' Auto-resize all columns
        For i As Integer = 0 To lvInventoryManagement.Columns.Count - 1
            lvInventoryManagement.Columns(i).Width = -2
        Next
    End Sub

    Private Sub btnAddStock_Click(sender As Object, e As EventArgs) Handles btnAddStock.Click
        Dim addForm As New frmStaffAddStock()
        addForm.ShowDialog()
        LoadInventory() ' Refresh inventory after adding stock
    End Sub

    Private Sub btnRemoveStock_Click(sender As Object, e As EventArgs) Handles btnRemoveStock.Click
        If lvInventoryManagement.SelectedItems.Count = 0 Then
            MessageBox.Show("Please select a product to remove stock from.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim selectedItem As ListViewItem = lvInventoryManagement.SelectedItems(0)
        Dim selectedProduct As New InventoryItem With {
            .ProductID = selectedItem.SubItems(0).Text,
            .ProductName = selectedItem.SubItems(1).Text,
            .Unit = selectedItem.SubItems(2).Text,
            .UnitPrice = Decimal.Parse(selectedItem.SubItems(3).Text),
            .Stock = Integer.Parse(selectedItem.SubItems(4).Text)
        }

        Dim removeForm As New frmStaffRemoveStock()
        removeForm.SelectedProduct = selectedProduct
        removeForm.ShowDialog()

        LoadInventory()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadInventory()
    End Sub

    ' 🔍 Search box changed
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

    ' 💡 Core search + sort
    Private Sub ApplySearchAndSort()
        Dim keyword As String = txtSearch.Text.Trim().ToLower()
        Dim filtered = allProducts

        ' --- Filtering ---
        If keyword <> "" Then
            filtered = filtered.Where(Function(p)
                                          Select Case cmbFilterBy.SelectedItem.ToString()
                                              Case "Unit Price"
                                                  Return p.UnitPrice.ToString("N2").Contains(keyword)
                                              Case "Product Name"
                                                  Return p.ProductName.ToLower().Contains(keyword)
                                              Case "Stock"
                                                  ' Allow filtering by actual number or keywords
                                                  If keyword = "out of stock" AndAlso p.Stock <= 0 Then
                                                      Return True
                                                  ElseIf keyword = "low stock" AndAlso p.Stock > 0 AndAlso p.Stock <= 10 Then
                                                      Return True
                                                  Else
                                                      Return p.Stock.ToString().Contains(keyword)
                                                  End If
                                              Case Else
                                                  Return True
                                          End Select
                                      End Function).ToList()
        End If

        ' --- Sorting ---
        If radAscending.Checked Then
            filtered = filtered.OrderBy(Function(p)
                                            Select Case cmbFilterBy.SelectedItem.ToString()
                                                Case "Unit Price" : Return p.UnitPrice
                                                Case "Product Name" : Return p.ProductName
                                                Case "Stock" : Return p.Stock   ' <-- sort by actual numeric stock
                                                Case Else : Return p.UnitPrice
                                            End Select
                                        End Function).ToList()
        ElseIf radDescending.Checked Then
            filtered = filtered.OrderByDescending(Function(p)
                                                      Select Case cmbFilterBy.SelectedItem.ToString()
                                                          Case "Unit Price" : Return p.UnitPrice
                                                          Case "Product Name" : Return p.ProductName
                                                          Case "Stock" : Return p.Stock   ' <-- sort by actual numeric stock
                                                          Case Else : Return p.UnitPrice
                                                      End Select
                                                  End Function).ToList()
        End If

        DisplayInventory(filtered)
    End Sub

End Class

' ✅ Class model for products
Public Class InventoryItem
    Public Property ProductID As String
    Public Property ProductName As String
    Public Property Unit As String
    Public Property UnitPrice As Decimal
    Public Property Stock As Integer
End Class
