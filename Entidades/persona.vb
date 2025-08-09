Public Class persona

    Private _id As Integer
    Private _identificacion As String
    Private _nombre1 As String
    Private _nombre2 As String
    Private _apellido1 As String
    Private _apellido2 As String
    Private _direccion As String
    Private _telefono As String
    Private _correo As String
    Private _edad As Integer
    Private _sexo As String
    Private _fecha_nacimiento As Date
    Private _tipo_sangre As String
    Private _usuario_id As Integer

    Public Property id As Integer
        Get
            Return _id
        End Get
        Set(value As Integer)
            _id = value
        End Set
    End Property
    Public Property identificacion As String
        Get
            Return _identificacion
        End Get
        Set(value As String)
            _identificacion = value
        End Set
    End Property

    Public Property nombre1 As String
        Get
            Return _nombre1
        End Get
        Set(value As String)
            _nombre1 = value
        End Set
    End Property

    Public Property nombre2 As String
        Get
            Return _nombre2
        End Get
        Set(value As String)
            _nombre2 = value
        End Set
    End Property

    Public Property apellido1 As String
        Get
            Return _apellido1
        End Get
        Set(value As String)
            _apellido1 = value
        End Set
    End Property

    Public Property apellido2 As String
        Get
            Return _apellido2
        End Get
        Set(value As String)
            _apellido2 = value
        End Set
    End Property

    Public Property direccion As String
        Get
            Return _direccion
        End Get
        Set(value As String)
            _direccion = value
        End Set
    End Property

    Public Property telefono As String
        Get
            Return _telefono
        End Get
        Set(value As String)
            _telefono = value
        End Set
    End Property

    Public Property correo As String
        Get
            Return _correo
        End Get
        Set(value As String)
            _correo = value
        End Set
    End Property

    Public Property edad As Integer
        Get
            Return _edad
        End Get
        Set(value As Integer)
            _edad = value
        End Set
    End Property

    Public Property sexo As String
        Get
            Return _sexo
        End Get
        Set(value As String)
            _sexo = value
        End Set
    End Property

    Public Property fecha_nacimiento As Date
        Get
            Return _fecha_nacimiento
        End Get
        Set(value As Date)
            _fecha_nacimiento = value
        End Set
    End Property

    Public Property tipo_sangre As String
        Get
            Return _tipo_sangre
        End Get
        Set(value As String)
            _tipo_sangre = value
        End Set
    End Property

    Public Property usuario_id As Integer
        Get
            Return _usuario_id
        End Get
        Set(value As Integer)
            _usuario_id = value
        End Set
    End Property

End Class
