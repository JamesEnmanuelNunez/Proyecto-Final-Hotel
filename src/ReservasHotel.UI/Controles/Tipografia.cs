using System.Drawing;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Tipografías de Claria. Un objeto Font es inmutable, así que cualquier cantidad de
    /// controles puede usar el mismo. Segoe UI Semibold hace de fuente de títulos y etiquetas,
    /// Segoe UI del cuerpo y Consolas de números, fechas y montos.
    /// </summary>
    public static class Tipografia
    {
        public static readonly Font Display = new Font("Segoe UI", 26F, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font Titulo = new Font("Segoe UI Semibold", 17F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font Subtitulo = new Font("Segoe UI Semibold", 13F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font TituloTarjeta = new Font("Segoe UI Semibold", 11F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font Texto = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font TextoPequeno = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font Etiqueta = new Font("Segoe UI Semibold", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font EtiquetaPequena = new Font("Segoe UI Semibold", 9F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font Boton = new Font("Segoe UI Semibold", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font Entrada = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font Mono = new Font("Consolas", 10F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font KpiValor = new Font("Segoe UI Semibold", 17F, FontStyle.Regular, GraphicsUnit.Point);
    }
}
