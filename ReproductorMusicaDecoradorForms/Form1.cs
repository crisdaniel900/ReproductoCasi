using System;
using System.IO;
using System.Media;
using System.Windows.Forms;

namespace ReproductorMusicaDecoradorForms
{
    public partial class Form1 : Form
    {
        private string[] archivos;
        private int indiceActual = 0;
        private DecoradorComponenteCancion cancionActual;
        private AdaptadorIReproductorAudio reproductor;


        public Form1()
        {
            InitializeComponent();
            lblEstado.Text = "Estado: Pausado";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog d = new FolderBrowserDialog();
            if (d.ShowDialog() == DialogResult.OK)
            {
                archivos = Directory.GetFiles(d.SelectedPath);

                lstCanciones.Items.Clear();
                foreach (var a in archivos)
                    lstCanciones.Items.Add(Path.GetFileName(a));

                if (archivos.Length > 0)
                {
                    indiceActual = 0;
                    CargarCancionActual();
                }
            }
        }

        private void CargarCancionActual()
        {
            string ruta = archivos[indiceActual];

            cancionActual = new DecoradorCancionBasica(ruta);

            txtDescripcion.Text = cancionActual.Descripcion;
            lstCanciones.SelectedIndex = indiceActual;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void lstCanciones_SelectedIndexChanged(object sender, EventArgs e)
        {
            indiceActual = lstCanciones.SelectedIndex;
            CargarCancionActual();
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            if (archivos == null) return;

            indiceActual--;
            if (indiceActual < 0)
                indiceActual = archivos.Length - 1;

            CargarCancionActual();
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            if (archivos == null) return;

            indiceActual++;
            if (indiceActual >= archivos.Length)
                indiceActual = 0;

            CargarCancionActual();
        }

        private void btnPlayPause_Click(object sender, EventArgs e)
        {
            if (cancionActual == null) return;

            reproductor?.Detener();

            reproductor = AdaptadorFabricaReproductores.Crear(cancionActual.RutaArchivo);
            reproductor.Reproducir(cancionActual.RutaArchivo);

            lblEstado.Text = "Estado: Reproduciendo";
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            string ruta = archivos[indiceActual];

            cancionActual = new DecoradorCancionBasica(
                ruta,
                cancionActual.Artista,
                cancionActual.Album
            );

            txtDescripcion.Text = cancionActual.Descripcion;
        }

        private void btnEfectos_Click(object sender, EventArgs e)
        {
            if (cancionActual == null) return;

            FormEfectos f = new FormEfectos();
            if (f.ShowDialog() == DialogResult.OK)
            {
                switch (f.Seleccion)
                {
                    case 1:
                        cancionActual = new DecoradorEfectoAltaResolucion(cancionActual);
                        break;
                    case 2:
                        cancionActual = new DecoradorEfectoVelocidadX2(cancionActual);
                        break;
                    case 3:
                        cancionActual = new DecoradorEfectoConcierto(cancionActual);
                        break;
                }

                txtDescripcion.Text = cancionActual.Descripcion;
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            FormEditar f = new FormEditar();
            if (f.ShowDialog() == DialogResult.OK)
            {
                var artista = !string.IsNullOrWhiteSpace(f.NombreArtista)
                    ? PesoLigeroFabricaArtistas.ObtenerArtista(f.NombreArtista)
                    : null;

                var album = (!string.IsNullOrWhiteSpace(f.TituloAlbum) &&
                             !string.IsNullOrWhiteSpace(f.Anio))
                    ? PesoLigeroFabricaAlbumes.ObtenerAlbum(f.TituloAlbum, f.Anio)
                    : null;

                cancionActual = new DecoradorCancionBasica(
                    archivos[indiceActual],
                    artista,
                    album
                );

                txtDescripcion.Text = cancionActual.Descripcion;
            }
        }

        private void btnMemoria_Click(object sender, EventArgs e)
        {
            FormMemoria f = new FormMemoria();
            f.ShowDialog();
        }
    }
}
