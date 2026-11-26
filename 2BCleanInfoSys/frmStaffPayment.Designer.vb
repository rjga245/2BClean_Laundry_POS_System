<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmStaffPayment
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
        btnBack = New Button()
        btnNext = New Button()
        Label2 = New Label()
        Label1 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        TextBox1 = New TextBox()
        ComboBox1 = New ComboBox()
        lblTotalAmount = New Label()
        lblAmountChange = New Label()
        SuspendLayout()
        ' 
        ' btnBack
        ' 
        btnBack.Font = New Font("Agency FB", 10.8F)
        btnBack.Location = New Point(44, 298)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(121, 45)
        btnBack.TabIndex = 13
        btnBack.Text = "Back"
        btnBack.UseVisualStyleBackColor = True
        ' 
        ' btnNext
        ' 
        btnNext.Font = New Font("Agency FB", 10.8F)
        btnNext.Location = New Point(392, 298)
        btnNext.Name = "btnNext"
        btnNext.Size = New Size(121, 45)
        btnNext.TabIndex = 12
        btnNext.Text = "Next"
        btnNext.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Agency FB", 12F)
        Label2.Location = New Point(58, 38)
        Label2.Name = "Label2"
        Label2.Size = New Size(83, 24)
        Label2.TabIndex = 15
        Label2.Text = "Total Amount"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Agency FB", 12F)
        Label1.Location = New Point(58, 78)
        Label1.Name = "Label1"
        Label1.Size = New Size(82, 24)
        Label1.TabIndex = 16
        Label1.Text = "Amount Paid"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Agency FB", 12F)
        Label3.Location = New Point(58, 120)
        Label3.Name = "Label3"
        Label3.Size = New Size(104, 24)
        Label3.TabIndex = 17
        Label3.Text = "Payment Method"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Agency FB", 12F)
        Label4.Location = New Point(58, 160)
        Label4.Name = "Label4"
        Label4.Size = New Size(100, 24)
        Label4.TabIndex = 18
        Label4.Text = "Amount Change"
        ' 
        ' TextBox1
        ' 
        TextBox1.BackColor = Color.White
        TextBox1.Font = New Font("Agency FB", 10.2F)
        TextBox1.Location = New Point(228, 78)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(115, 28)
        TextBox1.TabIndex = 19
        ' 
        ' ComboBox1
        ' 
        ComboBox1.BackColor = Color.White
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox1.Font = New Font("Agency FB", 10.2F)
        ComboBox1.FormattingEnabled = True
        ComboBox1.Location = New Point(228, 120)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(171, 30)
        ComboBox1.TabIndex = 20
        ' 
        ' lblTotalAmount
        ' 
        lblTotalAmount.AutoSize = True
        lblTotalAmount.BackColor = Color.Transparent
        lblTotalAmount.Font = New Font("Agency FB", 13.2000008F)
        lblTotalAmount.Location = New Point(243, 38)
        lblTotalAmount.Name = "lblTotalAmount"
        lblTotalAmount.Size = New Size(22, 28)
        lblTotalAmount.TabIndex = 21
        lblTotalAmount.Text = "0"
        ' 
        ' lblAmountChange
        ' 
        lblAmountChange.AutoSize = True
        lblAmountChange.BackColor = Color.Transparent
        lblAmountChange.Font = New Font("Agency FB", 13.2000008F)
        lblAmountChange.Location = New Point(243, 160)
        lblAmountChange.Name = "lblAmountChange"
        lblAmountChange.Size = New Size(22, 28)
        lblAmountChange.TabIndex = 22
        lblAmountChange.Text = "0"
        ' 
        ' frmStaffPayment
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(557, 397)
        Controls.Add(lblAmountChange)
        Controls.Add(lblTotalAmount)
        Controls.Add(ComboBox1)
        Controls.Add(TextBox1)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label1)
        Controls.Add(Label2)
        Controls.Add(btnBack)
        Controls.Add(btnNext)
        Name = "frmStaffPayment"
        Text = "frmStaffPayment"
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents btnBack As Button
    Friend WithEvents btnNext As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents lblTotalAmount As Label
    Friend WithEvents lblAmountChange As Label
End Class
