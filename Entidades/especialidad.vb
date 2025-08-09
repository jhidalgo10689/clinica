Public Class Especialidad

    Private _id As Integer
    Private _id_especialidad As String
    Private _descripcion As String

    Public Property id As Integer
        Get
            Return id
        End Get
        Set(value As Integer)
            _id = value
        End Set
    End Property

    Public Property id_especialidad As String
        Get
            Return _id_especialidad
        End Get
        Set(value As String)
            _id_especialidad = value
        End Set
    End Property

    Public Property descripcion As String
        Get
            Return _descripcion
        End Get
        Set(value As String)
            _descripcion = value
        End Set
    End Property

End Class
