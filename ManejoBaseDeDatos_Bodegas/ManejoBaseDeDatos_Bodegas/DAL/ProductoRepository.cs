using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using ManejoBaseDeDatos_Bodegas.Modelo;

namespace ManejoBaseDeDatos_Bodegas.DAL
{
    public class ProductoRepository
    {
        private readonly ConexionSql _dbConnection;

        public ProductoRepository()
        {
            _dbConnection = new ConexionSql();
        }

        public List<Producto> GetAll()
        {
            List<Producto> productos = new List<Producto>();
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                // Incluye el nombre del estado para mostrar en la interfaz
                string query = @"
                    SELECT p.id_producto, p.sku, p.nombre, p.descripcion, p.unidad_medida, p.id_estado,
                           ep.nombre_estado
                    FROM Productos p
                    INNER JOIN Estados_Producto ep ON p.id_estado = ep.id_estado";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            productos.Add(new Producto
                            {
                                IdProducto = reader.GetInt32("id_producto"),
                                Sku = reader.GetString("sku"),
                                Nombre = reader.GetString("nombre"),
                                Descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion")) ? null : reader.GetString("descripcion"),
                                UnidadMedida = reader.GetString("unidad_medida"),
                                IdEstado = reader.GetInt32("id_estado"),
                                Estado = new EstadoProducto
                                {
                                    IdEstado = reader.GetInt32("id_estado"),
                                    NombreEstado = reader.GetString("nombre_estado")
                                }
                            });
                        }
                    }
                }
            }
            return productos;
        }

        public Producto GetById(int idProducto)
        {
            Producto producto = null;
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                string query = @"
                    SELECT p.id_producto, p.sku, p.nombre, p.descripcion, p.unidad_medida, p.id_estado,
                           ep.nombre_estado
                    FROM Productos p
                    INNER JOIN Estados_Producto ep ON p.id_estado = ep.id_estado
                    WHERE p.id_producto = @idProducto";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@idProducto", idProducto);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            producto = new Producto
                            {
                                IdProducto = reader.GetInt32("id_producto"),
                                Sku = reader.GetString("sku"),
                                Nombre = reader.GetString("nombre"),
                                Descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion")) ? null : reader.GetString("descripcion"),
                                UnidadMedida = reader.GetString("unidad_medida"),
                                IdEstado = reader.GetInt32("id_estado"),
                                Estado = new EstadoProducto
                                {
                                    IdEstado = reader.GetInt32("id_estado"),
                                    NombreEstado = reader.GetString("nombre_estado")
                                }
                            };
                        }
                    }
                }
            }
            return producto;
        }

        public void Add(Producto producto)
        {
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                string query = "INSERT INTO Productos (sku, nombre, descripcion, unidad_medida, id_estado) VALUES (@sku, @nombre, @descripcion, @unidadMedida, @idEstado)";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@sku", producto.Sku);
                    command.Parameters.AddWithValue("@nombre", producto.Nombre);
                    command.Parameters.AddWithValue("@descripcion", (object)producto.Descripcion ?? DBNull.Value);
                    command.Parameters.AddWithValue("@unidadMedida", producto.UnidadMedida);
                    command.Parameters.AddWithValue("@idEstado", producto.IdEstado);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Update(Producto producto)
        {
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                string query = "UPDATE Productos SET sku = @sku, nombre = @nombre, descripcion = @descripcion, unidad_medida = @unidadMedida, id_estado = @idEstado WHERE id_producto = @idProducto";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@sku", producto.Sku);
                    command.Parameters.AddWithValue("@nombre", producto.Nombre);
                    command.Parameters.AddWithValue("@descripcion", (object)producto.Descripcion ?? DBNull.Value);
                    command.Parameters.AddWithValue("@unidadMedida", producto.UnidadMedida);
                    command.Parameters.AddWithValue("@idEstado", producto.IdEstado);
                    command.Parameters.AddWithValue("@idProducto", producto.IdProducto);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int idProducto)
        {
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                // ¡Advertencia! Antes de eliminar un producto, asegúrate de que no tenga entradas en Inventario_Bodega o Kardex.
                // Podrías considerar un "activo" booleano también para Productos en lugar de eliminar, o limpiar dependencias.
                string query = "DELETE FROM Productos WHERE id_producto = @idProducto";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@idProducto", idProducto);
                    command.ExecuteNonQuery();
                }
            }
        }

        public int AddAndReturnId(Producto producto)
        {
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();

                string query = @"INSERT INTO Productos (sku, nombre, descripcion, unidad_medida, id_estado) 
                         VALUES (@Sku, @Nombre, @Descripcion, @UnidadMedida, @IdEstado); 
                         SELECT LAST_INSERT_ID();";

                using (var cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Sku", producto.Sku);
                    cmd.Parameters.AddWithValue("@Nombre", producto.Nombre);
                    cmd.Parameters.AddWithValue("@Descripcion", producto.Descripcion);
                    cmd.Parameters.AddWithValue("@UnidadMedida", producto.UnidadMedida);
                    cmd.Parameters.AddWithValue("@IdEstado", producto.IdEstado);

                    int newId = Convert.ToInt32(cmd.ExecuteScalar());
                    return newId;
                }
            }
        }

        public List<Producto> GetProductosByBodegaId(int idBodega)
        {
            List<Producto> productos = new List<Producto>();
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                string query = @"
                    SELECT 
                        P.id_producto, 
                        P.sku, 
                        P.nombre, 
                        P.descripcion, 
                        P.unidad_medida, 
                        P.id_estado,
                        EP.nombre_estado
                    FROM Inventario_Bodega AS IB
                    INNER JOIN Productos AS P ON IB.id_producto = P.id_producto
                    INNER JOIN Estados_Producto AS EP ON P.id_estado = EP.id_estado
                    WHERE IB.id_bodega = @idBodega AND IB.cantidad > 0;";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@idBodega", idBodega);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            productos.Add(new Producto
                            {
                                IdProducto = reader.GetInt32("id_producto"),
                                Sku = reader.GetString("sku"),
                                Nombre = reader.GetString("nombre"),
                                Descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion")) ? null : reader.GetString("descripcion"),
                                UnidadMedida = reader.GetString("unidad_medida"),
                                IdEstado = reader.GetInt32("id_estado"),
                                Estado = new EstadoProducto
                                {
                                    IdEstado = reader.GetInt32("id_estado"),
                                    NombreEstado = reader.GetString("nombre_estado")
                                }
                            });
                        }
                    }
                }
            }
            return productos;
        }
    }
}
