Imports System.Drawing.Drawing2D
Imports MySql.Data.MySqlClient


Public Class frmOwnerDashboard

    Private connectionString As String = "Server=localhost;Database=db_2bcleanlaundry;Uid=root;Pwd=;"

    ' === Dashboard Load ===
    Private Sub frmOwnerDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' === Initialize UI for form ===
        DesignHelper.RoundFormEdges(Me, 25)

        ' === Initialize UI for panels ===
        DesignHelper.MakePanelRounded(pnlSidebar, 20)
        DesignHelper.MakePanelRounded(pnlMain, 20)

        ' === Sidebar Buttons (refined teal–grey theme) ===
        DesignHelper.ApplyGradientButtonStyle(btnOwnerDashboardHome,
            Color.FromArgb(200, 245, 240),    ' Soft Mint top
            Color.FromArgb(140, 210, 200),    ' Gentle Teal bottom
            Color.White, 2, 18)

        DesignHelper.ApplyGradientButtonStyle(btnOwnerStaffManagement,
            Color.FromArgb(215, 240, 245),    ' Light Aqua-Grey top
            Color.FromArgb(160, 200, 205),    ' Muted Blue-Teal bottom
            Color.White, 2, 18)

        DesignHelper.ApplyGradientButtonStyle(btnOwnerSalesReport,
            Color.FromArgb(210, 250, 240),    ' Light Mint top
            Color.FromArgb(130, 200, 190),    ' Calm Teal bottom
            Color.White, 2, 18)

        DesignHelper.ApplyGradientButtonStyle(btnTransactionHistory,
            Color.FromArgb(220, 245, 245),    ' Pale Aqua top
            Color.FromArgb(160, 210, 215),    ' Soft Blue-Teal bottom
            Color.White, 2, 18)

        DesignHelper.ApplyGradientButtonStyle(btnAttendanceLogs,
            Color.FromArgb(235, 235, 235),    ' Light Grey top
            Color.FromArgb(190, 190, 190),    ' Warm Grey bottom
            Color.White, 2, 18)

        DesignHelper.ApplyGradientButtonStyle(btnAccountAudit,
            Color.FromArgb(235, 235, 235),    ' Light Grey top
            Color.FromArgb(190, 190, 190),    ' Warm Grey bottom
            Color.White, 2, 18)

        ' === Logout Button (balanced coral–grey tone) ===
        DesignHelper.ApplyGradientButtonStyle(btnOwnerLogout,
            Color.FromArgb(255, 160, 150),    ' Soft Coral top
            Color.FromArgb(210, 100, 100),    ' Muted Red bottom
            Color.White, 2, 18)

        ' === Load the default dashboard content ===
        LoadFormInPanel(New frmOwnerDashboardHome())
        btnOwnerDashboardHome.Select()
    End Sub

    ' === Gradient Sidebar Paint ===
    Private Sub pnlSidebar_Paint(sender As Object, e As PaintEventArgs) Handles pnlSidebar.Paint
        ' Elegant teal-grey sidebar gradient
        Using gradientBrush As New LinearGradientBrush(pnlSidebar.ClientRectangle,
                                                       Color.FromArgb(235, 255, 250),    ' Mint Cream top
                                                       Color.FromArgb(190, 210, 210),    ' Pale Grey-Teal bottom
                                                       LinearGradientMode.Vertical)
            e.Graphics.FillRectangle(gradientBrush, pnlSidebar.ClientRectangle)
        End Using
    End Sub

    ' Keep gradient consistent when resizing
    Private Sub pnlSidebar_Resize(sender As Object, e As EventArgs) Handles pnlSidebar.Resize
        pnlSidebar.Invalidate()
    End Sub

    ' === Load Form Into Main Panel ===
    Private Sub LoadFormInPanel(childForm As Form)
        pnlMain.Controls.Clear()
        childForm.TopLevel = False
        childForm.FormBorderStyle = FormBorderStyle.None
        childForm.Dock = DockStyle.Fill
        pnlMain.Controls.Add(childForm)
        childForm.Show()
    End Sub

    ' === Button Clicks ===
    Private Sub btnOwnerDashboardHome_Click(sender As Object, e As EventArgs) Handles btnOwnerDashboardHome.Click
        LoadFormInPanel(New frmOwnerDashboardHome())
    End Sub
    Private Sub btnOwnerStaffManagement_Click(sender As Object, e As EventArgs) Handles btnOwnerStaffManagement.Click
        LoadFormInPanel(New frmOwnerStaffManagement())
    End Sub
    Private Sub btnOwnerSalesAnalytics_Click(sender As Object, e As EventArgs) Handles btnOwnerSalesReport.Click
        LoadFormInPanel(New frmOwnerSalesReport)
    End Sub
    Private Sub btnTransactionHistory_Click(sender As Object, e As EventArgs) Handles btnTransactionHistory.Click
        LoadFormInPanel(New frmOwnerTransactionHistory)
    End Sub
    Private Sub btnAttendanceLogs_Click(sender As Object, e As EventArgs) Handles btnAttendanceLogs.Click
        LoadFormInPanel(New frmOwnerAttendanceLogs())
    End Sub
    Private Sub btnAccountAudit_Click(sender As Object, e As EventArgs) Handles btnAccountAudit.Click
        LoadFormInPanel(New frmOwnerAccountAudit())
    End Sub


    Public Sub RecordLogoutAttendance()
        Try
            Using conn As New MySqlConnection(connectionString)
                conn.Open()

                ' Update the last attendance record for the logged-in user
                Dim query As String = "
                UPDATE tbl_attendance
                SET ClockOut = @ClockOut,
                    TotalTime = SEC_TO_TIME(TIMESTAMPDIFF(SECOND, ClockIn, @ClockOut))
                WHERE UserInfoID = @UserInfoID AND ClockOut IS NULL
                ORDER BY ClockIn DESC
                LIMIT 1
            "

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@UserInfoID", LoggedInUserId)
                    cmd.Parameters.AddWithValue("@ClockOut", DateTime.Now)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Failed to record logout attendance: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnOwnerLogout_Click(sender As Object, e As EventArgs) Handles btnOwnerLogout.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to log out?",
                                                     "Confirm Logout",
                                                     MessageBoxButtons.YesNo,
                                                     MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            ' Record logout for current user
            RecordLogoutAttendance()

            MessageBox.Show("You have been logged out.", "Logout", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.Hide()
            frmLogin.Show()
        End If
    End Sub

End Class
