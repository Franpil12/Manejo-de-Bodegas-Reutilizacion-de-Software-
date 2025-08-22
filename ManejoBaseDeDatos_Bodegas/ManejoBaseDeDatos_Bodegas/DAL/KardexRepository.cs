using ManejoBaseDeDatos_Bodegas.Modelo;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManejoBaseDeDatos_Bodegas.DAL
{
    public class KardexRepository
    {
        private readonly ConexionSql _dbConnection;

        public KardexRepository()
        {
            _dbConnection = new ConexionSql();
        }

        public List<Kardex> GetAll()
        {
            List<Kardex> movimientos = new List<Kardex>();
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                string query = @"
                    SELECT k.id_kardex, k.id_bodega, k.id_producto, k.id_tipo_movimiento, k.id_usuario,
                           k.cantidad, k.fecha_movimiento, k.descripcion,
                           b.nombre AS nombre_bodega, p.nombre AS nombre_producto,
                           tm.nombre_tipo AS nombre_tipo_movimiento, tm.es_entrada,
                           u.nombre_usuario
                    FROM Kardex k
                    INNER JOIN Bodegas b ON k.id_bodega = b.id_bodega
                    INNER JOIN Productos p ON k.id_producto = p.id_producto
                    INNER JOIN Tipos_Movimiento tm ON k.id_tipo_movimiento = tm.id_tipo_movimiento
                    INNER JOIN Usuarios u ON k.id_usuario = u.id_usuario
                    ORDER BY k.fecha_movimiento DESC"; // Ordenar por fecha para ver los más recientes
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            movimientos.Add(new Kardex
                            {
                                IdKardex = reader.GetInt32("id_kardex"),
                                IdBodega = reader.GetInt32("id_bodega"),
                                IdProducto = reader.GetInt32("id_producto"),
                                IdTipoMovimiento = reader.GetInt32("id_tipo_movimiento"),
                                IdUsuario = reader.GetInt32("id_usuario"),
                                Cantidad = reader.GetDecimal("cantidad"),
                                FechaMovimiento = reader.GetDateTime("fecha_movimiento"),
                                Descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion")) ? null : reader.GetString("descripcion"),
                                Bodega = new Bodega { IdBodega = reader.GetInt32("id_bodega"), Nombre = reader.GetString("nombre_bodega") },
                                Producto = new Producto { IdProducto = reader.GetInt32("id_producto"), Nombre = reader.GetString("nombre_producto") },
                                TipoMovimiento = new TipoMovimiento { IdTipoMovimiento = reader.GetInt32("id_tipo_movimiento"), NombreTipo = reader.GetString("nombre_tipo_movimiento"), EsEntrada = reader.GetBoolean("es_entrada") },
                                Usuario = new Usuario { IdUsuario = reader.GetInt32("id_usuario"), NombreUsuario = reader.GetString("nombre_usuario") }
                            });
                        }
                    }
                }
            }
            return movimientos;
        }

        // Este método agrega un nuevo registro al Kardex
        public int Add(Kardex kardex, MySqlConnection connection, MySqlTransaction transaction)
        {
            string query = "INSERT INTO Kardex (id_bodega, id_producto, id_tipo_movimiento, id_usuario, cantidad, descripcion) " +
                           "VALUES (@idBodega, @idProducto, @idTipoMovimiento, @idUsuario, @cantidad, @descripcion)";
            using (MySqlCommand command = new MySqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@idBodega", kardex.IdBodega);
                command.Parameters.AddWithValue("@idProducto", kardex.IdProducto);
                command.Parameters.AddWithValue("@idTipoMovimiento", kardex.IdTipoMovimiento);
                command.Parameters.AddWithValue("@idUsuario", kardex.IdUsuario);
                command.Parameters.AddWithValue("@cantidad", kardex.Cantidad);
                command.Parameters.AddWithValue("@descripcion", (object)kardex.Descripcion ?? DBNull.Value);
                command.ExecuteNonQuery();
                return (int)command.LastInsertedId; // Devuelve el ID del registro de Kardex insertado
            }
        }

        public void add2(Kardex kardex)
        {

            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                string query = "INSERT INTO Kardex (id_bodega, id_producto, id_tipo_movimiento, id_usuario, cantidad, descripcion) " +
                           "VALUES (@idBodega, @idProducto, @idTipoMovimiento, @idUsuario, @cantidad, @descripcion)";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@idBodega", kardex.IdBodega);
                    command.Parameters.AddWithValue("@idProducto", kardex.IdProducto);
                    command.Parameters.AddWithValue("@idTipoMovimiento", kardex.IdTipoMovimiento);
                    command.Parameters.AddWithValue("@idUsuario", kardex.IdUsuario);
                    command.Parameters.AddWithValue("@cantidad", kardex.Cantidad);
                    command.Parameters.AddWithValue("@descripcion", (object)kardex.Descripcion ?? DBNull.Value);
                    command.ExecuteNonQuery();

                }
            }
                
        }

        public void UpdateKardex(int idKardex, int idTipoMovimiento, string descripcion)
        {
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                string query = "UPDATE Kardex " +
                               "SET id_tipo_movimiento = @idTipoMovimiento, descripcion = @descripcion " +
                               "WHERE id_kardex = @idKardex";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@idTipoMovimiento", idTipoMovimiento);
                    command.Parameters.AddWithValue("@descripcion", (object)descripcion ?? DBNull.Value);
                    command.Parameters.AddWithValue("@idKardex", idKardex);

                    command.ExecuteNonQuery();
                }
            }
        }

    }
}
