Imports MySql.Data.MySqlClient

Public Class LaundryServiceManager
    Private ReadOnly db As DbExecutor

    Public Sub New(dbExecutor As DbExecutor)
        db = dbExecutor
    End Sub

    ' ============================
    ' PRODUCT FUNCTIONS
    ' ============================
    Public Function AddProduct(productName As String, unitPrice As Decimal, stock As Integer, staffID As Integer) As Boolean
        Try
            Dim success = db.ExecuteTransaction(Function(cmd)
                                                    ' 1. Insert product
                                                    cmd.CommandText = "INSERT INTO product (ProductName, UnitPrice, Stock) VALUES (@name, @price, @stock)"
                                                    cmd.Parameters.Clear()
                                                    cmd.Parameters.AddWithValue("@name", productName)
                                                    cmd.Parameters.AddWithValue("@price", unitPrice)
                                                    cmd.Parameters.AddWithValue("@stock", stock)
                                                    cmd.ExecuteNonQuery()

                                                    Dim productId = cmd.LastInsertedId
                                                    If productId <= 0 Then Throw New Exception("Failed to retrieve inserted ProductID.")

                                                    ' 2. Insert inventory log
                                                    cmd.CommandText = "INSERT INTO inventory (ProductID, QuantityChange, Reason, StaffID) VALUES (@pid, @qty, 'PURCHASE', @staff)"
                                                    cmd.Parameters.Clear()
                                                    cmd.Parameters.AddWithValue("@pid", productId)
                                                    cmd.Parameters.AddWithValue("@qty", stock)
                                                    cmd.Parameters.AddWithValue("@staff", staffID)
                                                    cmd.ExecuteNonQuery()

                                                    Return True
                                                End Function)

            If Not success Then Throw New Exception(db.errorMessage)
            Return True

        Catch ex As Exception
            db.errorMessage = $"AddProduct failed: {ex.Message}"
            Return False
        End Try
    End Function

    ' ============================
    ' TRANSACTION FUNCTIONS
    ' ============================
    Public Function CreateTransaction(customerID As Integer, staffID As Integer, totalAmount As Decimal, paymentMethod As String) As Integer
        Try
            Dim result = db.ExecuteScalar(
                "INSERT INTO transaction (CustomerID, StaffID, TotalAmount, PaymentMethod)
                 VALUES (@cid, @sid, @total, @method);
                 SELECT LAST_INSERT_ID();",
                ("@cid", customerID), ("@sid", staffID), ("@total", totalAmount), ("@method", paymentMethod))

            If result Is Nothing Then Throw New Exception("Failed to create transaction: " & db.errorMessage)
            Return Convert.ToInt32(result)

        Catch ex As Exception
            db.errorMessage = $"CreateTransaction failed: {ex.Message}"
            Return -1
        End Try
    End Function

    Public Function AddTransactionProduct(transactionID As Integer, productID As Integer, qty As Integer, price As Decimal) As Boolean
        Try
            Dim rows = db.ExecuteNonQuery(
                "INSERT INTO transaction_product (TransactionID, ProductID, Quantity, Price)
                 VALUES (@tid, @pid, @qty, @price)",
                ("@tid", transactionID), ("@pid", productID), ("@qty", qty), ("@price", price))

            If rows <= 0 Then Throw New Exception(db.errorMessage)
            Return True

        Catch ex As Exception
            db.errorMessage = $"AddTransactionProduct failed: {ex.Message}"
            Return False
        End Try
    End Function

    Public Function AddTransactionService(transactionID As Integer, serviceID As Integer, qty As Integer, price As Decimal) As Boolean
        Try
            Dim rows = db.ExecuteNonQuery(
                "INSERT INTO transaction_service (TransactionID, ServiceID, Quantity, Price)
                 VALUES (@tid, @sid, @qty, @price)",
                ("@tid", transactionID), ("@sid", serviceID), ("@qty", qty), ("@price", price))

            If rows <= 0 Then Throw New Exception(db.errorMessage)
            Return True

        Catch ex As Exception
            db.errorMessage = $"AddTransactionService failed: {ex.Message}"
            Return False
        End Try
    End Function

    ' ============================
    ' FEEDBACK FUNCTIONS
    ' ============================
    Public Function SubmitFeedback(customerID As Integer, transactionID As Integer, rating As Integer, comments As String) As Boolean
        Try
            Dim rows = db.ExecuteNonQuery(
                "INSERT INTO feedback (CustomerID, TransactionID, Rating, Comments)
                 VALUES (@cid, @tid, @rating, @comment)",
                ("@cid", customerID), ("@tid", transactionID), ("@rating", rating), ("@comment", comments))

            If rows <= 0 Then Throw New Exception(db.errorMessage)
            Return True

        Catch ex As Exception
            db.errorMessage = $"SubmitFeedback failed: {ex.Message}"
            Return False
        End Try
    End Function

End Class
