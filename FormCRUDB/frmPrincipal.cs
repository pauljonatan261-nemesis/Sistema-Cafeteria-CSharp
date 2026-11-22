using System;
using System.Drawing;
using System.Windows.Forms;

namespace FormCRUDB
{
    public partial class frmPrincipal : Form
    {
        private Form formularioActivo = null;
        private Button botonActivo = null;

        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void ResaltarBotonMenu(object senderBtn)
        {
            if (senderBtn != null && senderBtn is Button)
            {
                // Restaura el botón anterior al color beige latte
                if (botonActivo != null)
                {
                    botonActivo.BackColor = TemaCafeteria.LatteLateral;
                    botonActivo.ForeColor = TemaCafeteria.EspressoOscuro;
                }

                // Ilumina el botón actual en tono caramelo tostado
                botonActivo = (Button)senderBtn;
                botonActivo.BackColor = TemaCafeteria.CarameloActivo;
                botonActivo.ForeColor = TemaCafeteria.EspressoOscuro;
            }
        }

        private void AbrirFormularioHijo(Form formularioHijo, string titulo, object botonSender)
        {
            if (formularioActivo != null)
            {
                formularioActivo.Close();
            }

            ResaltarBotonMenu(botonSender);

            formularioActivo = formularioHijo;
            formularioHijo.TopLevel = false;
            formularioHijo.FormBorderStyle = FormBorderStyle.None;
            formularioHijo.Dock = DockStyle.Fill;

            // Aplica automáticamente toda la paleta café vintage al módulo hijo
            TemaCafeteria.AplicarTema(formularioHijo);

            panelContenedor.Controls.Add(formularioHijo);
            panelContenedor.Tag = formularioHijo;
            formularioHijo.BringToFront();
            formularioHijo.Show();

            lblTituloForm.Text = titulo;
        }

        public void MostrarPantallaInicio()
        {
            if (formularioActivo != null)
            {
                formularioActivo.Close();
                formularioActivo = null;
            }

            if (botonActivo != null)
            {
                botonActivo.BackColor = TemaCafeteria.LatteLateral;
                botonActivo = null;
            }

            lblTituloForm.Text = "Sistema de Gestión de Cafetería";
        }

        // --- EVENTOS DE LOS BOTONES DEL MENÚ LATERAL ---

        private void btnVenta_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FormVentas(), "Punto de Venta - Registrador de Pedidos", sender);
        }

        private void btnInventarioProductos_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new Form1(), "Gestión de Productos e Inventario", sender);
        }

        private void btnCocina_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FormCocina(), "Cocina (Barista) - Pedidos Pendientes", sender);
        }

        private void btnCierre_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FormCierreCaja(), "Cierre de Caja y Gestión de Clientes", sender);
        }

        private void btnSesionFuera_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}