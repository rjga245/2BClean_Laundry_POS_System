<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmOwnerStaffManagement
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
        lvStaffManagement = New ListView()
        btnAddAccount = New Button()
        btnUpdateAccount = New Button()
        Label1 = New Label()
        txtSearch = New TextBox()
        Label2 = New Label()
        radAscending = New RadioButton()
        radDescending = New RadioButton()
        Label4 = New Label()
        cmbFilterBy = New ComboBox()
        btnRefresh = New Button()
        Label3 = New Label()
        SuspendLayout()
        ' 
        ' lvStaffManagement
        ' 
        lvStaffManagement.FullRowSelect = True
        lvStaffManagement.GridLines = True
        lvStaffManagement.Location = New Point(161, 211)
        lvStaffManagement.Name = "lvStaffManagement"
        lvStaffManagement.Size = New Size(598, 267)
        lvStaffManagement.TabIndex = 0
        lvStaffManagement.UseCompatibleStateImageBehavior = False
        lvStaffManagement.View = View.Details
        ' 
        ' btnAddAccount
        ' 
        btnAddAccount.BackColor = Color.White
        btnAddAccount.FlatStyle = FlatStyle.Flat
        btnAddAccount.Font = New Font("Agency FB", 10.2F)
        btnAddAccount.Location = New Point(30, 106)
        btnAddAccount.Name = "btnAddAccount"
        btnAddAccount.Size = New Size(94, 61)
        btnAddAccount.TabIndex = 1
        btnAddAccount.Text = "Add Account"
        btnAddAccount.UseVisualStyleBackColor = False
        ' 
        ' btnUpdateAccount
        ' 
        btnUpdateAccount.BackColor = Color.White
        btnUpdateAccount.FlatStyle = FlatStyle.Flat
        btnUpdateAccount.Font = New Font("Agency FB", 10.2F)
        btnUpdateAccount.Location = New Point(30, 211)
        btnUpdateAccount.Name = "btnUpdateAccount"
        btnUpdateAccount.Size = New Size(94, 61)
        btnUpdateAccount.TabIndex = 2
        btnUpdateAccount.Text = "Update Account"
        btnUpdateAccount.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Agency FB", 12F)
        Label1.Location = New Point(176, 101)
        Label1.Name = "Label1"
        Label1.Size = New Size(55, 24)
        Label1.TabIndex = 5
        Label1.Text = "Search:"
        ' 
        ' txtSearch
        ' 
        txtSearch.Font = New Font("Agency FB", 12F)
        txtSearch.Location = New Point(238, 94)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(169, 31)
        txtSearch.TabIndex = 6
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Agency FB", 12F)
        Label2.Location = New Point(176, 147)
        Label2.Name = "Label2"
        Label2.Size = New Size(55, 24)
        Label2.TabIndex = 7
        Label2.Text = "Sort By:"
        ' 
        ' radAscending
        ' 
        radAscending.AutoSize = True
        radAscending.Font = New Font("Agency FB", 12F)
        radAscending.Location = New Point(254, 143)
        radAscending.Name = "radAscending"
        radAscending.Size = New Size(90, 28)
        radAscending.TabIndex = 8
        radAscending.TabStop = True
        radAscending.Text = "Ascending"
        radAscending.UseVisualStyleBackColor = True
        ' 
        ' radDescending
        ' 
        radDescending.AutoSize = True
        radDescending.Font = New Font("Agency FB", 12F)
        radDescending.Location = New Point(369, 143)
        radDescending.Name = "radDescending"
        radDescending.Size = New Size(98, 28)
        radDescending.TabIndex = 9
        radDescending.TabStop = True
        radDescending.Text = "Descending"
        radDescending.UseVisualStyleBackColor = True
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Agency FB", 12F)
        Label4.Location = New Point(537, 101)
        Label4.Name = "Label4"
        Label4.Size = New Size(59, 24)
        Label4.TabIndex = 11
        Label4.Text = "Filter By:"
        ' 
        ' cmbFilterBy
        ' 
        cmbFilterBy.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFilterBy.Font = New Font("Agency FB", 12F)
        cmbFilterBy.FormattingEnabled = True
        cmbFilterBy.Location = New Point(608, 94)
        cmbFilterBy.Name = "cmbFilterBy"
        cmbFilterBy.Size = New Size(151, 32)
        cmbFilterBy.TabIndex = 12
        ' 
        ' btnRefresh
        ' 
        btnRefresh.BackColor = Color.White
        btnRefresh.FlatStyle = FlatStyle.Flat
        btnRefresh.Font = New Font("Agency FB", 10.2F)
        btnRefresh.Location = New Point(30, 315)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(94, 61)
        btnRefresh.TabIndex = 13
        btnRefresh.Text = "Refresh"
        btnRefresh.UseVisualStyleBackColor = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Agency FB", 24F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(30, 20)
        Label3.Name = "Label3"
        Label3.Size = New Size(255, 49)
        Label3.TabIndex = 14
        Label3.Text = "STAFF MANAGEMENT"
        ' 
        ' frmOwnerStaffManagement
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        AutoScroll = True
        ClientSize = New Size(800, 624)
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
        Controls.Add(btnAddAccount)
        Controls.Add(lvStaffManagement)
        Name = "frmOwnerStaffManagement"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmStaffManagement"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lvStaffManagement As ListView
    Friend WithEvents btnAddAccount As Button
    Friend WithEvents btnUpdateAccount As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents radAscending As RadioButton
    Friend WithEvents radDescending As RadioButton
    Friend WithEvents Label4 As Label
    Friend WithEvents cmbFilterBy As ComboBox
    Friend WithEvents btnRefresh As Button
    Friend WithEvents Label3 As Label
End Class
