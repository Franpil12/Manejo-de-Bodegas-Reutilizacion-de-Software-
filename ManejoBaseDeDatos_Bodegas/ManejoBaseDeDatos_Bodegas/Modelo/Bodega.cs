using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManejoBaseDeDatos_Bodegas.Modelo
{
    public class Bodega
    {
        public int IdBodega { get; set; }
        public string Nombre { get; set; }
        public string Direccion { get; set; } // ¡CAMBIADO!
        public int Telefono { get; set; }  // ¡AÑADIDO!
        public bool Activo { get; set; }
    }
}
