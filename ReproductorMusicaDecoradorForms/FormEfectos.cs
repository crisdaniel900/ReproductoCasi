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
    public partial class FormEfectos : Form
    {
        public int Seleccion { get; private set; } = 0;

        public FormEfectos()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void btnAltaResolucion_Click(object sender, EventArgs e)
        {
            Seleccion = 1;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnVelocidad_Click(object sender, EventArgs e)
        {
            Seleccion = 2;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnConcierto_Click(object sender, EventArgs e)
        {
            Seleccion = 3;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
