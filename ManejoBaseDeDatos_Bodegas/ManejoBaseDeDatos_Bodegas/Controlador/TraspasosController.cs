using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ManejoBaseDeDatos_Bodegas.Modelo;
using ManejoBaseDeDatos_Bodegas.DAL;
using MySql.Data.MySqlClient;

namespace ManejoBaseDeDatos_Bodegas.Controlador
{
    public class TraspasosController
    {
        private readonly MovimientoEntreBodegasRepository _traspasoRepository;
        private readonly KardexRepository _kardexRepository;
        private readonly InventarioBodegaRepository _inventarioBodegaRepository;
        private readonly BodegaRepository _bodegaRepository;
        private readonly ProductoRepository _productoRepository;
        private readonly EstadoTraspasoRepository _estadoTraspasoRepository;
        private readonly TipoMovimientoRepository _tipoMovimientoRepository;
        private readonly ConexionSql _dbConnection;

        // IDs predefinidos para Tipos_Movimiento y Estados_Traspaso (ajustar si tus IDs son diferentes)
        private const int TIPO_MOV_SALIDA_TRASPASO_ID = 5; // Asume que ID 5 es 'Salida por Traspaso'
        private const int TIPO_MOV_ENTRADA_TRASPASO_ID = 6; // Asume que ID 6 es 'Entrada por Traspaso'
        private const int ESTADO_PENDIENTE_ID = 1; // Asume que ID 1 es 'PENDIENTE'
        private const int ESTADO_APROBADO_ID = 2; // Asume que ID 2 es 'APROBADO'
        private const int ESTADO_RECHAZADO_ID = 3; // Asume que ID 3 es 'RECHAZADO'

        public TraspasosController()
        {
            _traspasoRepository = new MovimientoEntreBodegasRepository();
            _kardexRepository = new KardexRepository();
            _inventarioBodegaRepository = new InventarioBodegaRepository();
            _bodegaRepository = new BodegaRepository();
            _productoRepository = new ProductoRepository();
            _estadoTraspasoRepository = new EstadoTraspasoRepository();
            _tipoMovimientoRepository = new TipoMovimientoRepository();
            _dbConnection = new ConexionSql();
        }

        public List<MovimientoEntreBodegas> ObtenerTodosLosTraspasos()
        {
            try
            {
                return _traspasoRepository.GetAll();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener traspasos: {ex.Message}");
                throw new ApplicationException("No se pudieron cargar los traspasos.", ex);
            }
        }

        public List<EstadoTraspaso> estadoTraspasos()
        {
            try
            {
                return _estadoTraspasoRepository.GetAll();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener estados de traspaso: {ex.Message}");
                throw new ApplicationException("No se pudieron cargar los estados de traspaso.", ex);
            }
        }

        public List<Bodega> ObtenerTodasLasBodegas()
        {
            try
            {
                return _bodegaRepository.GetAll();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener bodegas: {ex.Message}");
                throw new ApplicationException("No se pudieron cargar las bodegas.", ex);
            }
        }

        public List<Producto> ObtenerTodosLosProductos()
        {
            try
            {
                return _productoRepository.GetAll();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener productos: {ex.Message}");
                throw new ApplicationException("No se pudieron cargar los productos.", ex);
            }
        }

        public List<EstadoTraspaso> ObtenerTodosLosEstadosTraspaso()
        {
            try
            {
                return _estadoTraspasoRepository.GetAll();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener estados de traspaso: {ex.Message}");
                throw new ApplicationException("No se pudieron cargar los estados de traspaso.", ex);
            }
        }

        public InventarioBodega ObtenerStockActual(int idBodega, int idProducto)
        {
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                // No necesitamos una transacción aquí ya que es solo una lectura
                return _inventarioBodegaRepository.GetByBodegaAndProducto(idBodega, idProducto, connection, null);
            }
        }

