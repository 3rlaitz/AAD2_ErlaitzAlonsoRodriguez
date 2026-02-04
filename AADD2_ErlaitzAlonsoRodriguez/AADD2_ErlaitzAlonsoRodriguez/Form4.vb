Imports System.Net.Http
Imports Newtonsoft.Json.Linq

Public Class Form4
    Private Async Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim client As New HttpClient()
        client.DefaultRequestHeaders.Add("User-Agent", "request")

        Try
            Dim response As String = Await client.GetStringAsync("https://api.github.com/users/3rlaitz")
            Dim data As JObject = JObject.Parse(response)

            nomGitHub.Text = data("name").ToString()
            reposGitHub.Text = "Repos públicos: " & data("public_repos").ToString()
            fotoGitHub.ImageLocation = data("avatar_url").ToString()
        Catch ex As Exception
            MsgBox("Error API: " & ex.Message)
        End Try
    End Sub

    Private Sub pbGithub_Click(sender As Object, e As EventArgs) Handles fotoGitHub.Click
        Process.Start(New ProcessStartInfo("https://github.com/3rlaitz") With {.UseShellExecute = True})
    End Sub
End Class