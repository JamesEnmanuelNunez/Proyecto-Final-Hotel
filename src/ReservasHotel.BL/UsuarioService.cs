using System;
using System.Collections.Generic;
using System.Linq;
using ReservasHotel.DAL;
using ReservasHotel.Entities;

namespace ReservasHotel.BL
{
    public class UsuarioService
    {
        private readonly IUsuarioRepository _repositorio;

        public UsuarioService()
            : this(RepositorioFactory.CrearUsuarioRepository())
        {
        }

        public UsuarioService(IUsuarioRepository repositorio)
        {
            if (repositorio == null)
            {
                throw new ArgumentNullException(nameof(repositorio));
            }

            _repositorio = repositorio;
        }

        public ResultadoOperacion<Usuario> IniciarSesion(string correo, string contrasena)
        {
            SesionActual.Instancia.Cerrar();

            correo = Validador.Limpiar(correo);
            if (!Validador.CorreoValido(correo) || string.IsNullOrEmpty(contrasena))
            {
                return ResultadoOperacion.CrearFallo<Usuario>(
                    "Correo o contraseña incorrectos.", CodigosError.CredencialesInvalidas);
            }

            try
            {
                Usuario usuario = _repositorio.Autenticar(correo, HashService.Hash(contrasena));
                if (usuario == null)
                {
                    return ResultadoOperacion.CrearFallo<Usuario>(
                        "Correo o contraseña incorrectos.", CodigosError.CredencialesInvalidas);
                }

                if (!usuario.Estado)
                {
                    return ResultadoOperacion.CrearFallo<Usuario>(
                        "El usuario está inactivo. Contacte al administrador.",
                        CodigosError.UsuarioInactivo);
                }

                SesionActual.Instancia.Iniciar(usuario);
                return ResultadoOperacion.CrearExito(usuario, "Bienvenido, " + usuario.Nombre + ".");
            }
            catch (Exception ex)
            {
                ErrorTraducido error = ErrorMapper.Traducir(ex, "IniciarSesion");
                return ResultadoOperacion.CrearFallo<Usuario>(error.Mensaje, error.Codigo);
            }
        }

        public void CerrarSesion()
        {
            SesionActual.Instancia.Cerrar();
        }

        public ResultadoOperacion<int> RegistrarCliente(string nombre, string correo, string contrasena)
        {
            Usuario usuario = new Usuario
            {
                Nombre = Validador.Limpiar(nombre),
                Correo = Validador.Limpiar(correo),
                Rol = "Cliente",
                Estado = true
            };

            string error = ValidarDatos(usuario, contrasena);
            if (error != null)
            {
                return ResultadoOperacion.CrearFallo<int>(error, CodigosError.DatoObligatorio);
            }

            try
            {
                int id = _repositorio.RegistrarCliente(usuario, HashService.Hash(contrasena));
                return ResultadoOperacion.CrearExito(id, "Cuenta creada correctamente. Ya puede iniciar sesión.");
            }
            catch (Exception ex)
            {
                ErrorTraducido traducido = ErrorMapper.Traducir(ex, "RegistrarCliente");
                return ResultadoOperacion.CrearFallo<int>(traducido.Mensaje, traducido.Codigo);
            }
        }

        public ResultadoOperacion<int> RegistrarUsuario(Usuario usuario, string contrasena)
        {
            ResultadoOperacion permiso = ExigirAdministrador();
            if (permiso != null)
            {
                return ResultadoOperacion.CrearFallo<int>(permiso.Mensaje, permiso.Codigo);
            }

            if (usuario == null)
            {
                return ResultadoOperacion.CrearFallo<int>(
                    "Complete los datos del usuario.", CodigosError.DatoObligatorio);
            }

            usuario.Nombre = Validador.Limpiar(usuario.Nombre);
            usuario.Correo = Validador.Limpiar(usuario.Correo);
            usuario.Rol = Validador.Limpiar(usuario.Rol);

            string error = ValidarDatos(usuario, contrasena);
            if (error == null && !Validador.RolValido(usuario.Rol))
            {
                error = "El rol debe ser Administrador o Cliente.";
            }

            if (error != null)
            {
                return ResultadoOperacion.CrearFallo<int>(error, CodigosError.ParametrosInvalidos);
            }

            try
            {
                int id = _repositorio.Registrar(usuario, HashService.Hash(contrasena));
                return ResultadoOperacion.CrearExito(id, "Usuario registrado correctamente.");
            }
            catch (Exception ex)
            {
                ErrorTraducido traducido = ErrorMapper.Traducir(ex, "RegistrarUsuario");
                return ResultadoOperacion.CrearFallo<int>(traducido.Mensaje, traducido.Codigo);
            }
        }

        public ResultadoOperacion ActualizarUsuario(Usuario usuario)
        {
            ResultadoOperacion permiso = ExigirAdministrador();
            if (permiso != null)
            {
                return permiso;
            }

            if (usuario == null || usuario.IdUsuario <= 0)
            {
                return ResultadoOperacion.CrearFallo(
                    "Seleccione un usuario válido.", CodigosError.ParametrosInvalidos);
            }

            usuario.Nombre = Validador.Limpiar(usuario.Nombre);
            usuario.Correo = Validador.Limpiar(usuario.Correo);
            usuario.Rol = Validador.Limpiar(usuario.Rol);

            string error = ValidarDatos(usuario, null);
            if (error == null && !Validador.RolValido(usuario.Rol))
            {
                error = "El rol debe ser Administrador o Cliente.";
            }

            if (error != null)
            {
                return ResultadoOperacion.CrearFallo(error, CodigosError.ParametrosInvalidos);
            }

            try
            {
                _repositorio.Actualizar(usuario);

                Usuario enSesion = SesionActual.Instancia.Usuario;
                if (enSesion != null && enSesion.IdUsuario == usuario.IdUsuario)
                {
                    SesionActual.Instancia.Iniciar(usuario);
                }

                return ResultadoOperacion.CrearExito("Usuario actualizado correctamente.");
            }
            catch (Exception ex)
            {
                ErrorTraducido traducido = ErrorMapper.Traducir(ex, "ActualizarUsuario");
                return ResultadoOperacion.CrearFallo(traducido.Mensaje, traducido.Codigo);
            }
        }

