namespace FormCRUDB
{
    partial class frmPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrincipal));
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnSesionFuera = new System.Windows.Forms.Button();
            this.btnCierre = new System.Windows.Forms.Button();
            this.btnBarista = new System.Windows.Forms.Button();
            this.btnInventarioProductos = new System.Windows.Forms.Button();
            this.btnVenta = new System.Windows.Forms.Button();
            this.lblLogoCafeteria = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblTituloForm = new System.Windows.Forms.Label();
            this.panelContenedor = new System.Windows.Forms.Panel();
            this.ptbLogoCafeteria = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panelContenedor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ptbLogoCafeteria)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(224)))), ((int)(((byte)(210)))));
            this.panel1.Controls.Add(this.btnSesionFuera);
            this.panel1.Controls.Add(this.btnCierre);
            this.panel1.Controls.Add(this.btnBarista);
            this.panel1.Controls.Add(this.btnInventarioProductos);
            this.panel1.Controls.Add(this.btnVenta);
            this.panel1.Controls.Add(this.lblLogoCafeteria);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(185, 480);
            this.panel1.TabIndex = 0;
            // 
            // btnSesionFuera
            // 
            this.btnSesionFuera.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSesionFuera.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(53)))), ((int)(((byte)(46)))));
            this.btnSesionFuera.FlatAppearance.BorderSize = 0;
            this.btnSesionFuera.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSesionFuera.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSesionFuera.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.btnSesionFuera.Location = new System.Drawing.Point(12, 425);
            this.btnSesionFuera.Name = "btnSesionFuera";
            this.btnSesionFuera.Size = new System.Drawing.Size(160, 38);
            this.btnSesionFuera.TabIndex = 4;
            this.btnSesionFuera.Text = "Cerrar Sesión";
            this.btnSesionFuera.UseVisualStyleBackColor = false;
            this.btnSesionFuera.Click += new System.EventHandler(this.btnSesionFuera_Click);
            // 
            // btnCierre
            // 
            this.btnCierre.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(224)))), ((int)(((byte)(210)))));
            this.btnCierre.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(185)))), ((int)(((byte)(166)))));
            this.btnCierre.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCierre.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCierre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(40)))), ((int)(((byte)(30)))));
            this.btnCierre.Location = new System.Drawing.Point(12, 226);
            this.btnCierre.Name = "btnCierre";
            this.btnCierre.Size = new System.Drawing.Size(160, 38);
            this.btnCierre.TabIndex = 3;
            this.btnCierre.Text = "Cierre de caja";
            this.btnCierre.UseVisualStyleBackColor = false;
            this.btnCierre.Click += new System.EventHandler(this.btnCierre_Click);
            // 
            // btnBarista
            // 
            this.btnBarista.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(224)))), ((int)(((byte)(210)))));
            this.btnBarista.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(185)))), ((int)(((byte)(166)))));
            this.btnBarista.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBarista.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnBarista.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(40)))), ((int)(((byte)(30)))));
            this.btnBarista.Location = new System.Drawing.Point(12, 179);
            this.btnBarista.Name = "btnBarista";
            this.btnBarista.Size = new System.Drawing.Size(160, 38);
            this.btnBarista.TabIndex = 2;
            this.btnBarista.Text = "Cocina (Barista)";
            this.btnBarista.UseVisualStyleBackColor = false;
            this.btnBarista.Click += new System.EventHandler(this.btnCocina_Click);
            // 
            // btnInventarioProductos
            // 
            this.btnInventarioProductos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(224)))), ((int)(((byte)(210)))));
            this.btnInventarioProductos.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(185)))), ((int)(((byte)(166)))));
            this.btnInventarioProductos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInventarioProductos.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnInventarioProductos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(40)))), ((int)(((byte)(30)))));
            this.btnInventarioProductos.Location = new System.Drawing.Point(12, 132);
            this.btnInventarioProductos.Name = "btnInventarioProductos";
            this.btnInventarioProductos.Size = new System.Drawing.Size(160, 38);
            this.btnInventarioProductos.TabIndex = 1;
            this.btnInventarioProductos.Text = "Inventario";
            this.btnInventarioProductos.UseVisualStyleBackColor = false;
            this.btnInventarioProductos.Click += new System.EventHandler(this.btnInventarioProductos_Click);
            // 
            // btnVenta
            // 
            this.btnVenta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(224)))), ((int)(((byte)(210)))));
            this.btnVenta.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(185)))), ((int)(((byte)(166)))));
            this.btnVenta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVenta.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnVenta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(40)))), ((int)(((byte)(30)))));
            this.btnVenta.Location = new System.Drawing.Point(12, 85);
            this.btnVenta.Name = "btnVenta";
            this.btnVenta.Size = new System.Drawing.Size(160, 38);
            this.btnVenta.TabIndex = 0;
            this.btnVenta.Text = "Ventas";
            this.btnVenta.UseVisualStyleBackColor = false;
            this.btnVenta.Click += new System.EventHandler(this.btnVenta_Click);
            // 
            // lblLogoCafeteria
            // 
            this.lblLogoCafeteria.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(40)))), ((int)(((byte)(30)))));
            this.lblLogoCafeteria.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLogoCafeteria.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Bold);
            this.lblLogoCafeteria.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.lblLogoCafeteria.Location = new System.Drawing.Point(0, 0);
            this.lblLogoCafeteria.Name = "lblLogoCafeteria";
            this.lblLogoCafeteria.Size = new System.Drawing.Size(185, 65);
            this.lblLogoCafeteria.TabIndex = 5;
            this.lblLogoCafeteria.Text = "CAFETERÍA";
            this.lblLogoCafeteria.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(40)))), ((int)(((byte)(30)))));
            this.panel2.Controls.Add(this.lblTituloForm);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(185, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(655, 65);
            this.panel2.TabIndex = 1;
            // 
            // lblTituloForm
            // 
            this.lblTituloForm.AutoSize = true;
            this.lblTituloForm.Font = new System.Drawing.Font("Georgia", 14F, System.Drawing.FontStyle.Bold);
            this.lblTituloForm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.lblTituloForm.Location = new System.Drawing.Point(22, 20);
            this.lblTituloForm.Name = "lblTituloForm";
            this.lblTituloForm.Size = new System.Drawing.Size(322, 23);
            this.lblTituloForm.TabIndex = 2;
            this.lblTituloForm.Text = "Sistema de Gestión de Cafetería";
            // 
            // panelContenedor
            // 
            this.panelContenedor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.panelContenedor.Controls.Add(this.ptbLogoCafeteria);
            this.panelContenedor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContenedor.Location = new System.Drawing.Point(185, 65);
            this.panelContenedor.Name = "panelContenedor";
            this.panelContenedor.Size = new System.Drawing.Size(655, 415);
            this.panelContenedor.TabIndex = 2;
            // 
            // ptbLogoCafeteria
            // 
            this.ptbLogoCafeteria.Image = ((System.Drawing.Image)(resources.GetObject("ptbLogoCafeteria.Image")));
            this.ptbLogoCafeteria.Location = new System.Drawing.Point(6, 3);
            this.ptbLogoCafeteria.Name = "ptbLogoCafeteria";
            this.ptbLogoCafeteria.Size = new System.Drawing.Size(637, 409);
            this.ptbLogoCafeteria.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ptbLogoCafeteria.TabIndex = 4;
            this.ptbLogoCafeteria.TabStop = false;
            // 
            // frmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.ClientSize = new System.Drawing.Size(840, 480);
            this.Controls.Add(this.panelContenedor);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "frmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema de Gestión de Cafetería";
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panelContenedor.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ptbLogoCafeteria)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblLogoCafeteria;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panelContenedor;
        private System.Windows.Forms.Label lblTituloForm;
        private System.Windows.Forms.Button btnVenta;
        private System.Windows.Forms.Button btnSesionFuera;
        private System.Windows.Forms.Button btnBarista;
        private System.Windows.Forms.Button btnInventarioProductos;
        private System.Windows.Forms.Button btnCierre;
        private System.Windows.Forms.PictureBox ptbLogoCafeteria;
    }
}