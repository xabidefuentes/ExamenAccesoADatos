Public Class FormCreditos

    Private urlPerfil As String = ""

    Private Async Sub FormCreditos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' CAMBIA "TU_USUARIO" por tu usuario de GitHub
        Dim usuario As GitHubAPI.GitHubUser = Await GitHubAPI.ObtenerUsuario("TU_USUARIO")

        If usuario IsNot Nothing Then
            lblNombre.Text = usuario.login
            lblRepos.Text = "Repositorios públicos: " & usuario.public_repos.ToString()
            urlPerfil = usuario.html_url

            Try
                pbFoto.Load(usuario.avatar_url)
            Catch ex As Exception
                pbFoto.Image = Nothing
            End Try
        Else
            lblNombre.Text = "Error al cargar datos"
            lblRepos.Text = ""
        End If
    End Sub

    Private Sub pbFoto_Click(sender As Object, e As EventArgs) Handles pbFoto.Click
        If Not String.IsNullOrEmpty(urlPerfil) Then
            Try
                Process.Start(urlPerfil)
            Catch ex As Exception
                MessageBox.Show("No se pudo abrir el navegador", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

End Class