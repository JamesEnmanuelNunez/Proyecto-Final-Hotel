using System;
using System.Drawing;
using System.IO;
using System.Reflection;

namespace ReservasHotel.UI.Recursos
{
    /// <summary>
    /// Identidad gráfica de Claria: icono de la ventana y logos, leídos una sola vez de los
    /// recursos incrustados. El logo se usa tal cual, sin redibujarlo ni recolorearlo.
    /// </summary>
    internal static class IconoApp
    {
        // Nombre incrustado = RootNamespace + carpeta + archivo (el guion del archivo se conserva):
        //   ReservasHotel.UI.Recursos.claria.ico
        //   ReservasHotel.UI.Recursos.claria-logo.png
        //   ReservasHotel.UI.Recursos.claria-marca.png
        private const string RutaIcono = "ReservasHotel.UI.Recursos.claria.ico";
        private const string RutaLogo = "ReservasHotel.UI.Recursos.claria-logo.png";
        private const string RutaMarca = "ReservasHotel.UI.Recursos.claria-marca.png";

        private static readonly Lazy<Icon> IconoLazy = new Lazy<Icon>(CargarIcono);
        private static readonly Lazy<Image> LogoLazy = new Lazy<Image>(() => CargarImagen(RutaLogo));
        private static readonly Lazy<Image> MarcaLazy = new Lazy<Image>(() => CargarImagen(RutaMarca));

        /// <summary>
        /// Icono de las ventanas (claria.ico).
        /// </summary>
        public static Icon Icono
        {
            get { return IconoLazy.Value; }
        }

        /// <summary>
        /// Logo completo: símbolo y palabra "Claria".
        /// </summary>
        public static Image Logo
        {
            get { return LogoLazy.Value; }
        }

        /// <summary>
        /// Solo el símbolo de la marca.
        /// </summary>
        public static Image Marca
        {
            get { return MarcaLazy.Value; }
        }

        private static Icon CargarIcono()
        {
            using (Stream flujo = Abrir(RutaIcono))
            {
                return flujo == null ? SystemIcons.Application : new Icon(flujo);
            }
        }

        private static Image CargarImagen(string ruta)
        {
            using (Stream flujo = Abrir(ruta))
            {
                if (flujo == null)
                {
                    return new Bitmap(1, 1);
                }

                // Image.FromStream exige mantener abierto el flujo; se copia a un Bitmap propio.
                using (Image original = Image.FromStream(flujo))
                {
                    return new Bitmap(original);
                }
            }
        }

        private static Stream Abrir(string ruta)
        {
            return Assembly.GetExecutingAssembly().GetManifestResourceStream(ruta);
        }
    }
}
