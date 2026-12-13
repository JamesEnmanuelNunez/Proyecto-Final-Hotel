using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using ReservasHotel.BL;
using ReservasHotel.Entities;
using ReservasHotel.UI.Controles;

namespace ReservasHotel.UI
{
    /// <summary>
    /// Inicio del cliente: indicadores propios, calendario de reservas y las próximas tres.
    /// </summary>
    public partial class FrmInicioCliente : FrmModulo
    {
        private const int MaximoProximas = 3;

        public FrmInicioCliente()
        {
            InitializeComponent();
            encabezado.Acciones.Controls.Add(botonNueva);
            botonNueva.Click += delegate { PedirNavegacion("Reservas"); };
            botonVerMas.Click += delegate { PedirNavegacion("Reservas"); };
            panelLista.SizeChanged += delegate { AjustarAnchoBloques(); };
        }

        public override void Recargar()
        {
            Usuario usuario = SesionActual.Instancia.Usuario;
            string nombre = usuario == null ? string.Empty : usuario.Nombre;
            int hora = DateTime.Now.Hour;
            string saludo = hora < 12 ? "Buenos días" : (hora < 19 ? "Buenas tardes" : "Buenas noches");
            string fecha = DateTime.Today.ToString("dddd d 'de' MMMM 'de' yyyy", CultureInfo.CurrentCulture);
            fecha = char.ToUpper(fecha[0], CultureInfo.CurrentCulture) + fecha.Substring(1);

            encabezado.Titulo = saludo + ", " + nombre;
            encabezado.Subtitulo = fecha + " · Calendario y próximas estancias";

            ResultadoOperacion<List<Reserva>> resultado =
                Llamar(() => new ReservaService().Listar(null, null, false));

            if (resultado == null || !resultado.Exito)
            {
                if (resultado != null)
                {
                    Mensajes.Mostrar(this, resultado);
                }

                return;
            }

            List<Reserva> reservas = resultado.Datos;
            CargarIndicadores(reservas);
            calendario.Mostrar(reservas);
            CargarProximas(reservas);
        }

        private void CargarIndicadores(List<Reserva> reservas)
        {
            List<Reserva> efectivas = reservas
                .Where(r => r.Estado == "Confirmada" || r.Estado == "Completada")
                .ToList();
            decimal gastos = efectivas.Sum(r => r.Precio);
            int canceladas = reservas.Count(r => r.Estado == "Cancelada");
            List<Reserva> activas = Activas(reservas);

            tarjetaGastos.Valor = gastos.ToString(EstiloGrid.FormatoMoneda, CultureInfo.CurrentCulture);
            tarjetaGastos.Nota = "En " + efectivas.Count + (efectivas.Count == 1 ? " estancia efectiva" : " estancias efectivas");

            tarjetaHechas.Valor = reservas.Count.ToString(CultureInfo.CurrentCulture);
            tarjetaHechas.Nota = "Historial completo";

            tarjetaActivas.Valor = activas.Count.ToString(CultureInfo.CurrentCulture);
            tarjetaActivas.Nota = activas.Count == 0
                ? "Sin reservas próximas"
                : "Próxima: " + activas[0].FechaHora.ToString(EstiloGrid.FormatoFecha, CultureInfo.CurrentCulture);

            double porcentaje = reservas.Count == 0 ? 0d : canceladas * 100d / reservas.Count;
            tarjetaCanceladas.Valor = canceladas.ToString(CultureInfo.CurrentCulture);
            tarjetaCanceladas.Nota = porcentaje.ToString("0.#", CultureInfo.CurrentCulture) + " % de tus reservas";
        }

        private static List<Reserva> Activas(IEnumerable<Reserva> reservas)
        {
            DateTime hoy = DateTime.Today;
            return reservas
                .Where(r => r.Estado == "Confirmada" && r.FechaHora >= hoy)
                .OrderBy(r => r.FechaHora)
                .ToList();
        }

        private void CargarProximas(List<Reserva> reservas)
        {
            List<Reserva> activas = Activas(reservas);
            List<Reserva> proximas = activas.Take(MaximoProximas).ToList();

            lblSubReservas.Text = "Primeras " + proximas.Count + " de " + activas.Count +
                (activas.Count == 1 ? " reserva activa" : " reservas activas");
            lblContador.Text = proximas.Count + " / " + activas.Count;

            panelLista.SuspendLayout();
            foreach (Control anterior in panelLista.Controls.Cast<Control>().ToList())
            {
                panelLista.Controls.Remove(anterior);
                anterior.Dispose();
            }

            if (proximas.Count == 0)
            {
                AgregarVacio();
            }
            else
            {
                for (int i = 0; i < proximas.Count; i++)
                {
                    panelLista.Controls.Add(CrearBloque(proximas[i], i == 0));
                }
            }

            panelLista.ResumeLayout(true);
            AjustarAnchoBloques();
        }

