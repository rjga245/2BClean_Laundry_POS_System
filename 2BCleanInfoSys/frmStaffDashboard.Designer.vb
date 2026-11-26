<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmStaffDashboard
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
        pnlMain = New Panel()
        pnlSidebar = New Panel()
        btnAccountSettings = New Button()
        btnStaffLogout = New Button()
        btnStaffDashboardHome = New Button()
        btnMachineManagemant = New Button()
        btnInventoryManagement = New Button()
        pnlSidebar.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlMain
        ' 
        pnlMain.AutoScroll = True
        pnlMain.Location = New Point(242, 3)
        pnlMain.Name = "pnlMain"
        pnlMain.Size = New Size(955, 699)
        pnlMain.TabIndex = 3
        ' 
        ' pnlSidebar
        ' 
        pnlSidebar.Controls.Add(btnAccountSettings)
        pnlSidebar.Controls.Add(btnStaffLogout)
        pnlSidebar.Controls.Add(btnStaffDashboardHome)
        pnlSidebar.Controls.Add(btnMachineManagemant)
        pnlSidebar.Controls.Add(btnInventoryManagement)
        pnlSidebar.Location = New Point(-1, -3)
        pnlSidebar.Name = "pnlSidebar"
        pnlSidebar.Size = New Size(245, 667)
        pnlSidebar.TabIndex = 2
        ' 
        ' btnAccountSettings
        ' 
        btnAccountSettings.BackColor = Color.White
        btnAccountSettings.FlatStyle = FlatStyle.Flat
        btnAccountSettings.Font = New Font("Agency FB", 13.8F)
        btnAccountSettings.Location = New Point(27, 283)
        btnAccountSettings.Name = "btnAccountSettings"
        btnAccountSettings.Size = New Size(189, 51)
        btnAccountSettings.TabIndex = 7
        btnAccountSettings.Text = "Account Settings"
        btnAccountSettings.UseVisualStyleBackColor = False
        ' 
        ' btnStaffLogout
        ' 
        btnStaffLogout.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(128))
        btnStaffLogout.FlatStyle = FlatStyle.Flat
        btnStaffLogout.Font = New Font("Agency FB", 13.8F)
        btnStaffLogout.Location = New Point(27, 591)
        btnStaffLogout.Name = "btnStaffLogout"
        btnStaffLogout.Size = New Size(189, 51)
        btnStaffLogout.TabIndex = 6
        btnStaffLogout.Text = "Logout"
        btnStaffLogout.UseVisualStyleBackColor = False
        ' 
        ' btnStaffDashboardHome
        ' 
        btnStaffDashboardHome.BackColor = Color.White
        btnStaffDashboardHome.FlatStyle = FlatStyle.Flat
        btnStaffDashboardHome.Font = New Font("Agency FB", 13.8F)
        btnStaffDashboardHome.Location = New Point(27, 33)
        btnStaffDashboardHome.Name = "btnStaffDashboardHome"
        btnStaffDashboardHome.Size = New Size(189, 51)
        btnStaffDashboardHome.TabIndex = 5
        btnStaffDashboardHome.Text = "Home"
        btnStaffDashboardHome.UseVisualStyleBackColor = False
        ' 
        ' btnMachineManagemant
        ' 
        btnMachineManagemant.BackColor = Color.White
        btnMachineManagemant.FlatStyle = FlatStyle.Flat
        btnMachineManagemant.Font = New Font("Agency FB", 13.8F)
        btnMachineManagemant.Location = New Point(27, 201)
        btnMachineManagemant.Name = "btnMachineManagemant"
        btnMachineManagemant.Size = New Size(189, 51)
        btnMachineManagemant.TabIndex = 3
        btnMachineManagemant.Text = "Machine Management"
        btnMachineManagemant.UseVisualStyleBackColor = False
        ' 
        ' btnInventoryManagement
        ' 
        btnInventoryManagement.BackColor = Color.White
        btnInventoryManagement.FlatStyle = FlatStyle.Flat
        btnInventoryManagement.Font = New Font("Agency FB", 13.8F)
        btnInventoryManagement.Location = New Point(27, 115)
        btnInventoryManagement.Name = "btnInventoryManagement"
        btnInventoryManagement.Size = New Size(189, 51)
        btnInventoryManagement.TabIndex = 2
        btnInventoryManagement.Text = "Inventory Management"
        btnInventoryManagement.UseVisualStyleBackColor = False
        ' 
        ' frmStaffDashboard
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1199, 663)
        Controls.Add(pnlMain)
        Controls.Add(pnlSidebar)
        FormBorderStyle = FormBorderStyle.None
        Name = "frmStaffDashboard"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmStaffDashboard"
        pnlSidebar.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlMain As Panel
    Friend WithEvents pnlSidebar As Panel
    Friend WithEvents btnTransactionHistory As Button
    Friend WithEvents btnStaffLogout As Button
    Friend WithEvents btnStaffDashboardHome As Button
    Friend WithEvents btnOwnerActivityLog As Button
    Friend WithEvents btnMachineManagemant As Button
    Friend WithEvents btnInventoryManagement As Button
    Friend WithEvents btnAccountSettings As Button
End Class
