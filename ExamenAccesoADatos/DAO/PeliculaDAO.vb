Imports System.Data.SqlClient

Public Class PeliculaDAO
    Public Shared Function ObtenerTodas() As List(Of PeliculaDTO)
        Dim lista As New List(Of PeliculaDTO)

        Using conn = ConexionBD.ObtenerConexion()
            conn.Open()
            Using cmd As New SqlCommand("SELECT * FROM PELICULA", conn)
                Using reader = cmd.ExecuteReader()
                    While reader.Read()
                        ' Asignación directa: Si la BD tiene un NULL, esto explota.
                        ' Pero como prometes que hay datos, esto es lo más rápido.
                        lista.Add(New PeliculaDTO With {
                            .idPelicula = reader("idPelicula"),
                            .tituloPelicula = reader("tituloPelicula"),
                            .anioEstreno = reader("año"),
                            .duracion = reader("duracion"),
                            .sinopsis = reader("sinopsis"),
                            .imagen = reader("imagen"),
                            .entradasDisponibles = reader("entradasDisponibles"),
                            .precio = reader("precio"),
                            .sala = reader("sala")
                        })
                    End While
                End Using
            End Using
        End Using
        Return lista
    End Function

    Public Shared Function ActualizarEntradas(id As Integer, cant As Integer) As Boolean
        Try
            Using conn = ConexionBD.ObtenerConexion()
                conn.Open()
                Dim sql As String = $"UPDATE PELICULA SET entradasDisponibles = {cant} WHERE idPelicula = {id}"
                Dim cmd As New SqlCommand(sql, conn)
                cmd.ExecuteNonQuery()
            End Using
            Return True
        Catch
            Return False
        End Try
    End Function

End Class