<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmStaffAddStock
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
        cmbProductName = New ComboBox()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        txtStock = New TextBox()
        Label5 = New Label()
        btnCancel = New Button()
        btnConfirm = New Button()
        lbUnit = New Label()
        lbUnitPrice = New Label()
        SuspendLayout()
        ' 
        ' cmbProductName
        ' 
        cmbProductName.FormattingEnabled = True
        cmbProductName.Items.AddRange(New Object() {"Powder detergent ", "Liquid detergent", "Fabric conditioner / softene", "Bleach ", "Stain remover ", "Laundry sanitizer ", "Laundry powder ", "Laundry powder sachet "})
        cmbProductName.Location = New Point(214, 82)
        cmbProductName.Margin = New Padding(3, 4, 3, 4)
        cmbProductName.Name = "cmbProductName"
        cmbProductName.Size = New Size(151, 28)
        cmbProductName.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(70, 82)
        Label1.Name = "Label1"
        Label1.Size = New Size(138, 28)
        Label1.TabIndex = 1
        Label1.Text = "Product Name"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(117, 124)
        Label2.Name = "Label2"
        Label2.Size = New Size(49, 28)
        Label2.TabIndex = 2
        Label2.Text = "Unit"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(92, 164)
        Label3.Name = "Label3"
        Label3.Size = New Size(96, 28)
        Label3.TabIndex = 3
        Label3.Text = "Unit Price"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(117, 216)
        Label4.Name = "Label4"
        Label4.Size = New Size(60, 28)
        Label4.TabIndex = 4
        Label4.Text = "Stock"
        ' 
        ' txtStock
        ' 
        txtStock.Location = New Point(214, 217)
        txtStock.Name = "txtStock"
        txtStock.Size = New Size(151, 27)
        txtStock.TabIndex = 5
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(161, 26)
        Label5.Name = "Label5"
        Label5.Size = New Size(153, 41)
        Label5.TabIndex = 6
        Label5.Text = "Add Stock"
        ' 
        ' btnCancel
        ' 
        btnCancel.Location = New Point(141, 288)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(94, 29)
        btnCancel.TabIndex = 7
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = True
        ' 
        ' btnConfirm
        ' 
        btnConfirm.Location = New Point(271, 288)
        btnConfirm.Name = "btnConfirm"
        btnConfirm.Size = New Size(94, 29)
        btnConfirm.TabIndex = 8
        btnConfirm.Text = "Confirm"
        btnConfirm.UseVisualStyleBackColor = True
        ' 
        ' lbUnit
        ' 
        lbUnit.AutoSize = True
        lbUnit.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lbUnit.Location = New Point(255, 124)
        lbUnit.Name = "lbUnit"
        lbUnit.Size = New Size(23, 28)
        lbUnit.TabIndex = 9
        lbUnit.Text = "0"
        ' 
        ' lbUnitPrice
        ' 
        lbUnitPrice.AutoSize = True
        lbUnitPrice.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lbUnitPrice.Location = New Point(255, 164)
        lbUnitPrice.Name = "lbUnitPrice"
        lbUnitPrice.Size = New Size(23, 28)
        lbUnitPrice.TabIndex = 10
        lbUnitPrice.Text = "0"
        ' 
        ' frmStaffAddStock
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(513, 366)
        Controls.Add(lbUnitPrice)
        Controls.Add(lbUnit)
        Controls.Add(btnConfirm)
        Controls.Add(btnCancel)
        Controls.Add(Label5)
        Controls.Add(txtStock)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(cmbProductName)
        Margin = New Padding(3, 4, 3, 4)
        Name = "frmStaffAddStock"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmStaffAddStock"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents cmbProductName As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtStock As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents btnCancel As Button
    Friend WithEvents btnConfirm As Button
    Friend WithEvents lbUnit As Label
    Friend WithEvents lbUnitPrice As Label
End Class
