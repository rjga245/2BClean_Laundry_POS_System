<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmOwnerAccountAudit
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
        lvAccountAudit = New ListView()
        txtSearch = New TextBox()
        Label2 = New Label()
        radDescending = New RadioButton()
        radAscending = New RadioButton()
        Label3 = New Label()
        cmbFilterBy = New ComboBox()
        Label4 = New Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Agency FB", 24F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(41, 33)
        Label1.Name = "Label1"
        Label1.Size = New Size(204, 49)
        Label1.TabIndex = 13
        Label1.Text = "ACCOUNT AUDIT"
        ' 
        ' lvAccountAudit
        ' 
        lvAccountAudit.FullRowSelect = True
        lvAccountAudit.GridLines = True
        lvAccountAudit.Location = New Point(41, 221)
        lvAccountAudit.Name = "lvAccountAudit"
        lvAccountAudit.Size = New Size(676, 303)
        lvAccountAudit.TabIndex = 12
        lvAccountAudit.UseCompatibleStateImageBehavior = False
        lvAccountAudit.View = View.Details
        ' 
        ' txtSearch
        ' 
        txtSearch.Font = New Font("Agency FB", 12F)
        txtSearch.Location = New Point(142, 116)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(169, 31)
        txtSearch.TabIndex = 26
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Agency FB", 12F)
        Label2.Location = New Point(80, 124)
        Label2.Name = "Label2"
        Label2.Size = New Size(55, 24)
        Label2.TabIndex = 25
        Label2.Text = "Search:"
        ' 
        ' radDescending
        ' 
        radDescending.AutoSize = True
        radDescending.Font = New Font("Agency FB", 12F)
        radDescending.Location = New Point(273, 160)
        radDescending.Name = "radDescending"
        radDescending.Size = New Size(98, 28)
        radDescending.TabIndex = 24
        radDescending.TabStop = True
        radDescending.Text = "Descending"
        radDescending.UseVisualStyleBackColor = True
        ' 
        ' radAscending
        ' 
        radAscending.AutoSize = True
        radAscending.Font = New Font("Agency FB", 12F)
        radAscending.Location = New Point(158, 160)
        radAscending.Name = "radAscending"
        radAscending.Size = New Size(90, 28)
        radAscending.TabIndex = 23
        radAscending.TabStop = True
        radAscending.Text = "Ascending"
        radAscending.UseVisualStyleBackColor = True
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Agency FB", 12F)
        Label3.Location = New Point(80, 164)
        Label3.Name = "Label3"
        Label3.Size = New Size(55, 24)
        Label3.TabIndex = 22
        Label3.Text = "Sort By:"
        ' 
        ' cmbFilterBy
        ' 
        cmbFilterBy.DropDownStyle = ComboBoxStyle.DropDownList
        cmbFilterBy.Font = New Font("Agency FB", 12F)
        cmbFilterBy.FormattingEnabled = True
        cmbFilterBy.Location = New Point(503, 116)
        cmbFilterBy.Name = "cmbFilterBy"
        cmbFilterBy.Size = New Size(151, 32)
        cmbFilterBy.TabIndex = 21
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Agency FB", 12F)
        Label4.Location = New Point(432, 123)
        Label4.Name = "Label4"
        Label4.Size = New Size(59, 24)
        Label4.TabIndex = 20
        Label4.Text = "Filter By:"
        ' 
        ' frmOwnerAccountAudit
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(txtSearch)
        Controls.Add(Label2)
        Controls.Add(radDescending)
        Controls.Add(radAscending)
        Controls.Add(Label3)
        Controls.Add(cmbFilterBy)
        Controls.Add(Label4)
        Controls.Add(Label1)
        Controls.Add(lvAccountAudit)
        Name = "frmOwnerAccountAudit"
        Text = "frmOwnerAccountAudit"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents lvAccountAudit As ListView
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents radDescending As RadioButton
    Friend WithEvents radAscending As RadioButton
    Friend WithEvents Label3 As Label
    Friend WithEvents cmbFilterBy As ComboBox
    Friend WithEvents Label4 As Label
End Class
