using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManejoBaseDeDatos_Bodegas.Modelo
{
    public class LogSistema
    {
        public int IdLog { get; set; }
        public int? IdUsuario { get; set; } // Puede ser NULL si la acción es del sistema o antes del login
        public string Accion { get; set; }
        public DateTime FechaAccion { get; set; }

        // Propiedad de navegación (opcional, pero útil para mostrar quién hizo la acción)
        public Usuario Usuario { get; set; }
    }
}
