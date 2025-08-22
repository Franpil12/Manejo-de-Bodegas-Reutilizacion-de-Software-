using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ManejoBaseDeDatos_Bodegas.Modelo;
using MySql.Data.MySqlClient;

namespace ManejoBaseDeDatos_Bodegas.DAL
{
    public class RolRepository
    {
        private readonly ConexionSql _dbConnection;

        public RolRepository()
        {
            _dbConnection = new ConexionSql();
        }

        public List<Rol> GetAll()
        {
            List<Rol> roles = new List<Rol>();
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                string query = "SELECT id_rol, nombre_rol, descripcion FROM Roles";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            roles.Add(new Rol
                            {
                                IdRol = reader.GetInt32("id_rol"),
                                NombreRol = reader.GetString("nombre_rol"),
                                Descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion")) ? null : reader.GetString("descripcion")
                            });
                        }
                    }
                }
            }
            return roles;
        }

        public Rol GetById(int idRol)
        {
            Rol rol = null;
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                string query = "SELECT id_rol, nombre_rol, descripcion FROM Roles WHERE id_rol = @idRol";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@idRol", idRol);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            rol = new Rol
                            {
                                IdRol = reader.GetInt32("id_rol"),
                                NombreRol = reader.GetString("nombre_rol"),
                                Descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion")) ? null : reader.GetString("descripcion")
                            };
                        }
                    }
                }
            }
            return rol;
        }
        // No se necesitan métodos Add, Update, Delete para Roles, ya que estos suelen ser estáticos o gestionados de forma diferente.
    }
}
