<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmOwnerDashboard
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        pnlSidebar = New Panel()
        btnAccountAudit = New Button()
        btnTransactionHistory = New Button()
        btnOwnerLogout = New Button()
        btnOwnerDashboardHome = New Button()
        btnAttendanceLogs = New Button()
        btnOwnerSalesReport = New Button()
        btnOwnerStaffManagement = New Button()
        pnlMain = New Panel()
        pnlSidebar.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlSidebar
        ' 
        pnlSidebar.Controls.Add(btnAccountAudit)
        pnlSidebar.Controls.Add(btnTransactionHistory)
        pnlSidebar.Controls.Add(btnOwnerLogout)
        pnlSidebar.Controls.Add(btnOwnerDashboardHome)
        pnlSidebar.Controls.Add(btnAttendanceLogs)
        pnlSidebar.Controls.Add(btnOwnerSalesReport)
        pnlSidebar.Controls.Add(btnOwnerStaffManagement)
        pnlSidebar.Location = New Point(0, -3)
        pnlSidebar.Name = "pnlSidebar"
        pnlSidebar.Size = New Size(223, 636)
        pnlSidebar.TabIndex = 0
        ' 
        ' btnAccountAudit
        ' 
        btnAccountAudit.BackColor = Color.White
        btnAccountAudit.FlatStyle = FlatStyle.Flat
        btnAccountAudit.Font = New Font("Agency FB", 13.8F)
        btnAccountAudit.Location = New Point(28, 469)
        btnAccountAudit.Name = "btnAccountAudit"
        btnAccountAudit.Size = New Size(166, 51)
        btnAccountAudit.TabIndex = 8
        btnAccountAudit.Text = "Account Audit"
        btnAccountAudit.UseVisualStyleBackColor = False
        ' 
        ' btnTransactionHistory
        ' 
        btnTransactionHistory.BackColor = Color.White
        btnTransactionHistory.FlatStyle = FlatStyle.Flat
        btnTransactionHistory.Font = New Font("Agency FB", 13.8F)
        btnTransactionHistory.Location = New Point(28, 290)
        btnTransactionHistory.Name = "btnTransactionHistory"
        btnTransactionHistory.Size = New Size(166, 51)
        btnTransactionHistory.TabIndex = 7
        btnTransactionHistory.Text = "Transaction History"
        btnTransactionHistory.UseVisualStyleBackColor = False
        ' 
        ' btnOwnerLogout
        ' 
        btnOwnerLogout.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(128))
        btnOwnerLogout.FlatStyle = FlatStyle.Flat
        btnOwnerLogout.Font = New Font("Agency FB", 13.8F)
        btnOwnerLogout.Location = New Point(28, 561)
        btnOwnerLogout.Name = "btnOwnerLogout"
        btnOwnerLogout.Size = New Size(166, 51)
        btnOwnerLogout.TabIndex = 6
        btnOwnerLogout.Text = "Logout"
        btnOwnerLogout.UseVisualStyleBackColor = False
        ' 
        ' btnOwnerDashboardHome
        ' 
        btnOwnerDashboardHome.BackColor = Color.White
        btnOwnerDashboardHome.FlatStyle = FlatStyle.Flat
        btnOwnerDashboardHome.Font = New Font("Agency FB", 13.8F)
        btnOwnerDashboardHome.Location = New Point(28, 33)
        btnOwnerDashboardHome.Name = "btnOwnerDashboardHome"
        btnOwnerDashboardHome.Size = New Size(166, 51)
        btnOwnerDashboardHome.TabIndex = 5
        btnOwnerDashboardHome.Text = "Home"
        btnOwnerDashboardHome.UseVisualStyleBackColor = False
        ' 
        ' btnAttendanceLogs
        ' 
        btnAttendanceLogs.BackColor = Color.White
        btnAttendanceLogs.FlatStyle = FlatStyle.Flat
        btnAttendanceLogs.Font = New Font("Agency FB", 13.8F)
        btnAttendanceLogs.Location = New Point(28, 380)
        btnAttendanceLogs.Name = "btnAttendanceLogs"
        btnAttendanceLogs.Size = New Size(166, 51)
        btnAttendanceLogs.TabIndex = 4
        btnAttendanceLogs.Text = "Attendance Logs"
        btnAttendanceLogs.UseVisualStyleBackColor = False
        ' 
        ' btnOwnerSalesReport
        ' 
        btnOwnerSalesReport.BackColor = Color.White
        btnOwnerSalesReport.FlatStyle = FlatStyle.Flat
        btnOwnerSalesReport.Font = New Font("Agency FB", 13.8F)
        btnOwnerSalesReport.Location = New Point(28, 201)
        btnOwnerSalesReport.Name = "btnOwnerSalesReport"
        btnOwnerSalesReport.Size = New Size(166, 51)
        btnOwnerSalesReport.TabIndex = 3
        btnOwnerSalesReport.Text = "Sales Report"
        btnOwnerSalesReport.UseVisualStyleBackColor = False
        ' 
        ' btnOwnerStaffManagement
        ' 
        btnOwnerStaffManagement.BackColor = Color.White
        btnOwnerStaffManagement.FlatStyle = FlatStyle.Flat
        btnOwnerStaffManagement.Font = New Font("Agency FB", 13.8F)
        btnOwnerStaffManagement.Location = New Point(28, 114)
        btnOwnerStaffManagement.Name = "btnOwnerStaffManagement"
        btnOwnerStaffManagement.Size = New Size(166, 51)
        btnOwnerStaffManagement.TabIndex = 2
        btnOwnerStaffManagement.Text = "Staff Management"
        btnOwnerStaffManagement.UseVisualStyleBackColor = False
        ' 
        ' pnlMain
        ' 
        pnlMain.Location = New Point(223, 1)
        pnlMain.Name = "pnlMain"
        pnlMain.Size = New Size(827, 632)
        pnlMain.TabIndex = 1
        ' 
        ' frmOwnerDashboard
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1048, 632)
        Controls.Add(pnlMain)
        Controls.Add(pnlSidebar)
        FormBorderStyle = FormBorderStyle.None
        Name = "frmOwnerDashboard"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmOwnerDashboard"
        pnlSidebar.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlSidebar As Panel
    Friend WithEvents pnlMain As Panel
    Friend WithEvents btnAttendanceLogs As Button
    Friend WithEvents btnOwnerSalesReport As Button
    Friend WithEvents btnOwnerStaffManagement As Button
    Friend WithEvents btnOwnerDashboardHome As Button
    Friend WithEvents btnOwnerLogout As Button
    Friend WithEvents btnTransactionHistory As Button
    Friend WithEvents btnAccountAudit As Button
End Class
