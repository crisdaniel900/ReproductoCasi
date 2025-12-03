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
    public partial class FormMemoria : Form
    {
        public FormMemoria()
        {
            InitializeComponent();
        }

        private void FormMemoria_Load(object sender, EventArgs e)
        {
            lstArtistas.Items.Clear();
            foreach (var a in PesoLigeroFabricaArtistas.Artistas)
                lstArtistas.Items.Add(a.Nombre);

            lstAlbumes.Items.Clear();
            foreach (var al in PesoLigeroFabricaAlbumes.Albumes)
                lstAlbumes.Items.Add($"{al.Titulo} ({al.Año})");
        }
    }
}
