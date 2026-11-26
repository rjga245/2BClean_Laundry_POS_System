<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmOwnerDeleteAccount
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
        Label3 = New Label()
        btnRefresh = New Button()
        cmbFilterBy = New ComboBox()
        Label4 = New Label()
        radDescending = New RadioButton()
        radAscending = New RadioButton()
        Label2 = New Label()
        txtSearch = New TextBox()
        Label1 = New Label()
        btnUpdateAccount = New Button()
        lvDeleteAccount = New ListView()
        SuspendLayout()
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Agency FB", 24F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(25, 9)
        Label3.Name = "Label3"
        Label3.Size = New Size(175, 40)
        Label3.TabIndex = 26
        Label3.Text = "DELETE ACCOUNT"
        ' 
        ' btnRefresh
        ' 
        btnRefresh.BackColor = Color.White
        btnRefresh.FlatStyle = FlatStyle.Flat
        btnRefresh.Font = New Font("Agency FB", 10.2F)
        btnRefresh.Location = New Point(29, 236)
        btnRefresh.Margin = New Padding(3, 2, 3, 2)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(82, 46)
        btnRefresh.TabIndex = 25
        btnRefresh.Text = "Refresh"
        btnRefresh.UseVisualStyleBackColor = False
        ' 
        ' cmbFilterBy
        ' 
        cmbFilterBy.Font = New Font("Agency FB", 12F)
        cmbFilterBy.FormattingEnabled = True
        cmbFilterBy.Location = New Point(535, 70)
        cmbFilterBy.Margin = New Padding(3, 2, 3, 2)
        cmbFilterBy.Name = "cmbFilterBy"
        cmbFilterBy.Size = New Size(133, 28)
        cmbFilterBy.TabIndex = 24
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Agency FB", 12F)
        Label4.Location = New Point(473, 76)
        Label4.Name = "Label4"
        Label4.Size = New Size(48, 20)
        Label4.TabIndex = 23
        Label4.Text = "Filter By:"
        ' 
        ' radDescending
        ' 
        radDescending.AutoSize = True
        radDescending.Font = New Font("Agency FB", 12F)
        radDescending.Location = New Point(326, 107)
        radDescending.Margin = New Padding(3, 2, 3, 2)
        radDescending.Name = "radDescending"
        radDescending.Size = New Size(75, 24)
        radDescending.TabIndex = 22
        radDescending.TabStop = True
        radDescending.Text = "Descending"
        radDescending.UseVisualStyleBackColor = True
        ' 
        ' radAscending
        ' 
        radAscending.AutoSize = True
        radAscending.Font = New Font("Agency FB", 12F)
        radAscending.Location = New Point(225, 107)
        radAscending.Margin = New Padding(3, 2, 3, 2)
        radAscending.Name = "radAscending"
        radAscending.Size = New Size(70, 24)
        radAscending.TabIndex = 21
        radAscending.TabStop = True
        radAscending.Text = "Ascending"
        radAscending.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Agency FB", 12F)
        Label2.Location = New Point(157, 110)
        Label2.Name = "Label2"
        Label2.Size = New Size(46, 20)
        Label2.TabIndex = 20
        Label2.Text = "Sort By:"
        ' 
        ' txtSearch
        ' 
        txtSearch.Font = New Font("Agency FB", 12F)
        txtSearch.Location = New Point(211, 70)
        txtSearch.Margin = New Padding(3, 2, 3, 2)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(148, 26)
        txtSearch.TabIndex = 19
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Agency FB", 12F)
        Label1.Location = New Point(157, 76)
        Label1.Name = "Label1"
        Label1.Size = New Size(43, 20)
        Label1.TabIndex = 18
        Label1.Text = "Search:"
        ' 
        ' btnUpdateAccount
        ' 
        btnUpdateAccount.BackColor = Color.White
        btnUpdateAccount.FlatStyle = FlatStyle.Flat
        btnUpdateAccount.Font = New Font("Agency FB", 10.2F)
        btnUpdateAccount.Location = New Point(29, 158)
        btnUpdateAccount.Margin = New Padding(3, 2, 3, 2)
        btnUpdateAccount.Name = "btnUpdateAccount"
        btnUpdateAccount.Size = New Size(82, 46)
        btnUpdateAccount.TabIndex = 17
        btnUpdateAccount.Text = "Delete Account"
        btnUpdateAccount.UseVisualStyleBackColor = False
        ' 
        ' lvDeleteAccount
        ' 
        lvDeleteAccount.FullRowSelect = True
        lvDeleteAccount.GridLines = True
        lvDeleteAccount.Location = New Point(144, 158)
        lvDeleteAccount.Margin = New Padding(3, 2, 3, 2)
        lvDeleteAccount.Name = "lvDeleteAccount"
        lvDeleteAccount.Size = New Size(524, 201)
        lvDeleteAccount.TabIndex = 15
        lvDeleteAccount.UseCompatibleStateImageBehavior = False
        lvDeleteAccount.View = View.Details
        ' 
        ' frmOwnerDeleteAccount
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(700, 440)
        Controls.Add(Label3)
        Controls.Add(btnRefresh)
        Controls.Add(cmbFilterBy)
        Controls.Add(Label4)
        Controls.Add(radDescending)
        Controls.Add(radAscending)
        Controls.Add(Label2)
        Controls.Add(txtSearch)
        Controls.Add(Label1)
        Controls.Add(btnUpdateAccount)
        Controls.Add(lvDeleteAccount)
        Margin = New Padding(3, 2, 3, 2)
        Name = "frmOwnerDeleteAccount"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmOwnerDeleteAccount"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label3 As Label
    Friend WithEvents btnRefresh As Button
    Friend WithEvents cmbFilterBy As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents radDescending As RadioButton
    Friend WithEvents radAscending As RadioButton
    Friend WithEvents Label2 As Label
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnUpdateAccount As Button
    Friend WithEvents btnAddAccount As Button
    Friend WithEvents lvDeleteAccount As ListView
End Class
