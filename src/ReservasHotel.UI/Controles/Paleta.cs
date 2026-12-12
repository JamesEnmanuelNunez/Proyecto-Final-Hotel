using System.Drawing;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Tokens de color de Claria: la interfaz toma todos sus colores de aquí.
    /// </summary>
    public static class Paleta
    {
        // Superficies
        public static readonly Color Fondo = Color.FromArgb(0xF5, 0xF8, 0xFC);
        public static readonly Color Superficie = Color.FromArgb(0xFF, 0xFF, 0xFF);
        public static readonly Color SuperficieBaja = Color.FromArgb(0xF8, 0xFA, 0xFD);
        public static readonly Color SuperficieMedia = Color.FromArgb(0xEF, 0xF4, 0xFA);
        public static readonly Color SuperficieVariante = Color.FromArgb(0xE3, 0xED, 0xF7);
        public static readonly Color SuperficieAlta = Color.FromArgb(0xD7, 0xE3, 0xF2);

        // Líneas
        public static readonly Color Borde = Color.FromArgb(0xC7, 0xD5, 0xE8);
        public static readonly Color Contorno = Color.FromArgb(0x6C, 0x77, 0x8E);

        // Texto
        public static readonly Color Texto = Color.FromArgb(0x16, 0x22, 0x35);
        public static readonly Color TextoSecundario = Color.FromArgb(0x3B, 0x47, 0x5C);
        public static readonly Color Deshabilitado = Color.FromArgb(0x9A, 0xA5, 0xB8);

        // Acentos
        public static readonly Color Primario = Color.FromArgb(0x00, 0x5A, 0xC4);
        public static readonly Color PrimarioContenedor = Color.FromArgb(0xD8, 0xE2, 0xFF);
        public static readonly Color TextoPrimarioContenedor = Color.FromArgb(0x00, 0x1A, 0x41);
        public static readonly Color ClariaAzul = Color.FromArgb(0x2F, 0x7C, 0xF6);
        public static readonly Color ClariaMenta = Color.FromArgb(0x5C, 0xC8, 0xB8);
        public static readonly Color Secundario = Color.FromArgb(0x00, 0x6B, 0x5F);

        // Errores
        public static readonly Color Error = Color.FromArgb(0xBA, 0x1A, 0x1A);
        public static readonly Color ErrorContenedor = Color.FromArgb(0xFF, 0xDA, 0xD6);

        // Pasteles de los indicadores
        public static readonly Color PastelMenta = Color.FromArgb(0xD8, 0xF5, 0xEE);
        public static readonly Color TextoPastelMenta = Color.FromArgb(0x00, 0x37, 0x31);
        public static readonly Color PastelCielo = Color.FromArgb(0xDC, 0xE8, 0xFC);
        public static readonly Color TextoPastelCielo = Color.FromArgb(0x00, 0x2E, 0x6B);
        public static readonly Color PastelAmbar = Color.FromArgb(0xF9, 0xEC, 0xCC);
        public static readonly Color TextoPastelAmbar = Color.FromArgb(0x5C, 0x42, 0x12);
        public static readonly Color PastelRosa = Color.FromArgb(0xFD, 0xE2, 0xE1);
        public static readonly Color TextoPastelRosa = Color.FromArgb(0x7D, 0x23, 0x22);
    }
}
