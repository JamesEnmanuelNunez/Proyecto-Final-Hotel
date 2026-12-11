namespace ReservasHotel.Entities
{
    /// <summary>
    /// Resultado de una operación para que la UI no tenga que capturar excepciones.
    /// </summary>
    public class ResultadoOperacion
    {
        protected ResultadoOperacion(bool exito, string mensaje, int codigo)
        {
            Exito = exito;
            Mensaje = mensaje ?? string.Empty;
            Codigo = codigo;
        }

        public bool Exito { get; private set; }

        public string Mensaje { get; private set; }

        public int Codigo { get; private set; }

        public static ResultadoOperacion CrearExito(string mensaje = "")
        {
            return new ResultadoOperacion(true, mensaje, CodigosError.Ninguno);
        }

        public static ResultadoOperacion CrearFallo(string mensaje, int codigo = CodigosError.ErrorInesperado)
        {
            return new ResultadoOperacion(false, mensaje, codigo);
        }

        public static ResultadoOperacion<T> CrearExito<T>(T datos, string mensaje = "")
        {
            return new ResultadoOperacion<T>(datos, true, mensaje, CodigosError.Ninguno);
        }

        public static ResultadoOperacion<T> CrearFallo<T>(string mensaje, int codigo = CodigosError.ErrorInesperado)
        {
            return new ResultadoOperacion<T>(default(T), false, mensaje, codigo);
        }
    }

    public sealed class ResultadoOperacion<T> : ResultadoOperacion
    {
        internal ResultadoOperacion(T datos, bool exito, string mensaje, int codigo)
            : base(exito, mensaje, codigo)
        {
            Datos = datos;
        }

        public T Datos { get; private set; }
    }
}
