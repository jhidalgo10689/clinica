Imports System.Data
Imports DAL
Imports Entidades

Public Class usuarioBLL

    Dim usuarioDAL As New usuarioDAL()

    Public Function loggin(pUsuario As String, pPass As String)

        Return usuarioDAL.login(pUsuario, pPass)

    End Function

    Public Function validarUsuario(pUser As String) As Boolean
        Return usuarioDAL.validarUsuario(pUser)
    End Function
    Public Function registrarUsuario(pUsuario As Usuario) As Boolean
        Return usuarioDAL.registrarUsuario(pUsuario)
    End Function

    Public Function obtenerUsuarios() As DataTable
        Return usuarioDAL.obtenerUsuarios()
    End Function

    Public Function obtenerIDUsuario(pId As String) As Integer
        Return usuarioDAL.obtenerIDUsuario(pId)
    End Function


End Class
