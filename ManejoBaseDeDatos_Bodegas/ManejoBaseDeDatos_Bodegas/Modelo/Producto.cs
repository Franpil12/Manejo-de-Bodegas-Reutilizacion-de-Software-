using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManejoBaseDeDatos_Bodegas.Modelo
{
    public class Producto
    {
        public int IdProducto { get; set; }
        public string Sku { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string UnidadMedida { get; set; }
        public int IdEstado { get; set; }

        // Propiedad de navegación para el estado del producto
        public EstadoProducto Estado { get; set; }
    }
}