        private void AgregarVacio()
        {
            Label texto = new Label();
            texto.AutoSize = false;
            texto.Font = Tipografia.Texto;
            texto.ForeColor = Paleta.TextoSecundario;
            texto.Text = "Aún no tienes reservas próximas.";
            texto.TextAlign = ContentAlignment.MiddleLeft;
            texto.Height = Dpi.Escalar(this, 32);
            texto.Margin = new Padding(0, 0, 0, Dpi.Escalar(this, 8));
            panelLista.Controls.Add(texto);

            Boton reservar = new Boton();
            reservar.Text = "Reservar ahora";
            reservar.Size = new Size(Dpi.Escalar(this, 160), Dpi.Escalar(this, 40));
            reservar.Margin = new Padding(0);
            reservar.Click += delegate { PedirNavegacion("Reservas"); };
            panelLista.Controls.Add(reservar);
        }

        private Control CrearBloque(Reserva reserva, bool destacado)
        {
            PanelRedondeado bloque = new PanelRedondeado();
            bloque.Radio = 12;
            bloque.ColorRelleno = destacado ? Paleta.SuperficieVariante : Paleta.SuperficieBaja;
            bloque.ColorBorde = destacado ? Paleta.ClariaAzul : Paleta.Borde;
            bloque.Padding = new Padding(Dpi.Escalar(this, 16), Dpi.Escalar(this, 10),
                Dpi.Escalar(this, 16), Dpi.Escalar(this, 10));
            bloque.Height = Dpi.Escalar(this, 96);
            bloque.Margin = new Padding(0, 0, 0, Dpi.Escalar(this, 8));
            bloque.Tag = reserva;

            TableLayoutPanel tabla = new TableLayoutPanel();
            tabla.Dock = DockStyle.Fill;
            tabla.ColumnCount = 2;
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tabla.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tabla.RowCount = 3;
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));

            tabla.Controls.Add(CrearEtiqueta(reserva.Estado, Tipografia.EtiquetaPequena,
                Paleta.Secundario, ContentAlignment.MiddleLeft), 0, 0);
            tabla.Controls.Add(CrearEtiqueta("#" + reserva.IdReserva + " · RD$ " +
                reserva.Precio.ToString("N2", CultureInfo.CurrentCulture),
                Tipografia.Mono, Paleta.TextoSecundario, ContentAlignment.MiddleRight), 1, 0);

            Label nombre = CrearEtiqueta(reserva.Servicio, Tipografia.TituloTarjeta,
                Paleta.Texto, ContentAlignment.MiddleLeft);
            tabla.Controls.Add(nombre, 0, 1);
            tabla.SetColumnSpan(nombre, 2);

            tabla.Controls.Add(CrearEtiqueta(TextoFechas(reserva), Tipografia.Mono,
                Paleta.TextoSecundario, ContentAlignment.MiddleLeft), 0, 2);

            Label enlace = CrearEtiqueta("Reprogramar", Tipografia.Etiqueta, Paleta.Primario,
                ContentAlignment.MiddleRight);
            enlace.Cursor = Cursors.Hand;
            enlace.Click += delegate { Reprogramar(reserva); };
            tabla.Controls.Add(enlace, 1, 2);

            bloque.Controls.Add(tabla);
            return bloque;
        }

        private static Label CrearEtiqueta(string texto, Font fuente, Color color, ContentAlignment alineacion)
        {
            Label etiqueta = new Label();
            etiqueta.AutoSize = false;
            etiqueta.Dock = DockStyle.Fill;
            etiqueta.Font = fuente;
            etiqueta.ForeColor = color;
            etiqueta.Margin = new Padding(0);
            etiqueta.Text = texto;
            etiqueta.TextAlign = alineacion;
            etiqueta.AutoEllipsis = true;
            if (alineacion == ContentAlignment.MiddleRight)
            {
                etiqueta.AutoSize = true;
                etiqueta.Dock = DockStyle.Right;
            }

            return etiqueta;
        }

        private static string TextoFechas(Reserva r)
        {
            CultureInfo cultura = CultureInfo.CurrentCulture;
            if (r.EsPorDiaCompleto)
            {
                return r.FechaHora.ToString("dd/MM", cultura) + " → " +
                    r.FechaHoraFin.ToString("dd/MM/yyyy", cultura);
            }

            return r.FechaHora.ToString("dd/MM/yyyy", cultura) + " · " +
                r.FechaHora.ToString("HH:mm", cultura) + " — " + r.FechaHoraFin.ToString("HH:mm", cultura);
        }

        private void AjustarAnchoBloques()
        {
            int ancho = panelLista.ClientSize.Width;
            if (ancho <= 0)
            {
                return;
            }

            foreach (Control control in panelLista.Controls)
            {
                if (control is PanelRedondeado || control is Label)
                {
                    control.Width = ancho;
                }
            }
        }

        private void Reprogramar(Reserva reserva)
        {
            using (FrmReprogramar dialogo = new FrmReprogramar(reserva))
            {
                if (dialogo.ShowDialog(FindForm()) == DialogResult.OK)
                {
                    Recargar();
                }
            }
        }
    }
}
