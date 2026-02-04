<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form4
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
        fotoGitHub = New PictureBox()
        nomGitHub = New Label()
        reposGitHub = New Label()
        CType(fotoGitHub, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' fotoGitHub
        ' 
        fotoGitHub.Location = New Point(98, 42)
        fotoGitHub.Name = "fotoGitHub"
        fotoGitHub.Size = New Size(254, 229)
        fotoGitHub.TabIndex = 0
        fotoGitHub.TabStop = False
        ' 
        ' nomGitHub
        ' 
        nomGitHub.AutoSize = True
        nomGitHub.Location = New Point(202, 305)
        nomGitHub.Name = "nomGitHub"
        nomGitHub.Size = New Size(53, 20)
        nomGitHub.TabIndex = 1
        nomGitHub.Text = "Label1"
        ' 
        ' reposGitHub
        ' 
        reposGitHub.AutoSize = True
        reposGitHub.Location = New Point(202, 364)
        reposGitHub.Name = "reposGitHub"
        reposGitHub.Size = New Size(53, 20)
        reposGitHub.TabIndex = 2
        reposGitHub.Text = "Label2"
        ' 
        ' Form4
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(447, 430)
        Controls.Add(reposGitHub)
        Controls.Add(nomGitHub)
        Controls.Add(fotoGitHub)
        Name = "Form4"
        Text = "Form4"
        CType(fotoGitHub, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents fotoGitHub As PictureBox
    Friend WithEvents nomGitHub As Label
    Friend WithEvents reposGitHub As Label
End Class