        public ResultadoOperacion CambiarEstadoUsuario(int idUsuario, bool estado)
        {
            ResultadoOperacion permiso = ExigirAdministrador();
            if (permiso != null)
            {
                return permiso;
            }

            if (idUsuario <= 0)
            {
                return ResultadoOperacion.CrearFallo(
                    "Seleccione un usuario válido.", CodigosError.ParametrosInvalidos);
            }

            try
            {
                Usuario usuario = _repositorio.Listar().FirstOrDefault(u => u.IdUsuario == idUsuario);
                if (usuario == null)
                {
                    return ResultadoOperacion.CrearFallo(
                        "El usuario no existe.", CodigosError.UsuarioInactivo);
                }

                if (usuario.IdUsuario == SesionActual.Instancia.IdUsuario && !estado)
                {
                    return ResultadoOperacion.CrearFallo(
                        "No puede desactivar su propio usuario.", CodigosError.SinPermiso);
                }

                usuario.Estado = estado;
                _repositorio.Actualizar(usuario);
                return ResultadoOperacion.CrearExito(
                    estado ? "Usuario activado." : "Usuario desactivado.");
            }
            catch (Exception ex)
            {
                ErrorTraducido traducido = ErrorMapper.Traducir(ex, "CambiarEstadoUsuario");
                return ResultadoOperacion.CrearFallo(traducido.Mensaje, traducido.Codigo);
            }
        }

        public ResultadoOperacion CambiarContrasena(int idUsuario, string contrasenaNueva)
        {
            if (!SesionActual.Instancia.HaySesion)
            {
                return ResultadoOperacion.CrearFallo(
                    "La sesión expiró. Inicie sesión de nuevo.", CodigosError.SinSesion);
            }

            if (!SesionActual.Instancia.EsAdministrador &&
                SesionActual.Instancia.IdUsuario != idUsuario)
            {
                return ResultadoOperacion.CrearFallo(
                    "No puede cambiar la contraseña de otro usuario.", CodigosError.SinPermiso);
            }

            if (idUsuario <= 0 || string.IsNullOrWhiteSpace(contrasenaNueva))
            {
                return ResultadoOperacion.CrearFallo(
                    "La contraseña nueva es obligatoria.", CodigosError.DatoObligatorio);
            }

            try
            {
                _repositorio.CambiarContrasena(idUsuario, HashService.Hash(contrasenaNueva));
                return ResultadoOperacion.CrearExito("Contraseña actualizada correctamente.");
            }
            catch (Exception ex)
            {
                ErrorTraducido traducido = ErrorMapper.Traducir(ex, "CambiarContrasena");
                return ResultadoOperacion.CrearFallo(traducido.Mensaje, traducido.Codigo);
            }
        }

        public ResultadoOperacion<List<Usuario>> Listar(string filtro = null,
            string rol = null, bool? estado = null)
        {
            ResultadoOperacion permiso = ExigirAdministrador();
            if (permiso != null)
            {
                return ResultadoOperacion.CrearFallo<List<Usuario>>(permiso.Mensaje, permiso.Codigo);
            }

            try
            {
                List<Usuario> usuarios = _repositorio.Listar(
                    Validador.Limpiar(filtro),
                    string.IsNullOrWhiteSpace(rol) ? null : rol,
                    estado);
                return ResultadoOperacion.CrearExito(usuarios);
            }
            catch (Exception ex)
            {
                ErrorTraducido traducido = ErrorMapper.Traducir(ex, "ListarUsuarios");
                return ResultadoOperacion.CrearFallo<List<Usuario>>(traducido.Mensaje, traducido.Codigo);
            }
        }

        public ResultadoOperacion<List<Usuario>> ObtenerClientes()
        {
            return Listar(null, "Cliente", true);
        }

        private static ResultadoOperacion ExigirAdministrador()
        {
            if (!SesionActual.Instancia.HaySesion)
            {
                return ResultadoOperacion.CrearFallo(
                    "La sesión expiró. Inicie sesión de nuevo.", CodigosError.SinSesion);
            }

            if (!SesionActual.Instancia.EsAdministrador)
            {
                return ResultadoOperacion.CrearFallo(
                    "No tiene permisos para realizar esta operación.", CodigosError.SinPermiso);
            }

            return null;
        }

        private static string ValidarDatos(Usuario usuario, string contrasena)
        {
            if (string.IsNullOrWhiteSpace(usuario.Nombre))
            {
                return "El nombre es obligatorio.";
            }

            if (usuario.Nombre.Length > 100)
            {
                return "El nombre no puede superar 100 caracteres.";
            }

            if (!Validador.CorreoValido(usuario.Correo))
            {
                return "Indique un correo válido.";
            }

            if (usuario.Correo.Length > 120)
            {
                return "El correo no puede superar 120 caracteres.";
            }

            if (contrasena != null && string.IsNullOrWhiteSpace(contrasena))
            {
                return "La contraseña es obligatoria.";
            }

            return null;
        }
    }
}
