using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManejoBaseDeDatos_Bodegas.Modelo
{
    public class MovimientoEntreBodegas
    {
        public int IdTraspaso { get; set; }
        public int IdKardexSalida { get; set; } // FK a Kardex para la salida
        public int? IdKardexEntrada { get; set; } // <--- ¡CAMBIA ESTO A int? (Nullable int)
        public int IdUsuarioSolicita { get; set; }
        public int? IdUsuarioAprueba { get; set; } // Puede ser NULL
        public DateTime FechaSolicitud { get; set; }
        public DateTime? FechaAprobacion { get; set; } // Puede ser NULL
        public int IdEstadoTraspaso { get; set; } // FK a Estados_Traspaso
        public int? IdBodegaOrigen { get; set; } // Nueva propiedad para la bodega de origen
        public int? IdBodegaDestino { get; set; } // Nueva propiedad para la bodega de destino

        // Propiedades de navegación para mostrar información relacionada
        public Kardex KardexSalida { get; set; }
        public Kardex KardexEntrada { get; set; }
        public Usuario UsuarioSolicita { get; set; }
        public Usuario UsuarioAprueba { get; set; }
        public EstadoTraspaso EstadoTraspaso { get; set; }
        public Bodega BodegaOrigen { get; set; } // Nueva propiedad de navegación
        public Bodega BodegaDestino { get; set; } // Nueva propiedad de navegación
    }
}
