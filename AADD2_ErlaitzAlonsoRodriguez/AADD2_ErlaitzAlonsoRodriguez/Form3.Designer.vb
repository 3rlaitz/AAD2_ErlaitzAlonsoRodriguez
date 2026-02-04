<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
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
        btnComprar = New Button()
        Label1 = New Label()
        nudEntradas = New NumericUpDown()
        Label2 = New Label()
        precioTotal = New Label()
        btnCancelar = New Button()
        CType(nudEntradas, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnComprar
        ' 
        btnComprar.Location = New Point(194, 281)
        btnComprar.Name = "btnComprar"
        btnComprar.Size = New Size(169, 68)
        btnComprar.TabIndex = 0
        btnComprar.Text = "COMPRAR"
        btnComprar.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 20F, FontStyle.Bold)
        Label1.Location = New Point(135, 46)
        Label1.Name = "Label1"
        Label1.Size = New Size(307, 46)
        Label1.TabIndex = 1
        Label1.Text = "Comprar Entradas"
        ' 
        ' nudEntradas
        ' 
        nudEntradas.Location = New Point(337, 137)
        nudEntradas.Maximum = New Decimal(New Integer() {10, 0, 0, 0})
        nudEntradas.Name = "nudEntradas"
        nudEntradas.Size = New Size(66, 27)
        nudEntradas.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(135, 139)
        Label2.Name = "Label2"
        Label2.Size = New Size(154, 20)
        Label2.TabIndex = 3
        Label2.Text = "Cantidad de entradas:"
        ' 
        ' precioTotal
        ' 
        precioTotal.AutoSize = True
        precioTotal.Location = New Point(233, 210)
        precioTotal.Name = "precioTotal"
        precioTotal.Size = New Size(94, 20)
        precioTotal.TabIndex = 4
        precioTotal.Text = "Precio total..."
        ' 
        ' btnCancelar
        ' 
        btnCancelar.Location = New Point(26, 320)
        btnCancelar.Name = "btnCancelar"
        btnCancelar.Size = New Size(94, 29)
        btnCancelar.TabIndex = 5
        btnCancelar.Text = "Cancelar"
        btnCancelar.UseVisualStyleBackColor = True
        ' 
        ' Form3
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(576, 389)
        Controls.Add(btnCancelar)
        Controls.Add(precioTotal)
        Controls.Add(Label2)
        Controls.Add(nudEntradas)
        Controls.Add(Label1)
        Controls.Add(btnComprar)
        Name = "Form3"
        Text = "Form3"
        CType(nudEntradas, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnComprar As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents nudEntradas As NumericUpDown
    Friend WithEvents Label2 As Label
    Friend WithEvents precioTotal As Label
    Friend WithEvents btnCancelar As Button
End Class
