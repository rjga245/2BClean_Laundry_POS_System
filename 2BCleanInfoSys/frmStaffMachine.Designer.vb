<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmStaffMachine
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
        btnConfirm = New Button()
        btnWasher1 = New Button()
        btnWasher2 = New Button()
        btnWasher3 = New Button()
        btnDryer1 = New Button()
        btnWasherDryer1 = New Button()
        btnDryer2 = New Button()
        btnWasherDryer2 = New Button()
        btnDryer3 = New Button()
        btnWasherDryer3 = New Button()
        SuspendLayout()
        ' 
        ' btnBack
        ' 
        btnBack.Location = New Point(45, 297)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(121, 45)
        btnBack.TabIndex = 16
        btnBack.Text = "Back"
        btnBack.UseVisualStyleBackColor = True
        ' 
        ' btnConfirm
        ' 
        btnConfirm.Location = New Point(387, 297)
        btnConfirm.Name = "btnConfirm"
        btnConfirm.Size = New Size(121, 45)
        btnConfirm.TabIndex = 18
        btnConfirm.Text = "Confirm"
        btnConfirm.UseVisualStyleBackColor = True
        ' 
        ' btnWasher1
        ' 
        btnWasher1.Location = New Point(45, 30)
        btnWasher1.Name = "btnWasher1"
        btnWasher1.Size = New Size(126, 71)
        btnWasher1.TabIndex = 19
        btnWasher1.Text = "Washer 1"
        btnWasher1.UseVisualStyleBackColor = True
        ' 
        ' btnWasher2
        ' 
        btnWasher2.Location = New Point(45, 107)
        btnWasher2.Name = "btnWasher2"
        btnWasher2.Size = New Size(126, 71)
        btnWasher2.TabIndex = 20
        btnWasher2.Text = "Washer 2"
        btnWasher2.UseVisualStyleBackColor = True
        ' 
        ' btnWasher3
        ' 
        btnWasher3.Location = New Point(45, 184)
        btnWasher3.Name = "btnWasher3"
        btnWasher3.Size = New Size(126, 71)
        btnWasher3.TabIndex = 21
        btnWasher3.Text = "Washer 3"
        btnWasher3.UseVisualStyleBackColor = True
        ' 
        ' btnDryer1
        ' 
        btnDryer1.Location = New Point(217, 30)
        btnDryer1.Name = "btnDryer1"
        btnDryer1.Size = New Size(126, 71)
        btnDryer1.TabIndex = 22
        btnDryer1.Text = "Dryer 1"
        btnDryer1.UseVisualStyleBackColor = True
        ' 
        ' btnWasherDryer1
        ' 
        btnWasherDryer1.Location = New Point(389, 30)
        btnWasherDryer1.Name = "btnWasherDryer1"
        btnWasherDryer1.Size = New Size(126, 71)
        btnWasherDryer1.TabIndex = 23
        btnWasherDryer1.Text = "Washer & Dryer 1"
        btnWasherDryer1.UseVisualStyleBackColor = True
        ' 
        ' btnDryer2
        ' 
        btnDryer2.Location = New Point(217, 107)
        btnDryer2.Name = "btnDryer2"
        btnDryer2.Size = New Size(126, 71)
        btnDryer2.TabIndex = 24
        btnDryer2.Text = "Dryer 2"
        btnDryer2.UseVisualStyleBackColor = True
        ' 
        ' btnWasherDryer2
        ' 
        btnWasherDryer2.Location = New Point(389, 107)
        btnWasherDryer2.Name = "btnWasherDryer2"
        btnWasherDryer2.Size = New Size(126, 71)
        btnWasherDryer2.TabIndex = 25
        btnWasherDryer2.Text = "Washer & Dryer 2"
        btnWasherDryer2.UseVisualStyleBackColor = True
        ' 
        ' btnDryer3
        ' 
        btnDryer3.Location = New Point(217, 184)
        btnDryer3.Name = "btnDryer3"
        btnDryer3.Size = New Size(126, 71)
        btnDryer3.TabIndex = 26
        btnDryer3.Text = "Dryer 3"
        btnDryer3.UseVisualStyleBackColor = True
        ' 
        ' btnWasherDryer3
        ' 
        btnWasherDryer3.Location = New Point(389, 184)
        btnWasherDryer3.Name = "btnWasherDryer3"
        btnWasherDryer3.Size = New Size(126, 71)
        btnWasherDryer3.TabIndex = 27
        btnWasherDryer3.Text = "Washer & Dryer 3"
        btnWasherDryer3.UseVisualStyleBackColor = True
        ' 
        ' frmStaffMachine
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(557, 397)
        Controls.Add(btnWasherDryer3)
        Controls.Add(btnDryer3)
        Controls.Add(btnWasherDryer2)
        Controls.Add(btnDryer2)
        Controls.Add(btnWasherDryer1)
        Controls.Add(btnDryer1)
        Controls.Add(btnWasher3)
        Controls.Add(btnWasher2)
        Controls.Add(btnWasher1)
        Controls.Add(btnConfirm)
        Controls.Add(btnBack)
        Name = "frmStaffMachine"
        Text = "frmStaffMachine"
        ResumeLayout(False)
    End Sub
    Friend WithEvents btnBack As Button
    Friend WithEvents btnConfirm As Button
    Friend WithEvents btnWasher1 As Button
    Friend WithEvents btnWasher2 As Button
    Friend WithEvents btnWasher3 As Button
    Friend WithEvents btnDryer1 As Button
    Friend WithEvents btnWasherDryer1 As Button
    Friend WithEvents btnDryer2 As Button
    Friend WithEvents btnWasherDryer2 As Button
    Friend WithEvents btnDryer3 As Button
    Friend WithEvents btnWasherDryer3 As Button
End Class
