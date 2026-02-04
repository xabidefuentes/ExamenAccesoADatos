Imports System.IO

Public Class FormVenta

    Private pelicula As PeliculaDTO

    Public Sub New(peliculaSeleccionada As PeliculaDTO)
        InitializeComponent()
        Me.pelicula = peliculaSeleccionada
    End Sub

    Private Sub FormVenta_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblDisponibles.Text = "Entradas disponibles: " & pelicula.entradasDisponibles.ToString()
    End Sub

    Private Sub btnComprar_Click(sender As Object, e As EventArgs) Handles btnComprar.Click
        ' Validar que es un número
        Dim cantidad As Integer
        If Not Integer.TryParse(txtCantidad.Text, cantidad) Then
            MessageBox.Show("Por favor, ingresa un número válido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Validar que no sea más de 10
        If cantidad > 10 Then
            MessageBox.Show("No puedes comprar más de 10 entradas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Validar que haya suficientes entradas
        If cantidad > pelicula.entradasDisponibles Then
            MessageBox.Show("No hay suficientes entradas disponibles", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Validar cantidad positiva
        If cantidad <= 0 Then
            MessageBox.Show("La cantidad debe ser mayor a 0", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim nuevasCantidad As Integer = pelicula.entradasDisponibles - cantidad
        If PeliculaDAO.ActualizarEntradas(pelicula.idPelicula, nuevasCantidad) Then
            GuardarVentaEnFichero(cantidad)

            MessageBox.Show($"Compra realizada exitosamente!{vbCrLf}Entradas: {cantidad}{vbCrLf}Total: {(cantidad * pelicula.precio).ToString("0.00")}€",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.Close()
        End If

    End Sub

    Private Sub GuardarVentaEnFichero(cantidad As Integer)
        Try
            Dim carpeta As String = "C:\Users\ottoa\Desktop\ExamenAccesoADatos\ExamenAccesoADatos\VENTAS-REGISTRADAS\"

            ' Generar nombre ÚNICO
            Dim nombreArchivo As String = "Venta_" & DateTime.Now.ToString("yyyyMMdd_HHmmss") & ".txt"
            Dim rutaCompleta As String = Path.Combine(carpeta, nombreArchivo)
            Dim contenido As String = $"Fecha: {DateTime.Now}{vbCrLf}" &
                                     $"Película: {pelicula.tituloPelicula}{vbCrLf}" &
                                     $"Cantidad: {cantidad} entradas{vbCrLf}" &
                                     $"Precio unitario: {pelicula.precio.ToString("0.00")}€{vbCrLf}" &
                                     $"Total: {(cantidad * pelicula.precio).ToString("0.00")}€"

            File.WriteAllText(rutaCompleta, contenido)

        Catch ex As Exception
            MessageBox.Show("No se pudo guardar el Ticket: " & ex.Message)
        End Try
    End Sub

End Class