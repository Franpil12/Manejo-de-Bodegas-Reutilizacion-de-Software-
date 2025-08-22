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
using System.Text.RegularExpressions;

namespace ManejoBaseDeDatos_Bodegas.Vista.UsuariosManejo
{
    public partial class CrearUsuario : Form
    {
        private readonly UsuarioController _usuarioController;
        private int _selectedUserId = 0;
        public CrearUsuario()
        {
            InitializeComponent();
            _usuarioController = new UsuarioController();
            this.Text = "Gestión de Usuarios";
            LoadRoles();     // Cargar los roles antes de cargar usuarios
            LoadUsuarios();  // Cargar los usuarios al iniciar el formulario
            ClearFields();   // Limpiar campos y establecer estado inicial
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

        private void LoadRoles()
        {
            try
            {
                List<Rol> roles = _usuarioController.ObtenerTodosLosRoles();
                cmbRol.DataSource = roles;
                cmbRol.DisplayMember = "NombreRol";
                cmbRol.ValueMember = "IdRol";
            }
            catch (ApplicationException ex)
            {
                MessageBox.Show("Error al cargar roles: " + ex.Message, "Error de Carga", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado al cargar roles: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private void ClearFields()
        {
            txtNombreUsuario.Text = string.Empty;
            txtPassword.Text = string.Empty; // Limpiar campo de contraseña
            txtNombreCompleto.Text = string.Empty;
            txtEmail.Text = string.Empty;
            cmbRol.SelectedIndex = -1; // Deseleccionar
            chkActivo.Checked = true;  // Por defecto activo
            _selectedUserId = 0;       // Resetear ID
            lblMessage.Visible = false;          // Limpiar mensajes
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            try
            {
                // Obtener campos de texto
                string nombreUsuario = txtNombreUsuario.Text.Trim();
                string password = txtPassword.Text.Trim(); // Contraseña
                string nombreCompleto = txtNombreCompleto.Text.Trim();
                string email = txtEmail.Text.Trim();

                // ✅ Validar campos vacíos
                if (string.IsNullOrWhiteSpace(nombreUsuario))
                    throw new ArgumentException("El nombre de usuario no puede estar vacío.");
                if (string.IsNullOrWhiteSpace(password))
                    throw new ArgumentException("La contraseña no puede estar vacía.");
                if (string.IsNullOrWhiteSpace(nombreCompleto))
                    throw new ArgumentException("El nombre completo no puede estar vacío.");
                if (string.IsNullOrWhiteSpace(email))
                    throw new ArgumentException("El email no puede estar vacío.");

                // ✅ Validar formato de email
                if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                    throw new ArgumentException("El email no tiene un formato válido (ejemplo: hola@empresa.com).");

                // ✅ Validar ComboBox de rol
                if (cmbRol.SelectedValue == null || cmbRol.SelectedIndex == -1)
                    throw new ArgumentException("Debe seleccionar un rol.");

                int idRol = Convert.ToInt32(cmbRol.SelectedValue);
                bool activo = chkActivo.Checked;

                // Llamada al controlador para agregar usuario
                _usuarioController.AgregarUsuario(nombreUsuario, password, nombreCompleto, email, idRol, activo);

                lblMessage.Text = "Usuario creado exitosamente.";
                lblMessage.ForeColor = Color.Green;
                lblMessage.Visible = true;

                LoadUsuarios();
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
                lblMessage.Text = "Error al crear usuario: " + ex.Message;
                lblMessage.ForeColor = Color.Red;
                lblMessage.Visible = true;
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error inesperado al crear usuario: " + ex.Message;
                lblMessage.ForeColor = Color.Red;
                lblMessage.Visible = true;
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
