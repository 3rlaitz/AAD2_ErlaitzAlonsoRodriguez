Public Class Pelicula
    ' atributos
    Private titulo As String
    Private anioEstreno As Integer
    Private duracion As Integer
    Private precio As Double
    Private sinopsis As String
    Private URLImagen As String
    Private sala As Integer
    Private entradasDisponibles As Integer

    ' constructor 
    Public Sub New(titulo As String, anioEstreno As Integer, duracion As Integer, precio As Double, sinopsis As String, URLImagen As String, entradasDisponibles As Integer, sala As Integer)
        Me.titulo = titulo
        Me.anioEstreno = anioEstreno
        Me.duracion = duracion
        Me.precio = precio
        Me.sinopsis = sinopsis
        Me.URLImagen = URLImagen
        Me.entradasDisponibles = entradasDisponibles
        Me.sala = sala
    End Sub

    ' getters & setters
    Public Property PTitulo As String
        Get
            Return titulo
        End Get
        Set(ByVal value As String)
            titulo = value
        End Set
    End Property

    Public Property PAnioEstreno As Integer
        Get
            Return anioEstreno
        End Get
        Set(ByVal value As Integer)
            anioEstreno = value
        End Set
    End Property

    Public Property PDuracion As Integer
        Get
            Return duracion
        End Get
        Set(ByVal value As Integer)
            duracion = value
        End Set
    End Property

    Public Property PPrecio As Double
        Get
            Return precio
        End Get
        Set(ByVal value As Double)
            precio = value
        End Set
    End Property

    Public Property PSinopsis As String
        Get
            Return sinopsis
        End Get
        Set(ByVal value As String)
            sinopsis = value
        End Set
    End Property

    Public Property PURLImagen As String
        Get
            Return URLImagen
        End Get
        Set(ByVal value As String)
            URLImagen = value
        End Set
    End Property

    Public Property PSala As Integer
        Get
            Return sala
        End Get
        Set(ByVal value As Integer)
            sala = value
        End Set
    End Property

    Public Property PEntradasDisponibles As Integer
        Get
            Return entradasDisponibles
        End Get
        Set(ByVal value As Integer)
            entradasDisponibles = value
        End Set
    End Property
End Class