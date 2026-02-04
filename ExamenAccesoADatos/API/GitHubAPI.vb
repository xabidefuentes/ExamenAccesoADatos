Imports System.Net.Http
Imports Newtonsoft.Json

Public Class GitHubAPI
    Public Shared Property JsonConvert As Object

    Public Class GitHubUser
        Public Property login As String
        Public Property avatar_url As String
        Public Property public_repos As Integer
        Public Property html_url As String
    End Class

    Public Shared Async Function ObtenerUsuario(username As String) As Task(Of GitHubUser)
        Try
            Using client As New HttpClient()
                client.DefaultRequestHeaders.Add("User-Agent", "CineApp")
                Dim url As String = $"https://api.github.com/users/{username}"
                Dim response As String = Await client.GetStringAsync(url)
                Dim usuario As GitHubUser = JsonConvert.DeserializeObject(Of GitHubUser)(response)
                Return usuario
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al obtener datos de GitHub: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

End Class