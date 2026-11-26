<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmOwnerSalesReport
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
        Panel4 = New Panel()
        lblTotalSalesToday = New Label()
        Label7 = New Label()
        Label8 = New Label()
        Panel2 = New Panel()
        lblTotalOrders = New Label()
        Label2 = New Label()
        Panel3 = New Panel()
        lblTotalSalesThisMonth = New Label()
        Label6 = New Label()
        Label11 = New Label()
        Label1 = New Label()
        Panel4.SuspendLayout()
        Panel2.SuspendLayout()
        Panel3.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel4
        ' 
        Panel4.BackColor = Color.LightGray
        Panel4.Controls.Add(lblTotalSalesToday)
        Panel4.Controls.Add(Label7)
        Panel4.Controls.Add(Label8)
        Panel4.Location = New Point(283, 121)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(208, 125)
        Panel4.TabIndex = 6
        ' 
        ' lblTotalSalesToday
        ' 
        lblTotalSalesToday.AutoSize = True
        lblTotalSalesToday.Font = New Font("Agency FB", 19.8000011F)
        lblTotalSalesToday.Location = New Point(44, 60)
        lblTotalSalesToday.Name = "lblTotalSalesToday"
        lblTotalSalesToday.Size = New Size(66, 42)
        lblTotalSalesToday.TabIndex = 2
        lblTotalSalesToday.Text = "0.00"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Agency FB", 19.8000011F)
        Label7.Location = New Point(14, 60)
        Label7.Name = "Label7"
        Label7.Size = New Size(42, 42)
        Label7.TabIndex = 1
        Label7.Text = "₱"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Agency FB", 13.8F)
        Label8.Location = New Point(14, 15)
        Label8.Name = "Label8"
        Label8.Size = New Size(131, 28)
        Label8.TabIndex = 0
        Label8.Text = "Total Sales Today"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.LightGray
        Panel2.Controls.Add(lblTotalOrders)
        Panel2.Controls.Add(Label2)
        Panel2.Location = New Point(30, 121)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(208, 125)
        Panel2.TabIndex = 7
        ' 
        ' lblTotalOrders
        ' 
        lblTotalOrders.AutoSize = True
        lblTotalOrders.Font = New Font("Agency FB", 19.8000011F)
        lblTotalOrders.Location = New Point(17, 60)
        lblTotalOrders.Name = "lblTotalOrders"
        lblTotalOrders.Size = New Size(32, 42)
        lblTotalOrders.TabIndex = 2
        lblTotalOrders.Text = "0"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Agency FB", 13.8F)
        Label2.Location = New Point(17, 15)
        Label2.Name = "Label2"
        Label2.Size = New Size(96, 28)
        Label2.TabIndex = 0
        Label2.Text = "Total Orders"
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.LightGray
        Panel3.Controls.Add(lblTotalSalesThisMonth)
        Panel3.Controls.Add(Label6)
        Panel3.Controls.Add(Label11)
        Panel3.Location = New Point(529, 121)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(228, 125)
        Panel3.TabIndex = 9
        ' 
        ' lblTotalSalesThisMonth
        ' 
        lblTotalSalesThisMonth.AutoSize = True
        lblTotalSalesThisMonth.Font = New Font("Agency FB", 19.8000011F)
        lblTotalSalesThisMonth.Location = New Point(44, 60)
        lblTotalSalesThisMonth.Name = "lblTotalSalesThisMonth"
        lblTotalSalesThisMonth.Size = New Size(66, 42)
        lblTotalSalesThisMonth.TabIndex = 2
        lblTotalSalesThisMonth.Text = "0.00"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Agency FB", 19.8000011F)
        Label6.Location = New Point(14, 60)
        Label6.Name = "Label6"
        Label6.Size = New Size(42, 42)
        Label6.TabIndex = 1
        Label6.Text = "₱"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Agency FB", 13.8F)
        Label11.Location = New Point(14, 15)
        Label11.Name = "Label11"
        Label11.Size = New Size(162, 28)
        Label11.TabIndex = 0
        Label11.Text = "Total Sales This Month"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Agency FB", 24F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(30, 22)
        Label1.Name = "Label1"
        Label1.Size = New Size(224, 49)
        Label1.TabIndex = 10
        Label1.Text = "SALES ANALYTICS"
        ' 
        ' frmOwnerSalesAnalytics
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        AutoScroll = True
        BackColor = SystemColors.Control
        ClientSize = New Size(800, 450)
        Controls.Add(Label1)
        Controls.Add(Panel3)
        Controls.Add(Panel2)
        Controls.Add(Panel4)
        Name = "frmOwnerSalesAnalytics"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmSalesAnalytics"
        Panel4.ResumeLayout(False)
        Panel4.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Panel4 As Panel
    Friend WithEvents lblTotalSalesToday As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents lblTotalOrders As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents lblTotalSalesThisMonth As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label1 As Label
End Class
