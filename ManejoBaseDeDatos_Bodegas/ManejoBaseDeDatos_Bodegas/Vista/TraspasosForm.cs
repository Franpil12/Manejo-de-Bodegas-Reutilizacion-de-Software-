using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ManejoBaseDeDatos_Bodegas.Modelo;
using ManejoBaseDeDatos_Bodegas.Controlador;

namespace ManejoBaseDeDatos_Bodegas.Vista
{
    public partial class TraspasosForm : Form
    {
        private readonly TraspasosController _traspasosController;
        private int _currentUserId; // ID del usuario logueado

        public TraspasosForm(int currentUserId)
        {
            InitializeComponent();
            _traspasosController = new TraspasosController();
            _currentUserId = currentUserId;
            this.Text = "Gestión de Traspasos entre Bodegas";

            LoadComboBoxes();
            LoadTraspasos();
            ClearFields();

            // Configurar eventos para actualizar stock al cambiar bodega o producto
            cmbBodegaOrigen.SelectedIndexChanged += (s, e) => UpdateStockOrigenLabel();
            cmbProducto.SelectedIndexChanged += (s, e) => UpdateStockOrigenLabel();

            // Deshabilitar botones de Aprobar/Rechazar al inicio
            btnAprobarTraspaso.Enabled = false;
            btnRechazarTraspaso.Enabled = false;

            // Vincular evento de selección de fila en el DataGridView
            dgvTraspasos.SelectionChanged += dgvTraspasos_SelectionChanged;
        }

