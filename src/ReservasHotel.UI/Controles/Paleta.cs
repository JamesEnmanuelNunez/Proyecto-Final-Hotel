using System.Drawing;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Paleta única de la interfaz: todos los formularios toman sus colores de aquí.
    /// </summary>
    public static class Paleta
    {
        // Marca
        public static readonly Color AzulNoche = Color.FromArgb(0x1B, 0x2A, 0x41);
        public static readonly Color AzulTinta = Color.FromArgb(0x17, 0x32, 0x4D);
        public static readonly Color AzulIcono = Color.FromArgb(0x3F, 0x5D, 0x82);
        public static readonly Color Dorado = Color.FromArgb(0xD4, 0xA6, 0x3C);

        // Acción principal
        public static readonly Color Turquesa = Color.FromArgb(0x0F, 0x7C, 0x8A);
        public static readonly Color TurquesaSuave = Color.FromArgb(0xA3, 0xCB, 0xD2);

        // Texto
        public static readonly Color TextoTitulo = Color.FromArgb(0x11, 0x18, 0x27);
        public static readonly Color TextoEtiqueta = Color.FromArgb(0x1F, 0x29, 0x37);
        public static readonly Color TextoSecundario = Color.FromArgb(0x4B, 0x55, 0x63);
        public static readonly Color TextoDeshabilitado = Color.FromArgb(0x9C, 0xA3, 0xAF);
        public static readonly Color TextoSobreOscuro = Color.FromArgb(0xC9, 0xD2, 0xDE);
        public static readonly Color TextoSobreOscuroSuave = Color.FromArgb(0x93, 0xA1, 0xB5);
        public static readonly Color Obligatorio = Color.FromArgb(0xDC, 0x26, 0x26);

        // Controles
        public static readonly Color Borde = Color.FromArgb(0xCB, 0xD0, 0xD8);
        public static readonly Color BordeFuerte = Color.FromArgb(0xA3, 0xAB, 0xB8);
        public static readonly Color BordeSuave = Color.FromArgb(0xE3, 0xE6, 0xEB);
        public static readonly Color Foco = Color.FromArgb(0x4C, 0x8D, 0xF6);

        // Fondos
        public static readonly Color GrisFondo = Color.FromArgb(0xF3, 0xF4, 0xF6);
        public static readonly Color GrisSeparador = Color.FromArgb(0xE5, 0xE7, 0xEB);

        // Enlaces y avisos
        public static readonly Color AzulEnlace = Color.FromArgb(0x2A, 0x6F, 0xC2);
        public static readonly Color AzulEnlaceActivo = Color.FromArgb(0x1B, 0x4F, 0x8F);
        public static readonly Color AzulAvisoFondo = Color.FromArgb(0xDC, 0xEA, 0xFB);
        public static readonly Color AzulAvisoBorde = Color.FromArgb(0xB7, 0xD1, 0xF2);
        public static readonly Color AzulAvisoTexto = Color.FromArgb(0x1D, 0x4F, 0xB8);
        public static readonly Color IconoTarjetaFondo = Color.FromArgb(0xE2, 0xEF, 0xFA);

        // Contenido de la aplicación
        public static readonly Color FondoContenido = GrisFondo;
        public static readonly Color FilaAlterna = Color.FromArgb(0xF8, 0xFA, 0xFC);
        public static readonly Color SeleccionFila = Color.FromArgb(0xD7, 0xEC, 0xEF);

        // Estados
        public static readonly Color Exito = Color.FromArgb(0x15, 0x80, 0x3D);
        public static readonly Color ExitoFondo = Color.FromArgb(0xDC, 0xFC, 0xE7);
        public static readonly Color Peligro = Color.FromArgb(0xB9, 0x1C, 0x1C);
        public static readonly Color PeligroFondo = Color.FromArgb(0xFE, 0xE2, 0xE2);
        public static readonly Color Neutro = Color.FromArgb(0x47, 0x55, 0x69);
        public static readonly Color NeutroFondo = Color.FromArgb(0xE2, 0xE8, 0xF0);
        public static readonly Color TurquesaFondo = Color.FromArgb(0xD5, 0xEE, 0xF1);
        public static readonly Color DoradoFondo = Color.FromArgb(0xFB, 0xEF, 0xCF);

        // Barra lateral
        public static readonly Color NavActivo = Color.FromArgb(0x24, 0x39, 0x5A);
        public static readonly Color NavHover = Color.FromArgb(0x22, 0x34, 0x4F);
    }
}
