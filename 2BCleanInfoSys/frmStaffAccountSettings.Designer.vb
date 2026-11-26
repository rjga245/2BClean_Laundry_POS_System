<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmStaffAccountSettings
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
        btnChangePassword = New Button()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Button2 = New Button()
        lblFullName = New Label()
        lblUsername = New Label()
        lblPassword = New Label()
        lblContactNumber = New Label()
        lblEmail = New Label()
        lblAddress = New Label()
        SuspendLayout()
        ' 
        ' btnChangePassword
        ' 
        btnChangePassword.Location = New Point(585, 265)
        btnChangePassword.Margin = New Padding(3, 4, 3, 4)
        btnChangePassword.Name = "btnChangePassword"
        btnChangePassword.Size = New Size(130, 61)
        btnChangePassword.TabIndex = 0
        btnChangePassword.Text = "Change Password"
        btnChangePassword.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(49, 50)
        Label1.Name = "Label1"
        Label1.Size = New Size(100, 28)
        Label1.TabIndex = 1
        Label1.Text = "Full Name"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(49, 100)
        Label2.Name = "Label2"
        Label2.Size = New Size(99, 28)
        Label2.TabIndex = 2
        Label2.Text = "Username"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(49, 155)
        Label3.Name = "Label3"
        Label3.Size = New Size(93, 28)
        Label3.TabIndex = 3
        Label3.Text = "Password"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(410, 50)
        Label4.Name = "Label4"
        Label4.Size = New Size(157, 28)
        Label4.TabIndex = 4
        Label4.Text = "Contact Number"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(410, 100)
        Label6.Name = "Label6"
        Label6.Size = New Size(59, 28)
        Label6.TabIndex = 6
        Label6.Text = "Email"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(410, 155)
        Label7.Name = "Label7"
        Label7.Size = New Size(82, 28)
        Label7.TabIndex = 7
        Label7.Text = "Address"
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(437, 265)
        Button2.Margin = New Padding(3, 4, 3, 4)
        Button2.Name = "Button2"
        Button2.Size = New Size(130, 61)
        Button2.TabIndex = 8
        Button2.Text = "Update"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' lblFullName
        ' 
        lblFullName.AutoSize = True
        lblFullName.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblFullName.Location = New Point(190, 50)
        lblFullName.Name = "lblFullName"
        lblFullName.Size = New Size(100, 28)
        lblFullName.TabIndex = 9
        lblFullName.Text = "Full Name"
        ' 
        ' lblUsername
        ' 
        lblUsername.AutoSize = True
        lblUsername.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblUsername.Location = New Point(191, 100)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(99, 28)
        lblUsername.TabIndex = 10
        lblUsername.Text = "Username"
        ' 
        ' lblPassword
        ' 
        lblPassword.AutoSize = True
        lblPassword.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblPassword.Location = New Point(197, 155)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(93, 28)
        lblPassword.TabIndex = 11
        lblPassword.Text = "Password"
        ' 
        ' lblContactNumber
        ' 
        lblContactNumber.AutoSize = True
        lblContactNumber.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblContactNumber.Location = New Point(585, 50)
        lblContactNumber.Name = "lblContactNumber"
        lblContactNumber.Size = New Size(157, 28)
        lblContactNumber.TabIndex = 12
        lblContactNumber.Text = "Contact Number"
        ' 
        ' lblEmail
        ' 
        lblEmail.AutoSize = True
        lblEmail.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblEmail.Location = New Point(508, 100)
        lblEmail.Name = "lblEmail"
        lblEmail.Size = New Size(59, 28)
        lblEmail.TabIndex = 13
        lblEmail.Text = "Email"
        ' 
        ' lblAddress
        ' 
        lblAddress.AutoSize = True
        lblAddress.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblAddress.Location = New Point(508, 155)
        lblAddress.Name = "lblAddress"
        lblAddress.Size = New Size(82, 28)
        lblAddress.TabIndex = 14
        lblAddress.Text = "Address"
        ' 
        ' frmStaffAccountSettings
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 509)
        Controls.Add(lblAddress)
        Controls.Add(lblEmail)
        Controls.Add(lblContactNumber)
        Controls.Add(lblPassword)
        Controls.Add(lblUsername)
        Controls.Add(lblFullName)
        Controls.Add(Button2)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(btnChangePassword)
        Margin = New Padding(3, 4, 3, 4)
        Name = "frmStaffAccountSettings"
        Text = "Account Settings"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnChangePassword As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Button2 As Button
    Friend WithEvents lblFullName As Label
    Friend WithEvents lblUsername As Label
    Friend WithEvents lblPassword As Label
    Friend WithEvents lblContactNumber As Label
    Friend WithEvents lblEmail As Label
    Friend WithEvents lblAddress As Label
End Class
