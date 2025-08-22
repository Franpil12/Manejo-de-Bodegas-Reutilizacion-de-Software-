using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ManejoBaseDeDatos_Bodegas.Controlador;
using ManejoBaseDeDatos_Bodegas.Modelo;
using ManejoBaseDeDatos_Bodegas.Vista.UsuariosManejo;
using ManejoBaseDeDatos_Bodegas.Vista;

namespace ManejoBaseDeDatos_Bodegas.Vista
{
    public partial class UsuariosForm : Form
    {
        private readonly UsuarioController _usuarioController;
        private int _selectedUserId = 0; // Para almacenar el ID del usuario seleccionado


        public UsuariosForm()
        {
            InitializeComponent();
            _usuarioController = new UsuarioController();
            this.Text = "Gestión de Usuarios"; // Cargar los roles antes de cargar usuarios
            LoadUsuarios();  // Cargar los usuarios al iniciar el formulario   // Limpiar campos y establecer estado inicial
        }

        private void LoadUsuarios()
        {
            try
            {
                List<Usuario> usuarios = _usuarioController.ObtenerTodosLosUsuarios();
                dgvUsuarios.DataSource = usuarios
                    .Select(u => new
                    {
                        u.IdUsuario,
                        u.NombreUsuario,
                        u.NombreCompleto,
                        u.Email,
                        u.Activo,
                        u.IdRol,
                        u.PasswordHash,
                        Rol = u.Rol.NombreRol
                    })
                    .ToList();

                // Configurar las columnas del DataGridView
                dgvUsuarios.Columns["IdUsuario"].HeaderText = "ID";
                dgvUsuarios.Columns["NombreUsuario"].HeaderText = "Usuario";
                dgvUsuarios.Columns["NombreCompleto"].HeaderText = "Nombre Completo";
                dgvUsuarios.Columns["Email"].HeaderText = "Email";
                dgvUsuarios.Columns["Activo"].HeaderText = "Activo";
                dgvUsuarios.Columns["IdRol"].Visible = false;      // Ocultar ID del rol
                dgvUsuarios.Columns["PasswordHash"].Visible = false; // Ocultar hash de 
                dgvUsuarios.Columns["Rol"].HeaderText = "Rol";

                dgvUsuarios.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                lblMessage.Visible = false;
            }
            catch (ApplicationException ex)
            {
                lblMessage.Text = "Error al cargar usuarios: " + ex.Message;
                lblMessage.ForeColor = Color.Red;
                lblMessage.Visible = true;
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error inesperado al cargar usuarios: " + ex.Message;
                lblMessage.ForeColor = Color.Red;
                lblMessage.Visible = true;
                Console.WriteLine($"Error: {ex.Message}");
            }
        }


        // Evento click del botón "Nuevo"
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            CrearUsuario crearUsuarioForm = new CrearUsuario();
            crearUsuarioForm.FormClosed += (s, args) => {
                this.Show();
                LoadUsuarios(); 
            };
            crearUsuarioForm.Show();
            this.Hide();
        }


        private void btnEditar_Click(object sender, EventArgs e)
        {
            EditarUsuario editarUsuario = new EditarUsuario();
            editarUsuario.FormClosed += (s, args) => {
                this.Show();
                LoadUsuarios(); 
            };
            editarUsuario.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
    }
}
