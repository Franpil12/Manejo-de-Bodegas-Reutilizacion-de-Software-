using ManejoBaseDeDatos_Bodegas.Modelo;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManejoBaseDeDatos_Bodegas.DAL
{
    public class MovimientoEntreBodegasRepository
    {
        private readonly ConexionSql _dbConnection;

        public MovimientoEntreBodegasRepository()
        {
            _dbConnection = new ConexionSql();
        }

        public List<MovimientoEntreBodegas> GetAll()
        {
            List<MovimientoEntreBodegas> traspasos = new List<MovimientoEntreBodegas>();
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                string query = @"
                    SELECT 
                    mb.id_traspaso, mb.id_kardex_salida, mb.id_kardex_entrada,
                    mb.id_usuario_solicita, mb.id_usuario_aprueba, mb.fecha_solicitud,
                    mb.fecha_aprobacion, mb.id_estado_traspaso,
                    mb.id_bodega_origen, mb.id_bodega_destino,
                    bo.nombre AS nombre_bodega_origen,
                    bd.nombre AS nombre_bodega_destino,
                    us.nombre_usuario AS nombre_usuario_solicita,
                    ua.nombre_usuario AS nombre_usuario_aprueba,
                    es.nombre_estado AS nombre_estado_traspaso,
                    ks.cantidad AS cantidad_salida, ks.id_producto AS id_producto_salida, ks.id_bodega AS id_bodega_salida,
                    ke.cantidad AS cantidad_entrada, ke.id_producto AS id_producto_entrada, ke.id_bodega AS id_bodega_entrada,
                    ps.nombre AS nombre_producto_salida, bs.nombre AS nombre_bodega_salida,
                    pe.nombre AS nombre_producto_entrada, be.nombre AS nombre_bodega_entrada
                    FROM Movimientos_Entre_Bodegas mb
                    INNER JOIN Usuarios us ON mb.id_usuario_solicita = us.id_usuario
                    LEFT JOIN Usuarios ua ON mb.id_usuario_aprueba = ua.id_usuario
                    INNER JOIN Estados_Traspaso es ON mb.id_estado_traspaso = es.id_estado_traspaso
                    LEFT JOIN Kardex ks ON mb.id_kardex_salida = ks.id_kardex
                    LEFT JOIN Kardex ke ON mb.id_kardex_entrada = ke.id_kardex
                    LEFT JOIN Productos ps ON ks.id_producto = ps.id_producto
                    LEFT JOIN Bodegas bs ON ks.id_bodega = bs.id_bodega
                    LEFT JOIN Productos pe ON ke.id_producto = pe.id_producto
                    LEFT JOIN Bodegas be ON ke.id_bodega = be.id_bodega
                    LEFT JOIN Bodegas bo ON mb.id_bodega_origen = bo.id_bodega
                    LEFT JOIN Bodegas bd ON mb.id_bodega_destino = bd.id_bodega
                    ORDER BY mb.fecha_solicitud DESC;";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            MovimientoEntreBodegas traspaso = new MovimientoEntreBodegas
                            {
                                IdTraspaso = reader.GetInt32("id_traspaso"),
                                IdKardexSalida = reader.GetInt32("id_kardex_salida"),
                                IdKardexEntrada = reader.IsDBNull(reader.GetOrdinal("id_kardex_entrada")) ? (int?)null : reader.GetInt32("id_kardex_entrada"),
                                IdUsuarioSolicita = reader.GetInt32("id_usuario_solicita"),
                                IdUsuarioAprueba = reader.IsDBNull(reader.GetOrdinal("id_usuario_aprueba")) ? (int?)null : reader.GetInt32("id_usuario_aprueba"),
                                FechaSolicitud = reader.GetDateTime("fecha_solicitud"),
                                FechaAprobacion = reader.IsDBNull(reader.GetOrdinal("fecha_aprobacion")) ? (DateTime?)null : reader.GetDateTime("fecha_aprobacion"),
                                IdEstadoTraspaso = reader.GetInt32("id_estado_traspaso"),
                                UsuarioSolicita = new Usuario { IdUsuario = reader.GetInt32("id_usuario_solicita"), NombreUsuario = reader.GetString("nombre_usuario_solicita") },
                                UsuarioAprueba = reader.IsDBNull(reader.GetOrdinal("nombre_usuario_aprueba")) ? null : new Usuario { IdUsuario = reader.GetInt32("id_usuario_aprueba"), NombreUsuario = reader.GetString("nombre_usuario_aprueba") },
                                EstadoTraspaso = new EstadoTraspaso { IdEstadoTraspaso = reader.GetInt32("id_estado_traspaso"), NombreEstado = reader.GetString("nombre_estado_traspaso") },
                                IdBodegaOrigen = reader.IsDBNull(reader.GetOrdinal("id_bodega_origen")) ? (int?)null : reader.GetInt32("id_bodega_origen"),
                                BodegaOrigen = reader.IsDBNull(reader.GetOrdinal("nombre_bodega_origen")) ? null : new Bodega { IdBodega = reader.GetInt32("id_bodega_origen"), Nombre = reader.GetString("nombre_bodega_origen") },

                                IdBodegaDestino = reader.IsDBNull(reader.GetOrdinal("id_bodega_destino")) ? (int?)null : reader.GetInt32("id_bodega_destino"),
                                BodegaDestino = reader.IsDBNull(reader.GetOrdinal("nombre_bodega_destino")) ? null : new Bodega { IdBodega = reader.GetInt32("id_bodega_destino"), Nombre = reader.GetString("nombre_bodega_destino") },
                                KardexSalida = new Kardex
                                {
                                    IdKardex = reader.GetInt32("id_kardex_salida"),
                                    Cantidad = reader.GetDecimal("cantidad_salida"),
                                    Producto = new Producto { IdProducto = reader.GetInt32("id_producto_salida"), Nombre = reader.GetString("nombre_producto_salida") },
                                    Bodega = new Bodega { IdBodega = reader.GetInt32("id_bodega_salida"), Nombre = reader.GetString("nombre_bodega_salida") }
                                },
                                KardexEntrada = reader.IsDBNull(reader.GetOrdinal("id_kardex_entrada")) ? null : new Kardex
                                {
                                    IdKardex = reader.GetInt32("id_kardex_entrada"),
                                    Cantidad = reader.GetDecimal("cantidad_entrada"),
                                    Producto = new Producto { IdProducto = reader.GetInt32("id_producto_entrada"), Nombre = reader.GetString("nombre_producto_entrada") },
                                    Bodega = new Bodega { IdBodega = reader.GetInt32("id_bodega_entrada"), Nombre = reader.GetString("nombre_bodega_entrada") }
                                }
                            };
                            traspasos.Add(traspaso);
                        }
                    }
                }
            }
            return traspasos;
        }

        // Método para solicitar un nuevo traspaso
        public int Add(MovimientoEntreBodegas traspaso, MySqlConnection connection, MySqlTransaction transaction)
        {
            string query = @"
                INSERT INTO Movimientos_Entre_Bodegas (id_kardex_salida, id_usuario_solicita, fecha_solicitud, id_estado_traspaso, id_bodega_origen, id_bodega_destino)
                VALUES (@idKardexSalida, @idUsuarioSolicita, @fechaSolicitud, @idEstadoTraspaso, @idBodegaOrigen, @idBodegaDestino);
                SELECT LAST_INSERT_ID();"; // Para obtener el ID del nuevo traspaso
            using (MySqlCommand command = new MySqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@idKardexSalida", traspaso.IdKardexSalida);
                command.Parameters.AddWithValue("@idUsuarioSolicita", traspaso.IdUsuarioSolicita);
                command.Parameters.AddWithValue("@fechaSolicitud", traspaso.FechaSolicitud);
                command.Parameters.AddWithValue("@idEstadoTraspaso", traspaso.IdEstadoTraspaso);
                command.Parameters.AddWithValue("@idBodegaOrigen", traspaso.IdBodegaOrigen);
                command.Parameters.AddWithValue("@idBodegaDestino", traspaso.IdBodegaDestino);
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        // Método para actualizar un traspaso (aprobar/rechazar)
        public void Update(MovimientoEntreBodegas traspaso, MySqlConnection connection, MySqlTransaction transaction)
        {
            string query = @"
                UPDATE Movimientos_Entre_Bodegas
                SET id_kardex_entrada = @idKardexEntrada,
                    id_usuario_aprueba = @idUsuarioAprueba,
                    fecha_aprobacion = @fechaAprobacion,
                    id_estado_traspaso = @idEstadoTraspaso
                WHERE id_traspaso = @idTraspaso";
            using (MySqlCommand command = new MySqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@idKardexEntrada", (object)traspaso.IdKardexEntrada ?? DBNull.Value);
                command.Parameters.AddWithValue("@idUsuarioAprueba", (object)traspaso.IdUsuarioAprueba ?? DBNull.Value);
                command.Parameters.AddWithValue("@fechaAprobacion", (object)traspaso.FechaAprobacion ?? DBNull.Value);
                command.Parameters.AddWithValue("@idEstadoTraspaso", traspaso.IdEstadoTraspaso);
                command.Parameters.AddWithValue("@idTraspaso", traspaso.IdTraspaso);
                command.ExecuteNonQuery();
            }
        }
    }
}
