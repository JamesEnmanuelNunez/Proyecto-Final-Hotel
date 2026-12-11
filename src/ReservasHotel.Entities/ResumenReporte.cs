namespace ReservasHotel.Entities
{
    public class ResumenReporte
    {
        public int Total { get; set; }

        public int Canceladas { get; set; }

        public int Confirmadas { get; set; }

        public int Completadas { get; set; }

        public decimal PorcentajeCancelacion { get; set; }

        public decimal Ingresos { get; set; }

        public int NochesVendidas { get; set; }
    }
}
