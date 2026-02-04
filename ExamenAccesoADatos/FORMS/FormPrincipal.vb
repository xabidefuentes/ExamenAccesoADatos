Public Class FormPrincipal
    Private peliculas As List(Of PeliculaDTO)
    Private Sub FormPrincipal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarPeliculas()
    End Sub
    Private Sub CargarPeliculas()
        peliculas = PeliculaDAO.ObtenerTodas()

        ' Pelicula 1
        Label1.Text = peliculas(0).tituloPelicula
        Label2.Text = peliculas(0).sala
        CargarImagen(PictureBox1, peliculas(0).imagen)

        ' Pelicula 2
        Label3.Text = peliculas(1).tituloPelicula
        Label4.Text = peliculas(1).sala
        CargarImagen(PictureBox2, peliculas(1).imagen)

        ' Pelicula 3
        Label5.Text = peliculas(2).tituloPelicula
        Label6.Text = peliculas(2).sala
        CargarImagen(PictureBox3, peliculas(2).imagen)

        ' Pelicula 4
        Label7.Text = peliculas(3).tituloPelicula
        Label8.Text = peliculas(3).sala
        CargarImagen(PictureBox4, peliculas(3).imagen)

        ' Pelicula 5
        Label9.Text = peliculas(4).tituloPelicula
        Label10.Text = peliculas(4).sala
        CargarImagen(PictureBox5, peliculas(4).imagen)
    End Sub

    Private Sub ClickPeli1(sender As Object, e As EventArgs) Handles Panel1.Click, PictureBox1.Click, Label1.Click, Label2.Click
        AbrirDetalle(0)
    End Sub

    Private Sub ClickPeli2(sender As Object, e As EventArgs) Handles Panel2.Click, PictureBox2.Click, Label3.Click, Label4.Click
        AbrirDetalle(1)
    End Sub

    Private Sub ClickPeli3(sender As Object, e As EventArgs) Handles Panel3.Click, PictureBox3.Click, Label5.Click, Label6.Click
        AbrirDetalle(2)
    End Sub

    Private Sub ClickPeli4(sender As Object, e As EventArgs) Handles Panel4.Click, PictureBox4.Click, Label7.Click, Label8.Click
        AbrirDetalle(3)
    End Sub

    Private Sub ClickPeli5(sender As Object, e As EventArgs) Handles Panel5.Click, PictureBox5.Click, Label9.Click, Label10.Click
        AbrirDetalle(4)
    End Sub


    Private Sub AbrirDetalle(index As Integer)
        Dim formDetalle As New FormDetalle(peliculas(index))
        formDetalle.ShowDialog()
        CargarPeliculas() ' Recargar al volver por si se vendieron entradas
    End Sub

    Private Sub CargarImagen(pb As PictureBox, url As String)
        Try
            pb.Load(url)
        Catch
            pb.Image = Nothing
        End Try
    End Sub

    Private Sub btnCreditos_Click(sender As Object, e As EventArgs) Handles btnCreditos.Click
        Dim formCreditos As New FormCreditos()
        formCreditos.ShowDialog()
    End Sub

    Private Sub Label11_Click(sender As Object, e As EventArgs) Handles Label11.Click

    End Sub
End Class