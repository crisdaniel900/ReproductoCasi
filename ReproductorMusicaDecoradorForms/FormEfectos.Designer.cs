namespace ReproductorMusicaDecoradorForms
{
    partial class FormEfectos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnAltaResolucion = new System.Windows.Forms.Button();
            this.btnVelocidad = new System.Windows.Forms.Button();
            this.btnConcierto = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnAltaResolucion
            // 
            this.btnAltaResolucion.Location = new System.Drawing.Point(32, 79);
            this.btnAltaResolucion.Name = "btnAltaResolucion";
            this.btnAltaResolucion.Size = new System.Drawing.Size(75, 23);
            this.btnAltaResolucion.TabIndex = 0;
            this.btnAltaResolucion.Text = "Alta Resolucion";
            this.btnAltaResolucion.UseVisualStyleBackColor = true;
            this.btnAltaResolucion.Click += new System.EventHandler(this.btnAltaResolucion_Click);
            // 
            // btnVelocidad
            // 
            this.btnVelocidad.Location = new System.Drawing.Point(125, 79);
            this.btnVelocidad.Name = "btnVelocidad";
            this.btnVelocidad.Size = new System.Drawing.Size(75, 23);
            this.btnVelocidad.TabIndex = 1;
            this.btnVelocidad.Text = "Velocidad";
            this.btnVelocidad.UseVisualStyleBackColor = true;
            this.btnVelocidad.Click += new System.EventHandler(this.btnVelocidad_Click);
            // 
            // btnConcierto
            // 
            this.btnConcierto.Location = new System.Drawing.Point(226, 79);
            this.btnConcierto.Name = "btnConcierto";
            this.btnConcierto.Size = new System.Drawing.Size(75, 23);
            this.btnConcierto.TabIndex = 2;
            this.btnConcierto.Text = "Concierto";
            this.btnConcierto.UseVisualStyleBackColor = true;
            this.btnConcierto.Click += new System.EventHandler(this.btnConcierto_Click);
            // 
            // FormEfectos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(328, 164);
            this.Controls.Add(this.btnConcierto);
            this.Controls.Add(this.btnVelocidad);
            this.Controls.Add(this.btnAltaResolucion);
            this.Name = "FormEfectos";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnAltaResolucion;
        private System.Windows.Forms.Button btnVelocidad;
        private System.Windows.Forms.Button btnConcierto;
    }
}