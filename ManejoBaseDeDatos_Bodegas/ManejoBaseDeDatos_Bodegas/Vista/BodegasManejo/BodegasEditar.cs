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
    public partial class BodegasEditar : Form
    {
        private readonly BodegaController _bodegaController;
        private int _selectedBodegaId = 0;
        public BodegasEditar()
        {
            InitializeComponent();
            _bodegaController = new BodegaController();
            LoadBodegas();
            ClearFields();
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

        private void ClearFields()
        {
            txtIdBodega.Text = string.Empty;
            txtNombre.Text = string.Empty;
            txtDireccion.Text = string.Empty; // ¡CAMBIADO!
            txtTelefono.Text = string.Empty;  // ¡AÑADIDO!
            chkActivo.Checked = true;
            _selectedBodegaId = 0;
            lblMessage.Visible = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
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

                if (_selectedBodegaId == 0) // Si no hay una bodega seleccionada, no se puede "guardar" (actualizar)
                {
                    lblMessage.Text = "Seleccione una bodega existente para actualizar o use el botón 'Crear'.";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    lblMessage.Visible = true;
                    return; // Salir del método
                }

                // Es una actualización de una bodega existente
                _bodegaController.ActualizarBodega(_selectedBodegaId, nombre, direccion, telefono, activo);
                lblMessage.Text = "Bodega actualizada exitosamente.";

                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Visible = true;
                LoadBodegas(); // Recargar el DataGridView para ver los cambios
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
                lblMessage.Text = "Error al actualizar bodega: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Visible = true;
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error inesperado al guardar (actualizar) bodega: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Visible = true;
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private void dgvBodegas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvBodegas.Rows[e.RowIndex];

                _selectedBodegaId = Convert.ToInt32(row.Cells["IdBodega"].Value);
                txtIdBodega.Text = _selectedBodegaId.ToString();
                txtNombre.Text = row.Cells["Nombre"].Value.ToString();
                txtDireccion.Text = row.Cells["Direccion"].Value?.ToString();
                txtTelefono.Text = row.Cells["Telefono"].Value?.ToString();
                chkActivo.Checked = Convert.ToBoolean(row.Cells["Activo"].Value);
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
