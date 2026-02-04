Public Class Form2

    Private pelicula As Pelicula

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim p = Form1.PeliSeleccionada
        nomPeli.Text = p.PTitulo
        estreno.Text = p.PAnioEstreno
        duracion.Text = $"{p.PDuracion} minutos"
        precio.Text = $"{p.PPrecio}€"
        sinopsis.Text = p.PSinopsis
        peli.ImageLocation = p.PURLImagen
    End Sub

    ' cerrar ventana
    Private Sub btnAtras_Click(sender As Object, e As EventArgs) Handles btnAtras.Click
        Close()
    End Sub

    ' abrir formulario de venta de entradas
    Private Sub btnVenderEntradas_Click(sender As Object, e As EventArgs) Handles btnVenderEntradas.Click
        ' ir al formulario
        Form3.Show()
        ' ocultar pantalla actual
        Me.Hide()
    End Sub
End Class