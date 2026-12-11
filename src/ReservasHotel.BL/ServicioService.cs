using System;
using System.Collections.Generic;
using ReservasHotel.DAL;
using ReservasHotel.Entities;

namespace ReservasHotel.BL
{
    public class ServicioService
    {
        private readonly IServicioRepository _repositorio;

        public ServicioService()
            : this(RepositorioFactory.CrearServicioRepository())
        {
        }

        public ServicioService(IServicioRepository repositorio)
        {
            if (repositorio == null)
            {
                throw new ArgumentNullException(nameof(repositorio));
            }

            _repositorio = repositorio;
        }

        public ResultadoOperacion<List<Servicio>> Listar(bool soloActivos = false)
        {
            if (!SesionActual.Instancia.HaySesion)
            {
                return ResultadoOperacion.CrearFallo<List<Servicio>>(
                    "La sesión expiró. Inicie sesión de nuevo.", CodigosError.SinSesion);
            }

            if (!soloActivos && !SesionActual.Instancia.EsAdministrador)
            {
                return ResultadoOperacion.CrearFallo<List<Servicio>>(
                    "No tiene permisos para ver el inventario completo.", CodigosError.SinPermiso);
            }

            try
            {
                return ResultadoOperacion.CrearExito(_repositorio.Listar(soloActivos));
            }
            catch (Exception ex)
            {
                ErrorTraducido traducido = ErrorMapper.Traducir(ex, "ListarServicios");
                return ResultadoOperacion.CrearFallo<List<Servicio>>(traducido.Mensaje, traducido.Codigo);
            }
        }

        public ResultadoOperacion<List<Servicio>> ListarActivos()
        {
            return Listar(true);
        }

        public ResultadoOperacion<int> Insertar(Servicio servicio)
        {
            ResultadoOperacion permiso = ExigirAdministrador();
            if (permiso != null)
            {
                return ResultadoOperacion.CrearFallo<int>(permiso.Mensaje, permiso.Codigo);
            }

            string error = Validar(servicio);
            if (error != null)
            {
                return ResultadoOperacion.CrearFallo<int>(error, CodigosError.ParametrosInvalidos);
            }

            try
            {
                int id = _repositorio.Insertar(servicio);
                return ResultadoOperacion.CrearExito(id, "Servicio registrado correctamente.");
            }
            catch (Exception ex)
            {
                ErrorTraducido traducido = ErrorMapper.Traducir(ex, "InsertarServicio");
                return ResultadoOperacion.CrearFallo<int>(traducido.Mensaje, traducido.Codigo);
            }
        }

        public ResultadoOperacion Actualizar(Servicio servicio)
        {
            ResultadoOperacion permiso = ExigirAdministrador();
            if (permiso != null)
            {
                return permiso;
            }

            if (servicio == null || servicio.IdServicio <= 0)
            {
                return ResultadoOperacion.CrearFallo(
                    "Seleccione un servicio válido.", CodigosError.ParametrosInvalidos);
            }

            string error = Validar(servicio);
            if (error != null)
            {
                return ResultadoOperacion.CrearFallo(error, CodigosError.ParametrosInvalidos);
            }

            try
            {
                _repositorio.Actualizar(servicio);
                return ResultadoOperacion.CrearExito("Servicio actualizado correctamente.");
            }
            catch (Exception ex)
            {
                ErrorTraducido traducido = ErrorMapper.Traducir(ex, "ActualizarServicio");
                return ResultadoOperacion.CrearFallo(traducido.Mensaje, traducido.Codigo);
            }
        }

        public ResultadoOperacion CambiarEstado(int idServicio, bool estado)
        {
            ResultadoOperacion permiso = ExigirAdministrador();
            if (permiso != null)
            {
                return permiso;
            }

            if (idServicio <= 0)
            {
                return ResultadoOperacion.CrearFallo(
                    "Seleccione un servicio válido.", CodigosError.ParametrosInvalidos);
            }

            try
            {
                _repositorio.CambiarEstado(idServicio, estado);
                return ResultadoOperacion.CrearExito(
                    estado ? "Servicio activado." : "Servicio desactivado.");
            }
            catch (Exception ex)
            {
                ErrorTraducido traducido = ErrorMapper.Traducir(ex, "CambiarEstadoServicio");
                return ResultadoOperacion.CrearFallo(traducido.Mensaje, traducido.Codigo);
            }
        }

        public ResultadoOperacion Eliminar(int idServicio)
        {
            ResultadoOperacion permiso = ExigirAdministrador();
            if (permiso != null)
            {
                return permiso;
            }

            if (idServicio <= 0)
            {
                return ResultadoOperacion.CrearFallo(
                    "Seleccione un servicio válido.", CodigosError.ParametrosInvalidos);
            }

            try
            {
                _repositorio.Eliminar(idServicio);
                return ResultadoOperacion.CrearExito("Servicio eliminado correctamente.");
            }
            catch (Exception ex)
            {
                ErrorTraducido traducido = ErrorMapper.Traducir(ex, "EliminarServicio");
                return ResultadoOperacion.CrearFallo(traducido.Mensaje, traducido.Codigo);
            }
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
                    "No tiene permisos para administrar servicios.", CodigosError.SinPermiso);
            }

            return null;
        }

        private static string Validar(Servicio servicio)
        {
            if (servicio == null)
            {
                return "Complete los datos del servicio.";
            }

            servicio.Nombre = Validador.Limpiar(servicio.Nombre);
            servicio.Descripcion = Validador.Limpiar(servicio.Descripcion);

            if (string.IsNullOrWhiteSpace(servicio.Nombre))
            {
                return "El nombre del servicio es obligatorio.";
            }

            if (servicio.Nombre.Length > 100)
            {
                return "El nombre no puede superar 100 caracteres.";
            }

            if (servicio.Descripcion.Length > 250)
            {
                return "La descripción no puede superar 250 caracteres.";
            }

            if (servicio.Precio < 0)
            {
                return "El precio debe ser mayor o igual a cero.";
            }

            if (servicio.Duracion <= 0)
            {
                return "La duración debe ser mayor que cero minutos.";
            }

            return null;
        }
    }
}
