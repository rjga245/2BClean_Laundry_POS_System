<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmStaffChangePassword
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
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        txtCurrentPassword = New TextBox()
        txtNewPassword = New TextBox()
        txtConfirmPassword = New TextBox()
        btnConfirm = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(96, 64)
        Label1.Name = "Label1"
        Label1.Size = New Size(163, 28)
        Label1.TabIndex = 0
        Label1.Text = "Current Password"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(96, 111)
        Label2.Name = "Label2"
        Label2.Size = New Size(137, 28)
        Label2.TabIndex = 1
        Label2.Text = "New Password"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(96, 156)
        Label3.Name = "Label3"
        Label3.Size = New Size(168, 28)
        Label3.TabIndex = 2
        Label3.Text = "Confirm Password"
        ' 
        ' txtCurrentPassword
        ' 
        txtCurrentPassword.Location = New Point(307, 68)
        txtCurrentPassword.Name = "txtCurrentPassword"
        txtCurrentPassword.Size = New Size(202, 27)
        txtCurrentPassword.TabIndex = 3
        ' 
        ' txtNewPassword
        ' 
        txtNewPassword.Location = New Point(307, 115)
        txtNewPassword.Name = "txtNewPassword"
        txtNewPassword.Size = New Size(202, 27)
        txtNewPassword.TabIndex = 4
        ' 
        ' txtConfirmPassword
        ' 
        txtConfirmPassword.Location = New Point(307, 160)
        txtConfirmPassword.Name = "txtConfirmPassword"
        txtConfirmPassword.Size = New Size(202, 27)
        txtConfirmPassword.TabIndex = 5
        ' 
        ' btnConfirm
        ' 
        btnConfirm.Location = New Point(429, 233)
        btnConfirm.Name = "btnConfirm"
        btnConfirm.Size = New Size(106, 39)
        btnConfirm.TabIndex = 6
        btnConfirm.Text = "Confirm"
        btnConfirm.UseVisualStyleBackColor = True
        ' 
        ' frmStaffChangePassword
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(631, 310)
        Controls.Add(btnConfirm)
        Controls.Add(txtConfirmPassword)
        Controls.Add(txtNewPassword)
        Controls.Add(txtCurrentPassword)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "frmStaffChangePassword"
        Text = "frmStaffChangePassword"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtCurrentPassword As TextBox
    Friend WithEvents txtNewPassword As TextBox
    Friend WithEvents txtConfirmPassword As TextBox
    Friend WithEvents btnConfirm As Button
End Class
