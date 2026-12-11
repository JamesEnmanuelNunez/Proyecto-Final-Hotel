namespace ReservasHotel.Entities
{
    /// <summary>
    /// Códigos internos de la capa de negocio y códigos controlados de SQL Server.
    /// </summary>
    public static class CodigosError
    {
        public const int Ninguno = 0;
        public const int ParametrosInvalidos = 40000;
        public const int SinSesion = 40100;
        public const int SinPermiso = 40300;
        public const int NoPropietario = 40301;
        public const int ErrorInesperado = 90000;

        public const int ServicioInactivo = 50001;
        public const int DatoObligatorio = 50002;
        public const int FechaPasada = 50003;
        public const int ServicioInexistente = 50004;
        public const int RangoOcupado = 50005;
        public const int ReservaInexistente = 50006;
        public const int ValorNoPermitido = 50007;
        public const int TransicionNoPermitida = 50008;
        public const int CorreoDuplicado = 50009;
        public const int ServicioConReservas = 50010;
        public const int UsuarioInactivo = 50011;
        public const int CredencialesInvalidas = 50012;
        public const int DuracionConReservas = 50013;
    }
}
