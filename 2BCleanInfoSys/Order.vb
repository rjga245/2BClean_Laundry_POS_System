Module Order
    ' --- Transaction ID ---
    Public TransactionID As Integer ' <--- ADDED: Critical for linking tables and receipt

    ' --- Service info ---
    Public OrderServiceID As Integer
    Public OrderID As Integer
    Public LoadWeight As Double
    Public LoadType As String
    Public ServiceType As String
    Public BasePrice As Double
    Public EstimatedTime As String ' Note: EstimatedTime is a string here, but used as DateTime in DB logic

    ' --- Selected Machine info ---
    Public MachineName As String
    Public MachineType As String
    Public StartTime As DateTime
    Public EndTime As DateTime

    ' --- Product info (allow multiple selections) ---
    Public ProductIDs As New List(Of Integer)
    Public ProductNames As New List(Of String)
    Public ProductPrices As New List(Of Double) ' <--- RENAMED/FIXED: Used in receipt logic
    Public Quantities As New List(Of Integer)

    ' --- Payment info ---
    Public TotalAmount As Double      ' <--- ADDED: The calculated total cost
    Public AmountPaid As Double
    Public PaymentMethod As String
    Public AmountChange As Double

    ' --- Clear all order info ---
    Public Sub ClearOrder()
        TransactionID = 0           ' <--- ADDED to clear
        OrderID = 0
        OrderServiceID = 0
        LoadWeight = 0
        LoadType = ""
        ServiceType = ""
        BasePrice = 0
        EstimatedTime = ""

        MachineName = ""
        MachineType = ""
        StartTime = DateTime.MinValue
        EndTime = DateTime.MinValue

        ProductIDs.Clear()
        ProductNames.Clear()
        ProductPrices.Clear() ' <--- FIXED to clear
        Quantities.Clear()

        TotalAmount = 0             ' <--- ADDED to clear
        AmountPaid = 0
        PaymentMethod = ""
        AmountChange = 0
    End Sub
End Module