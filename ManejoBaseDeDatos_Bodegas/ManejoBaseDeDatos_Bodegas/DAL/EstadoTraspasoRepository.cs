using ManejoBaseDeDatos_Bodegas.Modelo;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManejoBaseDeDatos_Bodegas.DAL
{
    public class EstadoTraspasoRepository
    {
        private readonly ConexionSql _dbConnection;

        public EstadoTraspasoRepository()
        {
            _dbConnection = new ConexionSql();
        }

        public List<EstadoTraspaso> GetAll()
        {
            List<EstadoTraspaso> estados = new List<EstadoTraspaso>();
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                string query = "SELECT id_estado_traspaso, nombre_estado, descripcion FROM Estados_Traspaso";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            estados.Add(new EstadoTraspaso
                            {
                                IdEstadoTraspaso = reader.GetInt32("id_estado_traspaso"),
                                NombreEstado = reader.GetString("nombre_estado"),
                                Descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion")) ? null : reader.GetString("descripcion")
                            });
                        }
                    }
                }
            }
            return estados;
        }

        public EstadoTraspaso GetById(int idEstadoTraspaso)
        {
            EstadoTraspaso estado = null;
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                string query = "SELECT id_estado_traspaso, nombre_estado, descripcion FROM Estados_Traspaso WHERE id_estado_traspaso = @idEstadoTraspaso";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@idEstadoTraspaso", idEstadoTraspaso);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            estado = new EstadoTraspaso
                            {
                                IdEstadoTraspaso = reader.GetInt32("id_estado_traspaso"),
                                NombreEstado = reader.GetString("nombre_estado"),
                                Descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion")) ? null : reader.GetString("descripcion")
                            };
                        }
                    }
                }
            }
            return estado;
        }
        // No se suelen necesitar métodos Add, Update, Delete para esta tabla en la aplicación, solo lectura.
    }
}
