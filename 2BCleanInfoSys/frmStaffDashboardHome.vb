Imports MySql.Data.MySqlClient
Imports System.Drawing.Drawing2D

Public Class frmStaffDashboardHome
    Private db As DbExecutor
    Private WithEvents timerClock As New Timer()

    ' === Shared Instances for Option 2 ===
    Public serviceForm As New frmStaffService()
    Public productForm As New frmStaffProduct()
    Public paymentForm As New frmStaffPayment()
    Public machineForm As New frmStaffMachine()

    ' === FORM LOAD ===
    Private Sub frmStaffDashboardHome_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Initialize DB connection
        Dim connStr As String = "Server=localhost;Database=db_2bcleanlaundry;Uid=root;Pwd=;"
        db = New DbExecutor(connStr)

        InitializeUI()
        lblNOwner.Text = LoggedInUsername
        LoadDashboardData()

        ' Assign ParentDashboard to all shared instances
        serviceForm.ParentDashboard = Me
        productForm.ParentDashboard = Me
        paymentForm.ParentDashboard = Me
        machineForm.ParentDashboard = Me

        ' Load Service form by default
        ShowFormInProcess(serviceForm, btnService)

        ' Disable sidebar navigation buttons
        btnService.Enabled = False
        btnProduct.Enabled = False
        btnPayment.Enabled = False
        btnMachine.Enabled = False

        ' Start live clock
        timerClock.Interval = 1000
        timerClock.Start()
    End Sub


    ' === UI Setup ===
    Private Sub InitializeUI()
        DesignHelper.RoundFormEdges(Me, 25)
    End Sub

    ' === Gradient Background ===
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Using brush As New LinearGradientBrush(Me.ClientRectangle,
                                               Color.FromArgb(230, 250, 245),
                                               Color.FromArgb(200, 225, 235),
                                               LinearGradientMode.Vertical)
            e.Graphics.FillRectangle(brush, Me.ClientRectangle)
        End Using
    End Sub

    ' === Load Dashboard Data ===
    Private Sub LoadDashboardData()
        Try
            Dim localNow As DateTime = DateTime.Now
            lblDate.Text = localNow.ToString("MMMM dd, yyyy")
            lblTime.Text = localNow.ToString("hh:mm:ss tt")
        Catch ex As Exception
            MessageBox.Show("Error loading dashboard: " & ex.Message, "Dashboard Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' === Timer Tick for Live Clock ===
    Private Sub timerClock_Tick(sender As Object, e As EventArgs) Handles timerClock.Tick
        Dim localNow As DateTime = DateTime.Now
        lblTime.Text = localNow.ToString("hh:mm:ss tt")
        lblDate.Text = localNow.ToString("MMMM dd, yyyy")
    End Sub

    ' === Load a Form into Panel ===
    Private Sub LoadFormInPanel(childForm As Form, targetPanel As Panel)
        targetPanel.Controls.Clear()
        childForm.TopLevel = False
        childForm.FormBorderStyle = FormBorderStyle.None
        childForm.Dock = DockStyle.Fill
        targetPanel.Controls.Add(childForm)
        childForm.Show()
    End Sub

    ' === Highlight Sidebar Button ===
    Private Sub HighlightSidebarButton(selectedBtn As Button)
        btnService.BackColor = SystemColors.Control
        btnProduct.BackColor = SystemColors.Control
        btnPayment.BackColor = SystemColors.Control
        btnMachine.BackColor = SystemColors.Control

        selectedBtn.BackColor = Color.LightBlue
    End Sub

    ' === Public Method: Show Form and Highlight Button ===
    Public Sub ShowFormInProcess(childForm As Form, highlightBtn As Button)
        LoadFormInPanel(childForm, PnlProcess)
        HighlightSidebarButton(highlightBtn)
    End Sub

    ' === Sidebar Buttons (View-Only) ===
    Private Sub btnService_Click(sender As Object, e As EventArgs) Handles btnService.Click
        ShowFormInProcess(serviceForm, btnService)
    End Sub

    Private Sub btnProduct_Click(sender As Object, e As EventArgs) Handles btnProduct.Click
        ShowFormInProcess(productForm, btnProduct)
    End Sub

    Private Sub btnPayment_Click(sender As Object, e As EventArgs) Handles btnPayment.Click
        ShowFormInProcess(paymentForm, btnPayment)
    End Sub

    Private Sub btnMachine_Click(sender As Object, e As EventArgs) Handles btnMachine.Click
        ShowFormInProcess(machineForm, btnMachine)
    End Sub

    ' === Step Panel Paint (Optional) ===
    Private Sub PnlStep_Paint(sender As Object, e As PaintEventArgs) Handles PnlStep.Paint
        ' Optional custom drawing
    End Sub

End Class
