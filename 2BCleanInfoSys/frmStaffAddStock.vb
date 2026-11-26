Imports MySql.Data.MySqlClient

Public Class frmStaffAddStock

    Private ReadOnly connStr As String = "Server=localhost;Database=db_2bcleanlaundry;Uid=root;Pwd=;"

    Private Sub frmStaffAddStock_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbProductName.Items.Clear()
        cmbProductName.Items.AddRange(New String() {
            "Powder detergent",
            "Liquid detergent",
            "Fabric conditioner / softener",
            "Bleach",
            "Stain remover",
            "Laundry sanitizer",
            "Laundry powder",
            "Laundry powder sachet"
        })
    End Sub

    Private Sub cmbProductName_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbProductName.SelectedIndexChanged
        Select Case cmbProductName.Text
            Case "Powder detergent"
                lbUnit.Text = "(1 kg)"
                lbUnitPrice.Text = "₱120"
            Case "Liquid detergent"
                lbUnit.Text = "(1 L)"
                lbUnitPrice.Text = "₱150"
            Case "Fabric conditioner / softener"
                lbUnit.Text = "(1 L)"
                lbUnitPrice.Text = "₱130"
            Case "Bleach"
                lbUnit.Text = "(1 L)"
                lbUnitPrice.Text = "₱90"
            Case "Stain remover"
                lbUnit.Text = "(250 mL)"
                lbUnitPrice.Text = "₱180"
            Case "Laundry sanitizer"
                lbUnit.Text = "(1 L)"
                lbUnitPrice.Text = "₱160"
            Case "Laundry powder"
                lbUnit.Text = "(25 kg bulk)"
                lbUnitPrice.Text = "₱1000"
            Case "Laundry powder sachet"
                lbUnit.Text = "(65 g)"
                lbUnitPrice.Text = "₱40"
            Case Else
                lbUnit.Text = ""
                lbUnitPrice.Text = ""
        End Select
    End Sub

    Private Sub btnConfirm_Click(sender As Object, e As EventArgs) Handles btnConfirm.Click
        ' Validate input
        If cmbProductName.Text = "" OrElse txtStock.Text = "" Then
            MessageBox.Show("Please select a product and enter quantity.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim qtyToAdd As Integer
        If Not Integer.TryParse(txtStock.Text, qtyToAdd) OrElse qtyToAdd <= 0 Then
            MessageBox.Show("Please enter a valid quantity greater than 0.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Extract numeric price from label (remove ₱ symbol)
        Dim unitPrice As Decimal
        Decimal.TryParse(lbUnitPrice.Text.Replace("₱", "").Trim(), unitPrice)

        Try
            Using connection As New MySqlConnection(connStr)
                connection.Open()

                Dim productId As Integer = 0

                ' 1️⃣ Check if product exists
                Using cmdGet As New MySqlCommand("SELECT ProductID FROM tbl_inventory WHERE ProductName = @Name;", connection)
                    cmdGet.Parameters.AddWithValue("@Name", cmbProductName.Text)
                    Dim result = cmdGet.ExecuteScalar()
                    If result IsNot Nothing Then
                        productId = Convert.ToInt32(result)
                    Else
                        ' 2️⃣ If not found, insert new product
                        Using cmdInsert As New MySqlCommand("
                            INSERT INTO tbl_inventory (ProductName, Unit, UnitPrice, Stock)
                            VALUES (@Name, @Unit, @Price, @Stock); SELECT LAST_INSERT_ID();", connection)

                            cmdInsert.Parameters.AddWithValue("@Name", cmbProductName.Text)
                            cmdInsert.Parameters.AddWithValue("@Unit", lbUnit.Text)
                            cmdInsert.Parameters.AddWithValue("@Price", unitPrice)
                            cmdInsert.Parameters.AddWithValue("@Stock", qtyToAdd)
                            productId = Convert.ToInt32(cmdInsert.ExecuteScalar())
                        End Using

                        ' Log immediately after new product insertion
                        Using cmdHistory As New MySqlCommand("
                            INSERT INTO tbl_inventory_history (ProductID, QuantityChange, InventoryStatus, StaffID, ChangeDate)
                            VALUES (@ProductID, @Qty, 'STOCKIN', @StaffID, NOW());", connection)

                            cmdHistory.Parameters.AddWithValue("@ProductID", productId)
                            cmdHistory.Parameters.AddWithValue("@Qty", qtyToAdd)
                            cmdHistory.Parameters.AddWithValue("@StaffID", LoggedInUserId)
                            cmdHistory.ExecuteNonQuery()
                        End Using

                        MessageBox.Show("New product added to inventory and recorded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Me.Close()
                        Return
                    End If
                End Using

                ' 3️⃣ Update stock if product already exists
                Using cmdUpdate As New MySqlCommand("UPDATE tbl_inventory SET Stock = Stock + @Qty WHERE ProductID = @ProductID;", connection)
                    cmdUpdate.Parameters.AddWithValue("@Qty", qtyToAdd)
                    cmdUpdate.Parameters.AddWithValue("@ProductID", productId)
                    cmdUpdate.ExecuteNonQuery()
                End Using

                ' 4️⃣ Log the stock-in action
                Using cmdHistory As New MySqlCommand("
                    INSERT INTO tbl_inventory_history (ProductID, QuantityChange, InventoryStatus, StaffID, ChangeDate)
                    VALUES (@ProductID, @Qty, 'STOCKIN', @StaffID, NOW());", connection)

                    cmdHistory.Parameters.AddWithValue("@ProductID", productId)
                    cmdHistory.Parameters.AddWithValue("@Qty", qtyToAdd)
                    cmdHistory.Parameters.AddWithValue("@StaffID", LoggedInUserId)
                    cmdHistory.ExecuteNonQuery()
                End Using

                MessageBox.Show("Stock successfully updated and recorded!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.Close()
            End Using

        Catch ex As Exception
            MessageBox.Show("Error updating stock: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub

End Class