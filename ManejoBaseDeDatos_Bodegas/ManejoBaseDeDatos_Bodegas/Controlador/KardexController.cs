using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ManejoBaseDeDatos_Bodegas.Modelo;
using MySql.Data.MySqlClient;
using ManejoBaseDeDatos_Bodegas.DAL;

namespace ManejoBaseDeDatos_Bodegas.Controlador
{
    public class KardexController
    {
        private readonly KardexRepository _kardexRepository;
        private readonly InventarioBodegaRepository _inventarioBodegaRepository;
        private readonly BodegaRepository _bodegaRepository; // Para cargar bodegas
        private readonly ProductoRepository _productoRepository; // Para cargar productos
        private readonly TipoMovimientoRepository _tipoMovimientoRepository; // Para cargar tipos de movimiento
        private readonly ConexionSql _dbConnection; // Para manejar transacciones

        public KardexController()
        {
            _kardexRepository = new KardexRepository();
            _inventarioBodegaRepository = new InventarioBodegaRepository();
            _bodegaRepository = new BodegaRepository(); // Asume que ya tienes este repositorio
            _productoRepository = new ProductoRepository(); // Asume que ya tienes este repositorio
            _tipoMovimientoRepository = new TipoMovimientoRepository();
            _dbConnection = new ConexionSql(); // Obtener la conexión para transacciones
        }

        public List<Kardex> ObtenerTodosLosMovimientos()
        {
            try
            {
                return _kardexRepository.GetAll();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener movimientos de Kardex: {ex.Message}");
                throw new ApplicationException("No se pudieron cargar los movimientos del Kardex.", ex);
            }
        }

        public List<Bodega> ObtenerTodasLasBodegas()
        {
            // Reutiliza el método de BodegaController o el repositorio directamente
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
            // Reutiliza el método de ProductoController o el repositorio directamente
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

        public List<TipoMovimiento> ObtenerTodosLosTiposMovimiento()
        {
            try
            {
                return _tipoMovimientoRepository.GetAll();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener tipos de movimiento: {ex.Message}");
                throw new ApplicationException("No se pudieron cargar los tipos de movimiento.", ex);
            }
        }

        // Método para registrar un movimiento de Kardex y actualizar el inventario
        public void RegistrarMovimiento(int idBodega, int idProducto, int idTipoMovimiento, int idUsuario, decimal cantidad, string descripcion)
        {
            if (idBodega <= 0 || idProducto <= 0 || idTipoMovimiento <= 0 || idUsuario <= 0 || cantidad <= 0)
            {
                throw new ArgumentException("Todos los campos obligatorios deben ser válidos (Bodega, Producto, Tipo Movimiento, Usuario, Cantidad).");
            }

            using (MySqlConnection connection = _dbConnection.ObtenerConexion())
            {
                connection.Open();
                MySqlTransaction transaction = null;

                try
                {
                    transaction = connection.BeginTransaction();

                    // 1. Obtener el tipo de movimiento para saber si es entrada o salida
                    TipoMovimiento tipoMovimiento = _tipoMovimientoRepository.GetById(idTipoMovimiento);
                    if (tipoMovimiento == null)
                    {
                        throw new ArgumentException("Tipo de movimiento no encontrado.");
                    }

                    // 2. Registrar el movimiento en la tabla Kardex
                    Kardex nuevoMovimiento = new Kardex
                    {
                        IdBodega = idBodega,
                        IdProducto = idProducto,
                        IdTipoMovimiento = idTipoMovimiento,
                        IdUsuario = idUsuario,
                        Cantidad = cantidad,
                        Descripcion = descripcion,
                        FechaMovimiento = DateTime.Now // Asegura que la fecha es la actual del sistema
                    };
                    _kardexRepository.Add(nuevoMovimiento, connection, transaction);

                    // 3. Actualizar la tabla Inventario_Bodega
                    InventarioBodega inventarioActual = _inventarioBodegaRepository.GetByBodegaAndProducto(idBodega, idProducto, connection, transaction);

                    decimal nuevaCantidadEnInventario = 0;

                    if (inventarioActual != null)
                    {
                        // El producto ya existe en el inventario de esa bodega
                        if (tipoMovimiento.EsEntrada)
                        {
                            nuevaCantidadEnInventario = inventarioActual.Cantidad + cantidad;
                        }
                        else // Es salida o ajuste negativo
                        {
                            if (inventarioActual.Cantidad < cantidad)
                            {
                                throw new InvalidOperationException($"No hay suficiente stock del producto '{_productoRepository.GetById(idProducto)?.Nombre}' en la bodega '{_bodegaRepository.GetById(idBodega)?.Nombre}'. Stock actual: {inventarioActual.Cantidad}, Cantidad a retirar: {cantidad}.");
                            }
                            nuevaCantidadEnInventario = inventarioActual.Cantidad - cantidad;
                        }
                        _inventarioBodegaRepository.UpdateCantidad(idBodega, idProducto, nuevaCantidadEnInventario, connection, transaction);
                    }
                    else
                    {
                        // El producto no existe en el inventario de esa bodega
                        if (!tipoMovimiento.EsEntrada)
                        {
                            throw new InvalidOperationException($"No se puede registrar una salida del producto '{_productoRepository.GetById(idProducto)?.Nombre}' en la bodega '{_bodegaRepository.GetById(idBodega)?.Nombre}' porque no existe en su inventario.");
                        }
                        // Si es una entrada y el producto no existía, simplemente lo agregamos
                        _inventarioBodegaRepository.Add(idBodega, idProducto, cantidad, connection, transaction);
                        nuevaCantidadEnInventario = cantidad; // Para mensajes si se usa
                    }

                    transaction.Commit(); // Confirmar la transacción si todo fue bien
                }
                catch (Exception ex)
                {
                    if (transaction != null)
                    {
                        transaction.Rollback(); // Deshacer si algo falla
                    }
                    Console.WriteLine($"Error al registrar movimiento de inventario: {ex.Message}");
                    throw new ApplicationException("Ocurrió un error al registrar el movimiento y actualizar el inventario. Detalles: " + ex.Message, ex);
                }
            }
        }

        public void editarMovimiento(Kardex kardex)
        {
            // Validación básica de los campos obligatorios
            if (kardex == null || kardex.IdKardex <= 0 || kardex.IdTipoMovimiento <= 0)
            {
                throw new ArgumentException("Los campos obligatorios deben ser válidos (ID Kardex y Tipo Movimiento).");
            }

            try
            {
                // Aquí solo se editan TipoMovimiento y Descripción
                _kardexRepository.UpdateKardex(kardex.IdKardex, kardex.IdTipoMovimiento, kardex.Descripcion);

                Console.WriteLine("Movimiento de Kardex actualizado correctamente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al editar movimiento de Kardex: {ex.Message}");
                throw new ApplicationException("Ocurrió un error al editar el movimiento del Kardex.", ex);
            }
        }
    }
}
