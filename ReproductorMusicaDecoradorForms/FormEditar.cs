using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ReproductorMusicaDecoradorForms
{
    public partial class FormEditar : Form
    {
        public string NombreArtista => txtArtista.Text;
        public string TituloAlbum => txtAlbum.Text;
        public string Anio => txtAnio.Text;

        public FormEditar()
        {
            InitializeComponent();
        }

        private void FormEditar_Load(object sender, EventArgs e)
        {

        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
