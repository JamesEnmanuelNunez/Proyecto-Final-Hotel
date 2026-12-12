using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ReservasHotel.UI.Recursos;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Dibuja el logo de Claria (completo o solo el símbolo) sin alterar sus colores,
    /// escalado de forma proporcional y centrado. Con marco, lo enmarca en una caja blanca
    /// de esquinas redondeadas.
    /// </summary>
    public sealed class LogoClaria : Control
    {
        private bool _soloMarca;
        private bool _conMarco;

        public LogoClaria()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor,
                true);
            Size = new Size(80, 80);
            TabStop = false;
            AccessibleRole = AccessibleRole.Graphic;
            AccessibleName = "Claria";
        }

        /// <summary>
        /// true para dibujar solo el símbolo; false para el logo completo con la palabra.
        /// </summary>
        [DefaultValue(false)]
        public bool SoloMarca
        {
            get { return _soloMarca; }
            set
            {
                if (_soloMarca == value)
                {
                    return;
                }

                _soloMarca = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Dibuja una caja blanca con borde alrededor del logo.
        /// </summary>
        [DefaultValue(false)]
        public bool ConMarco
        {
            get { return _conMarco; }
            set
            {
                if (_conMarco == value)
                {
                    return;
                }

                _conMarco = value;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.Clear(Trazados.FondoDe(this));
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            RectangleF area = new RectangleF(0f, 0f, Width, Height);

            if (_conMarco)
            {
                RectangleF caja = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
                using (GraphicsPath forma = Trazados.Redondeado(caja, Dpi.Escalar(g, Medidas.RadioKpi)))
                {
                    using (SolidBrush relleno = new SolidBrush(Paleta.Superficie))
                    {
                        g.FillPath(relleno, forma);
                    }

                    using (Pen borde = new Pen(Paleta.Borde))
                    {
                        g.DrawPath(borde, forma);
                    }
                }

                float margen = Dpi.Escalar(g, 4);
                area = RectangleF.Inflate(area, -margen, -margen);
            }

            Image imagen = _soloMarca ? IconoApp.Marca : IconoApp.Logo;
            if (imagen == null || imagen.Width <= 0 || imagen.Height <= 0 ||
                area.Width <= 0f || area.Height <= 0f)
            {
                return;
            }

            float escala = Math.Min(area.Width / imagen.Width, area.Height / imagen.Height);
            float ancho = imagen.Width * escala;
            float alto = imagen.Height * escala;
            RectangleF destino = new RectangleF(
                area.Left + (area.Width - ancho) / 2f,
                area.Top + (area.Height - alto) / 2f,
                ancho, alto);

            g.DrawImage(imagen, destino);
        }
    }
}
