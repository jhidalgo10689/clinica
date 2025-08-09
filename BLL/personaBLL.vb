Imports System.Data
Imports DAL
Imports Entidades

Public Class personaBLL

    Public Function registrarPersona(pPersona As persona) As Boolean
        Dim personaDAL As New personaDAL()
        Return personaDAL.registrarPersona(pPersona)
    End Function

    Public Function obtenerPersonas() As DataTable
        Dim personaDAL As New personaDAL()
        Return personaDAL.obtenerPersonas()
    End Function


End Class
