using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ManejoBaseDeDatos_Bodegas.Modelo;

namespace ManejoBaseDeDatos_Bodegas.DAL
{
    public class UsuarioRepository
    {
        private readonly ConexionSql _dbConnection;

        public UsuarioRepository()
        {
            _dbConnection = new ConexionSql();
        }

        public List<Usuario> GetAll()
        {
            List<Usuario> usuarios = new List<Usuario>();
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                // Unimos con la tabla Roles para obtener el nombre del rol
                string query = @"
                    SELECT u.id_usuario, u.nombre_usuario, u.password_hash, u.nombre_completo,
                           u.email, u.id_rol, u.activo, r.nombre_rol
                    FROM Usuarios u
                    INNER JOIN Roles r ON u.id_rol = r.id_rol";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            usuarios.Add(new Usuario
                            {
                                IdUsuario = reader.GetInt32("id_usuario"),
                                NombreUsuario = reader.GetString("nombre_usuario"),
                                PasswordHash = reader.GetString("password_hash"),
                                NombreCompleto = reader.GetString("nombre_completo"),
                                Email = reader.IsDBNull(reader.GetOrdinal("email")) ? null : reader.GetString("email"),
                                IdRol = reader.GetInt32("id_rol"),
                                Activo = reader.GetBoolean("activo"),
                                Rol = new Rol // Creamos un objeto Rol para la propiedad de navegación
                                {
                                    IdRol = reader.GetInt32("id_rol"),
                                    NombreRol = reader.GetString("nombre_rol")
                                }
                            });
                        }
                    }
                }
            }
            return usuarios;
        }

        public Usuario GetById(int idUsuario)
        {
            Usuario usuario = null;
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                string query = @"
                    SELECT u.id_usuario, u.nombre_usuario, u.password_hash, u.nombre_completo,
                           u.email, u.id_rol, u.activo, r.nombre_rol
                    FROM Usuarios u
                    INNER JOIN Roles r ON u.id_rol = r.id_rol
                    WHERE u.id_usuario = @idUsuario";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@idUsuario", idUsuario);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            usuario = new Usuario
                            {
                                IdUsuario = reader.GetInt32("id_usuario"),
                                NombreUsuario = reader.GetString("nombre_usuario"),
                                PasswordHash = reader.GetString("password_hash"),
                                NombreCompleto = reader.GetString("nombre_completo"),
                                Email = reader.IsDBNull(reader.GetOrdinal("email")) ? null : reader.GetString("email"),
                                IdRol = reader.GetInt32("id_rol"),
                                Activo = reader.GetBoolean("activo"),
                                Rol = new Rol
                                {
                                    IdRol = reader.GetInt32("id_rol"),
                                    NombreRol = reader.GetString("nombre_rol")
                                }
                            };
                        }
                    }
                }
            }
            return usuario;
        }

        public void Add(Usuario usuario)
        {
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                string query = "INSERT INTO Usuarios (nombre_usuario, password_hash, nombre_completo, email, id_rol, activo) VALUES (@nombreUsuario, @passwordHash, @nombreCompleto, @email, @idRol, @activo)";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@nombreUsuario", usuario.NombreUsuario);
                    command.Parameters.AddWithValue("@passwordHash", usuario.PasswordHash);
                    command.Parameters.AddWithValue("@nombreCompleto", usuario.NombreCompleto);
                    command.Parameters.AddWithValue("@email", (object)usuario.Email ?? DBNull.Value);
                    command.Parameters.AddWithValue("@idRol", usuario.IdRol);
                    command.Parameters.AddWithValue("@activo", usuario.Activo);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Update(Usuario usuario)
        {
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                // Nota: No se actualiza el password_hash aquí. Si se quiere cambiar la contraseña, sería un método separado.
                string query = "UPDATE Usuarios SET nombre_usuario = @nombreUsuario, nombre_completo = @nombreCompleto, email = @email, id_rol = @idRol, activo = @activo WHERE id_usuario = @idUsuario";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@nombreUsuario", usuario.NombreUsuario);
                    command.Parameters.AddWithValue("@nombreCompleto", usuario.NombreCompleto);
                    command.Parameters.AddWithValue("@email", (object)usuario.Email ?? DBNull.Value);
                    command.Parameters.AddWithValue("@idRol", usuario.IdRol);
                    command.Parameters.AddWithValue("@activo", usuario.Activo);
                    command.Parameters.AddWithValue("@idUsuario", usuario.IdUsuario);
                    command.ExecuteNonQuery();
                }
            }
        }

        // Método para actualizar solo la contraseña (se usaría bcrypt para hash)
        public void UpdatePassword(int idUsuario, string newPasswordHash)
        {
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                string query = "UPDATE Usuarios SET password_hash = @newPasswordHash WHERE id_usuario = @idUsuario";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@newPasswordHash", newPasswordHash);
                    command.Parameters.AddWithValue("@idUsuario", idUsuario);
                    command.ExecuteNonQuery();
                }
            }
        }

        // Se recomienda no eliminar usuarios, sino desactivarlos para mantener el historial.
        // Si la tabla de usuarios tiene dependencias (logs, Kardex), no se permitirá la eliminación física.
        public void SetUserActiveStatus(int idUsuario, bool isActive)
        {
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                string query = "UPDATE Usuarios SET activo = @activo WHERE id_usuario = @idUsuario";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@activo", isActive);
                    command.Parameters.AddWithValue("@idUsuario", idUsuario);
                    command.ExecuteNonQuery();
                }
            }
        }

        public Usuario GetByNombreUsuario(string nombreUsuario)
        {
            Usuario usuario = null;
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                string query = @"
                    SELECT u.id_usuario, u.nombre_usuario, u.password_hash, u.nombre_completo,
                           u.email, u.id_rol, u.activo, r.nombre_rol, r.descripcion
                    FROM Usuarios u
                    INNER JOIN Roles r ON u.id_rol = r.id_rol
                    WHERE u.nombre_usuario = @nombreUsuario";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@nombreUsuario", nombreUsuario);
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            usuario = new Usuario
                            {
                                IdUsuario = reader.GetInt32("id_usuario"),
                                NombreUsuario = reader.GetString("nombre_usuario"),
                                PasswordHash = reader.GetString("password_hash"),
                                NombreCompleto = reader.GetString("nombre_completo"),
                                Email = reader.IsDBNull(reader.GetOrdinal("email")) ? null : reader.GetString("email"),
                                IdRol = reader.GetInt32("id_rol"),
                                Activo = reader.GetBoolean("activo"),
                                Rol = new Rol
                                {
                                    IdRol = reader.GetInt32("id_rol"),
                                    NombreRol = reader.GetString("nombre_rol"),
                                    Descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion")) ? null : reader.GetString("descripcion")
                                }
                            };
                        }
                    }
                }
            }
            return usuario;
        }

        public void Delete(int idUsuario)
        {
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                // ¡Advertencia! Antes de eliminar un producto, asegúrate de que no tenga entradas en Inventario_Bodega o Kardex.
                // Podrías considerar un "activo" booleano también para Productos en lugar de eliminar, o limpiar dependencias.
                string query = "DELETE FROM Usuarios WHERE id_usuario = @idUsuario";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@idUsuario", idUsuario);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}