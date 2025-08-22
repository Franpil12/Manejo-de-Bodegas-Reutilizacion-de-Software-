using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManejoBaseDeDatos_Bodegas.Modelo
{
    public class Kardex
    {
        public int IdKardex { get; set; }
        public int IdBodega { get; set; }
        public int IdProducto { get; set; }
        public int IdTipoMovimiento { get; set; }
        public int IdUsuario { get; set; }
        public decimal Cantidad { get; set; }
        public DateTime FechaMovimiento { get; set; }
        public string Descripcion { get; set; }

        // Propiedades de navegación para mostrar información relacionada
        public Bodega Bodega { get; set; }
        public Producto Producto { get; set; }
        public TipoMovimiento TipoMovimiento { get; set; }
        public Usuario Usuario { get; set; }
    }
}
