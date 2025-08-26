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
using ManejoBaseDeDatos_Bodegas.Vista;
using ManejoBaseDeDatos_Bodegas.Controlador;
using ManejoBaseDeDatos_Bodegas.Vista.Reportes;
using ManejoBaseDeDatos_Bodegas.Vista.MovimientoEntreBodegasInsertar;

namespace ManejoBaseDeDatos_Bodegas.Vista
{
    public partial class MainForm : Form
    {
        private Usuario _loggedInUser; // Almacena la información del usuario loggeado
        private AuthController _authController;
        // Constructor que recibe el objeto Usuario después del login exitoso
        public MainForm(Usuario user)
        {
            InitializeComponent();
            _loggedInUser = user;
            _authController = new AuthController();
            InitializeDashboard(); // Llama a un método para configurar el dashboard
            this.FormClosing += MainForm_FormClosing;
        }

        private void InitializeDashboard()
        {
            // 1. Mostrar información del usuario
            lblWelcomeMessage.Text = $"¡Bienvenido, {_loggedInUser.NombreCompleto}!";
            lblUserRole.Text = $"Rol: {_loggedInUser.Rol.NombreRol}";

            // 2. Configurar la navegación dinámica basada en el rol
            ConfigureNavigation(_loggedInUser.Rol.NombreRol);
        }

        private void ConfigureNavigation(string roleName)
        {
            // Limpiar cualquier control existente en el panel de navegación (por si se llama más de una vez)
            pnlNavigation.Controls.Clear();

            // Aquí definimos las opciones de menú y las acciones asociadas
            // Puedes cargar esto desde una configuración externa o una base de datos más adelante.
            Dictionary<string, Action> menuOptions = new Dictionary<string, Action>();

            switch (roleName)
            {
                case "Administrador":
                    menuOptions.Add("Gestionar Bodegas", OpenBodegasForm);
                    menuOptions.Add("Gestionar Productos", OpenProductsForm);
                    menuOptions.Add("Gestionar Usuarios", OpenUsersForm); // Nueva opción para el admin
                    menuOptions.Add("Ver Kardex", OpenKardexForm);
                    menuOptions.Add("Registros", OpenReportsForm);
                    menuOptions.Add("Traspasos entre Bodegas", OpenTransfersForm);
                    menuOptions.Add("Aceptar/Rechazar Traspasos", TranseferAcept);
                    break;
                case "Almacenero":
                    menuOptions.Add("Gestión de Inventario", OpenInventoryManagementForm);
                    menuOptions.Add("Traspasos entre Bodegas", OpenTransfersForm);
                    menuOptions.Add("Ver Mis Bodegas", OpenMyWarehousesForm);
                    break;
                case "Supervisor":
                    menuOptions.Add("Ver Reportes", OpenReportsForm);
                    menuOptions.Add("Auditoría de Movimientos", OpenAuditForm);
                    menuOptions.Add("Traspasos entre Bodegas", OpenTransfersForm);
                    break;
                default:
                    // En caso de un rol no reconocido o por defecto
                    pnlNavigation.Controls.Add(new Label()
                    {
                        Text = "Acceso limitado. Contacte al administrador.",
                        AutoSize = true,
                        Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic)
                    });
                    break;
            }

            // Crear botones para cada opción de menú y añadirlos al FlowLayoutPanel
            foreach (var option in menuOptions)
            {
                Button btn = new Button();
                btn.Text = option.Key; // Texto del botón
                btn.Tag = option.Value; // Almacenamos la acción (método) a ejecutar
                btn.Width = pnlNavigation.Width - 20; // Ajustar ancho para dejar un pequeño margen
                btn.Height = 40;
                btn.Margin = new Padding(5); // Espaciado entre botones
                btn.Click += NavigationButton_Click; // Asignar el mismo manejador de eventos
                pnlNavigation.Controls.Add(btn); // Añadir el botón al FlowLayoutPanel
            }
        }

