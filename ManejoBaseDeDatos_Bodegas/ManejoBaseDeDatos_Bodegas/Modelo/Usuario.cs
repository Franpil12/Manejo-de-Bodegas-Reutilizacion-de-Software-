using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManejoBaseDeDatos_Bodegas.Modelo
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; }
        public string PasswordHash { get; set; }
        public string NombreCompleto { get; set; }
        public string Email { get; set; }
        public int IdRol { get; set; }
        public bool Activo { get; set; }

        // Propiedad para el rol. Es importante que la clase Rol esté en el mismo namespace o sea accesible.
        public Rol Rol { get; set; }
    }
}
