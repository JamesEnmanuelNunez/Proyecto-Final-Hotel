using System;

namespace ReservasHotel.Entities
{
    /// <summary>
    /// Singleton de sesión. Guarda únicamente al usuario autenticado; nunca una conexión SQL.
    /// </summary>
    public sealed class SesionActual
    {
        private static readonly Lazy<SesionActual> InstanciaLazy =
            new Lazy<SesionActual>(() => new SesionActual());

        private readonly object _sync = new object();
        private Usuario _usuario;

        private SesionActual()
        {
        }

        public static SesionActual Instancia
        {
            get { return InstanciaLazy.Value; }
        }

        public Usuario Usuario
        {
            get
            {
                lock (_sync)
                {
                    return _usuario;
                }
            }
        }

        public bool HaySesion
        {
            get { return Usuario != null; }
        }

        public bool EsAdministrador
        {
            get
            {
                Usuario usuario = Usuario;
                return usuario != null && usuario.EsAdministrador;
            }
        }

        public int IdUsuario
        {
            get
            {
                Usuario usuario = Usuario;
                return usuario == null ? 0 : usuario.IdUsuario;
            }
        }

        public string Rol
        {
            get
            {
                Usuario usuario = Usuario;
                return usuario == null ? string.Empty : usuario.Rol;
            }
        }

        public void Iniciar(Usuario usuario)
        {
            if (usuario == null)
            {
                throw new ArgumentNullException(nameof(usuario));
            }

            lock (_sync)
            {
                _usuario = usuario;
            }
        }

        public void Cerrar()
        {
            lock (_sync)
            {
                _usuario = null;
            }
        }
    }
}
