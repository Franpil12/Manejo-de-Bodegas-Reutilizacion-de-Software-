using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManejoBaseDeDatos_Bodegas.Modelo
{
    public class TipoMovimiento
    {
        public int IdTipoMovimiento { get; set; }
        public string NombreTipo { get; set; }
        public bool EsEntrada { get; set; } // true para entrada, false para salida/ajuste negativo
        public string Descripcion { get; set; }
    }
}
