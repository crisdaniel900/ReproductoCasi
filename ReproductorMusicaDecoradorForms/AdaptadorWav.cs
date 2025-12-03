using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Media;

namespace ReproductorMusicaDecoradorForms
{
   

    public class AdaptadorWav : AdaptadorIReproductorAudio
    {
        private SoundPlayer player = new SoundPlayer();

        public void Reproducir(string rutaArchivo)
        {
            player.SoundLocation = rutaArchivo;
            player.Play();
        }

        public void Detener()
        {
            player.Stop();
        }
    }

}
