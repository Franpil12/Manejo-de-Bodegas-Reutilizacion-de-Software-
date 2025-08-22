using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ManejoBaseDeDatos_Bodegas.Modelo;
using MySql.Data.MySqlClient;

namespace ManejoBaseDeDatos_Bodegas.DAL
{
    public class BodegaRepository
    {
        private readonly ConexionSql _dbConnection;

        public BodegaRepository()
        {
            _dbConnection = new ConexionSql();
        }

        public List<Bodega> GetAll()
        {
            List<Bodega> bodegas = new List<Bodega>();
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                // ¡Consulta ajustada a las columnas de la DB!
                string query = "SELECT id_bodega, nombre, direccion, telefono, activo FROM Bodegas";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            bodegas.Add(new Bodega
                            {
                                IdBodega = reader.GetInt32("id_bodega"),
                                Nombre = reader.GetString("nombre"),
                                Direccion = reader.IsDBNull(reader.GetOrdinal("direccion")) ? null : reader.GetString("direccion"), // ¡CAMBIADO!
                                Telefono = reader.GetInt32("telefono"),
                                Activo = reader.GetBoolean("activo")
                            });
                        }
                    }
                }
            }
            return bodegas;
        }

        public Bodega GetById(int idBodega)
        {
            Bodega bodega = null;
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                // ¡Consulta ajustada!
                string query = "SELECT id_bodega, nombre, direccion, telefono, activo FROM Bodegas WHERE id_bodega = @idBodega";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@idBodega", idBodega);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            bodega = new Bodega
                            {
                                IdBodega = reader.GetInt32("id_bodega"),
                                Nombre = reader.GetString("nombre"),
                                Direccion = reader.IsDBNull(reader.GetOrdinal("direccion")) ? null : reader.GetString("direccion"), // ¡CAMBIADO!
                                Telefono = reader.GetInt32("telefono"),  // ¡AÑADIDO!
                                Activo = reader.GetBoolean("activo")
                            };
                        }
                    }
                }
            }
            return bodega;
        }

        public void Add(Bodega bodega)
        {
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                // ¡Consulta ajustada!
                string query = "INSERT INTO Bodegas (nombre, direccion, telefono, activo) VALUES (@nombre, @direccion, @telefono, @activo)";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@nombre", bodega.Nombre);
                    command.Parameters.AddWithValue("@direccion", (object)bodega.Direccion ?? DBNull.Value); // ¡CAMBIADO!
                    command.Parameters.AddWithValue("@telefono", (object)bodega.Telefono ?? DBNull.Value);   // ¡AÑADIDO!
                    command.Parameters.AddWithValue("@activo", bodega.Activo);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Update(Bodega bodega)
        {
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                // ¡Consulta ajustada!
                string query = "UPDATE Bodegas SET nombre = @nombre, direccion = @direccion, telefono = @telefono, activo = @activo WHERE id_bodega = @idBodega";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@nombre", bodega.Nombre);
                    command.Parameters.AddWithValue("@direccion", (object)bodega.Direccion ?? DBNull.Value); // ¡CAMBIADO!
                    command.Parameters.AddWithValue("@telefono", (object)bodega.Telefono ?? DBNull.Value);   // ¡AÑADIDO!
                    command.Parameters.AddWithValue("@activo", bodega.Activo);
                    command.Parameters.AddWithValue("@idBodega", bodega.IdBodega);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int idBodega)
        {
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                // Opcional: Considera cambiar esto a UPDATE Bodegas SET activo = FALSE WHERE id_bodega = @idBodega
                // para mantener la integridad histórica en lugar de borrar permanentemente.
                string query = "DELETE FROM Bodegas WHERE id_bodega = @idBodega";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@idBodega", idBodega);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