        private void LoadComboBoxes()
        {
            try
            {
                List<Bodega> bodegas = _traspasosController.ObtenerTodasLasBodegas();
                cmbBodegaOrigen.DataSource = new List<Bodega>(bodegas); // Crear nuevas instancias de lista
                cmbBodegaOrigen.DisplayMember = "Nombre";
                cmbBodegaOrigen.ValueMember = "IdBodega";

                cmbBodegaDestino.DataSource = new List<Bodega>(bodegas); // Mismas bodegas para destino
                cmbBodegaDestino.DisplayMember = "Nombre";
                cmbBodegaDestino.ValueMember = "IdBodega";

                List<Producto> productos = _traspasosController.ObtenerTodosLosProductos();
                cmbProducto.DataSource = productos;
                cmbProducto.DisplayMember = "Nombre";
                cmbProducto.ValueMember = "IdProducto";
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

        private void LoadTraspasos()
        {
            try
            {
                List<MovimientoEntreBodegas> traspasos = _traspasosController.ObtenerTodosLosTraspasos();
                dgvTraspasos.DataSource = traspasos;

                // Configurar columnas
                dgvTraspasos.Columns["IdTraspaso"].HeaderText = "ID Traspaso";
                dgvTraspasos.Columns["IdKardexSalida"].Visible = false;
                dgvTraspasos.Columns["IdKardexEntrada"].Visible = false;
                dgvTraspasos.Columns["IdUsuarioSolicita"].Visible = false;
                dgvTraspasos.Columns["IdUsuarioAprueba"].Visible = false;
                dgvTraspasos.Columns["IdEstadoTraspaso"].Visible = false;

                // Agregar columnas para los nombres de las entidades relacionadas
                if (!dgvTraspasos.Columns.Contains("ProductoNombre"))
                    dgvTraspasos.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductoNombre", HeaderText = "Producto" });
                if (!dgvTraspasos.Columns.Contains("BodegaOrigenNombre"))
                    dgvTraspasos.Columns.Add(new DataGridViewTextBoxColumn { Name = "BodegaOrigenNombre", HeaderText = "Bodega Origen" });
                if (!dgvTraspasos.Columns.Contains("BodegaDestinoNombre"))
                    dgvTraspasos.Columns.Add(new DataGridViewTextBoxColumn { Name = "BodegaDestinoNombre", HeaderText = "Bodega Destino" });
                if (!dgvTraspasos.Columns.Contains("CantidadMovimiento"))
                    dgvTraspasos.Columns.Add(new DataGridViewTextBoxColumn { Name = "CantidadMovimiento", HeaderText = "Cantidad" });
                if (!dgvTraspasos.Columns.Contains("UsuarioSolicitaNombre"))
                    dgvTraspasos.Columns.Add(new DataGridViewTextBoxColumn { Name = "UsuarioSolicitaNombre", HeaderText = "Solicitado Por" });
                if (!dgvTraspasos.Columns.Contains("EstadoTraspasoNombre"))
                    dgvTraspasos.Columns.Add(new DataGridViewTextBoxColumn { Name = "EstadoTraspasoNombre", HeaderText = "Estado" });
                if (!dgvTraspasos.Columns.Contains("UsuarioApruebaNombre"))
                    dgvTraspasos.Columns.Add(new DataGridViewTextBoxColumn { Name = "UsuarioApruebaNombre", HeaderText = "Aprobado Por" });

                // Llenar las columnas de navegación
                foreach (DataGridViewRow row in dgvTraspasos.Rows)
                {
                    if (row.DataBoundItem is MovimientoEntreBodegas traspaso)
                    {
                        row.Cells["ProductoNombre"].Value = traspaso.KardexSalida?.Producto?.Nombre;
                        row.Cells["BodegaOrigenNombre"].Value = traspaso.KardexSalida?.Bodega?.Nombre;
                        row.Cells["BodegaDestinoNombre"].Value = traspaso.KardexEntrada?.Bodega?.Nombre ?? "Pendiente"; // Si no hay entrada aún
                        row.Cells["CantidadMovimiento"].Value = traspaso.KardexSalida?.Cantidad;
                        row.Cells["UsuarioSolicitaNombre"].Value = traspaso.UsuarioSolicita?.NombreUsuario;
                        row.Cells["EstadoTraspasoNombre"].Value = traspaso.EstadoTraspaso?.NombreEstado;
                        row.Cells["UsuarioApruebaNombre"].Value = traspaso.UsuarioAprueba?.NombreUsuario ?? "N/A";

                        // Cambiar color de fila según el estado
                        if (traspaso.EstadoTraspaso?.NombreEstado == "APROBADO")
                        {
                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                        }
                        else if (traspaso.EstadoTraspaso?.NombreEstado == "RECHAZADO")
                        {
                            row.DefaultCellStyle.BackColor = Color.LightCoral;
                        }
                        else if (traspaso.EstadoTraspaso?.NombreEstado == "PENDIENTE")
                        {
                            row.DefaultCellStyle.BackColor = Color.LightYellow;
                        }
                    }
                }

                // Reordenar columnas para una mejor visualización
                dgvTraspasos.Columns["ProductoNombre"].DisplayIndex = 0;
                dgvTraspasos.Columns["CantidadMovimiento"].DisplayIndex = 1;
                dgvTraspasos.Columns["BodegaOrigenNombre"].DisplayIndex = 2;
                dgvTraspasos.Columns["BodegaDestinoNombre"].DisplayIndex = 3;
                dgvTraspasos.Columns["FechaSolicitud"].HeaderText = "Fecha Solicitud";
                dgvTraspasos.Columns["FechaSolicitud"].DisplayIndex = 4;
                dgvTraspasos.Columns["EstadoTraspasoNombre"].DisplayIndex = 5;
                dgvTraspasos.Columns["UsuarioSolicitaNombre"].DisplayIndex = 6;
                dgvTraspasos.Columns["UsuarioApruebaNombre"].DisplayIndex = 7;
                dgvTraspasos.Columns["FechaAprobacion"].HeaderText = "Fecha Aprobación";
                dgvTraspasos.Columns["FechaAprobacion"].DisplayIndex = 8;


                dgvTraspasos.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                lblMessage.Visible = false;
            }
            catch (ApplicationException ex)
            {
                lblMessage.Text = "Error al cargar traspasos: " + ex.Message;
                lblMessage.ForeColor = Color.Red;
                lblMessage.Visible = true;
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error inesperado al cargar traspasos: " + ex.Message;
                lblMessage.ForeColor = Color.Red;
                lblMessage.Visible = true;
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private void UpdateStockOrigenLabel()
        {
            lblStockOrigen.Text = "Stock: -"; // Reset
            if (cmbBodegaOrigen.SelectedValue == null || cmbProducto.SelectedValue == null)
            {
                return;
            }

            int idBodega = (int)cmbBodegaOrigen.SelectedValue;
            int idProducto = (int)cmbProducto.SelectedValue;

            try
            {
                InventarioBodega stock = _traspasosController.ObtenerStockActual(idBodega, idProducto);
                if (stock != null)
                {
                    lblStockOrigen.Text = $"Stock: {stock.Cantidad:N2}";
                }
                else
                {
                    lblStockOrigen.Text = "Stock: 0.00 (No existe)";
                }
            }
            catch (Exception ex)
            {
                lblStockOrigen.Text = "Error al cargar stock";
                Console.WriteLine($"Error al actualizar stock: {ex.Message}");
            }
        }

        private void ClearFields()
        {
            cmbBodegaOrigen.SelectedIndex = -1;
            cmbBodegaDestino.SelectedIndex = -1;
            cmbProducto.SelectedIndex = -1;
            txtCantidad.Text = string.Empty;
            txtDescripcion.Text = string.Empty;
            lblMessage.Visible = false;
            lblStockOrigen.Text = "Stock: -";
        }

        private void btnSolicitarTraspaso_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbBodegaOrigen.SelectedValue == null || cmbBodegaDestino.SelectedValue == null || cmbProducto.SelectedValue == null)
                {
                    throw new ArgumentException("Debe seleccionar bodega de origen, bodega de destino y un producto.");
                }

                int idBodegaOrigen = (int)cmbBodegaOrigen.SelectedValue;
                int idBodegaDestino = (int)cmbBodegaDestino.SelectedValue;
                int idProducto = (int)cmbProducto.SelectedValue;

                if (!decimal.TryParse(txtCantidad.Text.Trim(), out decimal cantidad) || cantidad <= 0)
                {
                    throw new ArgumentException("Ingrese una cantidad válida mayor que cero para el traspaso.");
                }

                string descripcion = txtDescripcion.Text.Trim();

                _traspasosController.SolicitarTraspaso(idBodegaOrigen, idBodegaDestino, idProducto, cantidad, _currentUserId, descripcion);

                lblMessage.Text = "Solicitud de traspaso enviada exitosamente.";
                lblMessage.ForeColor = Color.Green;
                lblMessage.Visible = true;
                LoadTraspasos();
                ClearFields();
            }
            catch (ArgumentException ex)
            {
                lblMessage.Text = ex.Message;
                lblMessage.ForeColor = Color.Red;
                lblMessage.Visible = true;
            }
            catch (InvalidOperationException ex)
            {
                lblMessage.Text = ex.Message;
                lblMessage.ForeColor = Color.Red;
                lblMessage.Visible = true;
            }
            catch (ApplicationException ex)
            {
                lblMessage.Text = "Error al solicitar traspaso: " + ex.Message;
                lblMessage.ForeColor = Color.Red;
                lblMessage.Visible = true;
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error inesperado al solicitar traspaso: " + ex.Message;
                lblMessage.ForeColor = Color.Red;
                lblMessage.Visible = true;
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private void dgvTraspasos_SelectionChanged(object sender, EventArgs e)
        {
            // Habilitar/deshabilitar botones de acción basados en la selección y el estado
            if (dgvTraspasos.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvTraspasos.SelectedRows[0];
                if (selectedRow.DataBoundItem is MovimientoEntreBodegas traspaso)
                {
                    // Obtener el nombre del estado (asumiendo que está en una columna llamada "EstadoTraspasoNombre")
                    string estado = selectedRow.Cells["EstadoTraspasoNombre"].Value?.ToString();

                    if (estado == "PENDIENTE")
                    {
                        btnAprobarTraspaso.Enabled = true;
                        btnRechazarTraspaso.Enabled = true;
                    }
                    else
                    {
                        btnAprobarTraspaso.Enabled = false;
                        btnRechazarTraspaso.Enabled = false;
                    }
                }
            }
            else
            {
                btnAprobarTraspaso.Enabled = false;
                btnRechazarTraspaso.Enabled = false;
            }
        }

        private void btnAprobarTraspaso_Click(object sender, EventArgs e)
        {
            if (dgvTraspasos.SelectedRows.Count == 0)
            {
                lblMessage.Text = "Seleccione un traspaso pendiente para aprobar.";
                lblMessage.ForeColor = Color.OrangeRed;
                lblMessage.Visible = true;
                return;
            }

            DataGridViewRow selectedRow = dgvTraspasos.SelectedRows[0];
            if (selectedRow.DataBoundItem is MovimientoEntreBodegas traspaso)
            {
                if (traspaso.EstadoTraspaso?.NombreEstado != "PENDIENTE")
                {
                    lblMessage.Text = "Solo se pueden aprobar traspasos pendientes.";
                    lblMessage.ForeColor = Color.OrangeRed;
                    lblMessage.Visible = true;
                    return;
                }

                DialogResult confirmResult = MessageBox.Show($"¿Está seguro que desea APROBAR el traspaso ID: {traspaso.IdTraspaso}?", "Confirmar Aprobación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirmResult == DialogResult.Yes)
                {
                    try
                    {
                        _traspasosController.AprobarTraspaso(traspaso.IdTraspaso, _currentUserId);
                        lblMessage.Text = $"Traspaso ID: {traspaso.IdTraspaso} aprobado exitosamente.";
                        lblMessage.ForeColor = Color.Green;
                        lblMessage.Visible = true;
                        LoadTraspasos();
                        ClearFields();
                    }
                    catch (ApplicationException ex)
                    {
                        lblMessage.Text = "Error al aprobar traspaso: " + ex.Message;
                        lblMessage.ForeColor = Color.Red;
                        lblMessage.Visible = true;
                    }
                    catch (Exception ex)
                    {
                        lblMessage.Text = "Error inesperado al aprobar traspaso: " + ex.Message;
                        lblMessage.ForeColor = Color.Red;
                        lblMessage.Visible = true;
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                }
            }
        }

        private void btnRechazarTraspaso_Click(object sender, EventArgs e)
        {
            if (dgvTraspasos.SelectedRows.Count == 0)
            {
                lblMessage.Text = "Seleccione un traspaso pendiente para rechazar.";
                lblMessage.ForeColor = Color.OrangeRed;
                lblMessage.Visible = true;
                return;
            }

            DataGridViewRow selectedRow = dgvTraspasos.SelectedRows[0];
            if (selectedRow.DataBoundItem is MovimientoEntreBodegas traspaso)
            {
                if (traspaso.EstadoTraspaso?.NombreEstado != "PENDIENTE")
                {
                    lblMessage.Text = "Solo se pueden rechazar traspasos pendientes.";
                    lblMessage.ForeColor = Color.OrangeRed;
                    lblMessage.Visible = true;
                    return;
                }

                // Solicitar motivo de rechazo
                string motivo = Prompt.ShowDialog("Ingrese el motivo del rechazo:", "Motivo de Rechazo");
                if (string.IsNullOrWhiteSpace(motivo))
                {
                    MessageBox.Show("El motivo de rechazo no puede estar vacío.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirmResult = MessageBox.Show($"¿Está seguro que desea RECHAZAR el traspaso ID: {traspaso.IdTraspaso}?\nMotivo: {motivo}", "Confirmar Rechazo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirmResult == DialogResult.Yes)
                {
                    try
                    {
                        _traspasosController.RechazarTraspaso(traspaso.IdTraspaso, _currentUserId, motivo);
                        lblMessage.Text = $"Traspaso ID: {traspaso.IdTraspaso} rechazado exitosamente.";
                        lblMessage.ForeColor = Color.Green;
                        lblMessage.Visible = true;
                        LoadTraspasos();
                        ClearFields();
                    }
                    catch (ApplicationException ex)
                    {
                        lblMessage.Text = "Error al rechazar traspaso: " + ex.Message;
                        lblMessage.ForeColor = Color.Red;
                        lblMessage.Visible = true;
                    }
                    catch (Exception ex)
                    {
                        lblMessage.Text = "Error inesperado al rechazar traspaso: " + ex.Message;
                        lblMessage.ForeColor = Color.Red;
                        lblMessage.Visible = true;
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                }
            }
        }
    }

    // Clase auxiliar para un cuadro de diálogo de entrada simple (si no tienes uno ya)
    public static class Prompt
    {
        public static string ShowDialog(string text, string caption)
        {
            Form prompt = new Form()
            {
                Width = 500,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = caption,
                StartPosition = FormStartPosition.CenterScreen
            };
            Label textLabel = new Label() { Left = 50, Top = 20, Width = 400, Text = text };
            TextBox textBox = new TextBox() { Left = 50, Top = 50, Width = 400 };
            Button confirmation = new Button() { Text = "Ok", Left = 350, Width = 100, Top = 80, DialogResult = DialogResult.OK };
            confirmation.Click += (sender, e) => { prompt.Close(); };
            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(textLabel);
            prompt.AcceptButton = confirmation;

            return prompt.ShowDialog() == DialogResult.OK ? textBox.Text : "";
        }
    }
}