using System;
using System.IO;

namespace ReproductorMusicaDecoradorForms
{
    public static class AdaptadorFabricaReproductores
    {
        public static AdaptadorIReproductorAudio Crear(string ruta)
        {
            string ext = Path.GetExtension(ruta).ToLower();

            switch (ext)
            {
                case ".wav":
                    return new AdaptadorWav();

                case ".mp3":
                    return new AdaptadorMp3();

                default:
                    throw new NotSupportedException("Formato no soportado: " + ext);
            }
        }
    }
}
