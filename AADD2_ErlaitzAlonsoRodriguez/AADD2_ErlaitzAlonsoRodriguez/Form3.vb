Imports System.IO

Public Class Form3

    ' calcular precio dinámicamente
    Private Sub precioTotal_TextChanged(sender As Object, e As EventArgs) Handles precioTotal.TextChanged
        Dim p = Form1.PeliSeleccionada
        Dim cantidad As Integer

        ' parsear a texto
        If Integer.TryParse(precioTotal.Text, cantidad) Then
            ' calcular el total (precio x cantidad)
            Dim total As Double = p.PPrecio * cantidad
            ' mostrar en el label
            precioTotal.Text = total.ToString("0.00") & " €"
        Else
            precioTotal.Text = "0,00 €"
        End If
    End Sub

    Private Sub btnComprar_Click(sender As Object, e As EventArgs) Handles btnComprar.Click

        Dim cant As Integer = Val(precioTotal.Text)
        Dim p = Form1.PeliSeleccionada

        ' comprobar que no se compran más de 10 entradas (el numericUpDown está limitado a un máximo de 10 igualmente) 
        If cant > 10 Then
            MsgBox("Máximo 10 entradas.") : Exit Sub
        End If

        ' comprobar que hay espacio disponible en la sala 
        If cant > p.PEntradasDisponibles Then
            MsgBox("No hay suficiente espacio en la sala. Disponibles: " & p.PEntradasDisponibles) : Exit Sub
        End If

        ' guardar datos en el fichero 
        Try
            Using sw As New StreamWriter("ventas.txt", True)
                sw.WriteLine($"Pelicula: {p.PTitulo}, Cantidad: {cant}, Fecha: {Now}")
            End Using
        Catch ex As Exception
            MsgBox("Error al escribir en el fichero: " & ex.Message)
        End Try

        ' actualizar stock
        p.PEntradasDisponibles -= cant

        MsgBox("¡Compra realizada con éxito!")

        ' cerrar y volver a la pantalla principal 
        Form1.Show()
        Me.Close()
        Form2.Close()
    End Sub

    Private Sub btnCancelar_Click(sender As Object, e As EventArgs) Handles btnCancelar.Click
        Me.Close()
    End Sub
End Class