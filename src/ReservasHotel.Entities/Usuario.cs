namespace ReservasHotel.Entities
{
    public class Usuario
    {
        public int IdUsuario { get; set; }

        public string Nombre { get; set; }

        public string Correo { get; set; }

        public string Rol { get; set; }

        public bool Estado { get; set; }

        public bool EsAdministrador
        {
            get { return Rol == "Administrador"; }
        }
    }
}
