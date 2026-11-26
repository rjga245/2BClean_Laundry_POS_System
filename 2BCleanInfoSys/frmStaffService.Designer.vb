<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmStaffService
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
        btnNext = New Button()
        btnWash = New Button()
        btnDry = New Button()
        btnWashDry = New Button()
        Label1 = New Label()
        txtLoadWeight = New TextBox()
        cmbLoadType = New ComboBox()
        Label2 = New Label()
        SuspendLayout()
        ' 
        ' btnNext
        ' 
        btnNext.Font = New Font("Agency FB", 10.8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnNext.Location = New Point(389, 313)
        btnNext.Name = "btnNext"
        btnNext.Size = New Size(121, 45)
        btnNext.TabIndex = 0
        btnNext.Text = "Next"
        btnNext.UseVisualStyleBackColor = True
        ' 
        ' btnWash
        ' 
        btnWash.Font = New Font("Agency FB", 13.2000008F)
        btnWash.Location = New Point(52, 167)
        btnWash.Name = "btnWash"
        btnWash.Size = New Size(111, 112)
        btnWash.TabIndex = 1
        btnWash.Text = "WASH"
        btnWash.UseVisualStyleBackColor = True
        ' 
        ' btnDry
        ' 
        btnDry.Font = New Font("Agency FB", 13.2000008F)
        btnDry.Location = New Point(200, 167)
        btnDry.Name = "btnDry"
        btnDry.Size = New Size(111, 112)
        btnDry.TabIndex = 2
        btnDry.Text = "DRY"
        btnDry.UseVisualStyleBackColor = True
        ' 
        ' btnWashDry
        ' 
        btnWashDry.Font = New Font("Agency FB", 13.2000008F)
        btnWashDry.Location = New Point(346, 167)
        btnWashDry.Name = "btnWashDry"
        btnWashDry.Size = New Size(117, 112)
        btnWashDry.TabIndex = 3
        btnWashDry.Text = "WASH & DRY"
        btnWashDry.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Agency FB", 12F)
        Label1.Location = New Point(99, 53)
        Label1.Name = "Label1"
        Label1.Size = New Size(64, 24)
        Label1.TabIndex = 4
        Label1.Text = "Load Type"
        ' 
        ' txtLoadWeight
        ' 
        txtLoadWeight.Font = New Font("Agency FB", 10.2F)
        txtLoadWeight.Location = New Point(200, 109)
        txtLoadWeight.Name = "txtLoadWeight"
        txtLoadWeight.Size = New Size(149, 28)
        txtLoadWeight.TabIndex = 6
        ' 
        ' cmbLoadType
        ' 
        cmbLoadType.DropDownStyle = ComboBoxStyle.DropDownList
        cmbLoadType.Font = New Font("Agency FB", 10.2F)
        cmbLoadType.FormattingEnabled = True
        cmbLoadType.Location = New Point(200, 49)
        cmbLoadType.Name = "cmbLoadType"
        cmbLoadType.Size = New Size(149, 30)
        cmbLoadType.TabIndex = 7
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Agency FB", 12F)
        Label2.Location = New Point(99, 113)
        Label2.Name = "Label2"
        Label2.Size = New Size(77, 24)
        Label2.TabIndex = 8
        Label2.Text = "Load Weight"
        ' 
        ' frmStaffService
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(557, 397)
        Controls.Add(Label2)
        Controls.Add(cmbLoadType)
        Controls.Add(txtLoadWeight)
        Controls.Add(Label1)
        Controls.Add(btnWashDry)
        Controls.Add(btnDry)
        Controls.Add(btnWash)
        Controls.Add(btnNext)
        Name = "frmStaffService"
        Text = "frmStaffService"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnNext As Button
    Friend WithEvents btnWash As Button
    Friend WithEvents btnDry As Button
    Friend WithEvents btnWashDry As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents txtLoadWeight As TextBox
    Friend WithEvents cmbLoadType As ComboBox
    Friend WithEvents Label2 As Label
End Class
