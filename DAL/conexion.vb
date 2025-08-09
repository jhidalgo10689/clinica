Imports MySql.Data.MySqlClient

Public MustInherit Class conexion

    Private conexionString As String

    Protected Sub New()

        conexionString = "server=localhost;user=root;password=admin;database=clinica_db"

    End Sub

    Public Function getConexion() As MySqlConnection

        Return New MySqlConnection(conexionString)

    End Function


End Class
