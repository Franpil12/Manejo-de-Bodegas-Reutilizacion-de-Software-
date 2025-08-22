using ManejoBaseDeDatos_Bodegas.Controlador;
using ManejoBaseDeDatos_Bodegas.Modelo;
using ManejoBaseDeDatos_Bodegas.Vista.BodegasManejo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ManejoBaseDeDatos_Bodegas.Vista
{
    public partial class Bodegas : Form
    {
        private readonly BodegaController _bodegaController;
        private int _selectedBodegaId = 0;
        public Bodegas()
        {
            InitializeComponent();
            _bodegaController = new BodegaController();
            LoadBodegas();
            this.Text = "Gestión de Bodegas";
        }

        private void LoadBodegas()
        {
            try
            {
                List<Bodega> bodegas = _bodegaController.ObtenerTodasLasBodegas();
                dgvBodegas.DataSource = bodegas;

                // Opcional: Configurar las columnas del DataGridView
                dgvBodegas.Columns["IdBodega"].HeaderText = "ID";
                dgvBodegas.Columns["Nombre"].HeaderText = "Nombre";
                dgvBodegas.Columns["Direccion"].HeaderText = "Dirección"; // ¡CAMBIADO!
                dgvBodegas.Columns["Telefono"].HeaderText = "Teléfono";   // ¡AÑADIDO!
                dgvBodegas.Columns["Activo"].HeaderText = "Activa";

                // Ocultar columnas que no quieres mostrar si las tuvieras
                // dgvBodegas.Columns["OtraPropiedadInterna"].Visible = false;

                dgvBodegas.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                lblMessage.Visible = false;
            }
            catch (ApplicationException ex)
            {
                lblMessage.Text = "Error al cargar bodegas: " + ex.Message;
                lblMessage.Visible = true;
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error inesperado al cargar bodegas: " + ex.Message;
                lblMessage.Visible = true;
                Console.WriteLine($"Error: {ex.Message}");
            }
        } 

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnPagCrear_Click(object sender, EventArgs e)
        {
            BodegasCrear bodegas = new BodegasCrear();
            bodegas.FormClosed += (s, args) => {
                this.Show();
                LoadBodegas(); 
            };
            this.Hide();
            bodegas.Show();
        }

        private void btnPagEditar_Click(object sender, EventArgs e)
        {
            BodegasEditar bodegas = new BodegasEditar();
            bodegas.FormClosed += (s, args) => {
                this.Show();
                LoadBodegas(); 
            };
            this.Hide();
            bodegas.Show();
        }

    }
}
