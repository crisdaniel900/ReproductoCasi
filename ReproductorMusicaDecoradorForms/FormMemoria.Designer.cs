namespace ReproductorMusicaDecoradorForms
{
    partial class FormMemoria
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
            this.lstArtistas = new System.Windows.Forms.ListBox();
            this.lstAlbumes = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // lstArtistas
            // 
            this.lstArtistas.FormattingEnabled = true;
            this.lstArtistas.Location = new System.Drawing.Point(27, 23);
            this.lstArtistas.Name = "lstArtistas";
            this.lstArtistas.Size = new System.Drawing.Size(120, 95);
            this.lstArtistas.TabIndex = 0;
            // 
            // lstAlbumes
            // 
            this.lstAlbumes.FormattingEnabled = true;
            this.lstAlbumes.Location = new System.Drawing.Point(170, 23);
            this.lstAlbumes.Name = "lstAlbumes";
            this.lstAlbumes.Size = new System.Drawing.Size(120, 95);
            this.lstAlbumes.TabIndex = 1;
            // 
            // FormMemoria
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(339, 179);
            this.Controls.Add(this.lstAlbumes);
            this.Controls.Add(this.lstArtistas);
            this.Name = "FormMemoria";
            this.Text = "FormMemoria";
            this.Load += new System.EventHandler(this.FormMemoria_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox lstArtistas;
        private System.Windows.Forms.ListBox lstAlbumes;
    }
}