Public Class FormPrincipal

    Private peliculas As List(Of PeliculaDTO)

    Private Sub FormPrincipal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarPeliculas()
    End Sub

    Private Sub CargarPeliculas()
        peliculas = PeliculaDAO.ObtenerTodas()

        If peliculas.Count >= 5 Then
            ' Película 1
            Label1.Text = peliculas(0).tituloPelicula
            Label2.Text = peliculas(0).sala
            CargarImagen(PictureBox1, peliculas(0).imagen)

            ' Película 2
            Label3.Text = peliculas(1).tituloPelicula
            Label4.Text = peliculas(1).sala
            CargarImagen(PictureBox2, peliculas(1).imagen)

            ' Película 3
            Label5.Text = peliculas(2).tituloPelicula
            Label6.Text = peliculas(2).sala
            CargarImagen(PictureBox3, peliculas(2).imagen)

            ' Película 4
            Label7.Text = peliculas(3).tituloPelicula
            Label8.Text = peliculas(3).sala
            CargarImagen(PictureBox4, peliculas(3).imagen)

            ' Película 5
            Label9.Text = peliculas(4).tituloPelicula
            Label10.Text = peliculas(4).sala
            CargarImagen(PictureBox5, peliculas(4).imagen)
        End If
    End Sub

    Private Sub CargarImagen(pb As PictureBox, url As String)
        Try
            pb.Load(url)
        Catch ex As Exception
            pb.Image = Nothing
        End Try
    End Sub

    ' Eventos Click para cada panel
    Private Sub Panel1_Click(sender As Object, e As EventArgs) Handles Panel1.Click
        AbrirDetalle(0)
    End Sub

    Private Sub Panel2_Click(sender As Object, e As EventArgs) Handles Panel2.Click
        AbrirDetalle(1)
    End Sub

    Private Sub Panel3_Click(sender As Object, e As EventArgs) Handles Panel3.Click
        AbrirDetalle(2)
    End Sub

    Private Sub Panel4_Click(sender As Object, e As EventArgs) Handles Panel4.Click
        AbrirDetalle(3)
    End Sub

    Private Sub Panel5_Click(sender As Object, e As EventArgs) Handles Panel5.Click
        AbrirDetalle(4)
    End Sub

    Private Sub AbrirDetalle(index As Integer)
        If peliculas IsNot Nothing AndAlso index < peliculas.Count Then
            Dim formDetalle As New FormDetalle(peliculas(index))
            formDetalle.ShowDialog()
            ' Recargar películas al volver (por si se compraron entradas)
            CargarPeliculas()
        End If
    End Sub

    Private Sub btnCreditos_Click(sender As Object, e As EventArgs) Handles btnCreditos.Click
        Dim formCreditos As New FormCreditos()
        formCreditos.ShowDialog()
    End Sub
End Class