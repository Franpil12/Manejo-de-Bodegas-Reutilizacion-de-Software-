using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ManejoBaseDeDatos_Bodegas.Modelo;
using MySql.Data.MySqlClient;

namespace ManejoBaseDeDatos_Bodegas.DAL
{
    public class LogSistemaRepository
    {
        private readonly ConexionSql _dbConnection;

        public LogSistemaRepository()
        {
            _dbConnection = new ConexionSql();
        }

        public void Add(LogSistema log)
        {
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                string query = @"
                    INSERT INTO Logs_Sistema (id_usuario, accion, fecha_accion)
                    VALUES (@idUsuario, @accion, @fechaAccion);";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@idUsuario", (object)log.IdUsuario ?? DBNull.Value); // Manejar NULL
                    command.Parameters.AddWithValue("@accion", log.Accion);
                    command.Parameters.AddWithValue("@fechaAccion", log.FechaAccion);
                    command.ExecuteNonQuery();
                }
            }
        }

        // Opcional: Podrías añadir métodos para obtener logs si planeas tener un formulario de auditoría
        public List<LogSistema> GetAll()
        {
            List<LogSistema> logs = new List<LogSistema>();
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                string query = @"
                    SELECT ls.id_log, ls.id_usuario, ls.accion, ls.fecha_accion,
                           u.nombre_usuario AS nombre_usuario
                    FROM Logs_Sistema ls
                    LEFT JOIN Usuarios u ON ls.id_usuario = u.id_usuario
                    ORDER BY ls.fecha_accion DESC";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            logs.Add(new LogSistema
                            {
                                IdLog = reader.GetInt32("id_log"),
                                IdUsuario = reader.IsDBNull(reader.GetOrdinal("id_usuario")) ? (int?)null : reader.GetInt32("id_usuario"),
                                Accion = reader.GetString("accion"),
                                FechaAccion = reader.GetDateTime("fecha_accion"),
                                Usuario = reader.IsDBNull(reader.GetOrdinal("nombre_usuario")) ? null : new Usuario { NombreUsuario = reader.GetString("nombre_usuario") }
                            });
                        }
                    }
                }
            }
            return logs;
        }
    }
}