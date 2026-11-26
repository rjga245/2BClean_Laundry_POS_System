<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmOwnerDashboardHome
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
        pnlTotalStaffAccounts = New Panel()
        lblTotalStaffAccounts = New Label()
        Label1 = New Label()
        Label2 = New Label()
        BackgroundWorker1 = New ComponentModel.BackgroundWorker()
        lblNOwner = New Label()
        Label5 = New Label()
        lblDate = New Label()
        lblTime = New Label()
        Label6 = New Label()
        Label7 = New Label()
        MySqlCommand1 = New MySqlConnector.MySqlCommand()
        PictureBox1 = New PictureBox()
        pnlTotalStaffAccounts.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlTotalStaffAccounts
        ' 
        pnlTotalStaffAccounts.BackColor = Color.White
        pnlTotalStaffAccounts.Controls.Add(lblTotalStaffAccounts)
        pnlTotalStaffAccounts.Controls.Add(Label1)
        pnlTotalStaffAccounts.Location = New Point(49, 211)
        pnlTotalStaffAccounts.Name = "pnlTotalStaffAccounts"
        pnlTotalStaffAccounts.Size = New Size(208, 125)
        pnlTotalStaffAccounts.TabIndex = 0
        ' 
        ' lblTotalStaffAccounts
        ' 
        lblTotalStaffAccounts.AutoSize = True
        lblTotalStaffAccounts.BackColor = Color.Transparent
        lblTotalStaffAccounts.Font = New Font("Agency FB", 22.2F)
        lblTotalStaffAccounts.Location = New Point(14, 60)
        lblTotalStaffAccounts.Name = "lblTotalStaffAccounts"
        lblTotalStaffAccounts.Size = New Size(36, 45)
        lblTotalStaffAccounts.TabIndex = 1
        lblTotalStaffAccounts.Text = "0"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Agency FB", 13.8F)
        Label1.Location = New Point(14, 15)
        Label1.Name = "Label1"
        Label1.Size = New Size(143, 28)
        Label1.TabIndex = 0
        Label1.Text = "Total Staff Accounts"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Agency FB", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(209, 23)
        Label2.Name = "Label2"
        Label2.Size = New Size(244, 42)
        Label2.TabIndex = 3
        Label2.Text = "2BClean Laundry Shop"
        ' 
        ' lblNOwner
        ' 
        lblNOwner.AutoSize = True
        lblNOwner.BackColor = Color.Transparent
        lblNOwner.Font = New Font("Agency FB", 13.8F)
        lblNOwner.Location = New Point(123, 105)
        lblNOwner.Name = "lblNOwner"
        lblNOwner.Size = New Size(40, 28)
        lblNOwner.TabIndex = 6
        lblNOwner.Text = "Staff"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Agency FB", 13.8F)
        Label5.Location = New Point(54, 105)
        Label5.Name = "Label5"
        Label5.Size = New Size(74, 28)
        Label5.TabIndex = 5
        Label5.Text = "Welcome,"
        ' 
        ' lblDate
        ' 
        lblDate.AutoSize = True
        lblDate.BackColor = Color.Transparent
        lblDate.Font = New Font("Agency FB", 13F)
        lblDate.Location = New Point(663, 23)
        lblDate.Name = "lblDate"
        lblDate.Size = New Size(42, 26)
        lblDate.TabIndex = 7
        lblDate.Text = "Date"
        ' 
        ' lblTime
        ' 
        lblTime.AutoSize = True
        lblTime.BackColor = Color.Transparent
        lblTime.Font = New Font("Agency FB", 13F)
        lblTime.Location = New Point(664, 61)
        lblTime.Name = "lblTime"
        lblTime.Size = New Size(44, 26)
        lblTime.TabIndex = 8
        lblTime.Text = "Time"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Agency FB", 13F)
        Label6.Location = New Point(603, 23)
        Label6.Name = "Label6"
        Label6.Size = New Size(46, 26)
        Label6.TabIndex = 9
        Label6.Text = "Date:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.Transparent
        Label7.Font = New Font("Agency FB", 13F)
        Label7.Location = New Point(603, 61)
        Label7.Name = "Label7"
        Label7.Size = New Size(48, 26)
        Label7.TabIndex = 10
        Label7.Text = "Time:"
        ' 
        ' MySqlCommand1
        ' 
        MySqlCommand1.CommandTimeout = 0
        MySqlCommand1.Connection = Nothing
        MySqlCommand1.Transaction = Nothing
        MySqlCommand1.UpdatedRowSource = UpdateRowSource.None
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources._2BCLEAN_LOGO
        PictureBox1.Location = New Point(14, 7)
        PictureBox1.Margin = New Padding(3, 4, 3, 4)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(113, 85)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 11
        PictureBox1.TabStop = False
        ' 
        ' frmOwnerDashboardHome
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(950, 675)
        Controls.Add(PictureBox1)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(lblTime)
        Controls.Add(lblDate)
        Controls.Add(lblNOwner)
        Controls.Add(Label5)
        Controls.Add(Label2)
        Controls.Add(pnlTotalStaffAccounts)
        Name = "frmOwnerDashboardHome"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmOwnerDashboardHome"
        pnlTotalStaffAccounts.ResumeLayout(False)
        pnlTotalStaffAccounts.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents pnlTotalStaffAccounts As Panel
    Friend WithEvents lblTotalStaffAccounts As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents lblNOwner As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents lblDate As Label
    Friend WithEvents lblTime As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents MySqlCommand1 As MySqlConnector.MySqlCommand
    Friend WithEvents PictureBox1 As PictureBox
End Class
