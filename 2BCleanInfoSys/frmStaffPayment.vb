Imports System.IO
Imports System.Drawing.Drawing2D

Public Class frmStaffPayment

    Public Property ParentDashboard As frmStaffDashboardHome

    ' 🌈 --- Light Gradient Background (Soft Blue-Lavender) ---
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Using brush As New LinearGradientBrush(Me.ClientRectangle,
                                               Color.FromArgb(240, 248, 255),    ' Alice Blue (very light)
                                               Color.FromArgb(230, 230, 250),    ' Lavender bottom
                                               LinearGradientMode.Vertical)
            e.Graphics.FillRectangle(brush, Me.ClientRectangle)
        End Using
    End Sub

    Private Sub frmStaffPayment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' --- Initialize payment method combobox ---
        ComboBox1.Items.Clear()
        ComboBox1.Items.AddRange({"Cash", "Gcash", "Card"})
        ComboBox1.SelectedIndex = 0 ' Default to Cash

        ' --- Display the pre-calculated Total Amount from the Order module ---
        DisplayTotalAmount()

        ' 💎 Apply gradient style to buttons
        DesignHelper.ApplyGradientButtonStyle(btnNext,
            Color.FromArgb(180, 210, 255),
            Color.FromArgb(200, 180, 255),
            Color.White, 2, 20)

        DesignHelper.ApplyGradientButtonStyle(btnBack,
            Color.FromArgb(220, 245, 255),
            Color.FromArgb(190, 225, 250),
            Color.White, 2, 20)

        btnNext.FlatStyle = FlatStyle.Flat
        btnNext.FlatAppearance.BorderSize = 0
        btnBack.FlatStyle = FlatStyle.Flat
        btnBack.FlatAppearance.BorderSize = 0
    End Sub

    ' --- Display Total Amount (Use Order.TotalAmount directly) ---
    Private Sub DisplayTotalAmount()
        ' The total amount is calculated in frmStaffProduct and stored in Order.TotalAmount.
        ' We display it here without recalculating to prevent errors.
        lblTotalAmount.Text = Order.TotalAmount.ToString("F2")

        ' Clear the paid amount and change fields on load/refresh
        TextBox1.Text = ""
        lblAmountChange.Text = "0.00"
    End Sub

    ' --- AmountPaid textbox changed ---
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        Dim totalAmount As Double

        ' Use the Order.TotalAmount property as the source of truth
        totalAmount = Order.TotalAmount

        Dim amountPaid As Double
        If Double.TryParse(TextBox1.Text, amountPaid) Then
            Dim change As Double = amountPaid - totalAmount
            lblAmountChange.Text = change.ToString("F2")
        Else
            lblAmountChange.Text = "0.00"
        End If
    End Sub

    ' BACK -> Product
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        If ParentDashboard Is Nothing Then Return
        Dim productForm As frmStaffProduct = ParentDashboard.productForm
        productForm.ParentDashboard = ParentDashboard
        ParentDashboard.ShowFormInProcess(productForm, ParentDashboard.btnProduct)
        productForm.Show()
        Me.Hide()
    End Sub

    ' NEXT -> Machine
    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        If ParentDashboard Is Nothing Then Return

        Dim totalAmount As Double = Order.TotalAmount ' Use Order.TotalAmount directly

        Dim amountPaid As Double
        If Not Double.TryParse(TextBox1.Text, amountPaid) Then
            MessageBox.Show("Please enter a valid amount paid.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If amountPaid < totalAmount Then
            MessageBox.Show("Amount paid must be equal to or greater than the total amount (₱" & totalAmount.ToString("F2") & ").", "Insufficient Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim confirm = MessageBox.Show("Confirm payment of ₱" & totalAmount.ToString("F2") &
                                      " via " & ComboBox1.SelectedItem.ToString() & "?",
                                      "Confirm Payment",
                                      MessageBoxButtons.YesNo,
                                      MessageBoxIcon.Question)
        If confirm = DialogResult.No Then Return

        ' --- 💾 Save payment details to Order module ---
        Order.AmountPaid = amountPaid
        Order.PaymentMethod = ComboBox1.SelectedItem.ToString()
        Order.AmountChange = amountPaid - totalAmount

        ' Note: Order.TotalAmount is already set in frmStaffProduct, so no need to set here.

        MessageBox.Show("Payment confirmed successfully! Proceeding to machine selection.", "Payment Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' --- Proceed to Machine Form ---
        Dim machineForm As frmStaffMachine = ParentDashboard.machineForm
        machineForm.ParentDashboard = ParentDashboard
        ParentDashboard.ShowFormInProcess(machineForm, ParentDashboard.btnMachine)
        machineForm.Show()
        Me.Hide()
    End Sub

End Class