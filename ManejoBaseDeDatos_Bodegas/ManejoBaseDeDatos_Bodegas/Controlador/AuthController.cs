using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ManejoBaseDeDatos_Bodegas.DAL;
using ManejoBaseDeDatos_Bodegas.Modelo;
using ManejoBaseDeDatos_Bodegas.Utils;

namespace ManejoBaseDeDatos_Bodegas.Controlador
{
    public class AuthController
    {
        private readonly UsuarioRepository _usuarioRepository;
        private readonly RolRepository _rolRepository;
        private readonly LogSistemaRepository _logSistemaRepository; // Instance for logging

        public AuthController()
        {
            _usuarioRepository = new UsuarioRepository();
            _rolRepository = new RolRepository();
            _logSistemaRepository = new LogSistemaRepository(); // Initialize LogSistemaRepository
        }

        public Usuario Login(string nombreUsuario, string password)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(password))
            {
                // Log failed attempt due to empty credentials
                _logSistemaRepository.Add(new LogSistema
                {
                    IdUsuario = null, // No specific user yet
                    Accion = $"Intento de inicio de sesión fallido: credenciales vacías para '{nombreUsuario}'",
                    FechaAccion = DateTime.Now
                });
                throw new ArgumentException("El nombre de usuario y la contraseña no pueden estar vacíos.");
            }

            Usuario usuario = _usuarioRepository.GetByNombreUsuario(nombreUsuario);

            if (usuario == null || !usuario.Activo || usuario.NombreUsuario != nombreUsuario)
            {
                // Log failed attempt: user not found or inactive
                _logSistemaRepository.Add(new LogSistema
                {
                    IdUsuario = usuario?.IdUsuario, // May be null if user is null
                    Accion = $"Intento de inicio de sesión fallido: usuario '{nombreUsuario}' no encontrado o inactivo.",
                    FechaAccion = DateTime.Now
                });
                return null;
            }

            if (PasswordHasher.VerifyPassword(password, usuario.PasswordHash))
            {
                // Log successful login
                _logSistemaRepository.Add(new LogSistema
                {
                    IdUsuario = usuario.IdUsuario,
                    Accion = $"Inicio de sesión exitoso para usuario: {usuario.NombreUsuario} ({usuario.NombreCompleto})",
                    FechaAccion = DateTime.Now
                });
                return usuario;
            }
            else
            {
                // Log failed attempt: incorrect password
                _logSistemaRepository.Add(new LogSistema
                {
                    IdUsuario = usuario.IdUsuario, // We know the user, but password was wrong
                    Accion = $"Intento de inicio de sesión fallido: contraseña incorrecta para usuario '{nombreUsuario}'.",
                    FechaAccion = DateTime.Now
                });
                return null;
            }
        }

        public void Logout(Usuario usuario)
        {
            if (usuario == null)
            {
                throw new ArgumentNullException(nameof(usuario), "El usuario no puede ser nulo al cerrar sesión.");
            }

            // Registrar en el log el cierre de sesión
            _logSistemaRepository.Add(new LogSistema
            {
                IdUsuario = usuario.IdUsuario,
                Accion = $"Cierre de sesión para usuario: {usuario.NombreUsuario} ({usuario.NombreCompleto})",
                FechaAccion = DateTime.Now
            });
        }
    }
}