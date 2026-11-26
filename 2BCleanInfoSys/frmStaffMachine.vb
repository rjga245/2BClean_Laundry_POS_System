Imports MySql.Data.MySqlClient
Imports System.Drawing
Imports System.IO ' Required for file operations (writing the receipt)
Imports System.Text ' Required for string builder (optional, but good practice)

' Note: The 'Order' and 'Login' Modules must be accessible in this project.

Public Class frmStaffMachine

    Public Property ParentDashboard As frmStaffDashboardHome

    Private connectionString As String = "Server=localhost;Database=db_2bcleanlaundry;Uid=root;Pwd=;"

    ' === BACK BUTTON ===
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        If ParentDashboard Is Nothing Then Return

        Dim paymentForm As frmStaffPayment = ParentDashboard.paymentForm
        paymentForm.ParentDashboard = ParentDashboard

        ParentDashboard.ShowFormInProcess(paymentForm, ParentDashboard.btnPayment)
        paymentForm.Show()
        Me.Hide()
    End Sub

    ' === FORM LOAD ===
    Private Sub frmStaffMachine_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadMachineStatuses()
    End Sub

    ' === LOAD MACHINE STATUS ===
    Private Sub LoadMachineStatuses()
        Try
            Using conn As New MySqlConnection(connectionString)
                conn.Open()

                Dim query As String = "SELECT MachineName, Status FROM tbl_laundry_machine"
                Using cmd As New MySqlCommand(query, conn)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim machineName As String = reader("MachineName").ToString()
                            Dim status As String = reader("Status").ToString()

                            UpdateButtonColor(machineName, status)
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to load machine statuses: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function IsServiceTypeButton(btn As Button) As Boolean
        If Order.ServiceType Is Nothing OrElse String.IsNullOrWhiteSpace(Order.ServiceType) Then Return True

        Select Case btn.Name
            Case "btnWasher1", "btnWasher2", "btnWasher3"
                Return Order.ServiceType = "WASH"
            Case "btnDryer1", "btnDryer2", "btnDryer3"
                Return Order.ServiceType = "DRY"
            Case "btnWasherDryer1", "btnWasherDryer2", "btnWasherDryer3"
                Return Order.ServiceType = "WASH & DRY"
            Case Else
                Return False
        End Select
    End Function

    Private Sub UpdateButtonColor(machineName As String, status As String)
        Dim btn As Button = Nothing

        Select Case machineName
            Case "Machine Washer 1" : btn = btnWasher1
            Case "Machine Washer 2" : btn = btnWasher2
            Case "Machine Washer 3" : btn = btnWasher3
            Case "Machine Dryer 1" : btn = btnDryer1
            Case "Machine Dryer 2" : btn = btnDryer2
            Case "Machine Dryer 3" : btn = btnDryer3
            Case "Machine Washer & Dryer 1" : btn = btnWasherDryer1
            Case "Machine Washer & Dryer 2" : btn = btnWasherDryer2
            Case "Machine Washer & Dryer 3" : btn = btnWasherDryer3
        End Select

        If btn IsNot Nothing Then
            Dim isServiceTypeAllowed = IsServiceTypeButton(btn)

            Select Case status
                Case "Available"
                    btn.BackColor = Color.LightGreen
                    btn.Enabled = isServiceTypeAllowed
                Case "In Use"
                    btn.BackColor = Color.LightCoral
                    btn.Enabled = False
                Case "Under Maintenance"
                    btn.BackColor = Color.Khaki
                    btn.Enabled = False
                Case Else
                    btn.BackColor = SystemColors.Control
                    btn.Enabled = False
            End Select
        End If
    End Sub

    Private Function GetEstimatedTime(loadType As String) As TimeSpan
        Select Case loadType
            Case "Light Clothes" : Return TimeSpan.FromHours(1.5)
            Case "Heavy Clothes" : Return TimeSpan.FromHours(2)
            Case "Comforter (Queen)" : Return TimeSpan.FromHours(2)
            Case "Comforter (King)" : Return TimeSpan.FromHours(2.5)
            Case Else : Return TimeSpan.FromHours(1.5)
        End Select
    End Function

    Private Function GetNextAvailableTime(machineName As String) As DateTime
        Dim nowTime As DateTime = DateTime.Now

        Try
            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Dim sql As String = "SELECT MAX(EndTime) FROM tbl_laundry_machine WHERE MachineName=@MachineName AND Status='In Use'"
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@MachineName", machineName)
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot DBNull.Value AndAlso result IsNot Nothing Then
                        Dim lastEndTime As DateTime = Convert.ToDateTime(result)
                        If lastEndTime > nowTime Then
                            Return lastEndTime
                        End If
                    End If
                End Using
            End Using
        Catch ex As Exception
            Console.WriteLine("Error checking machine schedule: " & ex.Message)
        End Try

        Return nowTime
    End Function

    ' Uses Login.LoggedInUserId and returns DBNull.Value for Owners
    Private Function GetValidatedStaffID() As Object
        Dim userInfoID As Integer = Login.LoggedInUserId

        If userInfoID = 0 Then Return DBNull.Value

        Try
            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Dim sql As String = "SELECT StaffID FROM tbl_staff_info WHERE UserInfoID = @UserInfoID"
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@UserInfoID", userInfoID)
                    Dim result = cmd.ExecuteScalar()

                    If result IsNot Nothing AndAlso result IsNot DBNull.Value Then
                        Return Convert.ToInt32(result)
                    Else
                        ' This prevents the StaffID Foreign Key Constraint error (image_8dc702.png, image_8dbbb7.png, image_8dd1aa.png)
                        Return DBNull.Value
                    End If
                End Using
            End Using
        Catch ex As Exception
            Console.WriteLine("Error validating StaffID: " & ex.Message)
            Return DBNull.Value
        End Try
    End Function

    ' === GET MACHINE ID ===
    Private Function GetMachineID(machineName As String, conn As MySqlConnection) As Integer
        Dim sql As String = "SELECT MachineID FROM tbl_laundry_machine WHERE MachineName=@MachineName"
        Using cmd As New MySqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MachineName", machineName)
            Dim result = cmd.ExecuteScalar()

            If result IsNot DBNull.Value AndAlso result IsNot Nothing Then
                Return Convert.ToInt32(result)
            Else
                ' This handles the MachineID not found error (image_8e33b8.png)
                Throw New Exception("MachineID not found for machine name: " & machineName)
            End If
        End Using
    End Function

    ' ------------------------------------------------------------------------------------
    ' 🧾 NEW: RECEIPT GENERATION SUBROUTINE
    ' ------------------------------------------------------------------------------------
    ' ------------------------------------------------------------------------------------
    ' 🧾 REVISED: RECEIPT GENERATION SUBROUTINE (Simplified Summary)
    ' ------------------------------------------------------------------------------------
    Private Sub GenerateAndSaveReceipt()
        ' Define the desired directory and file path
        Const RECEIPT_DIR As String = "C:\Users\ronan\Downloads\2BCleanInfoSys (12)\2BCleanInfoSys\Receipt"
        Dim fileName As String = $"Receipt_Order_{Order.OrderID}_{DateTime.Now.ToString("yyyyMMdd_HHmmss")}.txt"
        Dim filePath As String = Path.Combine(RECEIPT_DIR, fileName)

        Try
            ' 1. Ensure the directory exists
            If Not Directory.Exists(RECEIPT_DIR) Then
                Directory.CreateDirectory(RECEIPT_DIR)
            End If

            ' 2. Build the receipt content
            Dim receiptContent As New StringBuilder()

            receiptContent.AppendLine("==================================================")
            receiptContent.AppendLine("          2B CLEAN LAUNDRY - OFFICIAL RECEIPT     ")
            receiptContent.AppendLine("==================================================")
            receiptContent.AppendLine($"Date: {DateTime.Now:yyyy-MM-dd HH:mm:ss}")
            receiptContent.AppendLine($"Transaction ID: {Order.TransactionID}")
            receiptContent.AppendLine($"Order ID: {Order.OrderID}")
            receiptContent.AppendLine($"Served By Staff ID: {Login.LoggedInUserId}")
            receiptContent.AppendLine("--------------------------------------------------")

            ' A. Service Details
            receiptContent.AppendLine("🧺 LAUNDRY SERVICE")
            receiptContent.AppendLine($"Service Type: {Order.ServiceType}")
            receiptContent.AppendLine($"Load Type: {Order.LoadWeight}")
            receiptContent.AppendLine($"Machine: {Order.MachineName}")
            receiptContent.AppendLine($"Start Time: {Order.StartTime:HH:mm:ss}")
            receiptContent.AppendLine($"End Time: {Order.EndTime:HH:mm:ss}")
            receiptContent.AppendLine($"Service Price: {Order.BasePrice:C}")

            ' B. Products (if any)
            If Order.ProductNames IsNot Nothing AndAlso Order.ProductNames.Count > 0 Then
                receiptContent.AppendLine("--------------------------------------------------")
                receiptContent.AppendLine("🧴 ADD-ON PRODUCTS")
                Dim productTotal As Decimal = 0D
                For i As Integer = 0 To Order.ProductNames.Count - 1
                    Dim productPrice As Decimal = Order.ProductPrices(i) * Order.Quantities(i)
                    productTotal += productPrice
                    receiptContent.AppendLine($"- {Order.ProductNames(i)} (x{Order.Quantities(i)}) @ {Order.ProductPrices(i):C} = {productPrice:C}")
                Next
                receiptContent.AppendLine($"Product Total: {productTotal:C}")
            End If

            ' C. SUMMARY SECTION (Simplified)
            receiptContent.AppendLine("--------------------------------------------------")
            receiptContent.AppendLine("💰 TRANSACTION SUMMARY")
            receiptContent.AppendLine($"GRAND TOTAL: {Order.TotalAmount:C}")
            receiptContent.AppendLine($"Payment Method: {Order.PaymentMethod}")
            receiptContent.AppendLine($"AMOUNT PAID: {Order.AmountPaid:C}")
            receiptContent.AppendLine($"CHANGE: {Order.AmountChange:C}")
            receiptContent.AppendLine("==================================================")
            receiptContent.AppendLine("Thank you for choosing 2B Clean Laundry!")

            ' 3. Write the content to the file
            File.WriteAllText(filePath, receiptContent.ToString())

            MessageBox.Show($"✅ Order successfully saved! Receipt generated at:{vbCrLf}{filePath}", "Success & Receipt Generated", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show($"Warning: Order was saved, but failed to generate receipt: {ex.Message}", "Receipt Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ' === SAVE ORDER TO DATABASE (Fixed for Auto-Increment PK) ===
    Private Sub SaveOrderToDatabase()
        Try
            Dim staffIDForTransaction As Object = GetValidatedStaffID()
            Dim inventoryStatus As String = "STOCKOUT"

            Dim machineID As Integer
            Using connCheck As New MySqlConnection(connectionString)
                connCheck.Open()
                ' Ensure the MachineID is retrieved successfully before the transaction starts
                machineID = GetMachineID(Order.MachineName, connCheck)
            End Using

            ' Calculate iteration count based on the smallest necessary list size
            Dim productCount As Integer = 0
            If Order.ProductIDs IsNot Nothing AndAlso Order.Quantities IsNot Nothing Then
                productCount = Math.Min(Order.ProductIDs.Count, Order.Quantities.Count)
            Else
                productCount = 0
            End If

            ' Variables to hold the new IDs
            Dim transactionID As Integer = 0
            Dim orderID As Integer = 0

            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Using transaction As MySqlTransaction = conn.BeginTransaction()

                    ' --- 1. Insert transaction ---
                    Dim transSql As String = "INSERT INTO tbl_transaction (StaffID, TransactionDate, AmountPaid, PaymentMethod, AmountChange) " &
                                             "VALUES (@StaffID, @TransactionDate, @AmountPaid, @PaymentMethod, @AmountChange); SELECT LAST_INSERT_ID();"
                    Using cmd As New MySqlCommand(transSql, conn, transaction)
                        cmd.Parameters.AddWithValue("@StaffID", staffIDForTransaction)
                        cmd.Parameters.AddWithValue("@TransactionDate", DateTime.Now)
                        cmd.Parameters.AddWithValue("@AmountPaid", Order.AmountPaid)
                        cmd.Parameters.AddWithValue("@PaymentMethod", Order.PaymentMethod)
                        cmd.Parameters.AddWithValue("@AmountChange", Order.AmountChange)
                        transactionID = Convert.ToInt32(cmd.ExecuteScalar())
                        Order.TransactionID = transactionID ' Store new ID globally
                    End Using

                    ' --- 2. Insert order ---
                    Dim orderSql As String = "INSERT INTO tbl_orders (Transaction_ID, StaffID, OrderDate, TotalAmount, MachineID) " &
                                             "VALUES (@TransactionID, @StaffID, @OrderDate, @TotalAmount, @MachineID); SELECT LAST_INSERT_ID();"
                    Using cmd As New MySqlCommand(orderSql, conn, transaction)
                        cmd.Parameters.AddWithValue("@TransactionID", transactionID)
                        cmd.Parameters.AddWithValue("@StaffID", staffIDForTransaction)
                        cmd.Parameters.AddWithValue("@OrderDate", DateTime.Now)
                        cmd.Parameters.AddWithValue("@TotalAmount", Order.TotalAmount) ' Use TotalAmount here
                        cmd.Parameters.AddWithValue("@MachineID", machineID)
                        orderID = Convert.ToInt32(cmd.ExecuteScalar())
                        Order.OrderID = orderID ' Store new ID globally
                    End Using

                    ' --- 3. Insert order service ---
                    Dim serviceSql As String = "INSERT INTO tbl_order_service (OrderID, LoadWeight, ServiceType, BasePrice, EstimatedTime) " &
                                               "VALUES (@OrderID, @LoadWeight, @ServiceType, @BasePrice, @EstimatedTime)"
                    Using cmd As New MySqlCommand(serviceSql, conn, transaction)
                        cmd.Parameters.AddWithValue("@OrderID", Order.OrderID) ' Now using the correct, new OrderID
                        cmd.Parameters.AddWithValue("@LoadWeight", Order.LoadWeight)
                        cmd.Parameters.AddWithValue("@ServiceType", Order.ServiceType)
                        cmd.Parameters.AddWithValue("@BasePrice", Order.BasePrice)
                        cmd.Parameters.AddWithValue("@EstimatedTime", Order.EndTime)
                        cmd.ExecuteNonQuery()
                    End Using

                    ' --- 4. Update machine status (tbl_laundry_machine update) ---
                    Dim updateMachineSql As String = "UPDATE tbl_laundry_machine SET Status='In Use', StartTime=@StartTime, EndTime=@EndTime " &
                                                    "WHERE MachineName=@MachineName"
                    Using cmd As New MySqlCommand(updateMachineSql, conn, transaction)
                        cmd.Parameters.AddWithValue("@StartTime", Order.StartTime)
                        cmd.Parameters.AddWithValue("@EndTime", Order.EndTime)
                        cmd.Parameters.AddWithValue("@MachineName", Order.MachineName)
                        cmd.ExecuteNonQuery()
                    End Using

                    ' --- 5. Insert order products & update inventory ---
                    If productCount > 0 Then
                        For i As Integer = 0 To productCount - 1
                            Dim productID As Integer = Order.ProductIDs(i)
                            Dim quantity As Integer = Order.Quantities(i)

                            ' Insert order product
                            Dim productSql As String = "INSERT INTO tbl_order_product (OrderID, ProductID, Quantity) VALUES (@OrderID, @ProductID, @Quantity)"
                            Using cmd As New MySqlCommand(productSql, conn, transaction)
                                cmd.Parameters.AddWithValue("@OrderID", Order.OrderID)
                                cmd.Parameters.AddWithValue("@ProductID", productID)
                                cmd.Parameters.AddWithValue("@Quantity", quantity)
                                cmd.ExecuteNonQuery()
                            End Using

                            ' Update inventory
                            Dim updateStockSql As String = "UPDATE tbl_inventory SET Stock = Stock - @Quantity WHERE ProductID=@ProductID"
                            Using cmd As New MySqlCommand(updateStockSql, conn, transaction)
                                cmd.Parameters.AddWithValue("@Quantity", quantity)
                                cmd.Parameters.AddWithValue("@ProductID", productID)
                                cmd.ExecuteNonQuery()
                            End Using

                            ' Insert inventory history
                            Dim historySql As String = "INSERT INTO tbl_inventory_history (ProductID, QuantityChange, InventoryStatus, StaffID, ChangeDate) " &
                                                        "VALUES (@ProductID, @QuantityChange, @InventoryStatus, @StaffID, @ChangeDate)"
                            Using cmd As New MySqlCommand(historySql, conn, transaction)
                                cmd.Parameters.AddWithValue("@ProductID", productID)
                                cmd.Parameters.AddWithValue("@QuantityChange", -quantity)
                                cmd.Parameters.AddWithValue("@InventoryStatus", inventoryStatus)
                                cmd.Parameters.AddWithValue("@StaffID", staffIDForTransaction)
                                cmd.Parameters.AddWithValue("@ChangeDate", DateTime.Now)
                                cmd.ExecuteNonQuery()
                            End Using
                        Next
                    End If

                    ' Final Commit
                    transaction.Commit()
                End Using
            End Using

            ' 6. Generate receipt AFTER successful commit
            GenerateAndSaveReceipt()

            ' 7. Reload machine statuses (to show the machine as "In Use")
            LoadMachineStatuses()

            ' 8. Clear the Order module for the next transaction (crucial step)
            Order.ClearOrder()

            ' 9. Return to the dashboard (or stay, depending on desired flow)
            ' Me.Hide() 

        Catch ex As Exception
            MessageBox.Show("Error saving order: " & ex.Message & vbCrLf & "Transaction rolled back.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    ' === MACHINE BUTTON CLICK ===
    Private Sub MachineButton_Click(sender As Object, e As EventArgs) Handles btnWasher1.Click, btnWasher2.Click, btnWasher3.Click, btnDryer1.Click, btnDryer2.Click, btnDryer3.Click, btnWasherDryer1.Click, btnWasherDryer2.Click, btnWasherDryer3.Click
        Dim btn As Button = DirectCast(sender, Button)

        If Order.LoadType Is Nothing OrElse String.IsNullOrWhiteSpace(Order.LoadType) Then
            MessageBox.Show("Please select a Load Type first in the payment screen.", "Missing Details", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Correctly map the button name (btn.Name) to the exact MachineName in the database
        Dim machineName As String
        Select Case btn.Name
            Case "btnWasher1" : machineName = "Machine Washer 1"
            Case "btnWasher2" : machineName = "Machine Washer 2"
            Case "btnWasher3" : machineName = "Machine Washer 3"
            Case "btnDryer1" : machineName = "Machine Dryer 1"
            Case "btnDryer2" : machineName = "Machine Dryer 2"
            Case "btnDryer3" : machineName = "Machine Dryer 3"
            Case "btnWasherDryer1" : machineName = "Machine Washer & Dryer 1"
            Case "btnWasherDryer2" : machineName = "Machine Washer & Dryer 2"
            Case "btnWasherDryer3" : machineName = "Machine Washer & Dryer 3"
            Case Else
                MessageBox.Show("Internal Error: Unknown machine button.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
        End Select

        Order.MachineName = machineName
        Order.MachineType = Order.ServiceType ' This line is likely redundant but kept for consistency

        Dim startTime As DateTime = GetNextAvailableTime(machineName)
        Order.StartTime = startTime

        Dim estimated As TimeSpan = GetEstimatedTime(Order.LoadType)
        Order.EndTime = startTime.Add(estimated)

        MessageBox.Show($"Machine: {Order.MachineName}" & vbCrLf &
                        $"Start: {Order.StartTime:yyyy-MM-dd HH:mm:ss}" & vbCrLf &
                        $"End: {Order.EndTime:yyyy-MM-dd HH:mm:ss}", "Machine Scheduled", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub


    ' === CONFIRM ORDER BUTTON ===
    Private Sub btnConfirm_Click(sender As Object, e As EventArgs) Handles btnConfirm.Click
        If String.IsNullOrWhiteSpace(Order.MachineName) Then
            MessageBox.Show("Please select and schedule a machine first.", "Missing Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim confirm = MessageBox.Show("Are you sure you want to confirm this order and save the transaction?", "Confirm Order", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirm = DialogResult.Yes Then
            SaveOrderToDatabase()
        End If
    End Sub

End Class