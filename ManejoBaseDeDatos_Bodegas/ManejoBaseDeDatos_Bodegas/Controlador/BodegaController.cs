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
    public class BodegaController
    {
        private readonly BodegaRepository _bodegaRepository;

        public BodegaController()
        {
            _bodegaRepository = new BodegaRepository();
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

        public Bodega ObtenerBodegaPorId(int idBodega)
        {
            try
            {
                return _bodegaRepository.GetById(idBodega);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener bodega por ID: {ex.Message}");
                throw new ApplicationException($"No se pudo obtener la bodega con ID {idBodega}.", ex);
            }
        }

        // ¡Método con firma ajustada!
        public void AgregarBodega(string nombre, string direccion, int telefono, bool activo)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ArgumentException("El nombre de la bodega es obligatorio.");
            }

            Bodega nuevaBodega = new Bodega
            {
                Nombre = nombre,
                Direccion = direccion, // ¡CAMBIADO!
                Telefono = telefono,   // ¡AÑADIDO!
                Activo = activo
            };

            try
            {
                _bodegaRepository.Add(nuevaBodega);
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                throw new InvalidOperationException($"Ya existe una bodega con el nombre '{nombre}'.", ex);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al agregar bodega: {ex.Message}");
                throw new ApplicationException("Ocurrió un error al intentar agregar la bodega.", ex);
            }
        }

        // ¡Método con firma ajustada!
        public void ActualizarBodega(int idBodega, string nombre, string direccion, int telefono, bool activo)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ArgumentException("El nombre de la bodega es obligatorio.");
            }

            Bodega bodegaExistente = _bodegaRepository.GetById(idBodega);
            if (bodegaExistente == null)
            {
                throw new ArgumentException($"La bodega con ID {idBodega} no existe.");
            }

            bodegaExistente.Nombre = nombre;
            bodegaExistente.Direccion = direccion; // ¡CAMBIADO!
            bodegaExistente.Telefono = telefono;   // ¡AÑADIDO!
            bodegaExistente.Activo = activo;

            try
            {
                _bodegaRepository.Update(bodegaExistente);
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                throw new InvalidOperationException($"Ya existe otra bodega con el nombre '{nombre}'.", ex);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar bodega: {ex.Message}");
                throw new ApplicationException("Ocurrió un error al intentar actualizar la bodega.", ex);
            }
        }

        public void EliminarBodega(int idBodega)
        {
            try
            {
                _bodegaRepository.Delete(idBodega);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar bodega: {ex.Message}");
                throw new ApplicationException("Ocurrió un error al intentar eliminar la bodega. Asegúrese de que no tenga productos asociados.", ex);
            }
        }
    }
}