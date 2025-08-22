using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using ManejoBaseDeDatos_Bodegas.Modelo;

namespace ManejoBaseDeDatos_Bodegas.DAL
{
    public class EstadoProductoRepository
    {
        private readonly ConexionSql _dbConnection;

        public EstadoProductoRepository()
        {
            _dbConnection = new ConexionSql();
        }

        public List<EstadoProducto> GetAll()
        {
            List<EstadoProducto> estados = new List<EstadoProducto>();
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                string query = "SELECT id_estado, nombre_estado, descripcion FROM Estados_Producto";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            estados.Add(new EstadoProducto
                            {
                                IdEstado = reader.GetInt32("id_estado"),
                                NombreEstado = reader.GetString("nombre_estado"),
                                Descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion")) ? null : reader.GetString("descripcion")
                            });
                        }
                    }
                }
            }
            return estados;
        }

        public EstadoProducto GetById(int idEstado)
        {
            EstadoProducto estado = null;
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                string query = "SELECT id_estado, nombre_estado, descripcion FROM Estados_Producto WHERE id_estado = @idEstado";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@idEstado", idEstado);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            estado = new EstadoProducto
                            {
                                IdEstado = reader.GetInt32("id_estado"),
                                NombreEstado = reader.GetString("nombre_estado"),
                                Descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion")) ? null : reader.GetString("descripcion")
                            };
                        }
                    }
                }
            }
            return estado;
        }

        // Podrías añadir métodos Add, Update, Delete si los estados de producto también se gestionarán desde la app,
        // pero por ahora, solo la lectura es suficiente para el CRUD de Productos.
    }
}
