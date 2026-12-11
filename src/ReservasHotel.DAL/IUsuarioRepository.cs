using System.Collections.Generic;
using ReservasHotel.Entities;

namespace ReservasHotel.DAL
{
    public interface IUsuarioRepository
    {
        Usuario Autenticar(string correo, string hash);

        int Registrar(Usuario usuario, string hash);

        int RegistrarCliente(Usuario usuario, string hash);

        void Actualizar(Usuario usuario);

        void CambiarContrasena(int idUsuario, string hashNuevo);

        List<Usuario> Listar(string filtro = null, string rol = null, bool? estado = null);
    }
}
