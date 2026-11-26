<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmStaffDashboardHome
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
        Label2 = New Label()
        BackgroundWorker1 = New ComponentModel.BackgroundWorker()
        Label7 = New Label()
        Label6 = New Label()
        lblTime = New Label()
        lblDate = New Label()
        lblNOwner = New Label()
        Label5 = New Label()
        MySqlCommand1 = New MySqlConnector.MySqlCommand()
        PnlStep = New Panel()
        btnMachine = New Button()
        btnPayment = New Button()
        btnProduct = New Button()
        btnService = New Button()
        PnlProcess = New Panel()
        PictureBox1 = New PictureBox()
        PnlStep.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Agency FB", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(222, 112)
        Label2.Name = "Label2"
        Label2.Size = New Size(197, 32)
        Label2.TabIndex = 13
        Label2.Text = "2BClean Laundry Shop"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.Transparent
        Label7.Font = New Font("Agency FB", 13F)
        Label7.Location = New Point(533, 50)
        Label7.Name = "Label7"
        Label7.Size = New Size(36, 23)
        Label7.TabIndex = 19
        Label7.Text = "Time:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Agency FB", 13F)
        Label6.Location = New Point(533, 20)
        Label6.Name = "Label6"
        Label6.Size = New Size(36, 23)
        Label6.TabIndex = 18
        Label6.Text = "Date:"
        ' 
        ' lblTime
        ' 
        lblTime.AutoSize = True
        lblTime.BackColor = Color.Transparent
        lblTime.Font = New Font("Agency FB", 13F)
        lblTime.Location = New Point(585, 50)
        lblTime.Name = "lblTime"
        lblTime.Size = New Size(33, 23)
        lblTime.TabIndex = 17
        lblTime.Text = "Time"
        ' 
        ' lblDate
        ' 
        lblDate.AutoSize = True
        lblDate.BackColor = Color.Transparent
        lblDate.Font = New Font("Agency FB", 13F)
        lblDate.Location = New Point(584, 20)
        lblDate.Name = "lblDate"
        lblDate.Size = New Size(33, 23)
        lblDate.TabIndex = 16
        lblDate.Text = "Date"
        ' 
        ' lblNOwner
        ' 
        lblNOwner.AutoSize = True
        lblNOwner.BackColor = Color.Transparent
        lblNOwner.Font = New Font("Agency FB", 13.8F)
        lblNOwner.Location = New Point(113, 82)
        lblNOwner.Name = "lblNOwner"
        lblNOwner.Size = New Size(35, 24)
        lblNOwner.TabIndex = 15
        lblNOwner.Text = "Staff"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Agency FB", 13.8F)
        Label5.Location = New Point(52, 82)
        Label5.Name = "Label5"
        Label5.Size = New Size(64, 24)
        Label5.TabIndex = 14
        Label5.Text = "Welcome,"
        ' 
        ' MySqlCommand1
        ' 
        MySqlCommand1.CommandTimeout = 0
        MySqlCommand1.Connection = Nothing
        MySqlCommand1.Transaction = Nothing
        MySqlCommand1.UpdatedRowSource = UpdateRowSource.None
        ' 
        ' PnlStep
        ' 
        PnlStep.Controls.Add(btnMachine)
        PnlStep.Controls.Add(btnPayment)
        PnlStep.Controls.Add(btnProduct)
        PnlStep.Controls.Add(btnService)
        PnlStep.Location = New Point(52, 146)
        PnlStep.Margin = New Padding(3, 2, 3, 2)
        PnlStep.Name = "PnlStep"
        PnlStep.Size = New Size(165, 314)
        PnlStep.TabIndex = 20
        ' 
        ' btnMachine
        ' 
        btnMachine.Location = New Point(0, 115)
        btnMachine.Margin = New Padding(3, 2, 3, 2)
        btnMachine.Name = "btnMachine"
        btnMachine.Size = New Size(165, 34)
        btnMachine.TabIndex = 3
        btnMachine.Text = "MACHINE"
        btnMachine.UseVisualStyleBackColor = True
        ' 
        ' btnPayment
        ' 
        btnPayment.Location = New Point(0, 76)
        btnPayment.Margin = New Padding(3, 2, 3, 2)
        btnPayment.Name = "btnPayment"
        btnPayment.Size = New Size(165, 34)
        btnPayment.TabIndex = 2
        btnPayment.Text = "PAYMENT"
        btnPayment.UseVisualStyleBackColor = True
        ' 
        ' btnProduct
        ' 
        btnProduct.Location = New Point(0, 38)
        btnProduct.Margin = New Padding(3, 2, 3, 2)
        btnProduct.Name = "btnProduct"
        btnProduct.Size = New Size(165, 34)
        btnProduct.TabIndex = 1
        btnProduct.Text = "PRODUCT"
        btnProduct.UseVisualStyleBackColor = True
        ' 
        ' btnService
        ' 
        btnService.Location = New Point(0, 0)
        btnService.Margin = New Padding(3, 2, 3, 2)
        btnService.Name = "btnService"
        btnService.Size = New Size(165, 34)
        btnService.TabIndex = 0
        btnService.Text = "SERVICE"
        btnService.UseVisualStyleBackColor = True
        ' 
        ' PnlProcess
        ' 
        PnlProcess.AutoScroll = True
        PnlProcess.Location = New Point(222, 146)
        PnlProcess.Margin = New Padding(3, 2, 3, 2)
        PnlProcess.Name = "PnlProcess"
        PnlProcess.Size = New Size(588, 314)
        PnlProcess.TabIndex = 21
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources._2BCLEAN_LOGO
        PictureBox1.Location = New Point(222, 12)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(102, 84)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 22
        PictureBox1.TabStop = False
        ' 
        ' frmStaffDashboardHome
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(886, 524)
        Controls.Add(PictureBox1)
        Controls.Add(PnlProcess)
        Controls.Add(PnlStep)
        Controls.Add(Label2)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(lblTime)
        Controls.Add(lblDate)
        Controls.Add(lblNOwner)
        Controls.Add(Label5)
        Margin = New Padding(3, 2, 3, 2)
        Name = "frmStaffDashboardHome"
        Text = "frmStaffDashboardHome"
        PnlStep.ResumeLayout(False)
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Label2 As Label
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents lblTime As Label
    Friend WithEvents lblDate As Label
    Friend WithEvents lblNOwner As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents MySqlCommand1 As MySqlConnector.MySqlCommand
    Friend WithEvents PnlStep As Panel
    Friend WithEvents PnlProcess As Panel
    Friend WithEvents btnService As Button
    Friend WithEvents btnMachine As Button
    Friend WithEvents btnPayment As Button
    Friend WithEvents btnProduct As Button
    Friend WithEvents PictureBox1 As PictureBox
End Class
