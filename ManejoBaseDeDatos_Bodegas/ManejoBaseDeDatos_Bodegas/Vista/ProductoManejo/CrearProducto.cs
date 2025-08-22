using ManejoBaseDeDatos_Bodegas.Controlador;
using ManejoBaseDeDatos_Bodegas.Modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Text.RegularExpressions;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ManejoBaseDeDatos_Bodegas.Vista.ProductoManejo
{
    public partial class CrearProducto : Form
    {
        private readonly ProductoController _productoController;
        private readonly InventarioBodegaController inventarioBodegaController;
        private int _selectedProductoId = 0; // Para almacenar el ID del producto seleccionado
        private int _currentUserId;

        public CrearProducto(int currentUserId)
        {
            InitializeComponent();
            _productoController = new ProductoController();
            inventarioBodegaController = new InventarioBodegaController();
            _currentUserId = currentUserId;
            this.Text = "Gestión de Productos"; // Título del formulario
            LoadEstadosProducto();
            LoadBodegas();
            LoadProductos();       // Cargar los productos al iniciar el formulario
            ClearFields();
        }

        private void LoadProductos()
        {
            try
            {
                List<InventarioBodega> inventario = inventarioBodegaController.ObtenerTodosInventarios();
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
                        i.Cantidad,
                        i.StockMinimo,
                        i.IdBodega,
                        Bodega = i.Bodega.Nombre
                    }).ToList();

                dgvProductos.Columns["IdInventarioBodega"].HeaderText = "ID Inventario";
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
                List<Bodega> bodega = inventarioBodegaController.ObtenerBodegas();
                cmbBodegas.DataSource = bodega;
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



        private void ClearFields()
        {
            txtSku.Text = string.Empty;
            txtNombre.Text = string.Empty;
            txtDescripcion.Text = string.Empty;
            txtUnidadMedida.Text = string.Empty;
            cmbEstado.SelectedIndex = -1;
            cmbBodegas.SelectedIndex = -1;
            nupCantidad.Value = 0;      // Establecer al valor mínimo (o 0)
            nupStockMinimo.Value = 0;   // Establecer al valor mínimo (o 0)
            _selectedProductoId = 0;      // Resetear ID seleccionado
            lblMessage.Visible = false;   // Limpiar mensajes
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            try
            {
                // Obtener campos de texto
                string sku = txtSku.Text.Trim();
                string nombre = txtNombre.Text.Trim();
                string descripcion = txtDescripcion.Text.Trim();
                string unidadMedida = txtUnidadMedida.Text.Trim();

                // ✅ Validar que unidad de medida solo tenga letras
                if (string.IsNullOrWhiteSpace(unidadMedida))
                    throw new ArgumentException("La unidad de medida no puede estar vacía.");
                if (!Regex.IsMatch(unidadMedida, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$"))
                    throw new ArgumentException("La unidad de medida solo puede contener letras.");

                // ✅ Validar ComboBoxes
                if (cmbEstado.SelectedValue == null || cmbEstado.SelectedIndex == -1)
                    throw new ArgumentException("Debe seleccionar un estado.");
                if (cmbBodegas.SelectedValue == null || cmbBodegas.SelectedIndex == -1)
                    throw new ArgumentException("Debe seleccionar una bodega.");

                int idEstado = Convert.ToInt32(cmbEstado.SelectedValue);
                int idBodega = Convert.ToInt32(cmbBodegas.SelectedValue);

                // NumericUpDown
                decimal cantidad = nupCantidad.Value;
                decimal stockMinimo = nupStockMinimo.Value;
                int idUsuario = _currentUserId;

                lblMessage.Text = "Paso 1";
                lblMessage.Visible = true;

                // Llamada al controlador para agregar el producto
                inventarioBodegaController.AgregarProducto(
                    sku,
                    nombre,
                    descripcion,
                    unidadMedida,
                    idEstado,
                    idBodega,
                    cantidad,
                    stockMinimo,
                    idUsuario
                );

                lblMessage.Text = "Producto creado exitosamente.";
                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Visible = true;

                LoadProductos(); // Recargar DataGridView
                ClearFields();   // Limpiar campos después de crear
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
                lblMessage.Text = "Error al crear producto: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Visible = true;
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error inesperado al crear producto: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Visible = true;
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
