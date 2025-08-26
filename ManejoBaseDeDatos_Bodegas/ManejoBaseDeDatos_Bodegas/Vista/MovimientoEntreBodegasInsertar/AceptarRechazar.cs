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

namespace ManejoBaseDeDatos_Bodegas.Vista.MovimientoEntreBodegasInsertar
{
    public partial class AceptarRechazar : Form
    {
        private readonly TraspasosController _traspasosController;
        private int _currentUserId; // ID del usuario logueado
        public AceptarRechazar(int currentUserId)
        {
            InitializeComponent();
            _traspasosController = new TraspasosController();
            _currentUserId = currentUserId;
            this.Text = "Gestión de Traspasos entre Bodegas";
            cmbTipos.SelectedIndexChanged += new EventHandler(cmbTipos_SelectedIndexChanged);


            LoadComboBoxes();
            LoadTraspasos();
            ClearFields();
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

                // Llamar a un nuevo método en el controlador para obtener productos por bodega
                List<Producto> productos = _traspasosController.ObtenerTodosLosProductos();

                // Cargar los productos en el ComboBox
                cmbProducto.DataSource = productos;
                cmbProducto.DisplayMember = "Nombre";
                cmbProducto.ValueMember = "IdProducto";

                List<EstadoTraspaso> estados = _traspasosController.ObtenerTodosLosEstadosTraspaso();

                cmbTipos.DataSource = new List<EstadoTraspaso>(estados);
                cmbTipos.DisplayMember = "NombreEstado";
                cmbTipos.ValueMember = "IdEstadoTraspaso";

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
                        EstadoTraspasoNombre = t.EstadoTraspaso != null ? t.EstadoTraspaso.NombreEstado : "N/A",
                        IdProducto = t.KardexSalida != null ? t.KardexSalida.Producto.IdProducto : (t.KardexEntrada != null ? t.KardexEntrada.Producto.IdProducto : 0),
                        Nombre = t.KardexSalida != null ? t.KardexSalida.Producto.Nombre : (t.KardexEntrada != null ? t.KardexEntrada.Producto.Nombre : "N/A"),
                        Cantidad = t.KardexSalida != null ? t.KardexSalida.Cantidad : (t.KardexEntrada != null ? t.KardexEntrada.Cantidad : 0)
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
                dgvTraspasos.Columns["IdProducto"].HeaderText = "ID Producto";
                dgvTraspasos.Columns["Nombre"].HeaderText = "Producto";
                dgvTraspasos.Columns["Cantidad"].HeaderText = "Cantidad";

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

        private void ClearFields()
        {
            cmbBodegaOrigen.SelectedIndex = -1;
            cmbBodegaDestino.SelectedIndex = -1;
            cmbProducto.SelectedIndex = -1;
            cmbTipos.SelectedIndex = -1;
            nupCantidad.Value = nupCantidad.Minimum; // Establece el valor al mínimo configurado (por lo general, 1)
            nupCantidad.Enabled = false;
            lblMessage.Visible = false;
            gpBox.Enabled = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            // Verificar si se ha seleccionado una fila
            if (dgvTraspasos.SelectedRows.Count == 0)
            {
                lblMessage.Text = "Seleccione un traspaso pendiente para aprobar.";
                lblMessage.ForeColor = Color.OrangeRed;
                lblMessage.Visible = true;
                return;
            }

            // Obtener la fila seleccionada
            DataGridViewRow selectedRow = dgvTraspasos.SelectedRows[0];

            try
            {
                // Obtener el ID del traspaso y el estado directamente de las celdas de la fila
                int idTraspaso = Convert.ToInt32(selectedRow.Cells["IdTraspaso"].Value);
                string estadoTraspaso = selectedRow.Cells["EstadoTraspasoNombre"].Value.ToString();
                int idbodegaDestino = Convert.ToInt32(selectedRow.Cells["IdBodegaDestino"].Value);
                int idProducto = Convert.ToInt32(selectedRow.Cells["IdProducto"].Value);
                decimal cantidad = Convert.ToDecimal(selectedRow.Cells["Cantidad"].Value);

                // Verificar si el estado es "PENDIENTE"
                if (estadoTraspaso.ToUpper() != "PENDIENTE")
                {
                    lblMessage.Text = "Solo se pueden aprobar traspasos pendientes.";
                    lblMessage.ForeColor = Color.OrangeRed;
                    lblMessage.Visible = true;
                    return;
                }

                // Confirmación
                DialogResult confirmResult = MessageBox.Show(
                    $"¿Está seguro que desea APROBAR el traspaso ID: {idTraspaso}?",
                    "Confirmar Aprobación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirmResult == DialogResult.Yes)
                {
                    // Aprobar el traspaso
                    _traspasosController.AprobarTraspaso(idTraspaso, _currentUserId, idbodegaDestino, idProducto, cantidad);

                    // Mostrar mensaje de éxito
                    lblMessage.Text = $"Traspaso ID: {idTraspaso} aprobado exitosamente.";
                    lblMessage.ForeColor = Color.Green;
                    lblMessage.Visible = true;

                    // Recargar datos
                    LoadTraspasos();
                    ClearFields();
                }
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
        private void cmbTipos_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Obtiene el valor (IdEstadoTraspaso) del elemento seleccionado.
            // Usamos el operador as para evitar un error si no hay un valor.
            if (cmbTipos.SelectedValue is int idEstado)
            {
                // El GroupBox se habilita solo si el IdEstadoTraspaso es 1
                gpBox.Enabled = (idEstado == 1);
            }
            else
            {
                // Si no hay nada seleccionado, deshabilita el GroupBox
                gpBox.Enabled = false;
            }

            // Lógica para filtrar el DataGridView
            FiltrarTraspasos();
        }

        private void FiltrarTraspasos()
        {
            // Verifica si hay un elemento seleccionado en el ComboBox
            if (cmbTipos.SelectedValue != null)
            {
                try
                {
                    // Obtiene el ID del estado seleccionado
                    int idEstadoSeleccionado = (int)cmbTipos.SelectedValue;

                    // Obtiene todos los traspasos
                    List<MovimientoEntreBodegas> todosLosTraspasos = _traspasosController.ObtenerTodosLosTraspasos();

                    // Filtra los traspasos por el estado seleccionado
                    var traspasosFiltrados = todosLosTraspasos
                        .Where(t => t.EstadoTraspaso.IdEstadoTraspaso == idEstadoSeleccionado)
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
                            EstadoTraspasoNombre = t.EstadoTraspaso != null ? t.EstadoTraspaso.NombreEstado : "N/A",
                            IdProducto = t.KardexSalida != null ? t.KardexSalida.Producto.IdProducto : (t.KardexEntrada != null ? t.KardexEntrada.Producto.IdProducto : 0),
                            Nombre = t.KardexSalida != null ? t.KardexSalida.Producto.Nombre : (t.KardexEntrada != null ? t.KardexEntrada.Producto.Nombre : "N/A"),
                            Cantidad = t.KardexSalida != null ? t.KardexSalida.Cantidad : (t.KardexEntrada != null ? t.KardexEntrada.Cantidad : 0)
                        })
                        .ToList();

                    // Asigna la lista filtrada al DataGridView
                    dgvTraspasos.DataSource = traspasosFiltrados;
                    lblMessage.Visible = false;
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Error al filtrar los traspasos: " + ex.Message;
                    lblMessage.ForeColor = Color.Red;
                    lblMessage.Visible = true;
                }
            }
            else
            {
                // Si no hay nada seleccionado, muestra todos los traspasos nuevamente
                LoadTraspasos();
            }
        }

        private void dgvTraspasos_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (cmbTipos.SelectedValue == null || (int)cmbTipos.SelectedValue != 1)
            {
                return;
            }

            if (e.RowIndex >= 0)
            {
                // Obtiene la fila en la que se hizo clic
                DataGridViewRow fila = dgvTraspasos.Rows[e.RowIndex];

                if (fila.Cells["IdBodegaOrigen"].Value != DBNull.Value)
                {
                    cmbBodegaOrigen.SelectedValue = Convert.ToInt32(fila.Cells["IdBodegaOrigen"].Value);
                }
                else
                {
                    cmbBodegaOrigen.SelectedIndex = -1; // No hay bodega origen
                }

                // Llenar cmbBodegaDestino
                if (fila.Cells["IdBodegaDestino"].Value != DBNull.Value)
                {
                    cmbBodegaDestino.SelectedValue = Convert.ToInt32(fila.Cells["IdBodegaDestino"].Value);
                }
                else
                {
                    cmbBodegaDestino.SelectedIndex = -1; // No hay bodega destino
                }

                // Llenar cmbProducto (ComboBox de Producto)
                if (fila.Cells["Nombre"].Value != DBNull.Value)
                {
                    string nombreProducto = fila.Cells["Nombre"].Value.ToString();
                    // Utiliza FindStringExact para encontrar la posición del producto por su nombre
                    int index = cmbProducto.FindStringExact(nombreProducto);
                    if (index != -1)
                    {
                        cmbProducto.SelectedIndex = index;
                    }
                    else
                    {
                        cmbProducto.SelectedIndex = -1; // No se encontró el producto
                    }
                }
                else
                {
                    cmbProducto.SelectedIndex = -1;
                }

                // Llenar nupCantidad (NumericUpDown de Cantidad)
                if (fila.Cells["Cantidad"].Value != DBNull.Value)
                {
                    // Si es un NumericUpDown, usa Value.
                    nupCantidad.Value = Convert.ToDecimal(fila.Cells["Cantidad"].Value);
                }
                else
                {
                    // Opcional: poner el valor a 0 o un valor por defecto
                    nupCantidad.Value = 0;
                }
            }
        }

