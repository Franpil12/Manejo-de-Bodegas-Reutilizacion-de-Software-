using ManejoBaseDeDatos_Bodegas.DAL;
using ManejoBaseDeDatos_Bodegas.Modelo;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManejoBaseDeDatos_Bodegas.Controlador
{
    public class ProductoController
    {
        private readonly ProductoRepository _productoRepository;
        private readonly EstadoProductoRepository _estadoProductoRepository; // Para cargar los estados

        public ProductoController()
        {
            _productoRepository = new ProductoRepository();
            _estadoProductoRepository = new EstadoProductoRepository();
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

        public List<EstadoProducto> ObtenerTodosLosEstadosProducto()
        {
            try
            {
                return _estadoProductoRepository.GetAll();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener estados de producto: {ex.Message}");
                throw new ApplicationException("No se pudieron cargar los estados de producto.", ex);
            }
        }

        public void AgregarProducto(string sku, string nombre, string descripcion, string unidadMedida, int idEstado)
        {
            if (string.IsNullOrWhiteSpace(sku) || string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(unidadMedida))
            {
                throw new ArgumentException("SKU, nombre y unidad de medida del producto son obligatorios.");
            }
            if (idEstado <= 0)
            {
                throw new ArgumentException("Debe seleccionar un estado válido para el producto.");
            }

            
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
                _productoRepository.Add(nuevoProducto);
            }
            catch (MySql.Data.MySqlClient.MySqlException ex) when (ex.Number == 1062) // Error de UNIQUE constraint
            {
                throw new InvalidOperationException($"Ya existe un producto con el SKU '{sku}'.", ex);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al agregar producto: {ex.Message}");
                throw new ApplicationException("Ocurrió un error al intentar agregar el producto.", ex);
            }
        }

        public void ActualizarProducto(int idProducto, string sku, string nombre, string descripcion, string unidadMedida, int idEstado)
        {
            if (idProducto <= 0)
            {
                throw new ArgumentException("ID de producto inválido para actualizar.");
            }
            if (string.IsNullOrWhiteSpace(sku) || string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(unidadMedida))
            {
                throw new ArgumentException("SKU, nombre y unidad de medida del producto son obligatorios.");
            }
            if (idEstado <= 0)
            {
                throw new ArgumentException("Debe seleccionar un estado válido para el producto.");
            }

            Producto productoExistente = _productoRepository.GetById(idProducto);
            if (productoExistente == null)
            {
                throw new ArgumentException($"El producto con ID {idProducto} no existe.");
            }

            productoExistente.Sku = sku;
            productoExistente.Nombre = nombre;
            productoExistente.Descripcion = descripcion;
            productoExistente.UnidadMedida = unidadMedida;
            productoExistente.IdEstado = idEstado;

            try
            {
                _productoRepository.Update(productoExistente);
            }
            catch (MySql.Data.MySqlClient.MySqlException ex) when (ex.Number == 1062)
            {
                throw new InvalidOperationException($"Ya existe otro producto con el SKU '{sku}'.", ex);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar producto: {ex.Message}");
                throw new ApplicationException("Ocurrió un error al intentar actualizar el producto.", ex);
            }
        }

        public void EliminarProducto(int idProducto)
        {
            if (idProducto <= 0)
            {
                throw new ArgumentException("ID de producto inválido para eliminar.");
            }

            try
            {
                _productoRepository.Delete(idProducto);
            }
            catch (MySql.Data.MySqlClient.MySqlException ex) when (ex.Number == 1451) // Foreign key constraint fails
            {
                throw new ApplicationException("No se puede eliminar el producto porque está asociado a registros de inventario (Kardex o Inventario_Bodega). Desactive el producto en su lugar o elimine primero los registros dependientes.", ex);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar producto: {ex.Message}");
                throw new ApplicationException("Ocurrió un error al intentar eliminar el producto.", ex);
            }
        }


    }
}