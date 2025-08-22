using ManejoBaseDeDatos_Bodegas.Controlador;
using ManejoBaseDeDatos_Bodegas.Modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ManejoBaseDeDatos_Bodegas.Vista.ProductoManejo
{
    public partial class EditarProducto : Form
    {

        private readonly ProductoController _productoController;
        private readonly InventarioBodegaController inventarioBodegaController;
        private int _selectedProductoId = 0; // Para almacenar el ID del producto seleccionado
        private int _currentUserId;

        public EditarProducto(int currentUserId)
        {
            InitializeComponent();
            _productoController = new ProductoController();
            inventarioBodegaController = new InventarioBodegaController();
            _currentUserId = currentUserId;
            this.Text = "Gestión de Productos";
            cmbBodegas.SelectedIndexChanged += cmbBodegas_SelectedIndexChanged;
            LoadEstadosProducto();
            LoadBodegas();
            LoadProductos();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvProductos.CurrentRow == null)
                {
                    lblMessage.Text = "Por favor, seleccione un producto para editar.";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    lblMessage.Visible = true;
                    return;
                }

                // Obtener IDs directamente desde la fila seleccionada
                int idProducto = (int)dgvProductos.CurrentRow.Cells["IdProducto"].Value;
                int idBodegaProductoSeleccionado = (int)dgvProductos.CurrentRow.Cells["IdBodega"].Value;
                int idInventario = (int)dgvProductos.CurrentRow.Cells["IdInventarioBodega"].Value;

                // Obtener datos de los campos
                string sku = txtSku.Text.Trim();
                string nombre = txtNombre.Text.Trim();
                string descripcion = txtDescripcion.Text.Trim();
                string unidadMedida = txtUnidadMedida.Text.Trim();

                // ✅ Validar unidad de medida solo letras
                if (string.IsNullOrWhiteSpace(unidadMedida))
                    throw new ArgumentException("La unidad de medida no puede estar vacía.");
                if (!Regex.IsMatch(unidadMedida, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$"))
                    throw new ArgumentException("La unidad de medida solo puede contener letras.");

                // ✅ Validar ComboBox de estado
                if (cmbEstado.SelectedValue == null || cmbEstado.SelectedIndex == -1)
                    throw new ArgumentException("Debe seleccionar un estado.");

                int idEstado = Convert.ToInt32(cmbEstado.SelectedValue);

                decimal cantidadAntigua = (decimal)dgvProductos.CurrentRow.Cells["Cantidad"].Value;
                decimal cantidad = nupCantidad.Value;
                decimal stockMinimo = nupStockMinimo.Value;
                int idUsuario = _currentUserId;

                // Llamada al controlador para editar producto
                inventarioBodegaController.EditarProducto(
                    idInventario,
                    idProducto,
                    sku,
                    nombre,
                    descripcion,
                    unidadMedida,
                    idEstado,
                    idBodegaProductoSeleccionado, // ID de la bodega del producto seleccionado
                    cantidad,
                    cantidadAntigua,
                    stockMinimo,
                    idUsuario
                );

                lblMessage.Text = "Producto actualizado exitosamente.";
                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Visible = true;

                // Recargar productos, manteniendo el filtro de la bodega activa
                LoadProductos((int)cmbBodegas.SelectedValue);
                ClearFields();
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
                lblMessage.Text = "Error al editar producto: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Visible = true;
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error inesperado al editar producto: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Visible = true;
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private void LoadProductos(int? idBodega = null)
        {
            try
            {
                List<InventarioBodega> inventario = inventarioBodegaController.ObtenerTodosInventarios();

                // Si se proporciona un idBodega, filtra la lista
                if (idBodega.HasValue)
                {
                    inventario = inventario.Where(i => i.IdBodega == idBodega.Value).ToList();
                }

                dgvProductos.DataSource = inventario
                    .Select(i => new
                    {
                        i.IdInventarioBodega,
                        i.IdProducto,
                        i.Producto.Sku,
                        i.Producto.Nombre,
                        i.Producto.Descripcion,
                        i.Producto.UnidadMedida,
                        Estado = i.Producto.Estado.NombreEstado,
                        IdEstado = i.Producto.Estado.IdEstado,
                        i.Cantidad,
                        i.StockMinimo,
                        i.IdBodega,
                        Bodega = i.Bodega.Nombre
                    }).ToList();

                // Configuración de las columnas (esto solo necesitas hacerlo una vez, si las columnas no cambian)
                dgvProductos.Columns["IdInventarioBodega"].HeaderText = "Id";
                dgvProductos.Columns["IdProducto"].Visible = false;
                dgvProductos.Columns["IdBodega"].Visible = false;
                dgvProductos.Columns["Sku"].HeaderText = "SKU";
                dgvProductos.Columns["Nombre"].HeaderText = "Nombre del Producto";
                dgvProductos.Columns["Descripcion"].HeaderText = "Descripción";
                dgvProductos.Columns["Estado"].HeaderText = "Estado del Producto";
                dgvProductos.Columns["UnidadMedida"].HeaderText = "Unidad de Medida";
                dgvProductos.Columns["Cantidad"].HeaderText = "Cantidad en Stock";
                dgvProductos.Columns["StockMinimo"].HeaderText = "Stock Mínimo";
                dgvProductos.Columns["Bodega"].HeaderText = "Bodega";
                dgvProductos.Columns["IdEstado"].Visible = false;
            }
            catch (ApplicationException ex)
            {
                lblMessage.Text = "Error al cargar productos: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Visible = true;
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error inesperado al cargar productos: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Visible = true;
                Console.WriteLine($"Error: {ex.Message}"); // Para depuración
            }
        }

        private void cmbBodegas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBodegas.SelectedValue != null) // Asegúrate de que haya un valor seleccionado
            {
                // Convertimos el SelectedValue a int. Si no es un int, esto podría fallar,
                // pero con ValueMember="IdBodega", debería ser int.
                int idBodegaSeleccionada = (int)cmbBodegas.SelectedValue;

                // Si el ID de la bodega seleccionada es 0 (o el valor que uses para "Todas las Bodegas")
                if (idBodegaSeleccionada == 0)
                {
                    LoadProductos(); // Llama a LoadProductos sin argumentos para cargar todo
                    gbUno.Enabled = false;
                    ClearFields(); // Limpia los campos de edición
                }
                else
                {
                    ClearFields(); // Limpia los campos de edición
                    LoadProductos(idBodegaSeleccionada);
                    gbUno.Enabled = true;// Llama a LoadProductos con el ID de la bodega específica
                }
            }
            else
            {
                LoadProductos();
                gbUno.Enabled = false;
            }
        }

        private void LoadEstadosProducto()
        {
            try
            {
                List<EstadoProducto> estados = _productoController.ObtenerTodosLosEstadosProducto();
                cmbEstado.DataSource = estados;
                cmbEstado.DisplayMember = "NombreEstado"; // Propiedad a mostrar en el ComboBox
                cmbEstado.ValueMember = "IdEstado";       // Valor que se usará internamente (ID)
            }
            catch (ApplicationException ex)
            {
                MessageBox.Show("Error al cargar estados de producto: " + ex.Message, "Error de Carga", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado al cargar estados de producto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private void LoadBodegas()
        {
            try
            {
                List<Bodega> bodegas = inventarioBodegaController.ObtenerBodegas();
                // Agrega una opción "Todas las Bodegas" al inicio
                bodegas.Insert(0, new Bodega { IdBodega = 0, Nombre = "Todas las Bodegas" }); // Asume que IdBodega 0 no existe para una bodega real
                cmbBodegas.DataSource = bodegas;
                cmbBodegas.DisplayMember = "NombreBodega";
                cmbBodegas.ValueMember = "IdBodega";
            }
            catch (ApplicationException ex)
            {
                MessageBox.Show("Error al cargar estados de producto: " + ex.Message, "Error de Carga", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado al cargar estados de producto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (gbUno.Enabled && e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProductos.Rows[e.RowIndex];

                // Llenar los TextBox y ComboBox con los datos de la fila seleccionada
                // ... (todo tu código para llenar txtId, txtSku, cmbEstado, etc.) ...
                txtId.Text = row.Cells["IdProducto"].Value?.ToString();
                txtSku.Text = row.Cells["Sku"].Value?.ToString();
                txtNombre.Text = row.Cells["Nombre"].Value?.ToString();
                txtDescripcion.Text = row.Cells["Descripcion"].Value?.ToString();
                txtUnidadMedida.Text = row.Cells["UnidadMedida"].Value?.ToString();

                if (row.Cells["Cantidad"].Value != null && decimal.TryParse(row.Cells["Cantidad"].Value.ToString(), out decimal cantidad))
                {
                    nupCantidad.Value = cantidad;
                }
                else
                {
                    nupCantidad.Value = 0; // O el valor mínimo que desees si no hay valor válido
                }

                // Para nupStockMinimo (si también lo cambiaste de txtStockMinimo a NumericUpDown)
                if (row.Cells["StockMinimo"].Value != null && decimal.TryParse(row.Cells["StockMinimo"].Value.ToString(), out decimal stockMinimo))
                {
                    nupStockMinimo.Value = stockMinimo; // Asume que tienes un control llamado nupStockMinimo
                }
                else
                {
                    nupStockMinimo.Value = 0; // O el valor mínimo que desees
                }

                if (row.Cells["IdEstado"].Value != null)
                {
                    cmbEstado.SelectedValue = Convert.ToInt32(row.Cells["IdEstado"].Value);
                }
                else
                {
                    cmbEstado.SelectedIndex = -1;
                }
            }
            else if (gbUno.Enabled == false)
            {
                // Opcional: Si el GroupBox está deshabilitado, puedes limpiar los campos
                // LimpiarCamposEdicion();
            }
        }

        private void ClearFields()
        {
            txtId.Text = string.Empty;
            txtSku.Text = string.Empty;
            txtNombre.Text = string.Empty;
            txtDescripcion.Text = string.Empty;
            txtUnidadMedida.Text = string.Empty;
            cmbEstado.SelectedIndex = -1;
            nupCantidad.Value = 0; // Establecer al valor mínimo (o 0)
            nupStockMinimo.Value = 0; // Establecer al valor mínimo (o 0)
            _selectedProductoId = 0;      // Resetear ID seleccionado
            lblMessage.Visible = false;   // Limpiar mensajes
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
