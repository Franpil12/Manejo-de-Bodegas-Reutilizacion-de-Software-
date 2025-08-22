using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ManejoBaseDeDatos_Bodegas.Modelo;
using MySql.Data.MySqlClient;

namespace ManejoBaseDeDatos_Bodegas.DAL
{
    public class TipoMovimientoRepository
    {
        private readonly ConexionSql _dbConnection;

        public TipoMovimientoRepository()
        {
            _dbConnection = new ConexionSql();
        }

        public List<TipoMovimiento> GetAll()
        {
            List<TipoMovimiento> tipos = new List<TipoMovimiento>();
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                string query = "SELECT id_tipo_movimiento, nombre_tipo, es_entrada, descripcion FROM Tipos_Movimiento";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            tipos.Add(new TipoMovimiento
                            {
                                IdTipoMovimiento = reader.GetInt32("id_tipo_movimiento"),
                                NombreTipo = reader.GetString("nombre_tipo"),
                                EsEntrada = reader.GetBoolean("es_entrada"),
                                Descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion")) ? null : reader.GetString("descripcion")
                            });
                        }
                    }
                }
            }
            return tipos;
        }

        public TipoMovimiento GetById(int idTipoMovimiento)
        {
            TipoMovimiento tipo = null;
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                string query = "SELECT id_tipo_movimiento, nombre_tipo, es_entrada, descripcion FROM Tipos_Movimiento WHERE id_tipo_movimiento = @idTipoMovimiento";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@idTipoMovimiento", idTipoMovimiento);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            tipo = new TipoMovimiento
                            {
                                IdTipoMovimiento = reader.GetInt32("id_tipo_movimiento"),
                                NombreTipo = reader.GetString("nombre_tipo"),
                                EsEntrada = reader.GetBoolean("es_entrada"),
                                Descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion")) ? null : reader.GetString("descripcion")
                            };
                        }
                    }
                }
            }
            return tipo;
        }
        // Generalmente, los Tipos de Movimiento no se gestionan CRUD desde la app, solo se leen.
    }
}
