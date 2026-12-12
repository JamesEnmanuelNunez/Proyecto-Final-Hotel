using System.Drawing;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Tipografías compartidas por toda la interfaz. Un objeto Font es inmutable,
    /// así que cualquier cantidad de controles puede usar el mismo.
    /// </summary>
    public static class Tipografia
    {
        public static readonly Font TituloGrande = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font Titulo = new Font("Segoe UI", 17F, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font Marca = new Font("Segoe UI", 19F, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font MarcaSubtitulo = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font Subtitulo = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font Etiqueta = new Font("Segoe UI Semibold", 9F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font EtiquetaNota = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font Entrada = new Font("Segoe UI", 11.5F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font Boton = new Font("Segoe UI", 11.5F, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font BotonMediano = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
        public static readonly Font Texto = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font TextoPequeno = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font Micro = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
    }
}
