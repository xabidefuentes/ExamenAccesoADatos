Public Class FormDetalle

    Private pelicula As PeliculaDTO

    Public Sub New(peliculaSeleccionada As PeliculaDTO)
        InitializeComponent()
        Me.pelicula = peliculaSeleccionada
    End Sub

    Private Sub FormDetalle_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblTitulo.Text = pelicula.tituloPelicula
        lblAño.Text = "Año: " & pelicula.anioEstreno.ToString()
        lblDuracion.Text = "Duración: " & pelicula.duracion.ToString() & " min"
        lblPrecio.Text = "Precio: " & pelicula.precio.ToString("0.00") & "€"
        txtSinopsis.Text = pelicula.sinopsis
        cargarImagen(PictureBox1, pelicula.imagen)
        ' Pasamos el foco al botón para que el texto de la sinopsis no se seleccione.
        btnVenderEntradas.Select()
    End Sub

    Private Sub btnVenderEntradas_Click(sender As Object, e As EventArgs) Handles btnVenderEntradas.Click
        Dim formVenta As New FormVenta(pelicula)
        formVenta.ShowDialog()
        Me.Close()
    End Sub

    Private Sub cargarImagen(pb As PictureBox, url As String)
        Try
            pb.Load(url)
        Catch ex As Exception
            pb.Image = Nothing
        End Try
    End Sub
End Class