using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FormCRUDB
{
    public partial class frmBienvenida : Form
    {
        public frmBienvenida()
        {
            //Se aplica el tema al incio de la aplicación, antes de que se muestre la pantalla de bienvenida
            InitializeComponent();
            TemaCafeteria.AplicarTema(this);
        }

private void timerCarga_Tick(object sender, EventArgs e)
        {
            if (progressBar1.Value < 100)
            {
                progressBar1.Value += 2;
                lblPorcentaje.Text = progressBar1.Value + "%";

                if (progressBar1.Value == 20)
                {
                    lblEstado.Text = "Conectando con SQL Server...";
                }
                else if (progressBar1.Value == 50)
                {
                    lblEstado.Text = "Verificando stock e inventario...";
                }
                else if (progressBar1.Value == 80)
                {
                    lblEstado.Text = "Iniciando módulo de seguridad...";
                }
            }
            else
            {
                timerCarga.Stop();

                frmLogin login = new frmLogin();
                // Garantiza que al cerrar frmLogin se cierre frmBienvenida y no queden procesos ocultos
                login.FormClosed += (s, args) => this.Close();
                login.Show();

                this.Hide();
            }
        }

        private void frmBienvenida_Load(object sender, EventArgs e)
        {
            timerCarga.Start();
        }
    }

}


  
