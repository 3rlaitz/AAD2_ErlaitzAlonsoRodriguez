Imports MySql.Data.MySqlClient

Public Class Form1
    Public Shared ListaPeliculas As New List(Of Pelicula)
    Public Shared PeliSeleccionada As Pelicula

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarDesdeBD()
    End Sub

    Private Sub CargarDesdeBD()
        ' pa conectar a la BBDD
        Dim connStr As String = "Server=localhost; Database=cine; Uid=root; Pwd=;"

        Try
            Using conn As New MySqlConnection(connStr)
                conn.Open()
                ' 5 peliculas
                Dim cmd As New MySqlCommand("SELECT * FROM PELICULA", conn)
                Dim reader = cmd.ExecuteReader()

                ListaPeliculas.Clear()

                While reader.Read()
                    ListaPeliculas.Add(New Pelicula(
                        reader("titulo").ToString(),
                        CInt(reader("anioEstreno")),
                        CInt(reader("duracion")),
                        7.5,
                        reader("sinopsis").ToString(),
                        reader("urlImagen").ToString(),
                        CInt(reader("entradasDisponibles")),
                        CInt(reader("sala"))
                    ))
                End While
            End Using

            ' asignar datos
            If ListaPeliculas.Count >= 5 Then
                ' interestelar
                peli1.ImageLocation = ListaPeliculas(0).PURLImagen
                nomPeli1.Text = ListaPeliculas(0).PTitulo
                salaPeli1.Text = "Sala: " & ListaPeliculas(0).PSala

                ' teh housemaid
                peli2.ImageLocation = ListaPeliculas(1).PURLImagen
                nomPeli2.Text = ListaPeliculas(1).PTitulo
                salaPeli2.Text = "Sala: " & ListaPeliculas(1).PSala

                ' un cadáver a los postres
                peli3.ImageLocation = ListaPeliculas(2).PURLImagen
                nomPeli3.Text = ListaPeliculas(2).PTitulo
                salaPeli3.Text = "Sala: " & ListaPeliculas(2).PSala

                ' good will hunting
                peli4.ImageLocation = ListaPeliculas(3).PURLImagen
                nomPeli4.Text = ListaPeliculas(3).PTitulo
                salaPeli4.Text = "Sala: " & ListaPeliculas(3).PSala

                ' freaky friday
                peli5.ImageLocation = ListaPeliculas(4).PURLImagen
                nomPeli5.Text = ListaPeliculas(4).PTitulo
                salaPeli5.Text = "Sala: " & ListaPeliculas(4).PSala
            End If

        Catch ex As Exception
            MsgBox("Error al cargar datos: " & ex.Message)
        End Try
    End Sub

    ' abrir Form2 con la info de la pelicula
    ' interestelar
    Private Sub peli1_Click(sender As Object, e As EventArgs) Handles peli1.Click
        PeliSeleccionada = ListaPeliculas(0)
        AbrirDetalle()
    End Sub
    ' the housemaid
    Private Sub peli2_Click(sender As Object, e As EventArgs) Handles peli2.Click
        PeliSeleccionada = ListaPeliculas(1)
        AbrirDetalle()
    End Sub
    ' un cadáver a los postres
    Private Sub peli3_Click(sender As Object, e As EventArgs) Handles peli3.Click
        PeliSeleccionada = ListaPeliculas(2)
        AbrirDetalle()
    End Sub
    ' good will hunting
    Private Sub peli4_Click(sender As Object, e As EventArgs) Handles peli4.Click
        PeliSeleccionada = ListaPeliculas(3)
        AbrirDetalle()
    End Sub
    ' freaky friday
    Private Sub peli5_Click(sender As Object, e As EventArgs) Handles peli5.Click
        PeliSeleccionada = ListaPeliculas(4)
        AbrirDetalle()
    End Sub

    Private Sub AbrirDetalle()
        Form2.Show()
        Me.Hide()
    End Sub

    ' créditos (API)
    Private Sub btnCreditos_Click(sender As Object, e As EventArgs) Handles btnCreditos.Click
        Form4.Show()
    End Sub
End Class