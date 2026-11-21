using System;
using System.Drawing;
using System.Windows.Forms;

namespace FormCRUDB
{
    public partial class frmPrincipal : Form
    {
        private Form formularioActivo = null;

        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void AbrirFormularioHijo(Form formularioHijo, string titulo)
        {
            if (formularioActivo != null)
            {
                formularioActivo.Close();
            }

            formularioActivo = formularioHijo;
            formularioHijo.TopLevel = false;
            formularioHijo.FormBorderStyle = FormBorderStyle.None;
            formularioHijo.Dock = DockStyle.Fill;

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

            lblTituloForm.Text = "Sistema de Gestión de Cafetería";
        }

        // --- EVENTOS DE LOS BOTONES DEL MENÚ LATERAL ---

        private void btnVentas_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FormVentas(), "Punto de Venta - Registrador de Pedidos");
        }

        private void btnVenta_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FormVentas(), "Punto de Venta - Registrador de Pedidos");
        }

        private void btnInventario_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new Form1(), "Gestión de Productos e Inventario");
        }

        private void btnInventarioProductos_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new Form1(), "Gestión de Productos e Inventario");
        }

        private void btnCocina_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FormCocina(), "Cocina (Barista) - Pedidos Pendientes");
        }

        private void btnCierre_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new FormCierreCaja(), "Cierre de Caja y Gestión de Clientes");
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSesionFuera_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}