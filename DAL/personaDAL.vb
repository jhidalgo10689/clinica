Imports System.Data
Imports Entidades
Imports MySql.Data.MySqlClient

Public Class personaDAL

    Inherits conexion

    Public Function registrarPersona(pPersona As persona) As Boolean
        Using conexion = getConexion()
            conexion.Open()
            Using command = New MySql.Data.MySqlClient.MySqlCommand()
                command.Connection = conexion
                command.CommandType = CommandType.Text
                command.CommandText = "INSERT INTO persona (identificacion, nombre1,
                nombre2, apellido1, apellido2, direccion, telefono, correo, edad, sexo,
                fecha_nacimiento, tipo_sangre, usuarios_id) " &
                "VALUES (@identificacion, @nombre1, @nombre2, @apellido1, @apellido2,
                @direccion, @telefono, @correo, @edad, @sexo, @fecha_nacimiento,
                @tipo_sangre, @usuarios_id)"
                command.Parameters.AddWithValue("@identificacion", pPersona.identificacion)
                command.Parameters.AddWithValue("@nombre1", pPersona.nombre1)
                command.Parameters.AddWithValue("@nombre2", pPersona.nombre2)
                command.Parameters.AddWithValue("@apellido1", pPersona.apellido1)
                command.Parameters.AddWithValue("@apellido2", pPersona.apellido2)
                command.Parameters.AddWithValue("@direccion", pPersona.direccion)
                command.Parameters.AddWithValue("@telefono", pPersona.telefono)
                command.Parameters.AddWithValue("@correo", pPersona.correo)
                command.Parameters.AddWithValue("@edad", pPersona.edad)
                command.Parameters.AddWithValue("@sexo", pPersona.sexo)
                command.Parameters.AddWithValue("@fecha_nacimiento", pPersona.fecha_nacimiento)
                command.Parameters.AddWithValue("@tipo_sangre", pPersona.tipo_sangre)
                command.Parameters.AddWithValue("@usuarios_id", pPersona.usuario_id)
                Dim result = command.ExecuteNonQuery()
                If result > 0 Then
                    Return True
                Else
                    Return False
                End If
            End Using
        End Using
    End Function

    Public Function obtenerPersonas() As DataTable
        Dim dt As New DataTable()
        Using conexion = getConexion()
            conexion.Open()
            Using command = New MySqlCommand("SELECT * FROM vista_personas", conexion)
                Using reader = command.ExecuteReader()
                    dt.Load(reader)
                End Using
            End Using
        End Using
        Return dt
    End Function

End Class
