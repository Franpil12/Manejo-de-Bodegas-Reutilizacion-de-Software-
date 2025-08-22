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

namespace ManejoBaseDeDatos_Bodegas.Vista.KardexManejo
{
    public partial class EditarKardex : Form
    {
        private readonly KardexController _kardexController;
        private int _selectedKardexId = 0;
        public EditarKardex()
        {
            InitializeComponent();
            _kardexController = new KardexController();
            this.Text = "Gestión de Inventario (Kardex)";
            LoadComboBoxes(); // Cargar los ComboBoxes (Bodegas, Productos, Tipos Movimiento)
            LoadKardexMovimientos(); // Cargar el historial de movimientos
            ClearFields();
        }

        private void LoadKardexMovimientos()
        {
            try
            {
                List<Kardex> movimientos = _kardexController.ObtenerTodosLosMovimientos();
                dgvKardex.DataSource = movimientos
                .OrderBy(u => u.IdKardex)
                .Select(u => new
                {
                    u.IdKardex,
                    u.IdBodega,
                    Bodega = u.Bodega.Nombre,
                    u.IdUsuario,
                    Usuario = u.Usuario.NombreUsuario,
                    u.IdProducto,
                    ProductName = u.Producto.Nombre,
                    u.IdTipoMovimiento,
                    TipoMovimiento = u.TipoMovimiento.NombreTipo,
                    u.Cantidad,
                    FechaMovimiento = u.FechaMovimiento.ToString("yyyy-MM-dd HH:mm:ss"),
                    u.Descripcion
                })
                .ToList();

                dgvKardex.Columns["IdKardex"].HeaderText = "ID";
                dgvKardex.Columns["IdBodega"].Visible = false; // Ocultar ID de Bodega
                dgvKardex.Columns["Bodega"].HeaderText = "Bodega";
                dgvKardex.Columns["IdUsuario"].Visible = false; // Ocultar ID de Usuario
                dgvKardex.Columns["Usuario"].HeaderText = "Usuario";
                dgvKardex.Columns["IdProducto"].Visible = false; // Ocultar ID de Producto
                dgvKardex.Columns["ProductName"].HeaderText = "Producto";
                dgvKardex.Columns["IdTipoMovimiento"].Visible = false; // Ocultar ID de Tipo Movimiento
                dgvKardex.Columns["TipoMovimiento"].HeaderText = "Tipo Movimiento";
                dgvKardex.Columns["Cantidad"].HeaderText = "Cantidad";
                dgvKardex.Columns["FechaMovimiento"].HeaderText = "Fecha Movimiento";
                dgvKardex.Columns["Descripcion"].HeaderText = "Descripción";

                dgvKardex.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                lblMessage.Visible = false;
            }
            catch (ApplicationException ex)
            {
                lblMessage.Text = "Error al cargar movimientos de Kardex: " + ex.Message;
                lblMessage.ForeColor = Color.Red;
                lblMessage.Visible = true;
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error inesperado al cargar movimientos de Kardex: " + ex.Message;
                lblMessage.ForeColor = Color.Red;
                lblMessage.Visible = true;
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private void LoadComboBoxes()
        {
            try
            {
                // Cargar Tipos de Movimiento
                List<TipoMovimiento> tiposMovimiento = _kardexController.ObtenerTodosLosTiposMovimiento();
                cmbTipoMovimiento.DataSource = tiposMovimiento;
                cmbTipoMovimiento.DisplayMember = "NombreTipo";
                cmbTipoMovimiento.ValueMember = "IdTipoMovimiento";
            }
            catch (ApplicationException ex)
            {
                MessageBox.Show("Error al cargar datos para los campos de selección: " + ex.Message, "Error de Carga", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado al cargar datos para los campos de selección: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private void ClearFields()
        {
            cmbTipoMovimiento.SelectedIndex = -1;
            txtDescripcion.Text = string.Empty;
            lblMessage.Visible = false;
        }


        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRegistrarMovimiento_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedKardexId == 0)
                {
                    MessageBox.Show("Debe seleccionar un movimiento para editar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbTipoMovimiento.SelectedValue == null)
                {
                    MessageBox.Show("Debe seleccionar un tipo de movimiento.", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Tomar valores editados
                int idTipoMovimiento = Convert.ToInt32(cmbTipoMovimiento.SelectedValue);
                string descripcion = txtDescripcion.Text.Trim();

                // Crear objeto Kardex
                Kardex kardexEditado = new Kardex
                {
                    IdKardex = _selectedKardexId,
                    IdTipoMovimiento = idTipoMovimiento,
                    Descripcion = descripcion
                };

                // Llamar al controller
                _kardexController.editarMovimiento(kardexEditado);

                // Refrescar tabla
                LoadKardexMovimientos();
                ClearFields();
                _selectedKardexId = 0; // resetear
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar el movimiento: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvKardex_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKardex.Rows[e.RowIndex];

                // Guardar el ID del Kardex seleccionado
                _selectedKardexId = Convert.ToInt32(row.Cells["IdKardex"].Value);

                // Cargar en controles
                cmbTipoMovimiento.SelectedValue = Convert.ToInt32(row.Cells["IdTipoMovimiento"].Value);
                txtDescripcion.Text = row.Cells["Descripcion"].Value?.ToString();
            }
        }
    }
}
