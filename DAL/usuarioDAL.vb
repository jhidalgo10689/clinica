Imports MySql.Data.MySqlClient
Imports soporte
Imports System.Data
Imports Entidades


Public Class usuarioDAL

    Inherits conexion
    Public Function login(pUser As String, pPass As String) As Boolean

        Using conexion = getConexion()
            conexion.Open()
            Using command = New MySqlCommand()
                command.Connection = conexion
                command.CommandType = CommandType.Text
                command.CommandText = "SELECT * from usuarios where nombre=@user and password = @pass"
                command.Parameters.AddWithValue("@user", pUser)
                command.Parameters.AddWithValue("@pass", pPass)
                Dim lector = command.ExecuteReader()
                If lector.HasRows Then

                    While lector.Read()

                        usuarioActivo.ususario = lector("nombre").ToString()
                        usuarioActivo.correo = lector("correo").ToString()
                        usuarioActivo.tipoUsuario = lector("tipo_usuario").ToString()

                    End While

                    lector.Dispose()

                    Return True
                Else
                    Return False
                End If
            End Using
        End Using
    End Function

    Public Function validarUsuario(pUser As String) As Boolean
        Using conexion = getConexion()
            conexion.Open()
            Using command = New MySqlCommand()
                command.Connection = conexion
                command.CommandType = CommandType.Text
                command.CommandText = "SELECT * from usuarios where nombre=@user"
                command.Parameters.AddWithValue("@user", pUser)
                Dim lector = command.ExecuteReader()
                If lector.HasRows Then
                    Return True
                Else
                    Return False
                End If
            End Using
        End Using
    End Function

    Public Function registrarUsuario(pUsuario As usuario) As Boolean
        Using conexion = getConexion()
            conexion.Open()
            Using command = New MySqlCommand()
                command.Connection = conexion
                command.CommandType = CommandType.Text
                command.CommandText = "INSERT INTO usuarios (nombre, password, correo, tipo_usuario) " &
                                      "VALUES (@nombre, @password, @correo, @tipo_usuario)"
                command.Parameters.AddWithValue("@nombre", pUsuario.Nombre)
                command.Parameters.AddWithValue("@password", pUsuario.Password)
                command.Parameters.AddWithValue("@correo", pUsuario.Correo)
                command.Parameters.AddWithValue("@tipo_usuario", pUsuario.TipoUsuario)
                Dim result = command.ExecuteNonQuery()
                If result > 0 Then
                    Return True
                Else
                    Return False
                End If
            End Using
        End Using
    End Function

    Public Function obtenerUsuarios() As DataTable
        Dim dt As New DataTable()
        Using conexion = getConexion()
            conexion.Open()
            Using command = New MySqlCommand("SELECT * FROM usuarios", conexion)
                Using reader = command.ExecuteReader()
                    dt.Load(reader)
                End Using
            End Using
        End Using
        Return dt
    End Function

    Public Function obtenerIDUsuario(pUsuario As String) As Integer
        Using conexion = getConexion()
            conexion.Open()
            Using command = New MySqlCommand()
                command.Connection = conexion
                command.CommandType = CommandType.Text
                command.CommandText = "SELECT id FROM usuarios WHERE nombre=@user"
                command.Parameters.AddWithValue("@user", pUsuario)
                Dim lector = command.ExecuteReader()
                If lector.HasRows Then
                    lector.Read()
                    Return Convert.ToInt32(lector("id"))
                Else
                    Return 0
                End If
            End Using
        End Using
    End Function
End Class
