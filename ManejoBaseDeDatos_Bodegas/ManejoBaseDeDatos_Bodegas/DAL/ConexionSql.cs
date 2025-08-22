using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace ManejoBaseDeDatos_Bodegas.DAL
{
    public class ConexionSql
    {
        private readonly string cadenaConexion;

        public ConexionSql()

        {

            // Carga la cadena de conexión por el nombre definido en App.config 

            cadenaConexion = ConfigurationManager.ConnectionStrings["inventarioDb"].ConnectionString;

            if (string.IsNullOrEmpty(cadenaConexion))

            {

                throw new InvalidOperationException("La cadena de conexión 'inventarioDb' no se encontró en App.config.");

            }

        }

        public MySqlConnection ObtenerConexion()
        {
            try

            {

                MySqlConnection connection = new MySqlConnection(cadenaConexion);

                // No abras la conexión aquí, déjalo para el repositorio. 

                // Es una buena práctica que la capa de acceso a datos maneje la apertura y cierre. 

                return connection;

            }

            catch (Exception ex)

            {

                // Manejo de errores de conexión inicial (ej. cadena de conexión inválida) 

                Console.WriteLine($"Error al crear la conexión: {ex.Message}");

                throw new ApplicationException("Error al configurar la conexión a la base de datos.", ex);

            }
        }
    }
}
