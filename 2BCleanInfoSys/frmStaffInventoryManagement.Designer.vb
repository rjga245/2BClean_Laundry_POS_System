<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmStaffInventoryManagement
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
        btnRemoveStock = New Button()
        btnAddStock = New Button()
        lvInventoryManagement = New ListView()
        SuspendLayout()
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Agency FB", 24F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(32, 20)
        Label3.Name = "Label3"
        Label3.Size = New Size(311, 49)
        Label3.TabIndex = 26
        Label3.Text = "INVENTORY MANAGEMENT"
        ' 
        ' btnRefresh
        ' 
        btnRefresh.BackColor = Color.White
        btnRefresh.FlatStyle = FlatStyle.Flat
        btnRefresh.Font = New Font("Agency FB", 10.2F)
        btnRefresh.Location = New Point(32, 315)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(94, 61)
        btnRefresh.TabIndex = 25
        btnRefresh.Text = "Refresh"
        btnRefresh.UseVisualStyleBackColor = False
        ' 
        ' cmbFilterBy
        ' 
        cmbFilterBy.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFilterBy.Font = New Font("Agency FB", 12F)
        cmbFilterBy.FormattingEnabled = True
        cmbFilterBy.Location = New Point(610, 94)
        cmbFilterBy.Name = "cmbFilterBy"
        cmbFilterBy.Size = New Size(151, 32)
        cmbFilterBy.TabIndex = 24
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Agency FB", 12F)
        Label4.Location = New Point(539, 101)
        Label4.Name = "Label4"
        Label4.Size = New Size(59, 24)
        Label4.TabIndex = 23
        Label4.Text = "Filter By:"
        ' 
        ' radDescending
        ' 
        radDescending.AutoSize = True
        radDescending.Font = New Font("Agency FB", 12F)
        radDescending.Location = New Point(371, 143)
        radDescending.Name = "radDescending"
        radDescending.Size = New Size(98, 28)
        radDescending.TabIndex = 22
        radDescending.TabStop = True
        radDescending.Text = "Descending"
        radDescending.UseVisualStyleBackColor = True
        ' 
        ' radAscending
        ' 
        radAscending.AutoSize = True
        radAscending.Font = New Font("Agency FB", 12F)
        radAscending.Location = New Point(256, 143)
        radAscending.Name = "radAscending"
        radAscending.Size = New Size(90, 28)
        radAscending.TabIndex = 21
        radAscending.TabStop = True
        radAscending.Text = "Ascending"
        radAscending.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Agency FB", 12F)
        Label2.Location = New Point(178, 147)
        Label2.Name = "Label2"
        Label2.Size = New Size(55, 24)
        Label2.TabIndex = 20
        Label2.Text = "Sort By:"
        ' 
        ' txtSearch
        ' 
        txtSearch.Font = New Font("Agency FB", 12F)
        txtSearch.Location = New Point(240, 94)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(169, 31)
        txtSearch.TabIndex = 19
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Agency FB", 12F)
        Label1.Location = New Point(178, 101)
        Label1.Name = "Label1"
        Label1.Size = New Size(55, 24)
        Label1.TabIndex = 18
        Label1.Text = "Search:"
        ' 
        ' btnRemoveStock
        ' 
        btnRemoveStock.BackColor = Color.White
        btnRemoveStock.FlatStyle = FlatStyle.Flat
        btnRemoveStock.Font = New Font("Agency FB", 10.2F)
        btnRemoveStock.Location = New Point(32, 211)
        btnRemoveStock.Name = "btnRemoveStock"
        btnRemoveStock.Size = New Size(94, 61)
        btnRemoveStock.TabIndex = 17
        btnRemoveStock.Text = "Remove Stock"
        btnRemoveStock.UseVisualStyleBackColor = False
        ' 
        ' btnAddStock
        ' 
        btnAddStock.BackColor = Color.White
        btnAddStock.FlatStyle = FlatStyle.Flat
        btnAddStock.Font = New Font("Agency FB", 10.2F)
        btnAddStock.Location = New Point(32, 106)
        btnAddStock.Name = "btnAddStock"
        btnAddStock.Size = New Size(94, 61)
        btnAddStock.TabIndex = 16
        btnAddStock.Text = "Add Stock"
        btnAddStock.UseVisualStyleBackColor = False
        ' 
        ' lvInventoryManagement
        ' 
        lvInventoryManagement.FullRowSelect = True
        lvInventoryManagement.GridLines = True
        lvInventoryManagement.Location = New Point(163, 211)
        lvInventoryManagement.Name = "lvInventoryManagement"
        lvInventoryManagement.Size = New Size(598, 267)
        lvInventoryManagement.TabIndex = 15
        lvInventoryManagement.UseCompatibleStateImageBehavior = False
        lvInventoryManagement.View = View.Details
        ' 
        ' frmStaffInventoryManagement
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 509)
        Controls.Add(Label3)
        Controls.Add(btnRefresh)
        Controls.Add(cmbFilterBy)
        Controls.Add(Label4)
        Controls.Add(radDescending)
        Controls.Add(radAscending)
        Controls.Add(Label2)
        Controls.Add(txtSearch)
        Controls.Add(Label1)
        Controls.Add(btnRemoveStock)
        Controls.Add(btnAddStock)
        Controls.Add(lvInventoryManagement)
        Name = "frmStaffInventoryManagement"
        Text = "frmStaffInventoryManagement"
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
    Friend WithEvents btnRemoveStock As Button
    Friend WithEvents btnAddStock As Button
    Friend WithEvents lvInventoryManagement As ListView
End Class
