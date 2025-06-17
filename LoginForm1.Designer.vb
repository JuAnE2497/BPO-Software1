<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<Global.System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726")> _
Partial Class LoginForm1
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
    Friend WithEvents UsernameLabel As System.Windows.Forms.Label
    Friend WithEvents PasswordLabel As System.Windows.Forms.Label

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Dim CustomizableEdges1 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Guna.UI2.WinForms.Suite.CustomizableEdges()
        Dim CustomizableEdges2 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Guna.UI2.WinForms.Suite.CustomizableEdges()
        Dim CustomizableEdges3 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Guna.UI2.WinForms.Suite.CustomizableEdges()
        Dim CustomizableEdges4 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Guna.UI2.WinForms.Suite.CustomizableEdges()
        Dim CustomizableEdges5 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Guna.UI2.WinForms.Suite.CustomizableEdges()
        Dim CustomizableEdges6 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Guna.UI2.WinForms.Suite.CustomizableEdges()
        Dim CustomizableEdges7 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Guna.UI2.WinForms.Suite.CustomizableEdges()
        Dim CustomizableEdges8 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Guna.UI2.WinForms.Suite.CustomizableEdges()
        Dim CustomizableEdges9 As Guna.UI2.WinForms.Suite.CustomizableEdges = New Guna.UI2.WinForms.Suite.CustomizableEdges()
        UsernameLabel = New Label()
        PasswordLabel = New Label()
        Guna2GradientPanel1 = New Guna.UI2.WinForms.Guna2GradientPanel()
        Guna2CirclePictureBox1 = New Guna.UI2.WinForms.Guna2CirclePictureBox()
        UserTextBox1 = New Guna.UI2.WinForms.Guna2TextBox()
        PasswordTextBox1 = New Guna.UI2.WinForms.Guna2TextBox()
        Guna2BorderlessForm1 = New Guna.UI2.WinForms.Guna2BorderlessForm(components)
        CuiButton1 = New CuoreUI.Controls.cuiButton()
        StatusLabel = New CuoreUI.Controls.cuiLabel()
        Guna2ControlBox1 = New Guna.UI2.WinForms.Guna2ControlBox()
        Label1 = New Label()
        CType(Guna2CirclePictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' UsernameLabel
        ' 
        UsernameLabel.Location = New Point(422, 138)
        UsernameLabel.Name = "UsernameLabel"
        UsernameLabel.Size = New Size(220, 23)
        UsernameLabel.TabIndex = 0
        UsernameLabel.Text = "&User Name"
        UsernameLabel.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' PasswordLabel
        ' 
        PasswordLabel.Location = New Point(422, 207)
        PasswordLabel.Name = "PasswordLabel"
        PasswordLabel.Size = New Size(220, 23)
        PasswordLabel.TabIndex = 2
        PasswordLabel.Text = "&Password"
        PasswordLabel.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Guna2GradientPanel1
        ' 
        Guna2GradientPanel1.AutoSizeMode = AutoSizeMode.GrowAndShrink
        Guna2GradientPanel1.BackgroundImage = My.Resources.Resources.siixstructure
        Guna2GradientPanel1.CustomizableEdges = CustomizableEdges1
        Guna2GradientPanel1.GradientMode = Drawing2D.LinearGradientMode.Vertical
        Guna2GradientPanel1.Location = New Point(-4, 0)
        Guna2GradientPanel1.Name = "Guna2GradientPanel1"
        Guna2GradientPanel1.ShadowDecoration.CustomizableEdges = CustomizableEdges2
        Guna2GradientPanel1.Size = New Size(407, 355)
        Guna2GradientPanel1.TabIndex = 7
        ' 
        ' Guna2CirclePictureBox1
        ' 
        Guna2CirclePictureBox1.Image = My.Resources.Resources._5087607
        Guna2CirclePictureBox1.ImageRotate = 0F
        Guna2CirclePictureBox1.Location = New Point(489, 42)
        Guna2CirclePictureBox1.Name = "Guna2CirclePictureBox1"
        Guna2CirclePictureBox1.ShadowDecoration.CustomizableEdges = CustomizableEdges3
        Guna2CirclePictureBox1.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle
        Guna2CirclePictureBox1.Size = New Size(116, 106)
        Guna2CirclePictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        Guna2CirclePictureBox1.TabIndex = 8
        Guna2CirclePictureBox1.TabStop = False
        ' 
        ' UserTextBox1
        ' 
        UserTextBox1.CustomizableEdges = CustomizableEdges4
        UserTextBox1.DefaultText = ""
        UserTextBox1.DisabledState.BorderColor = Color.FromArgb(CByte(208), CByte(208), CByte(208))
        UserTextBox1.DisabledState.FillColor = Color.FromArgb(CByte(226), CByte(226), CByte(226))
        UserTextBox1.DisabledState.ForeColor = Color.FromArgb(CByte(138), CByte(138), CByte(138))
        UserTextBox1.DisabledState.PlaceholderForeColor = Color.FromArgb(CByte(138), CByte(138), CByte(138))
        UserTextBox1.FocusedState.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        UserTextBox1.Font = New Font("Segoe UI", 9F)
        UserTextBox1.HoverState.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        UserTextBox1.Location = New Point(422, 164)
        UserTextBox1.Name = "UserTextBox1"
        UserTextBox1.PlaceholderText = ""
        UserTextBox1.SelectedText = ""
        UserTextBox1.ShadowDecoration.CustomizableEdges = CustomizableEdges5
        UserTextBox1.Size = New Size(248, 36)
        UserTextBox1.TabIndex = 9
        ' 
        ' PasswordTextBox1
        ' 
        PasswordTextBox1.CustomizableEdges = CustomizableEdges6
        PasswordTextBox1.DefaultText = ""
        PasswordTextBox1.DisabledState.BorderColor = Color.FromArgb(CByte(208), CByte(208), CByte(208))
        PasswordTextBox1.DisabledState.FillColor = Color.FromArgb(CByte(226), CByte(226), CByte(226))
        PasswordTextBox1.DisabledState.ForeColor = Color.FromArgb(CByte(138), CByte(138), CByte(138))
        PasswordTextBox1.DisabledState.PlaceholderForeColor = Color.FromArgb(CByte(138), CByte(138), CByte(138))
        PasswordTextBox1.FocusedState.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        PasswordTextBox1.Font = New Font("Segoe UI", 9F)
        PasswordTextBox1.HoverState.BorderColor = Color.FromArgb(CByte(94), CByte(148), CByte(255))
        PasswordTextBox1.Location = New Point(422, 233)
        PasswordTextBox1.Name = "PasswordTextBox1"
        PasswordTextBox1.PasswordChar = "*"c
        PasswordTextBox1.PlaceholderText = ""
        PasswordTextBox1.SelectedText = ""
        PasswordTextBox1.ShadowDecoration.CustomizableEdges = CustomizableEdges7
        PasswordTextBox1.Size = New Size(248, 36)
        PasswordTextBox1.TabIndex = 10
        ' 
        ' Guna2BorderlessForm1
        ' 
        Guna2BorderlessForm1.ContainerControl = Me
        Guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6R
        Guna2BorderlessForm1.TransparentWhileDrag = True
        ' 
        ' CuiButton1
        ' 
        CuiButton1.CheckButton = False
        CuiButton1.Checked = False
        CuiButton1.CheckedBackground = Color.Blue
        CuiButton1.CheckedForeColor = Color.White
        CuiButton1.CheckedImageTint = Color.White
        CuiButton1.CheckedOutline = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        CuiButton1.Content = "Login"
        CuiButton1.DialogResult = DialogResult.None
        CuiButton1.Font = New Font("Microsoft Sans Serif", 9.75F)
        CuiButton1.ForeColor = Color.White
        CuiButton1.HoverBackground = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        CuiButton1.HoveredImageTint = Color.White
        CuiButton1.HoverForeColor = Color.White
        CuiButton1.HoverOutline = Color.Empty
        CuiButton1.Image = Nothing
        CuiButton1.ImageAutoCenter = True
        CuiButton1.ImageExpand = New Point(0, 0)
        CuiButton1.ImageOffset = New Point(0, 0)
        CuiButton1.ImageTint = Color.White
        CuiButton1.Location = New Point(502, 303)
        CuiButton1.Name = "CuiButton1"
        CuiButton1.NormalBackground = Color.Blue
        CuiButton1.NormalOutline = Color.Empty
        CuiButton1.OutlineThickness = 1.6F
        CuiButton1.PressedBackground = Color.LightSteelBlue
        CuiButton1.PressedForeColor = Color.White
        CuiButton1.PressedImageTint = Color.White
        CuiButton1.PressedOutline = Color.Empty
        CuiButton1.Rounding = New Padding(8)
        CuiButton1.Size = New Size(84, 30)
        CuiButton1.TabIndex = 11
        CuiButton1.TextOffset = New Point(0, 0)
        ' 
        ' StatusLabel
        ' 
        StatusLabel.CausesValidation = False
        StatusLabel.Content = ""
        StatusLabel.ForeColor = Color.Red
        StatusLabel.HorizontalAlignment = CuoreUI.Controls.cuiLabel.HorizontalAlignments.Center
        StatusLabel.Location = New Point(422, 275)
        StatusLabel.Margin = New Padding(4, 3, 4, 3)
        StatusLabel.Name = "StatusLabel"
        StatusLabel.Size = New Size(245, 22)
        StatusLabel.TabIndex = 11
        ' 
        ' Guna2ControlBox1
        ' 
        Guna2ControlBox1.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Guna2ControlBox1.CustomizableEdges = CustomizableEdges8
        Guna2ControlBox1.FillColor = Color.FromArgb(CByte(139), CByte(152), CByte(166))
        Guna2ControlBox1.IconColor = Color.White
        Guna2ControlBox1.Location = New Point(654, 0)
        Guna2ControlBox1.Name = "Guna2ControlBox1"
        Guna2ControlBox1.ShadowDecoration.CustomizableEdges = CustomizableEdges9
        Guna2ControlBox1.Size = New Size(39, 15)
        Guna2ControlBox1.TabIndex = 12
        ' 
        ' Label1
        ' 
        Label1.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(512, 16)
        Label1.Name = "Label1"
        Label1.Size = New Size(93, 23)
        Label1.TabIndex = 0
        Label1.Text = "USER LOGIN"
        Label1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' LoginForm1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        AutoValidate = AutoValidate.Disable
        ClientSize = New Size(693, 352)
        ControlBox = False
        Controls.Add(Guna2ControlBox1)
        Controls.Add(StatusLabel)
        Controls.Add(CuiButton1)
        Controls.Add(PasswordTextBox1)
        Controls.Add(UserTextBox1)
        Controls.Add(Guna2CirclePictureBox1)
        Controls.Add(Guna2GradientPanel1)
        Controls.Add(Label1)
        Controls.Add(UsernameLabel)
        Controls.Add(PasswordLabel)
        FormBorderStyle = FormBorderStyle.None
        MaximizeBox = False
        MinimizeBox = False
        Name = "LoginForm1"
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterScreen
        Text = "BPO Login"
        CType(Guna2CirclePictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)

    End Sub
    Friend WithEvents Guna2GradientPanel1 As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents Guna2CirclePictureBox1 As Guna.UI2.WinForms.Guna2CirclePictureBox
    Friend WithEvents UserTextBox1 As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents PasswordTextBox1 As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Guna2BorderlessForm1 As Guna.UI2.WinForms.Guna2BorderlessForm
    Friend WithEvents CuiButton1 As CuoreUI.Controls.cuiButton
    Friend WithEvents StatusLabel As CuoreUI.Controls.cuiLabel
    Friend WithEvents Guna2ControlBox1 As Guna.UI2.WinForms.Guna2ControlBox
    Friend WithEvents Label1 As Label

End Class
