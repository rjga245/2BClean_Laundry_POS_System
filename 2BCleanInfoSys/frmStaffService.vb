Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports MySql.Data.MySqlClient

Public Class frmStaffService

    Private selectedService As String = ""

    ' Dictionary for pricing & estimated time
    Private loadData As New Dictionary(Of String, (MaxWeight As Double, Wash As Double, Dry As Double, WashDry As Double, Time As String))

    ' Reference to parent dashboard
    Public Property ParentDashboard As frmStaffDashboardHome

    ' Database connection
    Private conn As MySqlConnection

    ' Timer to refresh availability
    Private WithEvents refreshTimer As New Timer()

    ' 🌈 --- Light Blue-Violet Gradient Background ---
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Using brush As New LinearGradientBrush(Me.ClientRectangle,
                                               Color.FromArgb(235, 240, 255),
                                               Color.FromArgb(220, 225, 245),
                                               LinearGradientMode.Vertical)
            e.Graphics.FillRectangle(brush, Me.ClientRectangle)
        End Using
    End Sub

    ' --- Form Load ---
    Private Sub frmStaffService_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Initialize DB connection
        conn = New MySqlConnection("Server=localhost;Database=db_2bcleanlaundry;Uid=root;Pwd=;")
        conn.Open()

        ' Fill combo box
        cmbLoadType.Items.Clear()
        cmbLoadType.Items.AddRange({"Light Clothes", "Heavy Clothes", "Comforter (Queen)", "Comforter (King)"})

        ' Define load data
        loadData("Light Clothes") = (8.0, 110, 90, 160, "1.5 – 2 hours")
        loadData("Heavy Clothes") = (6.0, 130, 110, 190, "2 – 2.5 hours")
        loadData("Comforter (Queen)") = (1.0, 160, 130, 230, "2 – 2.5 hours")
        loadData("Comforter (King)") = (1.0, 190, 160, 260, "2.5 – 3 hours")

        ' Apply gradient + circular style to NEXT button
        DesignHelper.ApplyGradientButtonStyle(btnNext,
            Color.FromArgb(180, 210, 255),
            Color.FromArgb(200, 180, 255),
            Color.White, 2, 20)

        btnNext.FlatStyle = FlatStyle.Flat
        btnNext.FlatAppearance.BorderSize = 0

        ' Update buttons based on machine availability
        UpdateServiceButtonStates()

        ' Start timer to refresh every 30 seconds
        refreshTimer.Interval = 30000
        refreshTimer.Start()
    End Sub

    ' ==========================
    ' SERVICE SELECTION BUTTONS
    ' ==========================
    Private Sub btnWash_Click(sender As Object, e As EventArgs) Handles btnWash.Click
        selectedService = "WASH"
        HighlightSelectedButton(btnWash)
    End Sub

    Private Sub btnDry_Click(sender As Object, e As EventArgs) Handles btnDry.Click
        selectedService = "DRY"
        HighlightSelectedButton(btnDry)
    End Sub
    Private Sub btnWashDry_Click(sender As Object, e As EventArgs) Handles btnWashDry.Click
        selectedService = "WASH & DRY"
        HighlightSelectedButton(btnWashDry)
    End Sub

    Private Sub HighlightSelectedButton(selectedBtn As Button)
        ' Reset buttons to availability color (respecting selected load type)
        Dim loadType As String = If(cmbLoadType.SelectedIndex >= 0, cmbLoadType.SelectedItem.ToString(), "")
        btnWash.BackColor = If(IsMachineTypeAvailable("Washer", loadType), Color.LightGreen, Color.LightCoral)
        btnDry.BackColor = If(IsMachineTypeAvailable("Dryer", loadType), Color.LightGreen, Color.LightCoral)
        btnWashDry.BackColor = If(IsMachineTypeAvailable("Washer & Dryer", loadType), Color.LightGreen, Color.LightCoral)

        ' Highlight the selected service button
        selectedBtn.BackColor = Color.LightBlue
    End Sub

    ' ==========================
    ' NEXT BUTTON
    ' ==========================
    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        ' --- Validation ---
        If selectedService = "" Then
            MessageBox.Show("Please select a service (Wash, Dry, or Wash & Dry).", "Missing Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If cmbLoadType.SelectedIndex = -1 Then
            MessageBox.Show("Please select a load type.", "Missing Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If String.IsNullOrWhiteSpace(txtLoadWeight.Text) Then
            MessageBox.Show("Please enter the load weight.", "Missing Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim weight As Double
        If Not Double.TryParse(txtLoadWeight.Text, weight) Then
            MessageBox.Show("Please enter a valid numeric weight.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim selectedLoad = cmbLoadType.SelectedItem.ToString()
        Dim info = loadData(selectedLoad)

        Dim basePrice As Double
        Select Case selectedService
            Case "WASH" : basePrice = info.Wash
            Case "DRY" : basePrice = info.Dry
            Case "WASH & DRY" : basePrice = info.WashDry
        End Select

        Dim price As Double = 0
        If Not selectedLoad.Contains("Comforter") Then
            If weight <= info.MaxWeight Then
                price = basePrice
            Else
                price = basePrice * (weight / info.MaxWeight)
            End If
        Else
            price = basePrice
            If weight <> 1 Then
                MessageBox.Show("Comforter load must be exactly 1 piece.", "Invalid Load", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
        End If

        ' --- Generate unique IDs ---
        Order.OrderServiceID = GenerateOrderServiceID()
        Order.LoadType = selectedLoad       ' <-- save selected LoadType
        Order.OrderID = GenerateOrderID()
        Order.ServiceType = selectedService
        Order.LoadWeight = weight
        Order.BasePrice = price
        Order.EstimatedTime = info.Time

        ' --- Load Product Form ---
        If ParentDashboard IsNot Nothing Then
            ParentDashboard.ShowFormInProcess(ParentDashboard.productForm, ParentDashboard.btnProduct)
            ParentDashboard.productForm.Show()
        End If

        Me.Hide()
    End Sub

    Private Function GenerateOrderServiceID() As Integer
        Return CInt(Int((100000 * Rnd()) + 1))
    End Function

    Private Function GenerateOrderID() As Integer
        Return CInt(Int((10000 * Rnd()) + 1))
    End Function

    ' ==========================
    ' MACHINE AVAILABILITY LOGIC
    ' ==========================
    Private Function IsMachineTypeAvailable(machineType As String, Optional loadType As String = "") As Boolean
        Try
            ' SQL: check availability for the machine type
            ' You can extend this query if certain load types are restricted for some machines
            Dim sql As String = "SELECT COUNT(*) FROM tbl_laundry_machine WHERE MachineType=@MachineType AND Status='Available'"
            Using cmd As New MySqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@MachineType", machineType)
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                Return (count > 0)
            End Using
        Catch ex As Exception
            MessageBox.Show("Error checking machine availability: " & ex.Message)
            Return False
        End Try
    End Function


    Private Sub UpdateServiceButtonStates(Optional loadType As String = "")
        ' Map buttons to machine types
        Dim buttonMapping As New Dictionary(Of Button, String) From {
        {btnWash, "Washer"},
        {btnDry, "Dryer"},
        {btnWashDry, "Washer & Dryer"}
    }

        For Each kvp In buttonMapping
            Dim btn As Button = kvp.Key
            Dim machineType As String = kvp.Value

            ' Check availability, optionally considering LoadType if needed
            If IsMachineTypeAvailable(machineType, loadType) Then
                btn.BackColor = Color.LightGreen
                btn.Enabled = True
            Else
                btn.BackColor = Color.LightCoral
                btn.Enabled = False
            End If
        Next
    End Sub


    ' ==========================
    ' LoadType selection triggers update
    ' ==========================
    Private Sub cmbLoadType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbLoadType.SelectedIndexChanged
        ' When user selects a load type, refresh button availability
        Dim loadType As String = cmbLoadType.SelectedItem.ToString()
        UpdateServiceButtonStates(loadType)
    End Sub


    ' Refresh availability every 30 seconds
    Private Sub refreshTimer_Tick(sender As Object, e As EventArgs) Handles refreshTimer.Tick
        UpdateServiceButtonStates()
    End Sub

End Class
