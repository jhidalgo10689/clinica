Public Class Usuario

    Private _id As Integer
    Private _nombre As String
    Private _password As String
    Private _correo As String
    Private _tipoUsuario As String

    Public Property Id As Integer
        Get
            Return _id
        End Get
        Set(value As Integer)
            _id = value
        End Set
    End Property

    Public Property Nombre As String
        Get
            Return _nombre
        End Get
        Set(value As String)
            _nombre = value
        End Set
    End Property

    Public Property Password As String
        Get
            Return _password
        End Get
        Set(value As String)
            _password = value
        End Set
    End Property

    Public Property Correo As String
        Get
            Return _correo
        End Get
        Set(value As String)
            _correo = value
        End Set
    End Property

    Public Property TipoUsuario As String
        Get
            Return _tipoUsuario
        End Get
        Set(value As String)
            _tipoUsuario = value
        End Set
    End Property

    Public Sub New()
        _nombre = String.Empty
        _password = String.Empty
        _correo = String.Empty
        _tipoUsuario = String.Empty
    End Sub




End Class
