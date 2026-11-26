<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmLogin
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Panel4 = New Panel()
        PictureBox5 = New PictureBox()
        btnExit = New Button()
        cbShowPass = New CheckBox()
        lnkForgotPassword = New LinkLabel()
        Label2 = New Label()
        btn_Login = New Button()
        pnl_Password = New Panel()
        PictureBox1 = New PictureBox()
        txt_Password = New TextBox()
        pnl_Username = New Panel()
        PictureBox2 = New PictureBox()
        txt_Username = New TextBox()
        Panel1 = New Panel()
        PictureBox7 = New PictureBox()
        PictureBox6 = New PictureBox()
        PictureBox3 = New PictureBox()
        PictureBox4 = New PictureBox()
        Label3 = New Label()
        Label4 = New Label()
        Panel4.SuspendLayout()
        CType(PictureBox5, ComponentModel.ISupportInitialize).BeginInit()
        pnl_Password.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        pnl_Username.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        CType(PictureBox7, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox6, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel4
        ' 
        Panel4.Controls.Add(PictureBox5)
        Panel4.Controls.Add(btnExit)
        Panel4.Controls.Add(cbShowPass)
        Panel4.Controls.Add(lnkForgotPassword)
        Panel4.Controls.Add(Label2)
        Panel4.Controls.Add(btn_Login)
        Panel4.Controls.Add(pnl_Password)
        Panel4.Controls.Add(pnl_Username)
        Panel4.Location = New Point(770, 35)
        Panel4.Margin = New Padding(3, 4, 3, 4)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(415, 747)
        Panel4.TabIndex = 5
        ' 
        ' PictureBox5
        ' 
        PictureBox5.Image = My.Resources.Resources._2BCLEAN_LOGO
        PictureBox5.Location = New Point(149, 41)
        PictureBox5.Margin = New Padding(3, 4, 3, 4)
        PictureBox5.Name = "PictureBox5"
        PictureBox5.Size = New Size(147, 119)
        PictureBox5.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox5.TabIndex = 9
        PictureBox5.TabStop = False
        ' 
        ' btnExit
        ' 
        btnExit.BackColor = Color.Transparent
        btnExit.Font = New Font("Agency FB", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnExit.ForeColor = Color.Black
        btnExit.Location = New Point(117, 636)
        btnExit.Margin = New Padding(3, 4, 3, 4)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(179, 55)
        btnExit.TabIndex = 8
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = False
        ' 
        ' cbShowPass
        ' 
        cbShowPass.AutoSize = True
        cbShowPass.Location = New Point(64, 455)
        cbShowPass.Margin = New Padding(3, 4, 3, 4)
        cbShowPass.Name = "cbShowPass"
        cbShowPass.Size = New Size(132, 24)
        cbShowPass.TabIndex = 7
        cbShowPass.Text = "Show Password"
        cbShowPass.UseVisualStyleBackColor = True
        ' 
        ' lnkForgotPassword
        ' 
        lnkForgotPassword.AutoSize = True
        lnkForgotPassword.Location = New Point(62, 501)
        lnkForgotPassword.Name = "lnkForgotPassword"
        lnkForgotPassword.Size = New Size(125, 20)
        lnkForgotPassword.TabIndex = 6
        lnkForgotPassword.TabStop = True
        lnkForgotPassword.Text = "Forgot Password?"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Tahoma", 30F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(62, 204)
        Label2.Name = "Label2"
        Label2.Size = New Size(187, 60)
        Label2.TabIndex = 3
        Label2.Text = "Log In"
        ' 
        ' btn_Login
        ' 
        btn_Login.BackColor = Color.Transparent
        btn_Login.Font = New Font("Agency FB", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btn_Login.ForeColor = Color.Black
        btn_Login.Location = New Point(117, 548)
        btn_Login.Margin = New Padding(3, 4, 3, 4)
        btn_Login.Name = "btn_Login"
        btn_Login.Size = New Size(179, 55)
        btn_Login.TabIndex = 0
        btn_Login.Text = "Log In"
        btn_Login.UseVisualStyleBackColor = False
        ' 
        ' pnl_Password
        ' 
        pnl_Password.BackColor = Color.White
        pnl_Password.Controls.Add(PictureBox1)
        pnl_Password.Controls.Add(txt_Password)
        pnl_Password.Location = New Point(64, 384)
        pnl_Password.Margin = New Padding(3, 4, 3, 4)
        pnl_Password.Name = "pnl_Password"
        pnl_Password.Size = New Size(291, 63)
        pnl_Password.TabIndex = 5
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.Transparent
        PictureBox1.Image = My.Resources.Resources.img_padlock
        PictureBox1.Location = New Point(13, 16)
        PictureBox1.Margin = New Padding(3, 4, 3, 4)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(23, 31)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 2
        PictureBox1.TabStop = False
        ' 
        ' txt_Password
        ' 
        txt_Password.BorderStyle = BorderStyle.None
        txt_Password.Font = New Font("Agency FB", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txt_Password.ForeColor = Color.Black
        txt_Password.Location = New Point(53, 15)
        txt_Password.Margin = New Padding(3, 4, 3, 4)
        txt_Password.Name = "txt_Password"
        txt_Password.PlaceholderText = "Password"
        txt_Password.Size = New Size(215, 29)
        txt_Password.TabIndex = 1
        ' 
        ' pnl_Username
        ' 
        pnl_Username.BackColor = Color.White
        pnl_Username.Controls.Add(PictureBox2)
        pnl_Username.Controls.Add(txt_Username)
        pnl_Username.Location = New Point(62, 295)
        pnl_Username.Margin = New Padding(3, 4, 3, 4)
        pnl_Username.Name = "pnl_Username"
        pnl_Username.Size = New Size(291, 63)
        pnl_Username.TabIndex = 5
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.Transparent
        PictureBox2.Image = My.Resources.Resources.img_UserProfile
        PictureBox2.Location = New Point(15, 16)
        PictureBox2.Margin = New Padding(3, 4, 3, 4)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(23, 31)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 3
        PictureBox2.TabStop = False
        ' 
        ' txt_Username
        ' 
        txt_Username.BorderStyle = BorderStyle.None
        txt_Username.Font = New Font("Agency FB", 14.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txt_Username.ForeColor = Color.Black
        txt_Username.Location = New Point(54, 15)
        txt_Username.Margin = New Padding(3, 4, 3, 4)
        txt_Username.Name = "txt_Username"
        txt_Username.PlaceholderText = "Username"
        txt_Username.Size = New Size(216, 29)
        txt_Username.TabIndex = 2
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Black
        Panel1.Controls.Add(PictureBox7)
        Panel1.Controls.Add(PictureBox6)
        Panel1.Controls.Add(PictureBox3)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Margin = New Padding(3, 4, 3, 4)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1185, 36)
        Panel1.TabIndex = 6
        ' 
        ' PictureBox7
        ' 
        PictureBox7.Image = My.Resources.Resources.img_btnExit
        PictureBox7.Location = New Point(61, 12)
        PictureBox7.Margin = New Padding(3, 4, 3, 4)
        PictureBox7.Name = "PictureBox7"
        PictureBox7.Size = New Size(11, 13)
        PictureBox7.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox7.TabIndex = 8
        PictureBox7.TabStop = False
        ' 
        ' PictureBox6
        ' 
        PictureBox6.Image = My.Resources.Resources.img_btnExit
        PictureBox6.Location = New Point(42, 12)
        PictureBox6.Margin = New Padding(3, 4, 3, 4)
        PictureBox6.Name = "PictureBox6"
        PictureBox6.Size = New Size(11, 13)
        PictureBox6.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox6.TabIndex = 8
        PictureBox6.TabStop = False
        ' 
        ' PictureBox3
        ' 
        PictureBox3.Image = My.Resources.Resources.img_btnExit
        PictureBox3.Location = New Point(24, 12)
        PictureBox3.Margin = New Padding(3, 4, 3, 4)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(11, 13)
        PictureBox3.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox3.TabIndex = 7
        PictureBox3.TabStop = False
        ' 
        ' PictureBox4
        ' 
        PictureBox4.BackColor = Color.Transparent
        PictureBox4.Image = My.Resources.Resources._2BCLEAN_LOGO
        PictureBox4.Location = New Point(131, 127)
        PictureBox4.Margin = New Padding(3, 4, 3, 4)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(483, 449)
        PictureBox4.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox4.TabIndex = 7
        PictureBox4.TabStop = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Tahoma", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(131, 671)
        Label3.Name = "Label3"
        Label3.Size = New Size(252, 33)
        Label3.TabIndex = 8
        Label3.Text = "OPEN MON - SUN"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Tahoma", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(381, 671)
        Label4.Name = "Label4"
        Label4.Size = New Size(265, 33)
        Label4.TabIndex = 9
        Label4.Text = "8:00 AM - 7:00 PM"
        ' 
        ' frmLogin
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1185, 780)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(PictureBox4)
        Controls.Add(Panel1)
        Controls.Add(Panel4)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(3, 4, 3, 4)
        Name = "frmLogin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "2BClean Login"
        Panel4.ResumeLayout(False)
        Panel4.PerformLayout()
        CType(PictureBox5, ComponentModel.ISupportInitialize).EndInit()
        pnl_Password.ResumeLayout(False)
        pnl_Password.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        pnl_Username.ResumeLayout(False)
        pnl_Username.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        CType(PictureBox7, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox6, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel4 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents btn_Login As Button
    Friend WithEvents pnl_Password As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents txt_Password As TextBox
    Friend WithEvents pnl_Username As Panel
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents txt_Username As TextBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents lnkForgotPassword As LinkLabel
    Friend WithEvents cbShowPass As CheckBox
    Friend WithEvents btnExit As Button
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents PictureBox7 As PictureBox
    Friend WithEvents PictureBox6 As PictureBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label

End Class
