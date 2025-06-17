Imports MySql.Data.MySqlClient

Public Class RegistrationFrm




    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim idNum As String = IDNumberTextbox.Text
        Dim userName As String = UserNameTextbox.Text
        Dim password As String = NewPasswordTextbox.Text
        Dim fname As String = FirstNameTextbox.Text
        Dim lname As String = LastNameTextbox.Text
        Dim Org As String = OrgTextBox.Text
        Dim Role As String = RoleTextbox.Text
        Dim cpassword As String = ConfirmPasswordTextbox.Text



        If (fname.Trim() = "" Or idNum.Trim() = "" Or password.Trim() = "" Or lname.Trim() = "" Or Org.Trim() = "" Or Role.Trim() = "") Then
            MsgBox("EMPTY FIELDS")

        ElseIf Not String.Equals(password, cpassword) Then
            MsgBox("Password Error")

        ElseIf usernameExist(userName) Then
            MsgBox("This user already Exist")

        Else
            Dim con As New My_Connection
            Dim table As New DataTable()
            Dim adapter As New MySqlDataAdapter()
            Dim command As New MySqlCommand("INSERT INTO `users`(`id_Number`, `username`, `password`, `FirstName`, `LastName`, `id_Org`, `role`) VALUES (@id_Number,@username,@password,@FirstName,@LastName,@id_org,@role)", con.getConnection)
            command.Parameters.Add("@id_Number", MySqlDbType.VarChar).Value = idNum
            command.Parameters.Add("@username", MySqlDbType.VarChar).Value = userName
            command.Parameters.Add("@password", MySqlDbType.VarChar).Value = password
            command.Parameters.Add("@FirstName", MySqlDbType.VarChar).Value = fname
            command.Parameters.Add("@LastName", MySqlDbType.VarChar).Value = lname
            command.Parameters.Add("@id_Org", MySqlDbType.VarChar).Value = Org
            command.Parameters.Add("@role", MySqlDbType.VarChar).Value = Role
            con.openConnection()

            If command.ExecuteNonQuery() = 1 Then
                MsgBox("User Inserted")
                con.close_connection()

            Else
                MsgBox("User Not Inserted")
                con.close_connection()
            End If

        End If



    End Sub

    Public Function usernameExist(ByVal username As String) As Boolean

        Dim con As New My_Connection
        Dim table As New DataTable()
        Dim adapter As New MySqlDataAdapter()
        Dim command As New MySqlCommand("SELECT * FROM `users` WHERE `username` = @usn", con.getConnection)
        command.Parameters.Add("@usn", MySqlDbType.VarChar).Value = username
        adapter.SelectCommand = command
        adapter.Fill(table)

        If (table.Rows.Count > 0) Then
            Return True

        Else
            Return False

        End If

    End Function
End Class