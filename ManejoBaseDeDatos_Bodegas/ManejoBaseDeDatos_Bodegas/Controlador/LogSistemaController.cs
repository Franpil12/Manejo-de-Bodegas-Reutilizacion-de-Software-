using ManejoBaseDeDatos_Bodegas.DAL;
using ManejoBaseDeDatos_Bodegas.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManejoBaseDeDatos_Bodegas.Controlador
{
    public class LogSistemaController
    {
        private readonly LogSistemaRepository _logSistemaDAL;

        public LogSistemaController()
        {
            _logSistemaDAL = new LogSistemaRepository(); // inicializas la capa DAL
        }

        // Método para obtener todos los logs
        public List<LogSistema> ObtenerTodosLosLogs()
        {
            try
            {
                return _logSistemaDAL.GetAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener los logs del sistema", ex);
            }
        }
    }
}
