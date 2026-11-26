<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmStaffUpdateAccount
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
        Panel1 = New Panel()
        btnUpdate = New Button()
        txtAddress = New TextBox()
        txtContactNo = New TextBox()
        txtEmail = New TextBox()
        txtFullName = New TextBox()
        txtUsername = New TextBox()
        Label7 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.Controls.Add(btnUpdate)
        Panel1.Controls.Add(txtAddress)
        Panel1.Controls.Add(txtContactNo)
        Panel1.Controls.Add(txtEmail)
        Panel1.Controls.Add(txtFullName)
        Panel1.Controls.Add(txtUsername)
        Panel1.Controls.Add(Label7)
        Panel1.Controls.Add(Label6)
        Panel1.Controls.Add(Label5)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(Label1)
        Panel1.Dock = DockStyle.Fill
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(800, 347)
        Panel1.TabIndex = 3
        ' 
        ' btnUpdate
        ' 
        btnUpdate.Location = New Point(504, 265)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(103, 55)
        btnUpdate.TabIndex = 13
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = True
        ' 
        ' txtAddress
        ' 
        txtAddress.Location = New Point(571, 192)
        txtAddress.Name = "txtAddress"
        txtAddress.Size = New Size(167, 27)
        txtAddress.TabIndex = 12
        ' 
        ' txtContactNo
        ' 
        txtContactNo.Location = New Point(571, 139)
        txtContactNo.Name = "txtContactNo"
        txtContactNo.Size = New Size(167, 27)
        txtContactNo.TabIndex = 11
        ' 
        ' txtEmail
        ' 
        txtEmail.Location = New Point(571, 92)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(167, 27)
        txtEmail.TabIndex = 10
        ' 
        ' txtFullName
        ' 
        txtFullName.Location = New Point(223, 139)
        txtFullName.Name = "txtFullName"
        txtFullName.Size = New Size(167, 27)
        txtFullName.TabIndex = 8
        ' 
        ' txtUsername
        ' 
        txtUsername.Location = New Point(223, 92)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(167, 27)
        txtUsername.TabIndex = 7
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label7.Location = New Point(443, 188)
        Label7.Name = "Label7"
        Label7.Size = New Size(81, 28)
        Label7.TabIndex = 6
        Label7.Text = "Address"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label6.Location = New Point(443, 135)
        Label6.Name = "Label6"
        Label6.Size = New Size(118, 28)
        Label6.TabIndex = 5
        Label6.Text = "Contact No."
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label5.Location = New Point(443, 88)
        Label5.Name = "Label5"
        Label5.Size = New Size(63, 28)
        Label5.TabIndex = 4
        Label5.Text = "Email"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label3.Location = New Point(101, 135)
        Label3.Name = "Label3"
        Label3.Size = New Size(105, 28)
        Label3.TabIndex = 2
        Label3.Text = "Full Name"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label2.Location = New Point(101, 88)
        Label2.Name = "Label2"
        Label2.Size = New Size(103, 28)
        Label2.TabIndex = 1
        Label2.Text = "Username"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 18F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(294, 22)
        Label1.Name = "Label1"
        Label1.Size = New Size(242, 41)
        Label1.TabIndex = 0
        Label1.Text = "Update Account"
        ' 
        ' frmStaffUpdateAccount
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 347)
        Controls.Add(Panel1)
        Name = "frmStaffUpdateAccount"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmStaffUpdateAccount"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnUpdate As Button
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents txtContactNo As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents txtFullName As TextBox
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
End Class