        // Manejador genérico para los clics de los botones de navegación
        private void NavigationButton_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;
            if (clickedButton != null && clickedButton.Tag is Action action)
            {
                action.Invoke(); // Ejecutar la acción (método) asociada al botón
            }
        }

        private void OpenBodegasForm()
        {
            Bodegas bodegas = new Bodegas();
            bodegas.FormClosed += (s, args) => this.Show(); // Mostrar MainForm al cerrar Bodegas
            bodegas.Show();
            this.Hide(); 
        }

        private void OpenProductsForm()
        {
            ProductosForm productosForm = new ProductosForm(_loggedInUser.IdUsuario);
            productosForm.FormClosed += (s, args) => this.Show();
            productosForm.Show();
            this.Hide(); 
        }

        private void OpenUsersForm()
        {
            UsuariosForm usuariosForm = new UsuariosForm();

            // Suscribirse al evento FormClosed del formulario hijo
            usuariosForm.FormClosed += (s, args) => this.Show();

            usuariosForm.Show();
            this.Hide();
        }

        private void OpenKardexForm()
        {
            // Primero, asegúrate de que _loggedInUser no sea nulo y tenga un IdUsuario válido.
            if (_loggedInUser == null || _loggedInUser.IdUsuario <= 0)
            {
                MessageBox.Show("No se pudo obtener la información del usuario logueado. Por favor, reinicie la aplicación.", "Error de Sesión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
           
            KardexForm kardexForm = new KardexForm(_loggedInUser.IdUsuario);
            kardexForm.FormClosed += (s, args) => this.Show(); 
            kardexForm.Show(); 
            this.Hide(); 
        }

        private void OpenReportsForm()
        {
            ReportesForm reportesForm = new ReportesForm();
            reportesForm.FormClosed += (s, args) => this.Show(); // Mostrar MainForm al cerrar Reportes
            reportesForm.Show();
            this.Hide();
        }

        private void OpenInventoryManagementForm()
        {
            if (_loggedInUser == null || _loggedInUser.IdUsuario <= 0)
            {
                MessageBox.Show("No se pudo obtener la información del usuario logueado. Por favor, reinicie la aplicación.", "Error de Sesión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // MessageBox.Show("Abriendo formulario de Traspasos entre Bodegas...", "Módulo: Traspasos", MessageBoxButtons.OK, MessageBoxIcon.Information);
            TraspasosForm traspasosForm = new TraspasosForm(_loggedInUser.IdUsuario);
            traspasosForm.Show(); // O ShowDialog()
            this.Hide(); // Opcional
        }

        private void OpenTransfersForm()
        {
            if (_loggedInUser == null || _loggedInUser.IdUsuario <= 0)
            {
                MessageBox.Show("No se pudo obtener la información del usuario logueado. Por favor, reinicie la aplicación.", "Error de Sesión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            TraspasosForm traspasosForm = new TraspasosForm(_loggedInUser.IdUsuario);
            traspasosForm.FormClosed += (s, args) => this.Show(); // Mostrar MainForm al cerrar Traspasos
            traspasosForm.Show(); // O ShowDialog()
            this.Hide(); // Opcional
        }

        private void TranseferAcept()
        {
            AceptarRechazar aceptarRechazarForm = new AceptarRechazar(_loggedInUser.IdUsuario);
            aceptarRechazarForm.FormClosed += (s, args) => this.Show(); // Mostrar MainForm al cerrar AceptarRechazar
            aceptarRechazarForm.Show(); // O ShowDialog()
            this.Hide(); // Opcional
        }

        private void OpenMyWarehousesForm()
        {
            MessageBox.Show("Abriendo formulario de Mis Bodegas (para Almacenero)...", "Módulo: Mis Bodegas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void OpenAuditForm()
        {
            MessageBox.Show("Abriendo formulario de Auditoría del Sistema...", "Módulo: Auditoría", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // --- Cierre de Sesión ---
        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Opcional: Manejar el cierre del formulario principal
        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Si el usuario cierra el MainForm directamente, aseguramos que la aplicación termine
            // o que el formulario de Login se muestre si no hay otras ventanas abiertas.
            if (Application.OpenForms.Count == 0)
            {
                Application.Exit();
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Preguntar al usuario si realmente quiere salir
            DialogResult result = MessageBox.Show(
                "¿Estás seguro que quieres cerrar sesión y salir?",
                "Cerrar Sesión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Registrar el logout en el log del sistema
                _authController.Logout(_loggedInUser);
                e.Cancel = false; // Permite cerrar la ventana
            }
            else
            {
                e.Cancel = true; // Cancela el cierre del formulario
            }
        }
    }
}
