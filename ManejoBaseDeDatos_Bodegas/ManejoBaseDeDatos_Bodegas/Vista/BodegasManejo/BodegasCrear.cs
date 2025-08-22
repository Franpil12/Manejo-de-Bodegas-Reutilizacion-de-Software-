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

namespace ManejoBaseDeDatos_Bodegas.Vista.BodegasManejo
{
    public partial class BodegasCrear : Form
    {
        private readonly BodegaController _bodegaController;
        private int _selectedBodegaId = 0;
        public BodegasCrear()
        {
            InitializeComponent();
            _bodegaController = new BodegaController();
            LoadBodegas();
            ClearFields();
            this.Text = "Gestión de Bodegas";
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = txtNombre.Text.Trim();
                string direccion = txtDireccion.Text.Trim();
                int telefono = int.Parse(txtTelefono.Text.Trim());
                bool activo = chkActivo.Checked;

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    throw new ArgumentException("El nombre de la bodega no puede estar vacío.");
                }

                // Llama al controlador para agregar una nueva bodega
                _bodegaController.AgregarBodega(nombre, direccion, telefono, activo);

                lblMessage.Text = "Bodega creada exitosamente.";
                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Visible = true;
                LoadBodegas(); // Recargar el DataGridView para ver el nuevo registro
                ClearFields(); // ¡Limpiar campos después de cada operación!
            }
            catch (ArgumentException ex)
            {
                lblMessage.Text = ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Visible = true;
            }
            catch (InvalidOperationException ex)
            {
                lblMessage.Text = ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Visible = true;
            }
            catch (ApplicationException ex)
            {
                lblMessage.Text = "Error al crear bodega: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Visible = true;
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error inesperado al crear bodega: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Visible = true;
                Console.WriteLine($"Error: {ex.Message}");
            }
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
        private void ClearFields()
        {
            txtNombre.Text = string.Empty;
            txtDireccion.Text = string.Empty; // ¡CAMBIADO!
            txtTelefono.Text = string.Empty;  // ¡AÑADIDO!
            chkActivo.Checked = true;
            _selectedBodegaId = 0;
            lblMessage.Visible = false;
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
