<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class RegistrationFrm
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
        UserNameTextbox = New TextBox()
        Label2 = New Label()
        Label3 = New Label()
        IDNumberTextbox = New TextBox()
        NewPasswordTextbox = New TextBox()
        ConfirmPasswordTextbox = New TextBox()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        FirstNameTextbox = New TextBox()
        LastNameTextbox = New TextBox()
        OrgTextBox = New TextBox()
        RoleTextbox = New TextBox()
        Button1 = New Button()
        Button2 = New Button()
        Label9 = New Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(55, 88)
        Label1.Name = "Label1"
        Label1.Size = New Size(68, 15)
        Label1.TabIndex = 0
        Label1.Text = "ID Number:"
        ' 
        ' UserNameTextbox
        ' 
        UserNameTextbox.Location = New Point(143, 117)
        UserNameTextbox.Name = "UserNameTextbox"
        UserNameTextbox.Size = New Size(100, 23)
        UserNameTextbox.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(55, 117)
        Label2.Name = "Label2"
        Label2.Size = New Size(68, 15)
        Label2.TabIndex = 0
        Label2.Text = "User Name:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(36, 146)
        Label3.Name = "Label3"
        Label3.Size = New Size(87, 15)
        Label3.TabIndex = 0
        Label3.Text = "New Password:"
        ' 
        ' IDNumberTextbox
        ' 
        IDNumberTextbox.Location = New Point(143, 88)
        IDNumberTextbox.Name = "IDNumberTextbox"
        IDNumberTextbox.Size = New Size(100, 23)
        IDNumberTextbox.TabIndex = 1
        ' 
        ' NewPasswordTextbox
        ' 
        NewPasswordTextbox.Location = New Point(143, 146)
        NewPasswordTextbox.Name = "NewPasswordTextbox"
        NewPasswordTextbox.PasswordChar = "*"c
        NewPasswordTextbox.Size = New Size(100, 23)
        NewPasswordTextbox.TabIndex = 1
        ' 
        ' ConfirmPasswordTextbox
        ' 
        ConfirmPasswordTextbox.Location = New Point(143, 175)
        ConfirmPasswordTextbox.Name = "ConfirmPasswordTextbox"
        ConfirmPasswordTextbox.PasswordChar = "*"c
        ConfirmPasswordTextbox.Size = New Size(100, 23)
        ConfirmPasswordTextbox.TabIndex = 1
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(16, 175)
        Label4.Name = "Label4"
        Label4.Size = New Size(107, 15)
        Label4.TabIndex = 0
        Label4.Text = "Confirm Password:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(320, 88)
        Label5.Name = "Label5"
        Label5.Size = New Size(67, 15)
        Label5.TabIndex = 2
        Label5.Text = "First Name:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(321, 117)
        Label6.Name = "Label6"
        Label6.Size = New Size(66, 15)
        Label6.TabIndex = 2
        Label6.Text = "Last Name:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(309, 146)
        Label7.Name = "Label7"
        Label7.Size = New Size(78, 15)
        Label7.TabIndex = 2
        Label7.Text = "Organization:"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(354, 178)
        Label8.Name = "Label8"
        Label8.Size = New Size(33, 15)
        Label8.TabIndex = 2
        Label8.Text = "Role:"
        ' 
        ' FirstNameTextbox
        ' 
        FirstNameTextbox.Location = New Point(393, 85)
        FirstNameTextbox.Name = "FirstNameTextbox"
        FirstNameTextbox.Size = New Size(100, 23)
        FirstNameTextbox.TabIndex = 1
        ' 
        ' LastNameTextbox
        ' 
        LastNameTextbox.Location = New Point(393, 114)
        LastNameTextbox.Name = "LastNameTextbox"
        LastNameTextbox.Size = New Size(100, 23)
        LastNameTextbox.TabIndex = 1
        ' 
        ' OrgTextBox
        ' 
        OrgTextBox.Location = New Point(393, 143)
        OrgTextBox.Name = "OrgTextBox"
        OrgTextBox.Size = New Size(100, 23)
        OrgTextBox.TabIndex = 1
        ' 
        ' RoleTextbox
        ' 
        RoleTextbox.Location = New Point(393, 175)
        RoleTextbox.Name = "RoleTextbox"
        RoleTextbox.Size = New Size(100, 23)
        RoleTextbox.TabIndex = 1
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(312, 223)
        Button1.Name = "Button1"
        Button1.Size = New Size(75, 23)
        Button1.TabIndex = 3
        Button1.Text = "Register"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(418, 223)
        Button2.Name = "Button2"
        Button2.Size = New Size(75, 23)
        Button2.TabIndex = 3
        Button2.Text = "Cancel"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(209, 32)
        Label9.Name = "Label9"
        Label9.Size = New Size(125, 15)
        Label9.TabIndex = 0
        Label9.Text = "Employee Registration"
        ' 
        ' RegistrationFrm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(545, 280)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(RoleTextbox)
        Controls.Add(OrgTextBox)
        Controls.Add(FirstNameTextbox)
        Controls.Add(IDNumberTextbox)
        Controls.Add(ConfirmPasswordTextbox)
        Controls.Add(LastNameTextbox)
        Controls.Add(NewPasswordTextbox)
        Controls.Add(UserNameTextbox)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label9)
        Controls.Add(Label1)
        Name = "RegistrationFrm"
        Text = "Register Account"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents UserNameTextbox As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents IDNumberTextbox As TextBox
    Friend WithEvents NewPasswordTextbox As TextBox
    Friend WithEvents ConfirmPasswordTextbox As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents FirstNameTextbox As TextBox
    Friend WithEvents LastNameTextbox As TextBox
    Friend WithEvents OrgTextBox As TextBox
    Friend WithEvents RoleTextbox As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Label9 As Label
End Class
