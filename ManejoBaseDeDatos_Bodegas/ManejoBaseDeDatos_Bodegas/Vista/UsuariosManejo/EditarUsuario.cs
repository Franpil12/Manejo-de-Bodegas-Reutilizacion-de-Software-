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

namespace ManejoBaseDeDatos_Bodegas.Vista.UsuariosManejo
{
    public partial class EditarUsuario : Form
    {
        private readonly UsuarioController _usuarioController;
        private int _selectedUserId = 0;

        public EditarUsuario()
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
            txtIdUsuario.Clear();
            txtNombreUsuario.Clear();
            txtPassword.Clear();
            txtNombreCompleto.Clear();
            txtEmail.Clear();
            cmbRol.SelectedIndex = -1;
            chkActivo.Checked = false;
            _selectedUserId = 0;
            lblMessage.Visible = false;
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                string nombreUsuario = txtNombreUsuario.Text.Trim();
                string nombreCompleto = txtNombreCompleto.Text.Trim();
                string email = txtEmail.Text.Trim();

                int idRol = (int)cmbRol.SelectedValue;
                bool activo = chkActivo.Checked;

                if (_selectedUserId == 0)
                {
                    lblMessage.Text = "Seleccione un usuario existente para actualizar o use el botón 'Crear'.";
                    lblMessage.ForeColor = Color.Red;
                    lblMessage.Visible = true;
                    return;
                }


                _usuarioController.ActualizarUsuario(_selectedUserId, nombreUsuario, nombreCompleto, email, idRol, activo);


                lblMessage.Text = "Usuario actualizado exitosamente.";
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
                lblMessage.Text = "Error al actualizar usuario: " + ex.Message;
                lblMessage.ForeColor = Color.Red;
                lblMessage.Visible = true;
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error inesperado al actualizar usuario: " + ex.Message;
                lblMessage.ForeColor = Color.Red;
                lblMessage.Visible = true;
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)

            {
                DataGridViewRow row = dgvUsuarios.Rows[e.RowIndex];

                _selectedUserId = (int)row.Cells["IdUsuario"].Value;
                txtIdUsuario.Text = _selectedUserId.ToString();
                txtNombreUsuario.Text = row.Cells["NombreUsuario"].Value.ToString();
                txtPassword.Text = row.Cells["PasswordHash"].Value.ToString();
                txtPassword.ReadOnly = true;
                txtNombreCompleto.Text = row.Cells["NombreCompleto"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                chkActivo.Checked = (bool)row.Cells["Activo"].Value;

                // Check for null before casting and setting the SelectedValue

                if (row.Cells["IdRol"].Value != null)
                {
                    int idRol = (int)row.Cells["IdRol"].Value;
                    // The SelectedValue property will find the correct item if the ComboBox is correctly configured
                    cmbRol.SelectedValue = idRol;
                }
                lblMessage.Visible = false;

            }
        }

        private void btnPassword_Click(object sender, EventArgs e)
        {
            Password passwordForm = new Password();
            passwordForm.FormClosed += (s, args) => {
                this.Show();
                LoadUsuarios(); 
            };
            passwordForm.Show();
            this.Hide();
        }
    }
}
