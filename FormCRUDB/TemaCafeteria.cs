using System;
using System.Drawing;
using System.Windows.Forms;

namespace FormCRUDB
{
    public static class TemaCafeteria
    {
        // Paleta Vintage Cafetería
        public static readonly Color CremaFondo = Color.FromArgb(244, 239, 230);      // #F4EFE6
        public static readonly Color CremaTarjeta = Color.FromArgb(250, 247, 242);    // #FAF7F2
        public static readonly Color LatteLateral = Color.FromArgb(234, 224, 210);    // #EAE0D2
        public static readonly Color CarameloActivo = Color.FromArgb(223, 199, 167);  // #DFC7A7
        public static readonly Color EspressoOscuro = Color.FromArgb(59, 40, 30);     // #3B281E
        public static readonly Color CafeTostado = Color.FromArgb(78, 54, 41);        // #4E3629
        public static readonly Color CanelaBorde = Color.FromArgb(200, 185, 166);     // #C8B9A6
        public static readonly Color TerracotaAlerta = Color.FromArgb(142, 53, 46);   // #8E352E
        public static readonly Color TextoCrema = Color.FromArgb(248, 245, 240);      // #F8F5F0

        /// <summary>
        /// Aplica recursivamente el tema café vintage a un formulario y todos sus controles.
        /// </summary>
        public static void AplicarTema(Control contenedor)
        {
            if (contenedor is Form)
            {
                contenedor.BackColor = CremaFondo;
                contenedor.ForeColor = EspressoOscuro;
            }

            foreach (Control ctrl in contenedor.Controls)
            {
                EstilizarControl(ctrl);

                if (ctrl.HasChildren)
                {
                    AplicarTema(ctrl);
                }
            }
        }

        private static void EstilizarControl(Control ctrl)
        {
            if (ctrl is Panel || ctrl is GroupBox)
            {
                // Mantiene contraste sutil para paneles internos
                if (ctrl.BackColor != LatteLateral && ctrl.BackColor != EspressoOscuro)
                {
                    ctrl.BackColor = CremaFondo;
                }
                ctrl.ForeColor = EspressoOscuro;
            }
            else if (ctrl is Label)
            {
                // Si el label está dentro de una barra oscura, usa texto claro; si no, marrón espresso
                if (ctrl.Parent != null && ctrl.Parent.BackColor == EspressoOscuro)
                {
                    ctrl.ForeColor = TextoCrema;
                }
                else
                {
                    ctrl.ForeColor = EspressoOscuro;
                }
            }
            else if (ctrl is Button)
            {
                Button btn = (Button)ctrl;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = CanelaBorde;
                btn.Cursor = Cursors.Hand;

                string nombre = (btn.Name + " " + btn.Text).ToLower();

                if (nombre.Contains("eliminar") || nombre.Contains("cancelar") || nombre.Contains("cerrar") || nombre.Contains("sesion"))
                {
                    btn.BackColor = TerracotaAlerta;
                    btn.ForeColor = TextoCrema;
                    btn.FlatAppearance.BorderColor = TerracotaAlerta;
                }
                else if (nombre.Contains("guardar") || nombre.Contains("registrar") || nombre.Contains("cobrar") || nombre.Contains("pagar") || nombre.Contains("entregado"))
                {
                    btn.BackColor = EspressoOscuro;
                    btn.ForeColor = TextoCrema;
                    btn.FlatAppearance.BorderColor = EspressoOscuro;
                }
                else
                {
                    btn.BackColor = CafeTostado;
                    btn.ForeColor = TextoCrema;
                    btn.FlatAppearance.BorderColor = EspressoOscuro;
                }
            }
            else if (ctrl is TextBox || ctrl is NumericUpDown)
            {
                ctrl.BackColor = CremaTarjeta;
                ctrl.ForeColor = EspressoOscuro;
            }
            else if (ctrl is ComboBox)
            {
                ComboBox cmb = (ComboBox)ctrl;
                cmb.BackColor = CremaTarjeta;
                cmb.ForeColor = EspressoOscuro;
                cmb.FlatStyle = FlatStyle.Flat;
            }
            else if (ctrl is DataGridView)
            {
                DataGridView dgv = (DataGridView)ctrl;
                dgv.BackgroundColor = CremaTarjeta;
                dgv.BorderStyle = BorderStyle.FixedSingle;
                dgv.GridColor = CanelaBorde;
                dgv.EnableHeadersVisualStyles = false;

                dgv.ColumnHeadersDefaultCellStyle.BackColor = EspressoOscuro;
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = TextoCrema;
                dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

                dgv.DefaultCellStyle.BackColor = CremaTarjeta;
                dgv.DefaultCellStyle.ForeColor = EspressoOscuro;
                dgv.DefaultCellStyle.SelectionBackColor = CarameloActivo;
                dgv.DefaultCellStyle.SelectionForeColor = EspressoOscuro;

                dgv.AlternatingRowsDefaultCellStyle.BackColor = CremaFondo;
                dgv.RowHeadersDefaultCellStyle.BackColor = LatteLateral;
                dgv.RowHeadersDefaultCellStyle.ForeColor = EspressoOscuro;
            }
        }
    }
}