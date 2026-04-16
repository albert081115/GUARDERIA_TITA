namespace GUARDERIA_TITA
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlMenuLateral = new System.Windows.Forms.Panel();
            this.pnlContenedorMaster = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnEmergencia = new System.Windows.Forms.Button();
            this.btnNinos = new System.Windows.Forms.Button();
            this.btnPagos = new System.Windows.Forms.Button();
            this.btnRegistro = new System.Windows.Forms.Button();
            this.btnInicio = new System.Windows.Forms.Button();
            this.pnlMenuLateral.SuspendLayout();
            this.pnlContenedorMaster.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlMenuLateral
            // 
            this.pnlMenuLateral.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(30)))), ((int)(((byte)(68)))));
            this.pnlMenuLateral.Controls.Add(this.btnEmergencia);
            this.pnlMenuLateral.Controls.Add(this.btnNinos);
            this.pnlMenuLateral.Controls.Add(this.btnPagos);
            this.pnlMenuLateral.Controls.Add(this.btnRegistro);
            this.pnlMenuLateral.Controls.Add(this.btnInicio);
            this.pnlMenuLateral.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMenuLateral.Location = new System.Drawing.Point(0, 0);
            this.pnlMenuLateral.Name = "pnlMenuLateral";
            this.pnlMenuLateral.Size = new System.Drawing.Size(250, 772);
            this.pnlMenuLateral.TabIndex = 0;
            // 
            // pnlContenedorMaster
            // 
            this.pnlContenedorMaster.BackColor = System.Drawing.Color.White;
            this.pnlContenedorMaster.Controls.Add(this.pictureBox1);
            this.pnlContenedorMaster.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenedorMaster.Location = new System.Drawing.Point(250, 0);
            this.pnlContenedorMaster.Name = "pnlContenedorMaster";
            this.pnlContenedorMaster.Size = new System.Drawing.Size(914, 772);
            this.pnlContenedorMaster.TabIndex = 1;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = global::GUARDERIA_TITA.Properties.Resources.Captura_de_pantalla_2026_02_26_083350_removebg_preview;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(914, 772);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // btnEmergencia
            // 
            this.btnEmergencia.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnEmergencia.FlatAppearance.BorderSize = 0;
            this.btnEmergencia.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnEmergencia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEmergencia.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEmergencia.ForeColor = System.Drawing.Color.White;
            this.btnEmergencia.Image = global::GUARDERIA_TITA.Properties.Resources.llamada_de_emergencia;
            this.btnEmergencia.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEmergencia.Location = new System.Drawing.Point(0, 200);
            this.btnEmergencia.Name = "btnEmergencia";
            this.btnEmergencia.Padding = new System.Windows.Forms.Padding(50, 0, 0, 0);
            this.btnEmergencia.Size = new System.Drawing.Size(250, 50);
            this.btnEmergencia.TabIndex = 4;
            this.btnEmergencia.Text = " DIRECCTORIO";
            this.btnEmergencia.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnEmergencia.UseVisualStyleBackColor = true;
            // 
            // btnNinos
            // 
            this.btnNinos.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNinos.FlatAppearance.BorderSize = 0;
            this.btnNinos.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnNinos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNinos.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNinos.ForeColor = System.Drawing.Color.White;
            this.btnNinos.Image = global::GUARDERIA_TITA.Properties.Resources.ninos;
            this.btnNinos.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNinos.Location = new System.Drawing.Point(0, 150);
            this.btnNinos.Name = "btnNinos";
            this.btnNinos.Padding = new System.Windows.Forms.Padding(50, 0, 0, 0);
            this.btnNinos.Size = new System.Drawing.Size(250, 50);
            this.btnNinos.TabIndex = 3;
            this.btnNinos.Text = " NIÑOS";
            this.btnNinos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNinos.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNinos.UseVisualStyleBackColor = true;
            // 
            // btnPagos
            // 
            this.btnPagos.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnPagos.FlatAppearance.BorderSize = 0;
            this.btnPagos.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnPagos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPagos.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPagos.ForeColor = System.Drawing.Color.White;
            this.btnPagos.Image = global::GUARDERIA_TITA.Properties.Resources.ahorrar_dinero;
            this.btnPagos.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPagos.Location = new System.Drawing.Point(0, 100);
            this.btnPagos.Name = "btnPagos";
            this.btnPagos.Padding = new System.Windows.Forms.Padding(50, 0, 0, 0);
            this.btnPagos.Size = new System.Drawing.Size(250, 50);
            this.btnPagos.TabIndex = 2;
            this.btnPagos.Text = " PAGOS";
            this.btnPagos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPagos.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnPagos.UseVisualStyleBackColor = true;
            // 
            // btnRegistro
            // 
            this.btnRegistro.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnRegistro.FlatAppearance.BorderSize = 0;
            this.btnRegistro.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnRegistro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistro.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegistro.ForeColor = System.Drawing.Color.White;
            this.btnRegistro.Image = global::GUARDERIA_TITA.Properties.Resources.agregar_usuario;
            this.btnRegistro.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRegistro.Location = new System.Drawing.Point(0, 50);
            this.btnRegistro.Name = "btnRegistro";
            this.btnRegistro.Padding = new System.Windows.Forms.Padding(50, 0, 0, 0);
            this.btnRegistro.Size = new System.Drawing.Size(250, 50);
            this.btnRegistro.TabIndex = 1;
            this.btnRegistro.Text = " REGISTRO";
            this.btnRegistro.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRegistro.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnRegistro.UseVisualStyleBackColor = true;
            // 
            // btnInicio
            // 
            this.btnInicio.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnInicio.FlatAppearance.BorderSize = 0;
            this.btnInicio.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnInicio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInicio.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInicio.ForeColor = System.Drawing.Color.White;
            this.btnInicio.Image = global::GUARDERIA_TITA.Properties.Resources.casa;
            this.btnInicio.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInicio.Location = new System.Drawing.Point(0, 0);
            this.btnInicio.Name = "btnInicio";
            this.btnInicio.Padding = new System.Windows.Forms.Padding(50, 0, 0, 0);
            this.btnInicio.Size = new System.Drawing.Size(250, 50);
            this.btnInicio.TabIndex = 0;
            this.btnInicio.Text = " INICIO";
            this.btnInicio.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInicio.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnInicio.UseVisualStyleBackColor = true;
            this.btnInicio.Click += new System.EventHandler(this.btnInicio_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ClientSize = new System.Drawing.Size(1164, 772);
            this.Controls.Add(this.pnlContenedorMaster);
            this.Controls.Add(this.pnlMenuLateral);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "LA CAS DE TITA";
            this.pnlMenuLateral.ResumeLayout(false);
            this.pnlContenedorMaster.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMenuLateral;
        private System.Windows.Forms.Panel pnlContenedorMaster;
        private System.Windows.Forms.Button btnInicio;
        private System.Windows.Forms.Button btnEmergencia;
        private System.Windows.Forms.Button btnNinos;
        private System.Windows.Forms.Button btnPagos;
        private System.Windows.Forms.Button btnRegistro;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