        // Método para SOLICITAR un nuevo traspaso
        public void SolicitarTraspaso(int idBodegaOrigen, int idBodegaDestino, int idProducto, decimal cantidad, int idUsuarioSolicita, string descripcion)
        {
            if (idBodegaOrigen <= 0 || idBodegaDestino <= 0 || idProducto <= 0 || cantidad <= 0 || idUsuarioSolicita <= 0)
            {
                throw new ArgumentException("Todos los campos obligatorios para la solicitud de traspaso deben ser válidos.");
            }
            if (idBodegaOrigen == idBodegaDestino)
            {
                throw new ArgumentException("La bodega de origen no puede ser la misma que la bodega de destino.");
            }

            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                MySqlTransaction transaction = null;

                try
                {
                    transaction = connection.BeginTransaction();

                    // 1. Verificar stock en bodega de origen
                    InventarioBodega stockOrigen = _inventarioBodegaRepository.GetByBodegaAndProducto(idBodegaOrigen, idProducto, connection, transaction);
                    if (stockOrigen == null || stockOrigen.Cantidad < cantidad)
                    {
                        string productoNombre = _productoRepository.GetById(idProducto)?.Nombre;
                        string bodegaOrigenNombre = _bodegaRepository.GetById(idBodegaOrigen)?.Nombre;
                        throw new InvalidOperationException($"No hay suficiente stock de '{productoNombre}' en la bodega '{bodegaOrigenNombre}'. Stock actual: {(stockOrigen?.Cantidad ?? 0)}, Cantidad a traspasar: {cantidad}.");
                    }

                    // 2. Registrar salida en Kardex de la bodega de origen
                    Kardex salidaKardex = new Kardex
                    {
                        IdBodega = idBodegaOrigen,
                        IdProducto = idProducto,
                        IdTipoMovimiento = 4, // Usar ID predefinido para Salida por Traspaso
                        IdUsuario = idUsuarioSolicita,
                        Cantidad = cantidad,
                        Descripcion = $"Traspaso solicitado a bodega {_bodegaRepository.GetById(idBodegaDestino)?.Nombre}. {descripcion}",
                        FechaMovimiento = DateTime.Now
                    };
                    int idKardexSalida = _kardexRepository.Add(salidaKardex, connection, transaction);

                    // 3. Actualizar stock en Inventario_Bodega de la bodega de origen
                    decimal nuevaCantidadOrigen = stockOrigen.Cantidad - cantidad;
                    _inventarioBodegaRepository.UpdateCantidad(idBodegaOrigen, idProducto, nuevaCantidadOrigen, connection, transaction);

                    // 4. Registrar la solicitud de traspaso en Movimientos_Entre_Bodegas
                    MovimientoEntreBodegas nuevoTraspaso = new MovimientoEntreBodegas
                    {
                        IdKardexSalida = idKardexSalida,
                        IdUsuarioSolicita = idUsuarioSolicita,
                        FechaSolicitud = DateTime.Now,
                        IdEstadoTraspaso = 1,
                        IdBodegaOrigen = idBodegaOrigen,
                        IdBodegaDestino = idBodegaDestino
                    };
                    _traspasoRepository.Add(nuevoTraspaso, connection, transaction);

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    if (transaction != null)
                    {
                        transaction.Rollback();
                    }
                    Console.WriteLine($"Error al solicitar traspaso: {ex.Message}");
                    throw new ApplicationException("Ocurrió un error al solicitar el traspaso. Detalles: " + ex.Message, ex);
                }
            }
        }

        // Método para APROBAR un traspaso
        public void 
            AprobarTraspaso(int idTraspaso, int idUsuarioAprueba, int idBodegaDestino, int idproducto, decimal Cantidad)
        {
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                MySqlTransaction transaction = null;

                try
                {
                    transaction = connection.BeginTransaction();

                    // 1. Obtener los detalles del traspaso pendiente
                    MovimientoEntreBodegas traspaso = _traspasoRepository.GetAll().Find(t => t.IdTraspaso == idTraspaso); // Puedes crear un GetById específico
                    if (traspaso == null)
                    {
                        throw new ArgumentException("Traspaso no encontrado.");
                    }
                    if (traspaso.IdEstadoTraspaso != ESTADO_PENDIENTE_ID)
                    {
                        throw new InvalidOperationException("Solo se pueden aprobar traspasos con estado PENDIENTE.");
                    }


                    // 2. Registrar entrada en Kardex de la bodega de destino
                    Kardex entradaKardex = new Kardex
                    {
                        IdBodega = idBodegaDestino, // La bodega de destino es la bodega que recibió el traspaso
                        IdProducto = idproducto,
                        IdTipoMovimiento = 3, // Usar ID predefinido para Entrada por Traspaso
                        IdUsuario = idUsuarioAprueba,
                        Cantidad = Cantidad, // Misma cantidad que salió
                        Descripcion = $"Traspaso recibido de otra bodega",
                        FechaMovimiento = DateTime.Now
                    };
                    int idKardexEntrada = _kardexRepository.Add(entradaKardex, connection, transaction);


                    // 3. Actualizar stock en Inventario_Bodega de la bodega de destino
                    InventarioBodega stockDestino = _inventarioBodegaRepository.GetByBodegaAndProducto(entradaKardex.IdBodega, entradaKardex.IdProducto, connection, transaction);
                    if (stockDestino != null)
                    {
                        decimal nuevaCantidadDestino = stockDestino.Cantidad + entradaKardex.Cantidad;
                        _inventarioBodegaRepository.UpdateCantidad(entradaKardex.IdBodega, entradaKardex.IdProducto, nuevaCantidadDestino, connection, transaction);
                    }
                    else
                    {
                        // Si el producto no existía en la bodega de destino, lo agregamos
                        _inventarioBodegaRepository.Add(entradaKardex.IdBodega, entradaKardex.IdProducto, entradaKardex.Cantidad, connection, transaction);
                    }

                    // 4. Actualizar el estado del traspaso a APROBADO
                    traspaso.IdKardexEntrada = idKardexEntrada; // Asignar el ID del registro de entrada
                    traspaso.IdUsuarioAprueba = idUsuarioAprueba;
                    traspaso.FechaAprobacion = DateTime.Now;
                    traspaso.IdEstadoTraspaso = 2;
                    _traspasoRepository.Update(traspaso, connection, transaction);

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    if (transaction != null)
                    {
                        transaction.Rollback();
                    }
                    Console.WriteLine($"Error al aprobar traspaso: {ex.Message}");
                    throw new ApplicationException("Ocurrió un error al aprobar el traspaso. Detalles: " + ex.Message, ex);
                }
            }
        }

        // Método para RECHAZAR un traspaso
        public void RechazarTraspaso(int idTraspaso, int idUsuarioAprueba, string motivoRechazo)
        {
            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                MySqlTransaction transaction = null;

                try
                {
                    transaction = connection.BeginTransaction();

                    // 1. Obtener los detalles del traspaso pendiente
                    MovimientoEntreBodegas traspaso = _traspasoRepository.GetAll().Find(t => t.IdTraspaso == idTraspaso); // Puedes crear un GetById específico
                    if (traspaso == null)
                    {
                        throw new ArgumentException("Traspaso no encontrado.");
                    }
                    if (traspaso.IdEstadoTraspaso != ESTADO_PENDIENTE_ID)
                    {
                        throw new InvalidOperationException("Solo se pueden rechazar traspasos con estado PENDIENTE.");
                    }

                    // 2. Revertir la salida de Kardex y stock de la bodega de origen
                    Kardex kardexSalida = _kardexRepository.GetAll().Find(k => k.IdKardex == traspaso.IdKardexSalida); // Obtener el registro de salida
                    if (kardexSalida == null)
                    {
                        throw new InvalidOperationException("No se encontró el registro de salida en el Kardex para este traspaso.");
                    }

                    InventarioBodega stockOrigen = _inventarioBodegaRepository.GetByBodegaAndProducto(kardexSalida.Bodega.IdBodega, kardexSalida.Producto.IdProducto, connection, transaction);
                    if (stockOrigen != null)
                    {
                        decimal nuevaCantidadOrigen = stockOrigen.Cantidad + kardexSalida.Cantidad; // Devolver la cantidad al stock de origen
                        _inventarioBodegaRepository.UpdateCantidad(kardexSalida.Bodega.IdBodega, kardexSalida.Producto.IdProducto, nuevaCantidadOrigen, connection, transaction);
                    }
                    else
                    {
                        // Si el producto no existía (lo cual no debería pasar si hubo una salida inicial), lo agregamos
                        _inventarioBodegaRepository.Add(kardexSalida.Bodega.IdBodega, kardexSalida.Producto.IdProducto, kardexSalida.Cantidad, connection, transaction);
                    }

                    // Opcional: Registrar un ajuste positivo en Kardex para la reversión
                    Kardex reversionKardex = new Kardex
                    {
                        IdBodega = kardexSalida.Bodega.IdBodega,
                        IdProducto = kardexSalida.Producto.IdProducto,
                        IdTipoMovimiento = TIPO_MOV_ENTRADA_TRASPASO_ID, // O un nuevo tipo 'Reversión Traspaso'
                        IdUsuario = idUsuarioAprueba, // O el usuario que solicitó
                        Cantidad = kardexSalida.Cantidad,
                        Descripcion = $"Reversión de traspaso (rechazado). Motivo: {motivoRechazo}",
                        FechaMovimiento = DateTime.Now
                    };
                    _kardexRepository.Add(reversionKardex, connection, transaction);


                    // 3. Actualizar el estado del traspaso a RECHAZADO
                    traspaso.IdUsuarioAprueba = idUsuarioAprueba;
                    traspaso.FechaAprobacion = DateTime.Now;
                    traspaso.IdEstadoTraspaso = ESTADO_RECHAZADO_ID;
                    // Opcional: podrías guardar el motivo del rechazo en una columna adicional en Movimientos_Entre_Bodegas
                    _traspasoRepository.Update(traspaso, connection, transaction);

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    if (transaction != null)
                    {
                        transaction.Rollback();
                    }
                    Console.WriteLine($"Error al rechazar traspaso: {ex.Message}");
                    throw new ApplicationException("Ocurrió un error al rechazar el traspaso. Detalles: " + ex.Message, ex);
                }
            }
        }

        public List<Producto> ObtenerProductosPorBodega(int idBodega)
        {
            try
            {
                // Llamar al método del repositorio para filtrar los productos por bodega
                return _productoRepository.GetProductosByBodegaId(idBodega);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener productos por bodega: {ex.Message}");
                throw new ApplicationException("No se pudieron cargar los productos de la bodega seleccionada.", ex);
            }
        }
    }
}