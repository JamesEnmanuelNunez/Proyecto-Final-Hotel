using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Escudo de la marca: corona y cama dibujadas con GDI+ en color dorado.
    /// Se escala solo para ocupar el área disponible del control.
    /// </summary>
    public sealed class EscudoHotel : Control
    {
        private const float AnchoDiseno = 112f;
        private const float AltoDiseno = 120f;
        private static readonly Color RellenoEscudo = Color.FromArgb(0x22, 0x35, 0x50);

        public EscudoHotel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Paleta.AzulNoche;
            Size = new Size(112, 120);
            TabStop = false;
            AccessibleRole = AccessibleRole.Graphic;
            AccessibleName = "Escudo de Hotel Gestión";
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            float escala = Math.Min(Width / AnchoDiseno, Height / AltoDiseno);
            if (escala <= 0f)
            {
                return;
            }

            g.TranslateTransform((Width - AnchoDiseno * escala) / 2f,
                (Height - AltoDiseno * escala) / 2f);
            g.ScaleTransform(escala, escala);

            DibujarCorona(g);
            DibujarEscudo(g);
        }

        private static void DibujarCorona(Graphics g)
        {
            PointF[] puntas =
            {
                new PointF(34f, 30f),
                new PointF(32f, 11f),
                new PointF(43f, 20f),
                new PointF(56f, 6f),
                new PointF(69f, 20f),
                new PointF(80f, 11f),
                new PointF(78f, 30f)
            };

            using (SolidBrush oro = new SolidBrush(Paleta.Dorado))
            {
                g.FillPolygon(oro, puntas);
                g.FillEllipse(oro, 29f, 7f, 6f, 6f);
                g.FillEllipse(oro, 52.5f, 1.5f, 7f, 7f);
                g.FillEllipse(oro, 77f, 7f, 6f, 6f);

                using (GraphicsPath banda = Trazados.Redondeado(
                    new RectangleF(34f, 25f, 44f, 7f), 3f))
                {
                    g.FillPath(oro, banda);
                }
            }
        }

        private static void DibujarEscudo(Graphics g)
        {
            using (GraphicsPath contorno = CrearEscudo(18f, 94f, 38f, 92f, 116f, 7f))
            {
                using (SolidBrush relleno = new SolidBrush(RellenoEscudo))
                {
                    g.FillPath(relleno, contorno);
                }

                using (Pen oro = new Pen(Paleta.Dorado, 2.2f))
                {
                    oro.LineJoin = LineJoin.Round;
                    g.DrawPath(oro, contorno);
                }
            }

            using (GraphicsPath interior = CrearEscudo(24f, 88f, 44f, 92f, 108f, 5f))
            using (Pen linea = new Pen(Color.FromArgb(95, Paleta.Dorado), 1f))
            {
                g.DrawPath(linea, interior);
            }

            using (SolidBrush oro = new SolidBrush(Paleta.Dorado))
            {
                using (GraphicsPath cabecero = Trazados.Redondeado(
                    new RectangleF(30f, 56f, 6f, 34f), 2f))
                {
                    g.FillPath(oro, cabecero);
                }

                using (GraphicsPath colchon = Trazados.Redondeado(
                    new RectangleF(35f, 76f, 45f, 12f), 3f))
                {
                    g.FillPath(oro, colchon);
                }

                using (GraphicsPath almohada = Trazados.Redondeado(
                    new RectangleF(39f, 65f, 16f, 8f), 2.5f))
                {
                    g.FillPath(oro, almohada);
                }

                g.FillRectangle(oro, 36f, 88f, 3f, 8f);
                g.FillRectangle(oro, 79f, 88f, 3f, 8f);
            }

            using (Pen pliegue = new Pen(RellenoEscudo, 1.2f))
            {
                g.DrawLine(pliegue, 55f, 80f, 78f, 80f);
                g.DrawLine(pliegue, 55f, 84f, 78f, 84f);
            }
        }

        /// <summary>
        /// Silueta de escudo con la punta inferior curva.
        /// </summary>
        private static GraphicsPath CrearEscudo(float izquierda, float derecha, float arriba,
            float hombro, float punta, float radio)
        {
            float centro = (izquierda + derecha) / 2f;
            GraphicsPath path = new GraphicsPath();
            path.StartFigure();
            path.AddArc(izquierda, arriba, radio * 2f, radio * 2f, 180f, 90f);
            path.AddLine(izquierda + radio, arriba, derecha - radio, arriba);
            path.AddArc(derecha - radio * 2f, arriba, radio * 2f, radio * 2f, 270f, 90f);
            path.AddLine(derecha, arriba + radio, derecha, hombro);
            path.AddBezier(derecha, hombro, derecha, hombro + 10f, centro + 26f, punta - 6f, centro, punta);
            path.AddBezier(centro, punta, centro - 26f, punta - 6f, izquierda, hombro + 10f, izquierda, hombro);
            path.CloseFigure();
            return path;
        }
    }
}
