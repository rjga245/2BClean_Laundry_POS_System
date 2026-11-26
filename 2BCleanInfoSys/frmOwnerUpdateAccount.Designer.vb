<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmOwnerUpdateAccount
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
        txtEmail = New TextBox()
        Label7 = New Label()
        Panel1 = New Panel()
        cmbStatus = New ComboBox()
        Label4 = New Label()
        btnUpdate = New Button()
        txtAddress = New TextBox()
        txtContactNo = New TextBox()
        txtFullName = New TextBox()
        txtUsername = New TextBox()
        Label6 = New Label()
        Label5 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' txtEmail
        ' 
        txtEmail.Location = New Point(500, 69)
        txtEmail.Margin = New Padding(3, 2, 3, 2)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(147, 23)
        txtEmail.TabIndex = 10
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label7.Location = New Point(388, 141)
        Label7.Name = "Label7"
        Label7.Size = New Size(67, 21)
        Label7.TabIndex = 6
        Label7.Text = "Address"
        ' 
        ' Panel1
        ' 
        Panel1.Controls.Add(cmbStatus)
        Panel1.Controls.Add(Label4)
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
        Panel1.Margin = New Padding(3, 2, 3, 2)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(700, 260)
        Panel1.TabIndex = 2
        ' 
        ' cmbStatus
        ' 
        cmbStatus.FormattingEnabled = True
        cmbStatus.Items.AddRange(New Object() {"ACTIVE", "INACTIVE", "DELETED"})
        cmbStatus.Location = New Point(195, 144)
        cmbStatus.Margin = New Padding(3, 2, 3, 2)
        cmbStatus.Name = "cmbStatus"
        cmbStatus.Size = New Size(147, 23)
        cmbStatus.TabIndex = 15
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label4.Location = New Point(88, 141)
        Label4.Name = "Label4"
        Label4.Size = New Size(55, 21)
        Label4.TabIndex = 14
        Label4.Text = "Status"
        ' 
        ' btnUpdate
        ' 
        btnUpdate.Location = New Point(441, 199)
        btnUpdate.Margin = New Padding(3, 2, 3, 2)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(90, 41)
        btnUpdate.TabIndex = 13
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = True
        ' 
        ' txtAddress
        ' 
        txtAddress.Location = New Point(500, 144)
        txtAddress.Margin = New Padding(3, 2, 3, 2)
        txtAddress.Name = "txtAddress"
        txtAddress.Size = New Size(147, 23)
        txtAddress.TabIndex = 12
        ' 
        ' txtContactNo
        ' 
        txtContactNo.Location = New Point(500, 104)
        txtContactNo.Margin = New Padding(3, 2, 3, 2)
        txtContactNo.Name = "txtContactNo"
        txtContactNo.Size = New Size(147, 23)
        txtContactNo.TabIndex = 11
        ' 
        ' txtFullName
        ' 
        txtFullName.Location = New Point(195, 104)
        txtFullName.Margin = New Padding(3, 2, 3, 2)
        txtFullName.Name = "txtFullName"
        txtFullName.Size = New Size(147, 23)
        txtFullName.TabIndex = 8
        ' 
        ' txtUsername
        ' 
        txtUsername.Location = New Point(195, 69)
        txtUsername.Margin = New Padding(3, 2, 3, 2)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(147, 23)
        txtUsername.TabIndex = 7
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label6.Location = New Point(388, 101)
        Label6.Name = "Label6"
        Label6.Size = New Size(95, 21)
        Label6.TabIndex = 5
        Label6.Text = "Contact No."
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label5.Location = New Point(388, 66)
        Label5.Name = "Label5"
        Label5.Size = New Size(51, 21)
        Label5.TabIndex = 4
        Label5.Text = "Email"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label3.Location = New Point(88, 101)
        Label3.Name = "Label3"
        Label3.Size = New Size(84, 21)
        Label3.TabIndex = 2
        Label3.Text = "Full Name"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label2.Location = New Point(88, 66)
        Label2.Name = "Label2"
        Label2.Size = New Size(82, 21)
        Label2.TabIndex = 1
        Label2.Text = "Username"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 18F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(207, 19)
        Label1.Name = "Label1"
        Label1.Size = New Size(252, 32)
        Label1.TabIndex = 0
        Label1.Text = "Update Staff Account"
        ' 
        ' frmOwnerUpdateAccount
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(700, 260)
        Controls.Add(Panel1)
        Margin = New Padding(3, 2, 3, 2)
        Name = "frmOwnerUpdateAccount"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmOwnerUpdateAccount"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents txtEmail As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents cmbStatus As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents btnUpdate As Button
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents txtContactNo As TextBox
    Friend WithEvents txtFullName As TextBox
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
End Class
