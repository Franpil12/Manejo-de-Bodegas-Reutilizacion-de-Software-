using ManejoBaseDeDatos_Bodegas.Controlador;
using ManejoBaseDeDatos_Bodegas.Modelo;
using ManejoBaseDeDatos_Bodegas.Vista;
using System;
using System.Windows.Forms;


namespace ManejoBaseDeDatos_Bodegas
{
    public partial class Login : Form
    {
        private readonly AuthController _authController;

        public Login()
        {
            InitializeComponent();
            _authController = new AuthController();
            lblLoginMessage.Text = "";
            lblLoginMessage.Visible = false;
            this.AcceptButton = btnLogin;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsernameLogin.Text;
            string password = txtPasswordLogin.Text;

            try
            {
                Usuario loggedInUser = _authController.Login(username, password);

                if (loggedInUser != null)
                {
                    // Login exitoso, ABRIR EL MAINFORM
                    MainForm mainForm = new MainForm(loggedInUser);
                    mainForm.FormClosed += (s, args) => this.Show();
                    mainForm.Show();
                    clearLoginFields();
                    this.Hide(); // Ocultar el formulario de login
                }
                else
                {
                    lblLoginMessage.Text = "Nombre de usuario o contraseña incorrectos.";
                    lblLoginMessage.Visible = true;
                }
            }
            catch (ArgumentException ex)
            {
                lblLoginMessage.Text = ex.Message;
                lblLoginMessage.Visible = true;
            }
            catch (ApplicationException ex)
            {
                lblLoginMessage.Text = ex.Message;
                lblLoginMessage.Visible = true;
            }
            catch (Exception ex)
            {
                lblLoginMessage.Text = "Ocurrió un error inesperado al intentar iniciar sesión.";
                lblLoginMessage.Visible = true;
                Console.WriteLine($"Error: {ex.Message}"); // Para depuración
            }
        }

        private void clearLoginFields()
        {
            txtUsernameLogin.Text = string.Empty;
            txtPasswordLogin.Text = string.Empty;
            lblLoginMessage.Visible = false;
        }

    }
}
