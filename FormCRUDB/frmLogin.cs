using System;
using System.Windows.Forms;

namespace FormCRUDB
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
            TemaCafeteria.AplicarTema(this);
            // Mantiene el encabezado superior en tono EspressoOscuro con letras crema
            panelHeader.BackColor = TemaCafeteria.EspressoOscuro;
            lblTituloLogin.ForeColor = TemaCafeteria.TextoCrema;
            lblSubtitulo.ForeColor = TemaCafeteria.CarameloActivo;
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Ingrese su usuario y contraseña.", "Campos requeridos",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsuario.Focus();
                return;
            }

            try
            {
                if (UsuarioDAL.ValidarLogin(usuario, password))
                {
                    txtPassword.Clear();
                    frmPrincipal principal = new frmPrincipal();

                    // Cuando frmPrincipal se cierre por btnSesionFuera, reaparece frmLogin limpio
                    principal.FormClosed += (s, args) =>
                    {
                        if (!SesionActual.EstaAutenticado && !this.IsDisposed)
                        {
                            txtUsuario.Clear();
                            txtPassword.Clear();
                            this.Show();
                            txtUsuario.Focus();
                        }
                    };

                    this.Hide();
                    principal.Show();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos, o cuenta inactiva.",
                                    "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión con SQL Server:\n" + ex.Message,
                                "Error del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chkMostrarPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkMostrarPassword.Checked;
        }

        private void btnCancelarSalir_Click(object sender, EventArgs e)
        {
            SesionActual.CerrarSesion();
            Application.Exit();
        }
    }
}