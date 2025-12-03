using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NAudio.Wave;


namespace ReproductorMusicaDecoradorForms
{
    

    public class AdaptadorMp3 : AdaptadorIReproductorAudio
    {
        private WaveOutEvent salida;
        private AudioFileReader lector;

        public void Reproducir(string rutaArchivo)
        {
            Detener();

            lector = new AudioFileReader(rutaArchivo);
            salida = new WaveOutEvent();
            salida.Init(lector);
            salida.Play();
        }

        public void Detener()
        {
            salida?.Stop();
            salida?.Dispose();
            lector?.Dispose();
        }
    }

}
