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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnVenta = new System.Windows.Forms.Button();
            this.btnInventarioProductos = new System.Windows.Forms.Button();
            this.btnBarista = new System.Windows.Forms.Button();
            this.btnCierre = new System.Windows.Forms.Button();
            this.btnSesionFuera = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblTituloForm = new System.Windows.Forms.Label();
            this.panelContenedor = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1 (Menú lateral fijo a la izquierda)
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.panel1.Controls.Add(this.btnSesionFuera);
            this.panel1.Controls.Add(this.btnCierre);
            this.panel1.Controls.Add(this.btnBarista);
            this.panel1.Controls.Add(this.btnInventarioProductos);
            this.panel1.Controls.Add(this.btnVenta);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(165, 450);
            this.panel1.TabIndex = 0;
            // 
            // btnVenta
            // 
            this.btnVenta.BackColor = System.Drawing.Color.Transparent;
            this.btnVenta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVenta.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnVenta.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnVenta.Location = new System.Drawing.Point(12, 20);
            this.btnVenta.Name = "btnVenta";
            this.btnVenta.Size = new System.Drawing.Size(140, 35);
            this.btnVenta.TabIndex = 0;
            this.btnVenta.Text = "Ventas";
            this.btnVenta.UseVisualStyleBackColor = false;
            this.btnVenta.Click += new System.EventHandler(this.btnVenta_Click);
            // 
            // btnInventarioProductos
            // 
            this.btnInventarioProductos.BackColor = System.Drawing.Color.Transparent;
            this.btnInventarioProductos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInventarioProductos.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnInventarioProductos.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnInventarioProductos.Location = new System.Drawing.Point(12, 65);
            this.btnInventarioProductos.Name = "btnInventarioProductos";
            this.btnInventarioProductos.Size = new System.Drawing.Size(140, 35);
            this.btnInventarioProductos.TabIndex = 1;
            this.btnInventarioProductos.Text = "Inventario";
            this.btnInventarioProductos.UseVisualStyleBackColor = false;
            this.btnInventarioProductos.Click += new System.EventHandler(this.btnInventarioProductos_Click);
            // 
            // btnBarista
            // 
            this.btnBarista.BackColor = System.Drawing.Color.Transparent;
            this.btnBarista.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBarista.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnBarista.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnBarista.Location = new System.Drawing.Point(12, 110);
            this.btnBarista.Name = "btnBarista";
            this.btnBarista.Size = new System.Drawing.Size(140, 35);
            this.btnBarista.TabIndex = 2;
            this.btnBarista.Text = "Cocina (Barista)";
            this.btnBarista.UseVisualStyleBackColor = false;
            this.btnBarista.Click += new System.EventHandler(this.btnCocina_Click);
            // 
            // btnCierre
            // 
            this.btnCierre.BackColor = System.Drawing.Color.Transparent;
            this.btnCierre.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCierre.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCierre.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnCierre.Location = new System.Drawing.Point(12, 155);
            this.btnCierre.Name = "btnCierre";
            this.btnCierre.Size = new System.Drawing.Size(140, 35);
            this.btnCierre.TabIndex = 3;
            this.btnCierre.Text = "Cierre de caja";
            this.btnCierre.UseVisualStyleBackColor = false;
            this.btnCierre.Click += new System.EventHandler(this.btnCierre_Click);
            // 
            // btnSesionFuera
            // 
            this.btnSesionFuera.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSesionFuera.BackColor = System.Drawing.Color.Transparent;
            this.btnSesionFuera.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSesionFuera.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSesionFuera.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnSesionFuera.Location = new System.Drawing.Point(12, 395);
            this.btnSesionFuera.Name = "btnSesionFuera";
            this.btnSesionFuera.Size = new System.Drawing.Size(140, 35);
            this.btnSesionFuera.TabIndex = 4;
            this.btnSesionFuera.Text = "Cerrar Sesión";
            this.btnSesionFuera.UseVisualStyleBackColor = false;
            this.btnSesionFuera.Click += new System.EventHandler(this.btnSesionFuera_Click);
            // 
            // panel2 (Barra superior fija arriba)
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(49)))), ((int)(((byte)(54)))));
            this.panel2.Controls.Add(this.lblTituloForm);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(246)))), ((int)(((byte)(247)))));
            this.panel2.Location = new System.Drawing.Point(165, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(635, 65);
            this.panel2.TabIndex = 1;
            // 
            // lblTituloForm
            // 
            this.lblTituloForm.AutoSize = true;
            this.lblTituloForm.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTituloForm.ForeColor = System.Drawing.Color.White;
            this.lblTituloForm.Location = new System.Drawing.Point(20, 20);
            this.lblTituloForm.Name = "lblTituloForm";
            this.lblTituloForm.Size = new System.Drawing.Size(296, 25);
            this.lblTituloForm.TabIndex = 2;
            this.lblTituloForm.Text = "Sistema de Gestión de Cafetería";
            // 
            // panelContenedor (Área libre exclusiva para los formularios hijos)
            // 
            this.panelContenedor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(244)))), ((int)(((byte)(249)))));
            this.panelContenedor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContenedor.Location = new System.Drawing.Point(165, 65);
            this.panelContenedor.Name = "panelContenedor";
            this.panelContenedor.Size = new System.Drawing.Size(635, 385);
            this.panelContenedor.TabIndex = 2;
            // 
            // frmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panelContenedor);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "frmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema de Gestión de Cafetería";
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panelContenedor;
        private System.Windows.Forms.Button btnVentas;
        private System.Windows.Forms.Button btnCerrarSesion;
        private System.Windows.Forms.Button btnCocina;
        private System.Windows.Forms.Button btnInventario;
        private System.Windows.Forms.Button btnCierre;
        private System.Windows.Forms.Label lblTituloForm;
        private System.Windows.Forms.Button btnVenta;
        private System.Windows.Forms.Button btnSesionFuera;
        private System.Windows.Forms.Button btnBarista;
        private System.Windows.Forms.Button btnInventarioProductos;
    }
}