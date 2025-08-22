using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ManejoBaseDeDatos_Bodegas.Modelo;
using MySql.Data.MySqlClient;

namespace ManejoBaseDeDatos_Bodegas.DAL
{
    public class InventarioBodegaRepository
    {
        private readonly ConexionSql _dbConnection;

        public InventarioBodegaRepository()
        {
            _dbConnection = new ConexionSql();
        }

        // Obtener el stock actual de un producto en una bodega específica
        public InventarioBodega GetByBodegaAndProducto(int idBodega, int idProducto, MySqlConnection connection, MySqlTransaction transaction)
        {
            InventarioBodega inventario = null;
            string query = "SELECT id_inventario_bodega, id_bodega, id_producto, cantidad, stock_minimo FROM Inventario_Bodega WHERE id_bodega = @idBodega AND id_producto = @idProducto";
            using (MySqlCommand command = new MySqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@idBodega", idBodega);
                command.Parameters.AddWithValue("@idProducto", idProducto);
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        inventario = new InventarioBodega
                        {
                            IdInventarioBodega = reader.GetInt32("id_inventario_bodega"),
                            IdBodega = reader.GetInt32("id_bodega"),
                            IdProducto = reader.GetInt32("id_producto"),
                            Cantidad = reader.GetDecimal("cantidad"),
                            StockMinimo = reader.GetDecimal("stock_minimo")
                        };
                    }
                }
            }
            return inventario;
        }

        public InventarioBodega GetByBodegaAndProducto2(int idBodega, int idProducto)
        {
            InventarioBodega inventario = null;

            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                string query = @"SELECT id_inventario_bodega, id_bodega, id_producto, cantidad, stock_minimo, ultima_actualizacion 
                         FROM Inventario_Bodega 
                         WHERE id_bodega = @idBodega AND id_producto = @idProducto";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@idBodega", idBodega);
                    command.Parameters.AddWithValue("@idProducto", idProducto);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            inventario = new InventarioBodega
                            {
                                IdInventarioBodega = reader.GetInt32("id_inventario_bodega"),
                                IdBodega = reader.GetInt32("id_bodega"),
                                IdProducto = reader.GetInt32("id_producto"),
                                Cantidad = reader.GetDecimal("cantidad"),
                                StockMinimo = reader.GetDecimal("stock_minimo"),
                                UltimaActualizacion = reader.GetDateTime("ultima_actualizacion")
                            };
                        }
                    }
                }
            }

            return inventario;
        }

        // Actualizar la cantidad de un producto en Inventario_Bodega
        public void UpdateCantidad(int idBodega, int idProducto, decimal nuevaCantidad, MySqlConnection connection, MySqlTransaction transaction)
        {
            string query = "UPDATE Inventario_Bodega SET cantidad = @cantidad WHERE id_bodega = @idBodega AND id_producto = @idProducto";
            using (MySqlCommand command = new MySqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@cantidad", nuevaCantidad);
                command.Parameters.AddWithValue("@idBodega", idBodega);
                command.Parameters.AddWithValue("@idProducto", idProducto);
                command.ExecuteNonQuery();
            }
        }

        // Insertar un nuevo registro si el producto no existe en esa bodega
        public void Add(int idBodega, int idProducto, decimal cantidad, MySqlConnection connection, MySqlTransaction transaction)
        {
            string query = "INSERT INTO Inventario_Bodega (id_bodega, id_producto, cantidad) VALUES (@idBodega, @idProducto, @cantidad)";
            using (MySqlCommand command = new MySqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@idBodega", idBodega);
                command.Parameters.AddWithValue("@idProducto", idProducto);
                command.Parameters.AddWithValue("@cantidad", cantidad);
                command.ExecuteNonQuery();
            }
        }

        public List<InventarioBodega> GetAll()
        {
            List<InventarioBodega> inventarioBodegas = new List<InventarioBodega>();
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                string query = @"
            SELECT 
                ib.id_inventario_bodega, ib.id_bodega, ib.id_producto, ib.cantidad, ib.stock_minimo,
                p.sku, p.nombre AS nombre_producto, p.descripcion, p.unidad_medida, p.id_estado,
                ep.nombre_estado,
                b.nombre AS nombre_bodega
            FROM Inventario_Bodega ib
            INNER JOIN Productos p ON ib.id_producto = p.id_producto
            INNER JOIN Bodegas b ON ib.id_bodega = b.id_bodega
            INNER JOIN Estados_Producto ep ON p.id_estado = ep.id_estado";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            inventarioBodegas.Add(new InventarioBodega
                            {
                                IdInventarioBodega = reader.GetInt32("id_inventario_bodega"),
                                IdBodega = reader.GetInt32("id_bodega"),
                                IdProducto = reader.GetInt32("id_producto"),
                                Cantidad = reader.GetDecimal("cantidad"),
                                StockMinimo = reader.IsDBNull(reader.GetOrdinal("stock_minimo")) ? 0 : reader.GetDecimal("stock_minimo"),

                                Producto = new Producto
                                {
                                    IdProducto = reader.GetInt32("id_producto"),
                                    Sku = reader.GetString("sku"),
                                    Nombre = reader.GetString("nombre_producto"),
                                    Descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion")) ? null : reader.GetString("descripcion"),
                                    UnidadMedida = reader.GetString("unidad_medida"),
                                    IdEstado = reader.GetInt32("id_estado"),
                                    Estado = new EstadoProducto
                                    {
                                        IdEstado = reader.GetInt32("id_estado"),
                                        NombreEstado = reader.GetString("nombre_estado")
                                    }
                                },

                                Bodega = new Bodega
                                {
                                    IdBodega = reader.GetInt32("id_bodega"),
                                    Nombre = reader.GetString("nombre_bodega")
                                }
                            });
                        }
                    }
                }
            }
            return inventarioBodegas;
        }

        public void Add2(InventarioBodega inventarioBodega)
        {

            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                string query = "INSERT INTO Inventario_Bodega (id_bodega, id_producto, cantidad, stock_minimo) VALUES (@idBodega, @idProducto, @cantidad, @stockMinimo)";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@idBodega", inventarioBodega.IdBodega);
                    command.Parameters.AddWithValue("@idProducto", inventarioBodega.IdProducto);
                    command.Parameters.AddWithValue("@cantidad", inventarioBodega.Cantidad);
                    command.Parameters.AddWithValue("@stockMinimo", inventarioBodega.StockMinimo);
                    command.ExecuteNonQuery();

                }

            }
        }

        public void Update(InventarioBodega inventarioBodega)
        {
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                string query = "UPDATE Inventario_Bodega SET cantidad = @cantidad, stock_minimo = @stockMinimo WHERE id_inventario_bodega = @idInventarioBodega";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@cantidad", inventarioBodega.Cantidad);
                    command.Parameters.AddWithValue("@stockMinimo", inventarioBodega.StockMinimo);
                    command.Parameters.AddWithValue("@idInventarioBodega", inventarioBodega.IdInventarioBodega);
                    command.ExecuteNonQuery();
                }
            }

        }
    }
}

