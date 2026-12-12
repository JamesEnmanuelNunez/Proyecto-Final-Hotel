using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace ReservasHotel.UI.Controles
{
    /// <summary>
    /// Iconos de la interfaz.
    /// </summary>
    public enum Icono
    {
        Inicio,
        Reservas,
        Habitaciones,
        Usuarios,
        Reportes,
        Salir,
        Agregar,
        EditarCalendario,
        Cancelar,
        Completar,
        Descargar,
        AgregarPersona,
        EventoOk,
        EventoCancelado,
        Maleta,
        Pagos,
        Hotel,
        Tendencia
    }

    /// <summary>
    /// Iconos de trazo fino (estilo Material Outlined) dibujados con GDI+. Cada icono se
    /// diseña en una cuadrícula de 24 unidades y se escala al área recibida, de modo que
    /// el grosor del trazo crece con el DPI sin que el llamador haga nada.
    /// </summary>
    public static class Iconos
    {
        private const float Cuadricula = 24f;

        // Grosor del trazo en unidades de la cuadrícula: 1.6 px en un icono de 20 px.
        private const float Trazo = 1.9f;

        /// <summary>
        /// Dibuja el icono dentro del área. Con <paramref name="relleno"/> se rellenan las
        /// formas principales (variante "activa"); los detalles interiores se recortan con
        /// el color de <see cref="Paleta.SuperficieVariante"/>.
        /// </summary>
        public static void Dibujar(Graphics g, Icono icono, RectangleF area, Color color, bool relleno = false)
        {
            if (area.Width <= 0f || area.Height <= 0f)
            {
                return;
            }

            float lado = Math.Min(area.Width, area.Height);
            float escala = lado / Cuadricula;
            float x0 = area.Left + (area.Width - lado) / 2f;
            float y0 = area.Top + (area.Height - lado) / 2f;

            GraphicsState estado = g.Save();
            try
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TranslateTransform(x0, y0);
                g.ScaleTransform(escala, escala);

                using (Pen lapiz = new Pen(color, Trazo))
                using (SolidBrush pincel = new SolidBrush(color))
                using (Pen detalle = new Pen(Paleta.SuperficieVariante, Trazo))
                {
                    lapiz.StartCap = LineCap.Round;
                    lapiz.EndCap = LineCap.Round;
                    lapiz.LineJoin = LineJoin.Round;
                    detalle.StartCap = LineCap.Round;
                    detalle.EndCap = LineCap.Round;
                    detalle.LineJoin = LineJoin.Round;

                    Trazar(g, icono, lapiz, pincel, detalle, relleno);
                }
            }
            finally
            {
                g.Restore(estado);
            }
        }

        private static void Trazar(Graphics g, Icono icono, Pen lapiz, SolidBrush pincel, Pen detalle, bool relleno)
        {
            switch (icono)
            {
                case Icono.Inicio:
                    PointF[] casa =
                    {
                        new PointF(4f, 11f), new PointF(12f, 4f), new PointF(20f, 11f),
                        new PointF(20f, 20f), new PointF(14.5f, 20f), new PointF(14.5f, 14.5f),
                        new PointF(9.5f, 14.5f), new PointF(9.5f, 20f), new PointF(4f, 20f)
                    };
                    if (relleno)
                    {
                        g.FillPolygon(pincel, casa);
                    }

                    g.DrawPolygon(lapiz, casa);
                    break;

                case Icono.Reservas:
                    Calendario(g, lapiz, pincel, detalle, relleno);
                    PuntosCalendario(g, pincel, relleno);
                    break;

                case Icono.Habitaciones:
                case Icono.Hotel:
                    Cama(g, lapiz, pincel, relleno);
                    break;

                case Icono.Usuarios:
                    Persona(g, lapiz, pincel, 7.5f, relleno);
                    g.DrawEllipse(lapiz, 14f, 4f, 5.5f, 5.5f);
                    g.DrawArc(lapiz, 13f, 12.5f, 9f, 9f, 215f, 135f);
                    break;

                case Icono.Reportes:
                    RectangleF[] barras =
                    {
                        new RectangleF(4.5f, 12f, 4f, 8f),
                        new RectangleF(10f, 4f, 4f, 16f),
                        new RectangleF(15.5f, 9f, 4f, 11f)
                    };
                    foreach (RectangleF barra in barras)
                    {
                        if (relleno)
                        {
                            g.FillRectangle(pincel, barra);
                        }

                        g.DrawRectangle(lapiz, barra.X, barra.Y, barra.Width, barra.Height);
                    }

                    break;

                case Icono.Salir:
                    g.DrawLines(lapiz, new[] { new PointF(10f, 4f), new PointF(4f, 4f), new PointF(4f, 20f), new PointF(10f, 20f) });
                    g.DrawLine(lapiz, 9f, 12f, 20f, 12f);
                    g.DrawLines(lapiz, new[] { new PointF(16f, 8f), new PointF(20f, 12f), new PointF(16f, 16f) });
                    break;

                case Icono.Agregar:
                    g.DrawLine(lapiz, 12f, 5f, 12f, 19f);
                    g.DrawLine(lapiz, 5f, 12f, 19f, 12f);
                    break;

                case Icono.EditarCalendario:
                    g.DrawLines(lapiz, new[]
                    {
                        new PointF(12f, 20f), new PointF(6f, 20f), new PointF(4f, 18f),
                        new PointF(4f, 7f), new PointF(6f, 5f), new PointF(18f, 5f),
                        new PointF(20f, 7f), new PointF(20f, 11f)
                    });
                    g.DrawLine(lapiz, 4f, 10f, 20f, 10f);
                    g.DrawLine(lapiz, 8f, 3f, 8f, 7f);
                    g.DrawLine(lapiz, 16f, 3f, 16f, 7f);
                    g.DrawLines(lapiz, new[]
                    {
                        new PointF(13f, 21f), new PointF(13f, 18.5f), new PointF(18.5f, 13f),
                        new PointF(21f, 15.5f), new PointF(15.5f, 21f), new PointF(13f, 21f)
                    });
                    break;

                case Icono.Cancelar:
                    g.DrawEllipse(lapiz, 3f, 3f, 18f, 18f);
                    g.DrawLine(lapiz, 9f, 9f, 15f, 15f);
                    g.DrawLine(lapiz, 15f, 9f, 9f, 15f);
                    break;

                case Icono.Completar:
                    g.DrawEllipse(lapiz, 3f, 3f, 18f, 18f);
                    g.DrawLines(lapiz, new[] { new PointF(8f, 12.5f), new PointF(11f, 15.5f), new PointF(16.5f, 9f) });
                    break;

                case Icono.Descargar:
                    g.DrawLine(lapiz, 12f, 4f, 12f, 15f);
                    g.DrawLines(lapiz, new[] { new PointF(7.5f, 10.5f), new PointF(12f, 15f), new PointF(16.5f, 10.5f) });
                    g.DrawLines(lapiz, new[] { new PointF(5f, 15f), new PointF(5f, 20f), new PointF(19f, 20f), new PointF(19f, 15f) });
                    break;

                case Icono.AgregarPersona:
                    Persona(g, lapiz, pincel, 6f, relleno);
                    g.DrawLine(lapiz, 18f, 8f, 18f, 14f);
                    g.DrawLine(lapiz, 15f, 11f, 21f, 11f);
                    break;

                case Icono.EventoOk:
                    Calendario(g, lapiz, pincel, detalle, relleno);
                    g.DrawLines(lapiz, new[] { new PointF(8.5f, 14.5f), new PointF(11f, 17f), new PointF(15.5f, 12.5f) });
                    break;

                case Icono.EventoCancelado:
                    Calendario(g, lapiz, pincel, detalle, relleno);
                    g.DrawLine(lapiz, 9.5f, 12.5f, 14.5f, 17.5f);
                    g.DrawLine(lapiz, 14.5f, 12.5f, 9.5f, 17.5f);
                    break;

                case Icono.Maleta:
                    using (GraphicsPath cuerpo = Trazados.Redondeado(new RectangleF(4f, 8f, 16f, 12f), 2f))
                    {
                        if (relleno)
                        {
                            g.FillPath(pincel, cuerpo);
                        }

                        g.DrawPath(lapiz, cuerpo);
                    }

                    g.DrawLines(lapiz, new[] { new PointF(9f, 8f), new PointF(9f, 5f), new PointF(15f, 5f), new PointF(15f, 8f) });
                    g.DrawLine(relleno ? detalle : lapiz, 4f, 13f, 20f, 13f);
                    break;

                case Icono.Pagos:
                    using (GraphicsPath billete = Trazados.Redondeado(new RectangleF(2.5f, 6.5f, 19f, 11f), 2f))
                    {
                        if (relleno)
                        {
                            g.FillPath(pincel, billete);
                        }

                        g.DrawPath(lapiz, billete);
                    }

                    g.DrawEllipse(relleno ? detalle : lapiz, 9.5f, 9.5f, 5f, 5f);
                    g.DrawLine(relleno ? detalle : lapiz, 5.5f, 12f, 5.6f, 12f);
                    g.DrawLine(relleno ? detalle : lapiz, 18.4f, 12f, 18.5f, 12f);
                    break;

                case Icono.Tendencia:
                    g.DrawLines(lapiz, new[]
                    {
                        new PointF(3f, 17f), new PointF(9f, 11f), new PointF(13f, 15f), new PointF(21f, 7f)
                    });
                    g.DrawLines(lapiz, new[] { new PointF(15f, 7f), new PointF(21f, 7f), new PointF(21f, 13f) });
                    break;
            }
        }

        private static void Calendario(Graphics g, Pen lapiz, SolidBrush pincel, Pen detalle, bool relleno)
        {
            using (GraphicsPath cuerpo = Trazados.Redondeado(new RectangleF(4f, 5f, 16f, 15f), 2.5f))
            {
                if (relleno)
                {
                    g.FillPath(pincel, cuerpo);
                }

                g.DrawPath(lapiz, cuerpo);
            }

            g.DrawLine(relleno ? detalle : lapiz, 4f, 10f, 20f, 10f);
            g.DrawLine(lapiz, 8f, 3f, 8f, 7f);
            g.DrawLine(lapiz, 16f, 3f, 16f, 7f);
        }

        private static void PuntosCalendario(Graphics g, SolidBrush pincel, bool relleno)
        {
            using (SolidBrush punto = new SolidBrush(relleno ? Paleta.SuperficieVariante : pincel.Color))
            {
                g.FillRectangle(punto, 7f, 13f, 2f, 2f);
                g.FillRectangle(punto, 11f, 13f, 2f, 2f);
                g.FillRectangle(punto, 15f, 13f, 2f, 2f);
                g.FillRectangle(punto, 7f, 16.5f, 2f, 2f);
                g.FillRectangle(punto, 11f, 16.5f, 2f, 2f);
            }
        }

        private static void Cama(Graphics g, Pen lapiz, SolidBrush pincel, bool relleno)
        {
            RectangleF colchon = new RectangleF(3f, 12.5f, 18f, 4f);
            RectangleF almohada = new RectangleF(5.5f, 8.5f, 5.5f, 4f);
            if (relleno)
            {
                g.FillRectangle(pincel, colchon);
                g.FillRectangle(pincel, almohada);
            }

            g.DrawRectangle(lapiz, colchon.X, colchon.Y, colchon.Width, colchon.Height);
            g.DrawRectangle(lapiz, almohada.X, almohada.Y, almohada.Width, almohada.Height);
            g.DrawLine(lapiz, 3f, 6f, 3f, 19f);
            g.DrawLine(lapiz, 21f, 16.5f, 21f, 19f);
            g.DrawLines(lapiz, new[] { new PointF(13.5f, 12.5f), new PointF(13.5f, 9.5f), new PointF(19f, 9.5f), new PointF(21f, 11.5f), new PointF(21f, 12.5f) });
        }

        private static void Persona(Graphics g, Pen lapiz, SolidBrush pincel, float centroX, bool relleno)
        {
            RectangleF cabeza = new RectangleF(centroX - 3.25f, 5f, 6.5f, 6.5f);
            RectangleF hombros = new RectangleF(centroX - 5.5f, 14f, 11f, 12f);
            if (relleno)
            {
                g.FillEllipse(pincel, cabeza);
                g.FillPie(pincel, hombros.X, hombros.Y, hombros.Width, hombros.Height, 180f, 180f);
            }

            g.DrawEllipse(lapiz, cabeza);
            g.DrawArc(lapiz, hombros, 180f, 180f);
            g.DrawLine(lapiz, hombros.Left, hombros.Top + hombros.Height / 2f, hombros.Right, hombros.Top + hombros.Height / 2f);
        }
    }
}
