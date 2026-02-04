<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        peli = New PictureBox()
        nomPeli = New Label()
        Label1 = New Label()
        Label2 = New Label()
        estreno = New Label()
        duracion = New Label()
        Label5 = New Label()
        Label6 = New Label()
        precio = New Label()
        sinopsis = New Label()
        btnAtras = New Button()
        btnVenderEntradas = New Button()
        CType(peli, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' peli
        ' 
        peli.Location = New Point(48, 90)
        peli.Name = "peli"
        peli.Size = New Size(263, 235)
        peli.TabIndex = 0
        peli.TabStop = False
        ' 
        ' nomPeli
        ' 
        nomPeli.AutoSize = True
        nomPeli.Font = New Font("Segoe UI", 15F, FontStyle.Bold)
        nomPeli.Location = New Point(497, 41)
        nomPeli.Name = "nomPeli"
        nomPeli.Size = New Size(92, 35)
        nomPeli.TabIndex = 1
        nomPeli.Text = "Label1"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(354, 118)
        Label1.Name = "Label1"
        Label1.Size = New Size(113, 20)
        Label1.TabIndex = 2
        Label1.Text = "Año de estreno:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(354, 183)
        Label2.Name = "Label2"
        Label2.Size = New Size(117, 20)
        Label2.TabIndex = 3
        Label2.Text = "Duración (mins):"
        ' 
        ' estreno
        ' 
        estreno.AutoSize = True
        estreno.Location = New Point(497, 118)
        estreno.Name = "estreno"
        estreno.Size = New Size(53, 20)
        estreno.TabIndex = 4
        estreno.Text = "Label3"
        ' 
        ' duracion
        ' 
        duracion.AutoSize = True
        duracion.Location = New Point(497, 183)
        duracion.Name = "duracion"
        duracion.Size = New Size(53, 20)
        duracion.TabIndex = 5
        duracion.Text = "Label4"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(354, 245)
        Label5.Name = "Label5"
        Label5.Size = New Size(53, 20)
        Label5.TabIndex = 6
        Label5.Text = "Precio:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(354, 296)
        Label6.Name = "Label6"
        Label6.Size = New Size(66, 20)
        Label6.TabIndex = 7
        Label6.Text = "Sinopsis:"
        ' 
        ' precio
        ' 
        precio.AutoSize = True
        precio.Location = New Point(497, 245)
        precio.Name = "precio"
        precio.Size = New Size(53, 20)
        precio.TabIndex = 8
        precio.Text = "Label7"
        ' 
        ' sinopsis
        ' 
        sinopsis.Location = New Point(354, 327)
        sinopsis.Name = "sinopsis"
        sinopsis.Size = New Size(434, 114)
        sinopsis.TabIndex = 9
        sinopsis.Text = "Label8"
        ' 
        ' btnAtras
        ' 
        btnAtras.Location = New Point(60, 375)
        btnAtras.Name = "btnAtras"
        btnAtras.Size = New Size(94, 29)
        btnAtras.TabIndex = 10
        btnAtras.Text = "Atrás"
        btnAtras.UseVisualStyleBackColor = True
        ' 
        ' btnVenderEntradas
        ' 
        btnVenderEntradas.Location = New Point(192, 363)
        btnVenderEntradas.Name = "btnVenderEntradas"
        btnVenderEntradas.Size = New Size(94, 52)
        btnVenderEntradas.TabIndex = 11
        btnVenderEntradas.Text = "Vender Entradas"
        btnVenderEntradas.UseVisualStyleBackColor = True
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnVenderEntradas)
        Controls.Add(btnAtras)
        Controls.Add(sinopsis)
        Controls.Add(precio)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(duracion)
        Controls.Add(estreno)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(nomPeli)
        Controls.Add(peli)
        Name = "Form2"
        Text = "Form2"
        CType(peli, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents peli As PictureBox
    Friend WithEvents nomPeli As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents estreno As Label
    Friend WithEvents duracion As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents precio As Label
    Friend WithEvents sinopsis As Label
    Friend WithEvents btnAtras As Button
    Friend WithEvents btnVenderEntradas As Button
End Class
