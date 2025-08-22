using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManejoBaseDeDatos_Bodegas.Modelo
{
    public class InventarioBodega
    {
        public int IdInventarioBodega { get; set; }
        public int IdBodega { get; set; }
        public int IdProducto { get; set; }
        public decimal Cantidad { get; set; }
        public decimal StockMinimo { get; set; }
        public DateTime UltimaActualizacion { get; set; }

        // Propiedades de navegación (opcional, pero útil para mostrar datos relacionados)
        public Bodega Bodega { get; set; }
        public Producto Producto { get; set; }
    }
}