        private void btnRechazar_Click(object sender, EventArgs e)
        {
            // Verificar si se ha seleccionado una fila
            if (dgvTraspasos.SelectedRows.Count == 0)
            {
                lblMessage.Text = "Seleccione un traspaso pendiente para rechazar.";
                lblMessage.ForeColor = Color.OrangeRed;
                lblMessage.Visible = true;
                return;
            }

            // Obtener la fila seleccionada
            DataGridViewRow selectedRow = dgvTraspasos.SelectedRows[0];

            try
            {
                // Obtener el ID del traspaso y el estado directamente de las celdas
                int idTraspaso = Convert.ToInt32(selectedRow.Cells["IdTraspaso"].Value);
                string estadoTraspaso = selectedRow.Cells["EstadoTraspasoNombre"].Value.ToString();

                // Verificar si el estado es "PENDIENTE"
                if (estadoTraspaso.ToUpper() != "PENDIENTE")
                {
                    lblMessage.Text = "Solo se pueden rechazar traspasos pendientes.";
                    lblMessage.ForeColor = Color.OrangeRed;
                    lblMessage.Visible = true;
                    return;
                }

                // Pedir motivo de rechazo
                string motivo = Prompt.ShowDialog("Ingrese el motivo del rechazo:", "Motivo de Rechazo");
                if (string.IsNullOrWhiteSpace(motivo))
                {
                    MessageBox.Show(
                        "El motivo de rechazo no puede estar vacío.",
                        "Advertencia",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // Confirmación
                DialogResult confirmResult = MessageBox.Show(
                    $"¿Está seguro que desea RECHAZAR el traspaso ID: {idTraspaso}?\nMotivo: {motivo}",
                    "Confirmar Rechazo",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirmResult == DialogResult.Yes)
                {
                    // Rechazar el traspaso usando la información de las celdas
                    _traspasosController.RechazarTraspaso(idTraspaso, _currentUserId, motivo);

                    // Mostrar mensaje de éxito
                    lblMessage.Text = $"Traspaso ID: {idTraspaso} rechazado exitosamente.";
                    lblMessage.ForeColor = Color.Green;
                    lblMessage.Visible = true;

                    // Recargar datos
                    LoadTraspasos();
                    ClearFields();
                }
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
