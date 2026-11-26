Imports System.Drawing.Drawing2D
' Make sure MySql.Data.MySqlClient is imported if database interaction is required later

Public Class frmStaffProduct

    Public Property ParentDashboard As frmStaffDashboardHome

    ' --- Product Price Mapping ---
    Private ProductPrices As New Dictionary(Of String, Double) From {
        {"PD", 120},    ' Powder Detergent
        {"LD", 150},    ' Liquid Detergent
        {"FC", 130},    ' Fabric Conditioner
        {"Bleach", 90},
        {"SR", 180},    ' Stain Remover
        {"LC", 160},    ' Laundry Sanitizer
        {"LP", 1000},   ' Laundry Powder 25kg
        {"LPS", 40}     ' Laundry Powder Sachet
    }

    ' --- Product ID Mapping (Crucial for DB insertion) ---
    ' NOTE: This dictionary should map the short code to the actual ProductID from tbl_inventory. 
    ' Assuming ProductID 1-8 corresponds to the above list in order.
    Private ProductIDsMap As New Dictionary(Of String, Integer) From {
        {"PD", 1},
        {"LD", 2},
        {"FC", 3},
        {"Bleach", 4},
        {"SR", 5},
        {"LC", 6},
        {"LP", 7},
        {"LPS", 8}
    }


    ' 🌈 --- Light Gradient Background (Soft Blue-Lavender) ---
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)

        ' Gentle pastel gradient for the whole form
        Using brush As New LinearGradientBrush(Me.ClientRectangle,
                                               Color.FromArgb(240, 248, 255),   ' Alice Blue (very light)
                                               Color.FromArgb(230, 230, 250),   ' Lavender bottom
                                               LinearGradientMode.Vertical)
            e.Graphics.FillRectangle(brush, Me.ClientRectangle)
        End Using
    End Sub

    ' --- Form Load ---
    Private Sub frmStaffProduct_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Rounded panels for product sections
        Try
            For Each ctrl As Control In Me.Controls
                If TypeOf ctrl Is Panel Then
                    DesignHelper.MakePanelRounded(DirectCast(ctrl, Panel), 20)
                End If
            Next
        Catch
        End Try

        ' 💎 Apply light gradient styles to buttons
        DesignHelper.ApplyGradientButtonStyle(btnNext,
            Color.FromArgb(200, 220, 255),   ' Soft powder blue top
            Color.FromArgb(170, 190, 250),   ' Gentle periwinkle bottom
            Color.White, 2, 20)

        DesignHelper.ApplyGradientButtonStyle(btnBack,
            Color.FromArgb(220, 245, 255),   ' Pale aqua top
            Color.FromArgb(190, 225, 250),   ' Light blue bottom
            Color.White, 2, 20)
    End Sub

    ' --- NEXT -> Payment ---
    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        If ParentDashboard Is Nothing Then Return

        ' --- Clear previous selections ---
        Order.ProductIDs.Clear()         ' <--- Added Clear
        Order.ProductNames.Clear()
        Order.ProductPrices.Clear()      ' <--- CORRECTED: Used new name
        Order.Quantities.Clear()
        Order.TotalAmount = Order.BasePrice ' Start TotalAmount with the Base Price (from Service screen)

        ' --- Helper to add product if textbox has a value ---
        Dim AddProduct = Sub(name As String, txtBox As TextBox)
                             Dim qty As Integer = 0
                             If Not String.IsNullOrWhiteSpace(txtBox.Text) AndAlso Integer.TryParse(txtBox.Text, qty) AndAlso qty > 0 Then

                                 Dim price As Double = ProductPrices(name)
                                 Dim productID As Integer = ProductIDsMap(name)
                                 Dim subtotal As Double = price * qty

                                 Order.ProductIDs.Add(productID)    ' <--- Added Product ID
                                 Order.ProductNames.Add(name)
                                 Order.ProductPrices.Add(price)     ' <--- CORRECTED: Used new name
                                 Order.Quantities.Add(qty)

                                 Order.TotalAmount += subtotal      ' <--- Calculate Total
                             End If
                         End Sub


        ' --- Check all textboxes ---
        AddProduct("PD", txtPD)
        AddProduct("LD", txtLD)
        AddProduct("FC", txtFC)
        AddProduct("Bleach", txtBleach)
        AddProduct("SR", txtSR)
        AddProduct("LC", txtLC)
        AddProduct("LP", txtLP)
        AddProduct("LPS", txtLPS)

        ' --- Confirmation message ---
        Dim confirmMsg As String = $"Service Base Price: ₱{Order.BasePrice:F2}{vbCrLf}"

        If Order.ProductNames.Count = 0 Then
            confirmMsg = "You have not selected any product. " & confirmMsg & "Final Total: ₱" & Order.BasePrice.ToString("F2") & vbCrLf & "Continue?"
        Else
            confirmMsg &= "--- Added Products ---" & vbCrLf
            For i As Integer = 0 To Order.ProductNames.Count - 1
                Dim subtotal = Order.ProductPrices(i) * Order.Quantities(i) ' <--- CORRECTED: Used new name
                confirmMsg &= $"- {Order.ProductNames(i)} | Price: ₱{Order.ProductPrices(i):F2} | Qty: {Order.Quantities(i)} | Subtotal: ₱{subtotal:F2}{vbCrLf}" ' <--- CORRECTED: Used new name
            Next
            confirmMsg &= "------------------------" & vbCrLf
            confirmMsg &= $"GRAND TOTAL: ₱{Order.TotalAmount:F2}{vbCrLf}"
            confirmMsg &= "Confirm this order?"
        End If

        Dim result = MessageBox.Show(confirmMsg, "Confirm Order", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.No Then Return

        ' --- Navigate to Payment form ---
        Dim paymentForm As frmStaffPayment = ParentDashboard.paymentForm
        paymentForm.ParentDashboard = ParentDashboard
        ParentDashboard.ShowFormInProcess(paymentForm, ParentDashboard.btnPayment)
        paymentForm.Show()
        Me.Hide()
    End Sub

    ' --- BACK -> Service ---
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        If ParentDashboard Is Nothing Then Return

        Dim serviceForm As frmStaffService = ParentDashboard.serviceForm
        serviceForm.ParentDashboard = ParentDashboard
        ParentDashboard.ShowFormInProcess(serviceForm, ParentDashboard.btnService)
        serviceForm.Show()
        Me.Hide()
    End Sub

    ' --- Restrict product textboxes to numeric input only ---
    Private Sub NumericOnly_KeyPress(sender As Object, e As KeyPressEventArgs) _
        Handles txtPD.KeyPress, txtLD.KeyPress, txtFC.KeyPress, txtBleach.KeyPress,
                txtSR.KeyPress, txtLC.KeyPress, txtLP.KeyPress, txtLPS.KeyPress

        Dim txtBox As TextBox = DirectCast(sender, TextBox)

        ' Only allow digits and control keys (backspace, delete). 
        ' Since quantity must be a whole number, we remove the decimal point logic.
        If Char.IsDigit(e.KeyChar) OrElse Char.IsControl(e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If
    End Sub

End Class