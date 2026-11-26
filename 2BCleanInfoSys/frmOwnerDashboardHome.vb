Imports MySql.Data.MySqlClient
Imports System.Drawing.Drawing2D

Public Class frmOwnerDashboardHome
    Private db As DbExecutor
    Private WithEvents timerClock As New Timer()

    Private Sub frmOwnerDashboardHome_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' ✅ Initialize database connection
        Dim connStr As String = "Server=localhost;Database=db_2bcleanlaundry;Uid=root;Pwd=;"
        db = New DbExecutor(connStr)

        ' ✅ Apply consistent UI design
        InitializeUI()

        ' ✅ Display logged-in username from global module
        lblNOwner.Text = LoggedInUsername

        ' ✅ Load dashboard data
        LoadDashboardData()

        ' ✅ Start timer for live date/time updates
        timerClock.Interval = 1000
        timerClock.Start()
    End Sub


    ' === UI Setup ===
    Private Sub InitializeUI()
        DesignHelper.RoundFormEdges(Me, 25)
        DesignHelper.MakePanelRounded(pnlTotalStaffAccounts, 20)
    End Sub

    ' 🌈 --- Gradient Background Paint ---
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)

        ' Background gradient that complements sidebar (teal + grey tone)
        Using brush As New LinearGradientBrush(Me.ClientRectangle,
                                               Color.FromArgb(230, 250, 245),   ' Soft Mint top
                                               Color.FromArgb(200, 225, 235),   ' Light Grey-Teal bottom
                                               LinearGradientMode.Vertical)
            e.Graphics.FillRectangle(brush, Me.ClientRectangle)
        End Using
    End Sub

    ' 🎨 --- Panel Gradient Paints ---
    Private Sub pnlTotalStaffAccounts_Paint(sender As Object, e As PaintEventArgs) Handles pnlTotalStaffAccounts.Paint
        Using brush As New LinearGradientBrush(pnlTotalStaffAccounts.ClientRectangle,
                                               Color.FromArgb(210, 240, 235),   ' Light Aqua top
                                               Color.FromArgb(180, 220, 220),   ' Muted Teal bottom
                                               LinearGradientMode.Vertical)
            e.Graphics.FillRectangle(brush, pnlTotalStaffAccounts.ClientRectangle)
        End Using
    End Sub

    ' 📊 --- Load Dashboard Data ---
    Private Sub LoadDashboardData()
        Try
            ' 🧮 Total Staff Accounts
            Dim staffCount = db.ExecuteScalar("SELECT COUNT(*) FROM tbl_staff_info")
            lblTotalStaffAccounts.Text = If(staffCount IsNot Nothing, staffCount.ToString(), "0")


            ' 👑 Owner Name
            'Dim queryOwner As String =
            '"SELECT ui.FullName 
            ' FROM tbl_user_info ui 
            ' INNER JOIN tbl_staff_info s ON ui.UserInfoID = s.UserInfoID
            ' WHERE s.Position = 'Owner' 
            ' LIMIT 1"
            'Dim ownerName = db.ExecuteScalar(queryOwner)
            'lblNOwner.Text = If(ownerName IsNot Nothing AndAlso ownerName.ToString() <> "", ownerName.ToString(), "N/A")

            ' 🕒 Local Date & Time
            Dim localNow As DateTime = DateTime.Now
            lblDate.Text = localNow.ToString("MMMM dd, yyyy")
            lblTime.Text = localNow.ToString("hh:mm:ss tt")

        Catch ex As Exception
            MessageBox.Show("Error loading dashboard: " & ex.Message, "Dashboard Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    ' 🕒 --- Live Clock Update ---
    Private Sub timerClock_Tick(sender As Object, e As EventArgs) Handles timerClock.Tick
        Dim localNow As DateTime = DateTime.Now
        lblTime.Text = localNow.ToString("hh:mm:ss tt")
        lblDate.Text = localNow.ToString("MMMM dd, yyyy")
    End Sub

    Private Sub lblNOwner_Click(sender As Object, e As EventArgs) Handles lblNOwner.Click

    End Sub
End Class