Imports System.Windows.Input
Imports CuoreUI
Imports Guna.Charts.WinForms
Imports MySql.Data.MySqlClient
Imports Org.BouncyCastle.Ocsp

Public Class LoginForm1





    ' TODO: Insert code to perform custom authentication using the provided username and password 
    ' (See https://go.microsoft.com/fwlink/?LinkId=35339).  
    ' The custom principal can then be attached to the current thread's principal as follows: 
    '     My.User.CurrentPrincipal = CustomPrincipal
    ' where CustomPrincipal is the IPrincipal implementation used to perform authentication. 
    ' Subsequently, My.User will return identity information encapsulated in the CustomPrincipal object
    ' such as the username, display name, etc.

    Private Sub OK_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim conn As New MySqlConnection("server=127.0.0.1;  userid=root; password='';database=bpomonitoring")
        Dim COMMAND As New MySqlCommand("select * from users where Username = @username and Password = @password", conn)


        COMMAND.Parameters.Add("@username", MySqlDbType.VarChar).Value = UserTextBox1.Text
        COMMAND.Parameters.Add("@password", MySqlDbType.VarChar).Value = PasswordTextBox1.Text

        Dim adapter As New MySqlDataAdapter(COMMAND)
        Dim table As New DataTable



        adapter.Fill(table)

        If table.Rows.Count <= 0 Then
            MessageBox.Show("Username or Password are Invalid!")
        Else
            Close()
            RegistrationFrm.Show()

        End If

    End Sub

    Private Sub Cancel_Click(ByVal sender As Object, ByVal e As EventArgs)
        Close()
        Form1.Close()
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs)
        If PasswordTextBox1.UseSystemPasswordChar = True Then
            PasswordTextBox1.UseSystemPasswordChar = False
        Else
            PasswordTextBox1.UseSystemPasswordChar = True

        End If
    End Sub

    Private Sub LoginForm1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub CuiButton1_Click(sender As Object, e As EventArgs) Handles CuiButton1.Click
        Dim conn As New MySqlConnection("server=127.0.0.1;  userid=root; password='';database=bpomonitoring")
        Dim COMMAND As New MySqlCommand("select * from users where Username = @username and Password = @password", conn)


        COMMAND.Parameters.Add("@username", MySqlDbType.VarChar).Value = UserTextBox1.Text
        COMMAND.Parameters.Add("@password", MySqlDbType.VarChar).Value = PasswordTextBox1.Text

        Dim adapter As New MySqlDataAdapter(COMMAND)
        Dim table As New DataTable()



        adapter.Fill(table)

        If (table.Rows.Count() <= 0) Then
            StatusLabel.ForeColor = Color.Red
            StatusLabel.Content = "Invalid UserName or Password!"

        Else
            Me.Hide()
            Form1.Show()



        End If
    End Sub

    Private Sub UserTextBox1_MouseClick(sender As Object, e As MouseEventArgs) Handles UserTextBox1.MouseClick

        StatusLabel.Content = ""
    End Sub

    Private Sub PasswordTextBox1_TextChanged(sender As Object, e As EventArgs) Handles PasswordTextBox1.TextChanged
        StatusLabel.Content = ""
    End Sub

    Private Sub Guna2ControlBox1_Click(sender As Object, e As EventArgs) Handles Guna2ControlBox1.Click
        Me.Close()
    End Sub


End Class
