using System.Collections.Generic;
using ReservasHotel.Entities;

namespace ReservasHotel.DAL
{
    public interface IServicioRepository
    {
        List<Servicio> Listar(bool soloActivos = false);

        int Insertar(Servicio servicio);

        void Actualizar(Servicio servicio);

        void CambiarEstado(int idServicio, bool estado);

        void Eliminar(int idServicio);
    }
}
