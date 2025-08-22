using ManejoBaseDeDatos_Bodegas.DAL;
using ManejoBaseDeDatos_Bodegas.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManejoBaseDeDatos_Bodegas.Controlador
{
    public class InventarioBodegaController
    {
        private readonly InventarioBodegaRepository _inventarioBodegaRepository;
        private readonly ProductoRepository _productoRepository;
        private readonly BodegaRepository _bodegaRepository;
        private readonly ConexionSql _dbConnection;
        private readonly KardexRepository _kardexRepository;

        public InventarioBodegaController()
        {
            _inventarioBodegaRepository = new InventarioBodegaRepository();
            _productoRepository = new ProductoRepository();
            _bodegaRepository = new BodegaRepository();
            _dbConnection = new ConexionSql();
            _kardexRepository = new KardexRepository();
        }

        public List<InventarioBodega> ObtenerTodosInventarios()
        {
            try
            {
                return _inventarioBodegaRepository.GetAll();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener inventarios: {ex.Message}");
                throw new ApplicationException("No se pudieron cargar los inventarios.", ex);
            }
        }

        public List<Bodega> ObtenerBodegas()
        {
            try
            {
                return _bodegaRepository.GetAll();
            }
            catch(Exception ex) 
            {
                Console.WriteLine($"Error al obtener las bogeas: {ex.Message}");
                throw new ApplicationException("No se pudieron cargar las bodegas.", ex);
            }
        }

        public void AgregarProducto(
            string sku,
            string nombre,
            string descripcion,
            string unidadMedida,
            int idEstado,
            int idBodega,
            decimal cantidadInicial,
            decimal stockMinimo,
            int idUsuario
            )   
        {
            if (string.IsNullOrWhiteSpace(sku) || string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(unidadMedida))
                throw new ArgumentException("SKU, nombre y unidad de medida del producto son obligatorios.");

            if (idEstado <= 0)
                throw new ArgumentException("Debe seleccionar un estado válido para el producto.");

            if (idBodega <= 0)
                throw new ArgumentException("Debe seleccionar una bodega válida.");

            if (cantidadInicial < 0)
                throw new ArgumentException("La cantidad inicial no puede ser negativa.");

            if (stockMinimo < 0)
                throw new ArgumentException("El stock mínimo no puede ser negativo.");

            // 1. Insertar producto
            Producto nuevoProducto = new Producto
            {
                Sku = sku,
                Nombre = nombre,
                Descripcion = descripcion,
                UnidadMedida = unidadMedida,
                IdEstado = idEstado
            };

            try
            {
                int idProducto = _productoRepository.AddAndReturnId(nuevoProducto);

                // 2. Insertar en Inventario_Bodega
                _inventarioBodegaRepository.Add2(new InventarioBodega
                {
                    IdBodega = idBodega,
                    IdProducto = idProducto,
                    Cantidad = cantidadInicial,
                    StockMinimo = stockMinimo
                });

                // 3. Registrar en Kardex la entrada inicial
                _kardexRepository.add2(new Kardex
                {
                    IdBodega = idBodega,
                    IdProducto = idProducto,
                    IdTipoMovimiento = 1, // 1 = ENTRADA
                    IdUsuario = idUsuario,
                    Cantidad = cantidadInicial,
                    Descripcion = "Stock inicial del producto"
                });
            }
            catch (MySql.Data.MySqlClient.MySqlException ex) when (ex.Number == 1062)
            {
                throw new InvalidOperationException($"Ya existe un producto con el SKU '{sku}'.", ex);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al agregar producto: {ex.Message}");
                throw new ApplicationException("Ocurrió un error al intentar agregar el producto.", ex);
            }
        }

        public void EditarProducto(
            int idInventarioBodega,
            int idProducto,
            string sku,
            string nombre,
            string descripcion,
            string unidadMedida,
            int idEstado,
            int idBodega, // Se mantiene para actualizar InventarioBodega, aunque el producto esté en una sola bodega en este método
            decimal nuevaCantidad,
            decimal cantidadAntigua,
            decimal stockMinimo,
            int idUsuario
            )
        {
            // 1. Validaciones
            if (idProducto <= 0)
                throw new ArgumentException("El ID del producto es obligatorio.");

            if (string.IsNullOrWhiteSpace(sku) || string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(unidadMedida))
                throw new ArgumentException("SKU, nombre y unidad de medida del producto son obligatorios.");

            if (idEstado <= 0)
                throw new ArgumentException("Debe seleccionar un estado válido para el producto.");

            if (idBodega <= 0)
                throw new ArgumentException("Debe seleccionar una bodega válida.");

            if (nuevaCantidad < 0)
                throw new ArgumentException("La nueva cantidad no puede ser negativa.");

            if (stockMinimo < 0)
                throw new ArgumentException("El stock mínimo no puede ser negativo.");

            Producto ProductoActualizar = new Producto
            {
                IdProducto = idProducto,
                Sku = sku,
                Nombre = nombre,
                Descripcion = descripcion,
                UnidadMedida = unidadMedida,
                IdEstado = idEstado
            };

            try
            {
                _productoRepository.Update(ProductoActualizar);

                InventarioBodega a  = new InventarioBodega
                {
                    IdInventarioBodega = idInventarioBodega,
                    IdBodega = idBodega,
                    IdProducto = idProducto,
                    Cantidad = nuevaCantidad,
                    StockMinimo = stockMinimo
                };

                
                _inventarioBodegaRepository.Update(a);
                decimal cantidadOriginal = cantidadAntigua;

                // 4. Registrar en Kardex según el cambio de cantidad
                if (nuevaCantidad > cantidadOriginal)
                {
                    // La cantidad aumentó (Reabastecimiento)
                    decimal cantidadMovimiento = nuevaCantidad - cantidadOriginal;
                    _kardexRepository.add2(new Kardex
                    {
                        IdBodega = idBodega,
                        IdProducto = idProducto,
                        IdTipoMovimiento = 1, // 1 = ENTRADA
                        IdUsuario = idUsuario,
                        Cantidad = cantidadMovimiento,
                        Descripcion = "Reabastecimiento de producto"
                    });
                }
                else if (nuevaCantidad < cantidadOriginal)
                {
                    // La cantidad disminuyó (Salida)
                    decimal cantidadMovimiento = cantidadOriginal - nuevaCantidad;
                    _kardexRepository.add2(new Kardex
                    {
                        IdBodega = idBodega,
                        IdProducto = idProducto,
                        IdTipoMovimiento = 2, // 2 = SALIDA (asumiendo que 2 es para salidas)
                        IdUsuario = idUsuario,
                        Cantidad = cantidadMovimiento,
                        Descripcion = "Salida de producto (ajuste o venta)"
                    });
                }
                // Si nuevaCantidad == cantidadOriginal, no se hace ningún movimiento en Kardex por cantidad.
            }
            catch (MySql.Data.MySqlClient.MySqlException ex) when (ex.Number == 1062)
            {
                throw new InvalidOperationException($"Ya existe otro producto con el SKU '{sku}'. Por favor, use un SKU diferente.", ex);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al editar producto: {ex.Message}");
                throw new ApplicationException("Ocurrió un error al intentar editar el producto.", ex);
            }
        }
    }
}
