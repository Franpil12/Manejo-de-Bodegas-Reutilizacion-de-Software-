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
using ManejoBaseDeDatos_Bodegas.Vista.KardexManejo;

namespace ManejoBaseDeDatos_Bodegas.Vista
{
    public partial class KardexForm : Form
    {
        private readonly KardexController _kardexController;
        private int _currentUserId; // Necesitamos el ID del usuario logueado

        // Constructor que recibe el ID del usuario logueado
        public KardexForm(int currentUserId)
        {
            InitializeComponent();
            _kardexController = new KardexController();
            _currentUserId = currentUserId; // Asigna el ID del usuario actual
            this.Text = "Gestión de Inventario (Kardex)";
            LoadKardexMovimientos(); // Cargar el historial de movimientos

        }

        private void LoadKardexMovimientos()
        {
            try
            {
                List<Kardex> movimientos = _kardexController.ObtenerTodosLosMovimientos();
                dgvKardex.DataSource = movimientos
                .OrderByDescending(u => u.IdKardex)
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
        private void btnInicio_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            EditarKardex editarKardex = new EditarKardex();
            editarKardex.FormClosed += (s, args) => {
                this.Show();
                LoadKardexMovimientos(); 
            };
            editarKardex.Show();
            this.Hide();
        }
    }
}
