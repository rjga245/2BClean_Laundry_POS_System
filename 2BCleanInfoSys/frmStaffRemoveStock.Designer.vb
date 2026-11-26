<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmStaffRemoveStock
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
        lblUnitPrice = New Label()
        lblUnit = New Label()
        btnConfirm = New Button()
        btnCancel = New Button()
        Label5 = New Label()
        txtStock = New TextBox()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        lblProductName = New Label()
        SuspendLayout()
        ' 
        ' lblUnitPrice
        ' 
        lblUnitPrice.AutoSize = True
        lblUnitPrice.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblUnitPrice.Location = New Point(271, 168)
        lblUnitPrice.Name = "lblUnitPrice"
        lblUnitPrice.Size = New Size(23, 28)
        lblUnitPrice.TabIndex = 21
        lblUnitPrice.Text = "0"
        ' 
        ' lblUnit
        ' 
        lblUnit.AutoSize = True
        lblUnit.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblUnit.Location = New Point(271, 128)
        lblUnit.Name = "lblUnit"
        lblUnit.Size = New Size(23, 28)
        lblUnit.TabIndex = 20
        lblUnit.Text = "0"
        ' 
        ' btnConfirm
        ' 
        btnConfirm.Location = New Point(287, 292)
        btnConfirm.Name = "btnConfirm"
        btnConfirm.Size = New Size(94, 29)
        btnConfirm.TabIndex = 19
        btnConfirm.Text = "Confirm"
        btnConfirm.UseVisualStyleBackColor = True
        ' 
        ' btnCancel
        ' 
        btnCancel.Location = New Point(157, 292)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(94, 29)
        btnCancel.TabIndex = 18
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = True
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(133, 30)
        Label5.Name = "Label5"
        Label5.Size = New Size(205, 41)
        Label5.TabIndex = 17
        Label5.Text = "Remove Stock"
        ' 
        ' txtStock
        ' 
        txtStock.Location = New Point(230, 221)
        txtStock.Name = "txtStock"
        txtStock.Size = New Size(151, 27)
        txtStock.TabIndex = 16
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(133, 220)
        Label4.Name = "Label4"
        Label4.Size = New Size(60, 28)
        Label4.TabIndex = 15
        Label4.Text = "Stock"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(108, 168)
        Label3.Name = "Label3"
        Label3.Size = New Size(96, 28)
        Label3.TabIndex = 14
        Label3.Text = "Unit Price"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(133, 128)
        Label2.Name = "Label2"
        Label2.Size = New Size(49, 28)
        Label2.TabIndex = 13
        Label2.Text = "Unit"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(86, 86)
        Label1.Name = "Label1"
        Label1.Size = New Size(138, 28)
        Label1.TabIndex = 12
        Label1.Text = "Product Name"
        ' 
        ' lblProductName
        ' 
        lblProductName.AutoSize = True
        lblProductName.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblProductName.Location = New Point(271, 86)
        lblProductName.Name = "lblProductName"
        lblProductName.Size = New Size(64, 28)
        lblProductName.TabIndex = 22
        lblProductName.Text = "Name"
        ' 
        ' frmStaffRemoveStock
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(513, 366)
        Controls.Add(lblProductName)
        Controls.Add(lblUnitPrice)
        Controls.Add(lblUnit)
        Controls.Add(btnConfirm)
        Controls.Add(btnCancel)
        Controls.Add(Label5)
        Controls.Add(txtStock)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "frmStaffRemoveStock"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmStaffRemoveStock"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblUnitPrice As Label
    Friend WithEvents lblUnit As Label
    Friend WithEvents btnConfirm As Button
    Friend WithEvents btnCancel As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents txtStock As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents lblProductName As Label
End Class
