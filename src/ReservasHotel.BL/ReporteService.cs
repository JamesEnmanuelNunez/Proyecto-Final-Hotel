using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using ReservasHotel.DAL;
using ReservasHotel.Entities;

namespace ReservasHotel.BL
{
    public class ReporteService
    {
        private readonly IReservaRepository _reservas;

        public ReporteService()
            : this(RepositorioFactory.CrearReservaRepository())
        {
        }

        public ReporteService(IReservaRepository reservas)
        {
            if (reservas == null)
            {
                throw new ArgumentNullException(nameof(reservas));
            }

            _reservas = reservas;
        }

        public ResultadoOperacion<ReporteHotel> Consultar(int? idUsuario,
            DateTime? fechaInicio, DateTime? fechaFin, string estado)
        {
            if (!SesionActual.Instancia.HaySesion)
            {
                return ResultadoOperacion.CrearFallo<ReporteHotel>(
                    "La sesión expiró. Inicie sesión de nuevo.", CodigosError.SinSesion);
            }

            if (fechaInicio.HasValue && fechaFin.HasValue &&
                fechaInicio.Value.Date > fechaFin.Value.Date)
            {
                return ResultadoOperacion.CrearFallo<ReporteHotel>(
                    "La fecha inicial no puede ser posterior a la final.",
                    CodigosError.ParametrosInvalidos);
            }

            if (!string.IsNullOrWhiteSpace(estado) && !Validador.EstadoReservaValido(estado))
            {
                return ResultadoOperacion.CrearFallo<ReporteHotel>(
                    "El estado indicado no es válido.", CodigosError.ValorNoPermitido);
            }

            int? usuarioFiltro = SesionActual.Instancia.EsAdministrador
                ? (idUsuario.HasValue && idUsuario.Value > 0 ? idUsuario : null)
                : SesionActual.Instancia.IdUsuario;

            try
            {
                DataTable detalle = _reservas.Reporte(
                    usuarioFiltro,
                    fechaInicio,
                    fechaFin,
                    string.IsNullOrWhiteSpace(estado) ? null : estado);

                ReporteHotel reporte = Calcular(detalle);
                return ResultadoOperacion.CrearExito(reporte);
            }
            catch (Exception ex)
            {
                ErrorTraducido traducido = ErrorMapper.Traducir(ex, "ReporteReservas");
                return ResultadoOperacion.CrearFallo<ReporteHotel>(traducido.Mensaje, traducido.Codigo);
            }
        }

        private static ReporteHotel Calcular(DataTable detalle)
        {
            if (detalle == null)
            {
                detalle = new DataTable();
            }

            List<DataRow> filas = detalle.Rows.Cast<DataRow>().ToList();
            ResumenReporte resumen = new ResumenReporte
            {
                Total = filas.Count
            };

            foreach (DataRow fila in filas)
            {
                string estado = Convert.ToString(fila["Estado"]);
                decimal ingreso = Convert.ToDecimal(fila["Ingreso"]);
                int duracion = Convert.ToInt32(fila["Duracion"]);

                switch (estado)
                {
                    case "Cancelada":
                        resumen.Canceladas++;
                        break;
                    case "Confirmada":
                        resumen.Confirmadas++;
                        break;
                    case "Completada":
                        resumen.Completadas++;
                        break;
                }

                resumen.Ingresos += ingreso;
                if (estado != "Cancelada" && duracion == 1440)
                {
                    resumen.NochesVendidas++;
                }
            }

            if (resumen.Total > 0)
            {
                resumen.PorcentajeCancelacion =
                    Math.Round(resumen.Canceladas * 100m / resumen.Total, 1);
            }

            List<DatoAgrupado> porServicio = filas
                .GroupBy(f => Convert.ToString(f["Servicio"]))
                .Select(g => new DatoAgrupado
                {
                    Clave = g.Key,
                    Cantidad = g.Count(),
                    Ingreso = g.Sum(f => Convert.ToDecimal(f["Ingreso"]))
                })
                .OrderByDescending(d => d.Cantidad)
                .ThenBy(d => d.Clave)
                .ToList();

            List<DatoAgrupado> porEstado = new List<DatoAgrupado>();
            foreach (string estado in new[] { "Confirmada", "Cancelada", "Completada" })
            {
                List<DataRow> grupo = filas
                    .Where(f => Convert.ToString(f["Estado"]) == estado)
                    .ToList();

                porEstado.Add(new DatoAgrupado
                {
                    Clave = estado,
                    Cantidad = grupo.Count,
                    Ingreso = grupo.Sum(f => Convert.ToDecimal(f["Ingreso"]))
                });
            }

            return new ReporteHotel
            {
                Detalle = detalle,
                Resumen = resumen,
                ReservasPorServicio = porServicio,
                ReservasPorEstado = porEstado
            };
        }
    }
}
