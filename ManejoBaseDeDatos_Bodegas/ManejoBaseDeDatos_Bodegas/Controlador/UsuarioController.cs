using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ManejoBaseDeDatos_Bodegas.DAL;
using ManejoBaseDeDatos_Bodegas.Modelo;
using BCrypt.Net;

namespace ManejoBaseDeDatos_Bodegas.Controlador
{
    public class UsuarioController
    {
        private readonly UsuarioRepository _usuarioRepository;
        private readonly RolRepository _rolRepository;

        public UsuarioController()
        {
            _usuarioRepository = new UsuarioRepository();
            _rolRepository = new RolRepository();
        }

        public List<Usuario> ObtenerTodosLosUsuarios()
        {
            try
            {
                return _usuarioRepository.GetAll();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener usuarios: {ex.Message}");
                throw new ApplicationException("No se pudieron cargar los usuarios.", ex);
            }
        }

        public List<Rol> ObtenerTodosLosRoles()
        {
            try
            {
                return _rolRepository.GetAll();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener roles: {ex.Message}");
                throw new ApplicationException("No se pudieron cargar los roles.", ex);
            }
        }

        public void AgregarUsuario(string nombreUsuario, string password, string nombreCompleto, string email, int idRol, bool activo)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(nombreCompleto))
            {
                throw new ArgumentException("Nombre de usuario, contraseña y nombre completo son obligatorios.");
            }
            if (idRol <= 0)
            {
                throw new ArgumentException("Debe seleccionar un rol válido para el usuario.");
            }

            // Hashing de la contraseña antes de guardarla
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

            Usuario nuevoUsuario = new Usuario
            {
                NombreUsuario = nombreUsuario,
                PasswordHash = passwordHash,
                NombreCompleto = nombreCompleto,
                Email = email,
                IdRol = idRol,
                Activo = activo
            };

            try
            {
                _usuarioRepository.Add(nuevoUsuario);
            }
            catch (MySql.Data.MySqlClient.MySqlException ex) when (ex.Number == 1062) // Duplicate entry for UNIQUE key
            {
                if (ex.Message.Contains("nombre_usuario"))
                {
                    throw new InvalidOperationException($"El nombre de usuario '{nombreUsuario}' ya existe.", ex);
                }
                else if (ex.Message.Contains("email"))
                {
                    throw new InvalidOperationException($"El correo electrónico '{email}' ya está registrado.", ex);
                }
                else
                {
                    throw new ApplicationException("Ocurrió un error de duplicidad al agregar el usuario.", ex);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al agregar usuario: {ex.Message}");
                throw new ApplicationException("Ocurrió un error al intentar agregar el usuario.", ex);
            }
        }

        public void ActualizarUsuario(int idUsuario, string nombreUsuario, string nombreCompleto, string email, int idRol, bool activo)
        {
            if (idUsuario <= 0)
            {
                throw new ArgumentException("ID de usuario inválido para actualizar.");
            }
            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(nombreCompleto))
            {
                throw new ArgumentException("Nombre de usuario y nombre completo son obligatorios.");
            }
            if (idRol <= 0)
            {
                throw new ArgumentException("Debe seleccionar un rol válido para el usuario.");
            }

            Usuario usuarioExistente = _usuarioRepository.GetById(idUsuario);
            if (usuarioExistente == null)
            {
                throw new ArgumentException($"El usuario con ID {idUsuario} no existe.");
            }

            usuarioExistente.NombreUsuario = nombreUsuario;
            usuarioExistente.NombreCompleto = nombreCompleto;
            usuarioExistente.Email = email;
            usuarioExistente.IdRol = idRol;
            usuarioExistente.Activo = activo;

            try
            {
                _usuarioRepository.Update(usuarioExistente);
            }
            catch (MySql.Data.MySqlClient.MySqlException ex) when (ex.Number == 1062)
            {
                if (ex.Message.Contains("nombre_usuario"))
                {
                    throw new InvalidOperationException($"El nombre de usuario '{nombreUsuario}' ya existe para otro usuario.", ex);
                }
                else if (ex.Message.Contains("email"))
                {
                    throw new InvalidOperationException($"El correo electrónico '{email}' ya está registrado para otro usuario.", ex);
                }
                else
                {
                    throw new ApplicationException("Ocurrió un error de duplicidad al actualizar el usuario.", ex);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar usuario: {ex.Message}");
                throw new ApplicationException("Ocurrió un error al intentar actualizar el usuario.", ex);
            }
        }

        public void ActualizarContraseña(int idUsuario, string nuevaPassword)
        {
            if (idUsuario <= 0 || string.IsNullOrWhiteSpace(nuevaPassword))
            {
                throw new ArgumentException("ID de usuario y nueva contraseña son obligatorios.");
            }

            // Hashing de la nueva contraseña
            string newPasswordHash = BCrypt.Net.BCrypt.HashPassword(nuevaPassword);

            try
            {
                _usuarioRepository.UpdatePassword(idUsuario, newPasswordHash);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar contraseña: {ex.Message}");
                throw new ApplicationException("Ocurrió un error al intentar actualizar la contraseña.", ex);
            }
        }

        // Se cambia el nombre del método para reflejar que es una desactivación lógica
        public void DesactivarActivarUsuario(int idUsuario, bool activar)
        {
            if (idUsuario <= 0)
            {
                throw new ArgumentException("ID de usuario inválido.");
            }

            // Una precaución: evita que un administrador se desactive a sí mismo sin tener un plan de contingencia.
            // if (CurrentUser.IdUsuario == idUsuario && !activar) { throw new InvalidOperationException("Un administrador no puede desactivarse a sí mismo."); }

            try
            {
                _usuarioRepository.SetUserActiveStatus(idUsuario, activar);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al {(activar ? "activar" : "desactivar")} usuario: {ex.Message}");
                throw new ApplicationException($"Ocurrió un error al intentar {(activar ? "activar" : "desactivar")} el usuario.", ex);
            }
        }

        public void EliminarUsuario(int idUsuario)
        {
            if (idUsuario <= 0)
            {
                throw new ArgumentException("ID de usuario inválido para eliminar.");
            }
            Usuario usuarioExistente = _usuarioRepository.GetById(idUsuario);
            if (usuarioExistente == null)
            {
                throw new ArgumentException($"El usuario con ID {idUsuario} no existe.");
            }
            try
            {
                _usuarioRepository.Delete(idUsuario);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar usuario: {ex.Message}");
                throw new ApplicationException("Ocurrió un error al intentar eliminar el usuario2.", ex);
            }
        }

    }
}
