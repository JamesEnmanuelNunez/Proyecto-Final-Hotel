namespace ReservasHotel.Entities
{
    public class Servicio
    {
        public int IdServicio { get; set; }

        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        public decimal Precio { get; set; }

        /// <summary>Duración en minutos. 1440 = una noche.</summary>
        public int Duracion { get; set; }

        public bool Estado { get; set; }

        public override string ToString()
        {
            return Nombre;
        }
    }
}
