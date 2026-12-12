using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Rol del usuario como texto pequeño, por ejemplo "Administrador" bajo el nombre.
    /// </summary>
    public class InsigniaRol : Control
    {
        private string _rol = "Cliente";

        public InsigniaRol()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            Size = new Size(160, 20);
            TabStop = false;
            AccessibleRole = AccessibleRole.StaticText;
        }

        [DefaultValue("Cliente")]
        public string Rol
        {
            get { return _rol; }
            set
            {
                _rol = value ?? string.Empty;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            TextRenderer.DrawText(e.Graphics, _rol, Tipografia.EtiquetaPequena, ClientRectangle,
                Paleta.TextoSecundario,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding |
                TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
        }
    }
}
