using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using ReservasHotel.BL;
using ReservasHotel.Entities;
using ReservasHotel.UI.Controles;

namespace ReservasHotel.UI
{
    /// <summary>
    /// Pantalla de bienvenida: indicadores generales y próximas reservas.
    /// </summary>
    public partial class FrmInicio : FrmModulo
    {
        public FrmInicio()
        {
            InitializeComponent();
            encabezado.Acciones.Controls.Add(botonNueva);
            ConfigurarGrid();
            botonNueva.Click += delegate { PedirNavegacion("Reservas"); };
            botonVerTodas.Click += delegate { PedirNavegacion("Reservas"); };
        }

        private void ConfigurarGrid()
        {
            bool admin = SesionActual.Instancia.EsAdministrador;
            EstiloGrid.Aplicar(gridProximas, false);
            EstiloGrid.Columna(gridProximas, "Servicio", "Habitación", 30);
            if (admin)
            {
                EstiloGrid.Columna(gridProximas, "Cliente", "Cliente", 25);
            }

            EstiloGrid.Columna(gridProximas, "FechaHora", "Entrada", EstiloGrid.FormatoFechaHora, 20);
            EstiloGrid.Columna(gridProximas, "FechaHoraFin", "Salida", EstiloGrid.FormatoFechaHora, 20);
            EstiloGrid.Columna(gridProximas, "Estado", "Estado", 15);
            EstiloGrid.PintarEstado(gridProximas, "Estado");
        }

        public override void Recargar()
        {
            Usuario usuario = SesionActual.Instancia.Usuario;
            string nombre = usuario == null ? string.Empty : usuario.Nombre;
            int hora = DateTime.Now.Hour;
            string saludo = hora < 12 ? "Buenos días" : (hora < 19 ? "Buenas tardes" : "Buenas noches");
            string fecha = DateTime.Today.ToString("dddd d 'de' MMMM 'de' yyyy", CultureInfo.CurrentCulture);

            encabezado.Titulo = saludo + ", " + nombre;
            encabezado.Subtitulo = char.ToUpper(fecha[0], CultureInfo.CurrentCulture) + fecha.Substring(1);

            CargarIndicadores();
            CargarProximas();
        }

        private void CargarIndicadores()
        {
            ResultadoOperacion<ReporteHotel> resultado =
                Llamar(() => new ReporteService().Consultar(null, null, null, null));

            if (resultado == null || !resultado.Exito)
            {
                if (resultado != null)
                {
                    Mensajes.Mostrar(this, resultado);
                }

                return;
            }

            ResumenReporte resumen = resultado.Datos.Resumen;
            tarjetaConfirmadas.Valor = resumen.Confirmadas.ToString(CultureInfo.CurrentCulture);
            tarjetaConfirmadas.Nota = "de " + resumen.Total + " reservas en total";
            tarjetaCancelacion.Valor = resumen.PorcentajeCancelacion.ToString("0.0", CultureInfo.CurrentCulture) + " %";
            tarjetaCancelacion.Nota = resumen.Canceladas + (resumen.Canceladas == 1 ? " cancelada" : " canceladas");
            tarjetaIngresos.Valor = resumen.Ingresos.ToString(EstiloGrid.FormatoMoneda, CultureInfo.CurrentCulture);
            tarjetaIngresos.Nota = resumen.NochesVendidas + " noches vendidas";
        }

        private void CargarProximas()
        {
            ResultadoOperacion<List<Reserva>> resultado =
                Llamar(() => new ReservaService().Listar(null, "Confirmada", true));

            if (resultado == null || !resultado.Exito)
            {
                if (resultado != null)
                {
                    Mensajes.Mostrar(this, resultado);
                }

                return;
            }

            List<Reserva> futuras = resultado.Datos.OrderBy(r => r.FechaHora).ToList();
            tarjetaProximas.Valor = futuras.Count.ToString(CultureInfo.CurrentCulture);
            tarjetaProximas.Nota = futuras.Count == 0
                ? "Sin reservas por llegar"
                : "Próxima: " + futuras[0].FechaHora.ToString(EstiloGrid.FormatoFecha, CultureInfo.CurrentCulture);

            gridProximas.DataSource = futuras.Take(8).ToList();
        }
    }
}
