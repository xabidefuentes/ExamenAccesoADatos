Imports System.Data.SqlClient

Public Class PeliculaDAO

    ' Obtener todas las películas
    Public Shared Function ObtenerTodas() As List(Of PeliculaDTO)
        Dim peliculas As New List(Of PeliculaDTO)

        Try
            Using conn As SqlConnection = ConexionBD.ObtenerConexion()
                conn.Open()
                Dim query As String = "SELECT * FROM PELICULA"
                Using cmd As New SqlCommand(query, conn)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim pelicula As New PeliculaDTO With {
                                .idPelicula = Convert.ToInt32(reader("idPelicula")),
                                .tituloPelicula = reader("tituloPelicula").ToString(),
                                .anioEstreno = If(IsDBNull(reader("año")), 0, Convert.ToInt32(reader("año"))),
                                .duracion = If(IsDBNull(reader("duracion")), 0, Convert.ToInt32(reader("duracion"))),
                                .sinopsis = If(IsDBNull(reader("sinopsis")), "", reader("sinopsis").ToString()),
                                .imagen = If(IsDBNull(reader("imagen")), "", reader("imagen").ToString()),
                                .entradasDisponibles = If(IsDBNull(reader("entradasDisponibles")), 0, Convert.ToInt32(reader("entradasDisponibles"))),
                                .precio = If(IsDBNull(reader("precio")), 0D, Convert.ToDecimal(reader("precio"))),
                                .sala = If(IsDBNull(reader("sala")), "", reader("sala").ToString())
                            }
                            peliculas.Add(pelicula)
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al obtener películas: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return peliculas
    End Function

    ' Actualizar entradas disponibles
    Public Shared Function ActualizarEntradas(idPelicula As Integer, nuevasCantidad As Integer) As Boolean
        Try
            Using conn As SqlConnection = ConexionBD.ObtenerConexion()
                conn.Open()
                Dim query As String = "UPDATE PELICULA SET entradasDisponibles = @cantidad WHERE idPelicula = @id"
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@cantidad", nuevasCantidad)
                    cmd.Parameters.AddWithValue("@id", idPelicula)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            Return True
        Catch ex As Exception
            MessageBox.Show("Error al actualizar entradas: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

End Class