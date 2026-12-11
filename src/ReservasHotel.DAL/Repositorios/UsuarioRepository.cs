using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ReservasHotel.Entities;

namespace ReservasHotel.DAL.Repositorios
{
    public sealed class UsuarioRepository : RepositorioBase, IUsuarioRepository
    {
        public Usuario Autenticar(string correo, string hash)
        {
            return Ejecutar("dbo.sp_Login", comando =>
            {
                comando.Parameters.Add(Parametro("@Correo", SqlDbType.NVarChar, 120, correo));
                comando.Parameters.Add(Parametro("@Contrasena", SqlDbType.NVarChar, 256, hash));
                return LeerUno(comando, MapearUsuario);
            });
        }

        public int Registrar(Usuario usuario, string hash)
        {
            return InsertarConRol("dbo.sp_RegistrarUsuario", usuario, hash, usuario.Rol);
        }

        public int RegistrarCliente(Usuario usuario, string hash)
        {
            return InsertarConRol("dbo.sp_RegistrarCliente", usuario, hash, null);
        }

        private int InsertarConRol(string procedimiento, Usuario usuario, string hash, string rol)
        {
            return Ejecutar(procedimiento, comando =>
            {
                comando.Parameters.Add(Parametro("@Nombre", SqlDbType.NVarChar, 100, usuario.Nombre));
                comando.Parameters.Add(Parametro("@Correo", SqlDbType.NVarChar, 120, usuario.Correo));
                comando.Parameters.Add(Parametro("@Contrasena", SqlDbType.NVarChar, 256, hash));

                if (rol != null)
                {
                    comando.Parameters.Add(Parametro("@Rol", SqlDbType.NVarChar, 20, rol));
                    comando.Parameters.Add(Parametro("@Estado", SqlDbType.Bit, usuario.Estado));
                }

                SqlParameter id = ParametroSalida("@IdUsuario", SqlDbType.Int);
                comando.Parameters.Add(id);
                EjecutarNoConsulta(comando);
                return Convert.ToInt32(id.Value);
            });
        }

        public void Actualizar(Usuario usuario)
        {
            Ejecutar("dbo.sp_ActualizarUsuario", comando =>
            {
                comando.Parameters.Add(Parametro("@IdUsuario", SqlDbType.Int, usuario.IdUsuario));
                comando.Parameters.Add(Parametro("@Nombre", SqlDbType.NVarChar, 100, usuario.Nombre));
                comando.Parameters.Add(Parametro("@Correo", SqlDbType.NVarChar, 120, usuario.Correo));
                comando.Parameters.Add(Parametro("@Rol", SqlDbType.NVarChar, 20, usuario.Rol));
                comando.Parameters.Add(Parametro("@Estado", SqlDbType.Bit, usuario.Estado));
                return EjecutarNoConsulta(comando);
            });
        }

        public void CambiarContrasena(int idUsuario, string hashNuevo)
        {
            Ejecutar("dbo.sp_CambiarContrasena", comando =>
            {
                comando.Parameters.Add(Parametro("@IdUsuario", SqlDbType.Int, idUsuario));
                comando.Parameters.Add(Parametro("@ContrasenaNueva", SqlDbType.NVarChar, 256, hashNuevo));
                return EjecutarNoConsulta(comando);
            });
        }

        public List<Usuario> Listar(string filtro = null, string rol = null, bool? estado = null)
        {
            return Ejecutar("dbo.sp_ListarUsuarios", comando =>
            {
                comando.Parameters.Add(Parametro("@Filtro", SqlDbType.NVarChar, 120, filtro));
                comando.Parameters.Add(Parametro("@Rol", SqlDbType.NVarChar, 20, rol));
                comando.Parameters.Add(Parametro("@Estado", SqlDbType.Bit, estado.HasValue ? (object)estado.Value : null));
                return LeerLista(comando, MapearUsuario);
            });
        }

        private static Usuario MapearUsuario(SqlDataReader lector)
        {
            return new Usuario
            {
                IdUsuario = Entero(lector, "IdUsuario"),
                Nombre = Texto(lector, "Nombre"),
                Correo = Texto(lector, "Correo"),
                Rol = Texto(lector, "Rol"),
                Estado = Booleano(lector, "Estado")
            };
        }
    }
}
