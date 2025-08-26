using ManejoBaseDeDatos_Bodegas.Controlador;
using ManejoBaseDeDatos_Bodegas.Modelo;
using ManejoBaseDeDatos_Bodegas.Vista.ProductoManejo;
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
    public partial class ProductosForm : Form
    {
        private readonly ProductoController _productoController;
        private readonly InventarioBodegaController inventarioBodegaController;
        private int _selectedProductoId = 0; // Para almacenar el ID del producto seleccionado
        private int _currentUserId;
        public ProductosForm(int currentUserId)
        {
            InitializeComponent();
            _productoController = new ProductoController();
            inventarioBodegaController = new InventarioBodegaController();
            _currentUserId = currentUserId;
            this.Text = "Gestión de Productos"; // Título del formulario
            LoadProductos();       // Cargar los productos al iniciar el formulario 
        }

        private void LoadProductos()
        {
            try
            {
                List<InventarioBodega> inventario = inventarioBodegaController.ObtenerTodosInventarios();
                dgvProductos.DataSource = inventario
                    .OrderByDescending(i => i.IdInventarioBodega)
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

        private void btnInicio_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnPagCrear_Click(object sender, EventArgs e)
        {
            CrearProducto crearProducto = new CrearProducto(_currentUserId);
            crearProducto.FormClosed += (s, args) => {
                this.Show();
                LoadProductos(); 
            };
            crearProducto.Show();
            this.Hide();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            EditarProducto editarProducto = new EditarProducto(_currentUserId);
            editarProducto.FormClosed += (s, args) => {
                this.Show();
                LoadProductos(); 
            };
            editarProducto.Show();
            this.Hide();
        }
    }
}
