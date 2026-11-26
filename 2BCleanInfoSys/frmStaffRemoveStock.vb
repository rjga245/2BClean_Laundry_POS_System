Imports MySql.Data.MySqlClient

Public Class frmStaffRemoveStock

    ' Property to receive the selected product
    Public Property SelectedProduct As InventoryItem

    Private ReadOnly connStr As String = "Server=localhost;Database=db_2bcleanlaundry;Uid=root;Pwd=;"

    Private Sub frmStaffRemoveStock_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If SelectedProduct IsNot Nothing Then
            lblProductName.Text = SelectedProduct.ProductName
            lblUnit.Text = SelectedProduct.Unit
            lblUnitPrice.Text = "₱" & SelectedProduct.UnitPrice.ToString("F2")
        End If
    End Sub

    Private Sub btnConfirm_Click(sender As Object, e As EventArgs) Handles btnConfirm.Click
        ' Validate input
        Dim qtyToRemove As Integer
        If Not Integer.TryParse(txtStock.Text, qtyToRemove) OrElse qtyToRemove <= 0 Then
            MessageBox.Show("Please enter a valid quantity greater than 0.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Check if quantity exceeds current stock
        If qtyToRemove > SelectedProduct.Stock Then
            MessageBox.Show("Cannot remove more than current stock.", "Insufficient Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using connection As New MySqlConnection(connStr)
                connection.Open()

                ' 1️⃣ Deduct stock in tbl_inventory
                Using cmdUpdate As New MySqlCommand("UPDATE tbl_inventory SET Stock = Stock - @Qty WHERE ProductID = @ProductID;", connection)
                    cmdUpdate.Parameters.AddWithValue("@Qty", qtyToRemove)
                    cmdUpdate.Parameters.AddWithValue("@ProductID", SelectedProduct.ProductID)
                    cmdUpdate.ExecuteNonQuery()
                End Using

                ' 2️⃣ Insert record into tbl_inventory_history as STOCKOUT
                Using cmdHistory As New MySqlCommand("
                    INSERT INTO tbl_inventory_history (ProductID, QuantityChange, InventoryStatus, StaffID, ChangeDate)
                    VALUES (@ProductID, @Qty, 'STOCKOUT', @StaffID, NOW());", connection)

                    cmdHistory.Parameters.AddWithValue("@ProductID", SelectedProduct.ProductID)
                    cmdHistory.Parameters.AddWithValue("@Qty", qtyToRemove)
                    cmdHistory.Parameters.AddWithValue("@StaffID", LoggedInUserId)
                    cmdHistory.ExecuteNonQuery()
                End Using

                MessageBox.Show("Stock successfully removed and recorded!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Close()
            End Using

        Catch ex As Exception
            MessageBox.Show("Error removing stock: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
