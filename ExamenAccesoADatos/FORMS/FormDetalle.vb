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
    End Sub

    Private Sub btnVenderEntradas_Click(sender As Object, e As EventArgs) Handles btnVenderEntradas.Click
        Dim formVenta As New FormVenta(pelicula)
        formVenta.ShowDialog()
        ' Cerrar este formulario y volver al principal
        Me.Close()
    End Sub

    Private Sub txtSinopsis_TextChanged(sender As Object, e As EventArgs) Handles txtSinopsis.TextChanged

    End Sub
End Class