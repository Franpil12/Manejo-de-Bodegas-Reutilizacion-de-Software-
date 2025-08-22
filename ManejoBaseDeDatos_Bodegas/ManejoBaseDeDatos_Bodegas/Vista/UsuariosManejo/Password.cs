using Google.Protobuf.WellKnownTypes;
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

namespace ManejoBaseDeDatos_Bodegas.Vista.UsuariosManejo
{
    public partial class Password : Form
    {
        private readonly UsuarioController _usuarioController;
        private int _selectedUserId = 0;

        public Password()
        {
            InitializeComponent();
            _usuarioController = new UsuarioController();
            this.Text = "Gestión de Usuarios";
            LoadUsuarios();
            ClearFields();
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

        private void ClearFields()
        {
            txtIdUsuario.Clear();
            txtNombreUsuario.Clear();
            txtPassword.Clear();
            _selectedUserId = 0;
            lblMessage.Visible = false;
        }


        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string newPassword = txtPassword.Text;
                if (string.IsNullOrWhiteSpace(newPassword))
                {
                    lblMessage.Text = "Ingrese una nueva contraseña.";
                    lblMessage.ForeColor = Color.Red;
                    lblMessage.Visible = true;
                    return;
                }
                _usuarioController.ActualizarContraseña(_selectedUserId, newPassword);
                lblMessage.Text = "Contraseña actualizado exitosamente.";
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
                txtPassword.Text = string.Empty;

            }
        }
    }
}
