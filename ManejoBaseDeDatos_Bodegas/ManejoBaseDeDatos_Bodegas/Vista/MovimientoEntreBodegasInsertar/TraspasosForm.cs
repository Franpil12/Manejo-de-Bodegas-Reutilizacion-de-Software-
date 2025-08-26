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
        }

        private void LoadComboBoxes()
        {
            try
            {
                // Cargar las bodegas de origen y destino
                List<Bodega> bodegas = _traspasosController.ObtenerTodasLasBodegas();
                cmbBodegaOrigen.DataSource = new List<Bodega>(bodegas);
                cmbBodegaOrigen.DisplayMember = "Nombre";
                cmbBodegaOrigen.ValueMember = "IdBodega";

                cmbBodegaDestino.DataSource = new List<Bodega>(bodegas);
                cmbBodegaDestino.DisplayMember = "Nombre";
                cmbBodegaDestino.ValueMember = "IdBodega";

                // Suscribir el evento SelectedIndexChanged
                // Esto hará que el método CargarProductosPorBodega se ejecute cada vez que se seleccione una nueva bodega de origen
                cmbBodegaOrigen.SelectedIndexChanged += new EventHandler(cmbBodegaOrigen_SelectedIndexChanged);

                // Llamar a este método inicialmente para cargar los productos de la primera bodega seleccionada por defecto
                // Opcional: limpiar la selección inicial para que no se active el evento inmediatamente
                cmbBodegaOrigen.SelectedIndex = -1;

                // Asegúrate de que el ComboBox de productos esté vacío al inicio
                cmbProducto.DataSource = null;
                cmbProducto.Items.Clear();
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

        private void cmbBodegaOrigen_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarProductosPorBodega();
            UpdateStockOrigenLabel();
        }

        private void CargarProductosPorBodega()
        {
            try
            {
                // Obtener la bodega seleccionada
                if (cmbBodegaOrigen.SelectedItem is Bodega bodegaSeleccionada)
                {
                    int idBodega = bodegaSeleccionada.IdBodega;

                    // Llamar a un nuevo método en el controlador para obtener productos por bodega
                    List<Producto> productos = _traspasosController.ObtenerProductosPorBodega(idBodega);

                    // Cargar los productos en el ComboBox
                    cmbProducto.DataSource = productos;
                    cmbProducto.DisplayMember = "Nombre";
                    cmbProducto.ValueMember = "IdProducto";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los productos de la bodega seleccionada: " + ex.Message, "Error de Carga", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTraspasos()
        {
            try
            {
                List<MovimientoEntreBodegas> traspasos = _traspasosController.ObtenerTodosLosTraspasos();
                dgvTraspasos.DataSource = traspasos
                    .OrderByDescending(t => t.IdTraspaso)
                    .Select(t => new
                    {
                        t.IdTraspaso,
                        t.IdKardexSalida,
                        t.IdBodegaOrigen,
                        BodegaOrigen = t.BodegaOrigen != null ? t.BodegaOrigen.Nombre : "N/A",
                        t.IdKardexEntrada,
                        t.IdBodegaDestino,
                        BodegaDestino = t.BodegaDestino != null ? t.BodegaDestino.Nombre : "N/A",
                        t.IdUsuarioSolicita,
                        UsuarioSolicita = t.UsuarioSolicita.NombreUsuario,
                        t.IdUsuarioAprueba,
                        UsuarioAprueba = t.UsuarioAprueba != null ? t.UsuarioAprueba.NombreUsuario : "N/A",
                        FechaSolicitud = t.FechaSolicitud.ToString("yyyy-MM-dd HH:mm:ss"),
                        FechaAprobacion = t.FechaAprobacion.HasValue ? t.FechaAprobacion.Value.ToString("yyyy-MM-dd HH:mm:ss") : "N/A",
                        EstadoTraspasoNombre = t.EstadoTraspaso != null ? t.EstadoTraspaso.NombreEstado : "N/A"
                    })
                    .ToList();

                dgvTraspasos.Columns["IdTraspaso"].HeaderText = "ID Traspaso";
                dgvTraspasos.Columns["IdKardexSalida"].Visible = false;
                dgvTraspasos.Columns["IdBodegaOrigen"].Visible = false;
                dgvTraspasos.Columns["BodegaOrigen"].HeaderText = "Bodega Origen";
                dgvTraspasos.Columns["IdKardexEntrada"].Visible = false;
                dgvTraspasos.Columns["IdBodegaDestino"].Visible = false;
                dgvTraspasos.Columns["BodegaDestino"].HeaderText = "Bodega Destino";
                dgvTraspasos.Columns["IdUsuarioSolicita"].Visible = false;
                dgvTraspasos.Columns["UsuarioSolicita"].HeaderText = "Solicitado Por";
                dgvTraspasos.Columns["IdUsuarioAprueba"].Visible = false;
                dgvTraspasos.Columns["UsuarioAprueba"].HeaderText = "Aprobado Por";
                dgvTraspasos.Columns["FechaSolicitud"].HeaderText = "Fecha Solicitud";
                dgvTraspasos.Columns["FechaAprobacion"].HeaderText = "Fecha Aprobación";
                dgvTraspasos.Columns["EstadoTraspasoNombre"].HeaderText = "Estado";

                dgvTraspasos.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                lblMessage.Visible = false;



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
            lblStockOrigen.Text = "Stock: -"; // Reiniciar la etiqueta de stock
            nupCantidad.Enabled = false; // Deshabilitar el NUP por defecto

            if (cmbBodegaOrigen.SelectedValue == null || cmbProducto.SelectedValue == null)
            {
                return;
            }

            int idBodega = (int)cmbBodegaOrigen.SelectedValue;
            int idProducto = (int)cmbProducto.SelectedValue;

            try
            {
                InventarioBodega stock = _traspasosController.ObtenerStockActual(idBodega, idProducto);
                if (stock != null && stock.Cantidad > 0)
                {
                    lblStockOrigen.Text = $"Stock: {stock.Cantidad:N2}";

                    // Habilitar y configurar el NumericUpDown con los valores de stock
                    nupCantidad.Enabled = true;
                    nupCantidad.Minimum = 1; // La cantidad mínima a traspasar es 1
                    nupCantidad.Maximum = stock.Cantidad;
                    nupCantidad.Value = stock.Cantidad; // Establecer el valor inicial en 1
                }
                else
                {
                    lblStockOrigen.Text = "Stock: 0.00 (No existe)";

                    // Si no hay stock, el NumericUpDown debe estar deshabilitado
                    nupCantidad.Enabled = false;
                    nupCantidad.Value = 0;
                    nupCantidad.Maximum = 0;
                }
            }
            catch (Exception ex)
            {
                lblStockOrigen.Text = "Error al cargar stock";
                nupCantidad.Enabled = false;
                nupCantidad.Value = 0;
                Console.WriteLine($"Error al actualizar stock: {ex.Message}");
            }
        }

        private void ClearFields()
        {
            cmbBodegaOrigen.SelectedIndex = -1;
            cmbBodegaDestino.SelectedIndex = -1;
            cmbProducto.SelectedIndex = -1;
            nupCantidad.Value = nupCantidad.Minimum; // Establece el valor al mínimo configurado (por lo general, 1)
            nupCantidad.Enabled = false;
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

                if (!decimal.TryParse(nupCantidad.Text.Trim(), out decimal cantidad) || cantidad <= 0)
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

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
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