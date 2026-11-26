<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmOwnerTransactionHistory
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
        MySqlCommand1 = New MySqlConnector.MySqlCommand()
        lvTransactionHistory = New ListView()
        Label1 = New Label()
        cmbFilterBy = New ComboBox()
        Label4 = New Label()
        radDescending = New RadioButton()
        radAscending = New RadioButton()
        Label2 = New Label()
        txtSearch = New TextBox()
        Label3 = New Label()
        SuspendLayout()
        ' 
        ' MySqlCommand1
        ' 
        MySqlCommand1.CommandTimeout = 0
        MySqlCommand1.Connection = Nothing
        MySqlCommand1.Transaction = Nothing
        MySqlCommand1.UpdatedRowSource = UpdateRowSource.None
        ' 
        ' lvTransactionHistory
        ' 
        lvTransactionHistory.FullRowSelect = True
        lvTransactionHistory.GridLines = True
        lvTransactionHistory.Location = New Point(33, 225)
        lvTransactionHistory.Name = "lvTransactionHistory"
        lvTransactionHistory.Size = New Size(662, 303)
        lvTransactionHistory.TabIndex = 2
        lvTransactionHistory.UseCompatibleStateImageBehavior = False
        lvTransactionHistory.View = View.Details
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Agency FB", 24F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(33, 25)
        Label1.Name = "Label1"
        Label1.Size = New Size(286, 49)
        Label1.TabIndex = 11
        Label1.Text = "TRANSACTION HISTORY"
        ' 
        ' cmbFilterBy
        ' 
        cmbFilterBy.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFilterBy.Font = New Font("Agency FB", 12F)
        cmbFilterBy.FormattingEnabled = True
        cmbFilterBy.Location = New Point(493, 108)
        cmbFilterBy.Name = "cmbFilterBy"
        cmbFilterBy.Size = New Size(151, 32)
        cmbFilterBy.TabIndex = 19
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Agency FB", 12F)
        Label4.Location = New Point(422, 115)
        Label4.Name = "Label4"
        Label4.Size = New Size(59, 24)
        Label4.TabIndex = 18
        Label4.Text = "Filter By:"
        ' 
        ' radDescending
        ' 
        radDescending.AutoSize = True
        radDescending.Font = New Font("Agency FB", 12F)
        radDescending.Location = New Point(254, 157)
        radDescending.Name = "radDescending"
        radDescending.Size = New Size(98, 28)
        radDescending.TabIndex = 17
        radDescending.TabStop = True
        radDescending.Text = "Descending"
        radDescending.UseVisualStyleBackColor = True
        ' 
        ' radAscending
        ' 
        radAscending.AutoSize = True
        radAscending.Font = New Font("Agency FB", 12F)
        radAscending.Location = New Point(139, 157)
        radAscending.Name = "radAscending"
        radAscending.Size = New Size(90, 28)
        radAscending.TabIndex = 16
        radAscending.TabStop = True
        radAscending.Text = "Ascending"
        radAscending.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Agency FB", 12F)
        Label2.Location = New Point(61, 161)
        Label2.Name = "Label2"
        Label2.Size = New Size(55, 24)
        Label2.TabIndex = 15
        Label2.Text = "Sort By:"
        ' 
        ' txtSearch
        ' 
        txtSearch.Font = New Font("Agency FB", 12F)
        txtSearch.Location = New Point(123, 108)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(169, 31)
        txtSearch.TabIndex = 14
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Agency FB", 12F)
        Label3.Location = New Point(61, 115)
        Label3.Name = "Label3"
        Label3.Size = New Size(55, 24)
        Label3.TabIndex = 13
        Label3.Text = "Search:"
        ' 
        ' frmOwnerTransactionHistory
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 770)
        Controls.Add(cmbFilterBy)
        Controls.Add(Label4)
        Controls.Add(radDescending)
        Controls.Add(radAscending)
        Controls.Add(Label2)
        Controls.Add(txtSearch)
        Controls.Add(Label3)
        Controls.Add(Label1)
        Controls.Add(lvTransactionHistory)
        Name = "frmOwnerTransactionHistory"
        Text = "frmTransactionHistory"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents MySqlCommand1 As MySqlConnector.MySqlCommand
    Friend WithEvents lvTransactionHistory As ListView
    Friend WithEvents Label1 As Label
    Friend WithEvents cmbFilterBy As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents radDescending As RadioButton
    Friend WithEvents radAscending As RadioButton
    Friend WithEvents Label2 As Label
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents Label3 As Label
End Class
