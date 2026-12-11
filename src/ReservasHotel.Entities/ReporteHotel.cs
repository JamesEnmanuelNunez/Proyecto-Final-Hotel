using System.Collections.Generic;
using System.Data;

namespace ReservasHotel.Entities
{
    /// <summary>
    /// Resultado completo del reporte: el DataTable que consume el grid y los
    /// indicadores/agrupaciones calculados sobre ese mismo conjunto de filas.
    /// </summary>
    public class ReporteHotel
    {
        public ReporteHotel()
        {
            ReservasPorServicio = new List<DatoAgrupado>();
            ReservasPorEstado = new List<DatoAgrupado>();
        }

        public DataTable Detalle { get; set; }

        public ResumenReporte Resumen { get; set; }

        public List<DatoAgrupado> ReservasPorServicio { get; set; }

        public List<DatoAgrupado> ReservasPorEstado { get; set; }
    }
}
