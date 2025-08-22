using ManejoBaseDeDatos_Bodegas.Controlador;
using ManejoBaseDeDatos_Bodegas.Modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ManejoBaseDeDatos_Bodegas.Vista.Reportes
{
    public partial class ReportesForm : Form
    {
        private readonly LogSistemaController _logController;
        public ReportesForm()
        {
            InitializeComponent();
            this.Text = "Reportes de Bodegas";
            _logController = new LogSistemaController();
            CargarReportes();

        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void CargarReportes()
        {
            try
            {
                List<LogSistema> logs = _logController.ObtenerTodosLosLogs();

                dgvReportes.DataSource = logs
                    .Select(l => new
                    {
                        l.IdLog,
                        l.IdUsuario,
                        Usuario = l.Usuario != null ? l.Usuario.NombreUsuario : "Desconocido",
                        l.Accion,
                        FechaAccion = l.FechaAccion.ToString("yyyy-MM-dd HH:mm:ss")
                    })
                    .ToList();

                dgvReportes.Columns["IdLog"].HeaderText = "ID Log";
                dgvReportes.Columns["IdUsuario"].Visible = false; // Ocultar ID de Usuario
                dgvReportes.Columns["Usuario"].HeaderText = "Usuario";
                dgvReportes.Columns["Accion"].HeaderText = "Acción";
                dgvReportes.Columns["FechaAccion"].HeaderText = "Fecha de Acción";
                dgvReportes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los reportes: " + ex.Message);
            }
        }

        private void FiltrarPorFechas()
        {
            try
            {
                DateTime fechaInicio = dtpUno.Value.Date; // inicio del día
                DateTime fechaFin = dtpDos.Value.Date.AddDays(1).AddTicks(-1); // fin del día

                var logs = _logController.ObtenerTodosLosLogs();

                var filtrados = logs
                    .Where(l => l.FechaAccion >= fechaInicio && l.FechaAccion <= fechaFin)
                    .Select(l => new
                    {
                        l.IdLog,
                        l.IdUsuario,
                        Usuario = l.Usuario != null ? l.Usuario.NombreUsuario : "Desconocido",
                        l.Accion,
                        FechaAccion = l.FechaAccion.ToString("yyyy-MM-dd HH:mm:ss")
                    })
                    .ToList();

                dgvReportes.DataSource = filtrados;

                // Ajustes de columnas
                dgvReportes.Columns["IdLog"].HeaderText = "ID Log";
                dgvReportes.Columns["IdUsuario"].Visible = false;
                dgvReportes.Columns["Usuario"].HeaderText = "Usuario";
                dgvReportes.Columns["Accion"].HeaderText = "Acción";
                dgvReportes.Columns["FechaAccion"].HeaderText = "Fecha de Acción";
                dgvReportes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al filtrar reportes: " + ex.Message);
            }
        }



        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarReportes();
        }

        private void dtpUno_ValueChanged(object sender, EventArgs e)
        {
            FiltrarPorFechas();
        }

        private void dtpDos_ValueChanged(object sender, EventArgs e)
        {
            FiltrarPorFechas();
        }
    }
}
