

Imports MySql.Data.MySqlClient

Public Class My_Connection
    Private conn As New MySqlConnection("datasource=127.0.0.1; port='3306'; userid='root'; password=''; database='bpomonitoring'")



    ReadOnly Property getConnection() As MySqlConnection
        Get
            Return conn
        End Get
    End Property


    Sub openConnection()
        If conn.State = ConnectionState.Closed Then
            conn.Open()
        End If

    End Sub

    Sub close_connection()
        If conn.State = ConnectionState.Open Then
            conn.Close()
        End If
    End Sub
End Class
