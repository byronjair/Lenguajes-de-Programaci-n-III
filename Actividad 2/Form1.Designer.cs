namespace Actividad_2
{
    partial class FrmMenu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMenu));
            this.LblTitulo = new System.Windows.Forms.Label();
            this.btnSaludo = new System.Windows.Forms.Button();
            this.btnDatos = new System.Windows.Forms.Button();
            this.btnOperaciones = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.picUniversidad = new System.Windows.Forms.PictureBox();
            this.picIngenieria = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picUniversidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIngenieria)).BeginInit();
            this.SuspendLayout();
            // 
            // LblTitulo
            // 
            this.LblTitulo.AutoSize = true;
            this.LblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblTitulo.Location = new System.Drawing.Point(304, 25);
            this.LblTitulo.Name = "LblTitulo";
            this.LblTitulo.Size = new System.Drawing.Size(192, 25);
            this.LblTitulo.TabIndex = 0;
            this.LblTitulo.Text = "MENÚ PRINCIPAL";
            this.LblTitulo.Click += new System.EventHandler(this.LblTitulo_Click);
            // 
            // btnSaludo
            // 
            this.btnSaludo.Location = new System.Drawing.Point(284, 63);
            this.btnSaludo.Name = "btnSaludo";
            this.btnSaludo.Size = new System.Drawing.Size(223, 50);
            this.btnSaludo.TabIndex = 1;
            this.btnSaludo.Text = "Saludo";
            this.btnSaludo.UseVisualStyleBackColor = true;
            this.btnSaludo.Click += new System.EventHandler(this.btnSaludo_Click);
            // 
            // btnDatos
            // 
            this.btnDatos.Location = new System.Drawing.Point(284, 119);
            this.btnDatos.Name = "btnDatos";
            this.btnDatos.Size = new System.Drawing.Size(223, 50);
            this.btnDatos.TabIndex = 2;
            this.btnDatos.Text = "Datos Personales";
            this.btnDatos.UseVisualStyleBackColor = true;
            this.btnDatos.Click += new System.EventHandler(this.btnDatos_Click);
            // 
            // btnOperaciones
            // 
            this.btnOperaciones.Location = new System.Drawing.Point(284, 175);
            this.btnOperaciones.Name = "btnOperaciones";
            this.btnOperaciones.Size = new System.Drawing.Size(223, 50);
            this.btnOperaciones.TabIndex = 3;
            this.btnOperaciones.Text = "Operaciones Básicas";
            this.btnOperaciones.UseVisualStyleBackColor = true;
            this.btnOperaciones.Click += new System.EventHandler(this.btnOperaciones_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(284, 231);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(223, 50);
            this.btnSalir.TabIndex = 4;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // picUniversidad
            // 
            this.picUniversidad.Image = ((System.Drawing.Image)(resources.GetObject("picUniversidad.Image")));
            this.picUniversidad.Location = new System.Drawing.Point(115, 12);
            this.picUniversidad.Name = "picUniversidad";
            this.picUniversidad.Size = new System.Drawing.Size(138, 75);
            this.picUniversidad.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picUniversidad.TabIndex = 5;
            this.picUniversidad.TabStop = false;
            this.picUniversidad.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // picIngenieria
            // 
            this.picIngenieria.Image = ((System.Drawing.Image)(resources.GetObject("picIngenieria.Image")));
            this.picIngenieria.Location = new System.Drawing.Point(552, 12);
            this.picIngenieria.Name = "picIngenieria";
            this.picIngenieria.Size = new System.Drawing.Size(208, 75);
            this.picIngenieria.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picIngenieria.TabIndex = 6;
            this.picIngenieria.TabStop = false;
            // 
            // FrmMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(835, 462);
            this.Controls.Add(this.picIngenieria);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnOperaciones);
            this.Controls.Add(this.btnDatos);
            this.Controls.Add(this.btnSaludo);
            this.Controls.Add(this.LblTitulo);
            this.Controls.Add(this.picUniversidad);
            this.Name = "FrmMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menu";
            ((System.ComponentModel.ISupportInitialize)(this.picUniversidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIngenieria)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LblTitulo;
        private System.Windows.Forms.Button btnSaludo;
        private System.Windows.Forms.Button btnDatos;
        private System.Windows.Forms.Button btnOperaciones;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.PictureBox picUniversidad;
        private System.Windows.Forms.PictureBox picIngenieria;
    }
}

