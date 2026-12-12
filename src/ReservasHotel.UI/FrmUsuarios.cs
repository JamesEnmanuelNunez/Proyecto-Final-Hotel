using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ReservasHotel.BL;
using ReservasHotel.Entities;
using ReservasHotel.UI.Controles;

namespace ReservasHotel.UI
{
    /// <summary>
    /// Administración de usuarios: alta, edición, roles, activación y restablecimiento de clave.
    /// Solo el administrador; la BL vuelve a validar el permiso en cada operación.
    /// </summary>
    public partial class FrmUsuarios : FrmModulo
    {
        private const int LongitudMinimaClave = 6;
        private const string RolAdministrador = "Administrador";
        private const string RolCliente = "Cliente";

        private Usuario _seleccionado;
        private bool _cargando = true;

        public FrmUsuarios()
        {
            InitializeComponent();
            encabezado.Acciones.Controls.Add(botonNuevo);
            ConfigurarGrid();
            ConfigurarFormulario();
            ConfigurarEventos();
        }

        /// <summary>
        /// Fila del grid: el usuario con el estado ya legible.
        /// </summary>
        private sealed class FilaUsuario
        {
            public Usuario Origen { get; set; }
            public string Nombre { get; set; }
            public string Correo { get; set; }
            public string Rol { get; set; }
            public string EstadoTexto { get; set; }
        }

        private void ConfigurarGrid()
        {
            EstiloGrid.Aplicar(gridUsuarios, false);
            EstiloGrid.Columna(gridUsuarios, "Nombre", "Nombre", 28);
            EstiloGrid.Columna(gridUsuarios, "Correo", "Correo", 34);
            EstiloGrid.Columna(gridUsuarios, "Rol", "Rol", 20);
            EstiloGrid.Columna(gridUsuarios, "EstadoTexto", "Estado", 18);
            EstiloGrid.PintarEstado(gridUsuarios, "Rol");
            EstiloGrid.PintarEstado(gridUsuarios, "EstadoTexto");
        }

        private void ConfigurarFormulario()
        {
            comboFiltroRol.Items.AddRange(new object[] { "Todos los roles", RolAdministrador, RolCliente });
            comboFiltroRol.SelectedIndex = 0;
            comboFiltroEstado.Items.AddRange(new object[] { "Todos", "Activos", "Inactivos" });
            comboFiltroEstado.SelectedIndex = 0;
            comboRol.Items.AddRange(new object[] { RolCliente, RolAdministrador });
            new ToolTip().SetToolTip(campoBuscar, "Buscar por nombre o correo");
            Nuevo();
        }

        private void ConfigurarEventos()
        {
            botonNuevo.Click += delegate { Nuevo(); };
            botonGuardar.Click += AlGuardar;
            botonEstado.Click += AlCambiarEstado;
            botonClave.Click += AlRestablecerClave;

            // Debounce: se consulta 300 ms después de la última tecla.
            campoBuscar.TextoCambiado += delegate
            {
                temporizadorBusqueda.Stop();
                temporizadorBusqueda.Start();
            };
            temporizadorBusqueda.Tick += delegate
            {
                temporizadorBusqueda.Stop();
                if (!_cargando)
                {
                    CargarLista(null);
                }
            };

            comboFiltroRol.SelectedIndexChanged += AlCambiarFiltro;
            comboFiltroEstado.SelectedIndexChanged += AlCambiarFiltro;

            gridUsuarios.SelectionChanged += AlCambiarSeleccion;
            campoNombre.TextoCambiado += delegate { campoNombre.LimpiarError(errores); };
            campoCorreo.TextoCambiado += delegate { campoCorreo.LimpiarError(errores); };
            campoClave.TextoCambiado += delegate { campoClave.LimpiarError(errores); };
        }

        public override void Recargar()
        {
            CargarLista(null);
        }

        private void AlCambiarFiltro(object sender, EventArgs e)
        {
            if (!_cargando)
            {
                CargarLista(null);
            }
        }

        private void CargarLista(int? idParaSeleccionar)
        {
            string filtro = campoBuscar.Texto.Trim();
            string rol = comboFiltroRol.SelectedIndex > 0
                ? Convert.ToString(comboFiltroRol.SelectedItem)
                : null;
            bool? estado = comboFiltroEstado.SelectedIndex == 1
                ? (bool?)true
                : (comboFiltroEstado.SelectedIndex == 2 ? (bool?)false : null);

            ResultadoOperacion<List<Usuario>> resultado =
                Llamar(() => new UsuarioService().Listar(filtro, rol, estado));

            if (resultado == null)
            {
                return;
            }

            if (!resultado.Exito)
            {
                Mensajes.Mostrar(this, resultado);
                return;
            }

            int? idActual = idParaSeleccionar ??
                (_seleccionado == null ? (int?)null : _seleccionado.IdUsuario);

            List<FilaUsuario> filas = resultado.Datos
                .OrderBy(u => u.Nombre)
                .Select(u => new FilaUsuario
                {
                    Origen = u,
                    Nombre = u.Nombre,
                    Correo = u.Correo,
                    Rol = u.Rol,
                    EstadoTexto = u.Estado ? "Activo" : "Inactivo"
                }).ToList();

            _cargando = true;
            gridUsuarios.DataSource = filas;
            gridUsuarios.ClearSelection();
            _cargando = false;

            lblContador.Text = filas.Count + (filas.Count == 1 ? " usuario" : " usuarios");

            if (idActual.HasValue)
            {
                foreach (DataGridViewRow fila in gridUsuarios.Rows)
                {
                    FilaUsuario datos = fila.DataBoundItem as FilaUsuario;
                    if (datos != null && datos.Origen.IdUsuario == idActual.Value)
                    {
                        fila.Selected = true;
                        break;
                    }
                }
            }
        }

        // ---- Edición --------------------------------------------------------------------

        private void AlCambiarSeleccion(object sender, EventArgs e)
        {
            if (_cargando || gridUsuarios.SelectedRows.Count == 0)
            {
                return;
            }

            FilaUsuario fila = gridUsuarios.SelectedRows[0].DataBoundItem as FilaUsuario;
            if (fila != null)
            {
                CargarEdicion(fila.Origen);
            }
        }

        private void Nuevo()
        {
            _seleccionado = null;
            lblTituloEdicion.Text = "Nuevo usuario";
            campoNombre.Texto = string.Empty;
            campoCorreo.Texto = string.Empty;
            campoClave.Texto = string.Empty;
            campoNombre.LimpiarError(errores);
            campoCorreo.LimpiarError(errores);
            campoClave.LimpiarError(errores);

            comboRol.SelectedItem = RolCliente;
            comboRol.Enabled = true;
            chkActivo.Checked = true;
            chkActivo.Enabled = true;

            lblClave.Visible = true;
            campoClave.Visible = true;
            botonEstado.Enabled = false;
            botonEstado.Text = "Desactivar";
            botonClave.Enabled = false;

            if (gridUsuarios.Rows.Count > 0)
            {
                bool previo = _cargando;
                _cargando = true;
                gridUsuarios.ClearSelection();
                _cargando = previo;
            }

            campoNombre.Enfocar();
        }

        private void CargarEdicion(Usuario usuario)
        {
            _seleccionado = usuario;
            lblTituloEdicion.Text = "Editar usuario";
            campoNombre.Texto = usuario.Nombre ?? string.Empty;
            campoCorreo.Texto = usuario.Correo ?? string.Empty;
            campoNombre.LimpiarError(errores);
            campoCorreo.LimpiarError(errores);
            comboRol.SelectedItem = usuario.Rol;
            chkActivo.Checked = usuario.Estado;

            // En edición la contraseña no se muestra: se cambia con "Restablecer clave".
            lblClave.Visible = false;
            campoClave.Visible = false;
            campoClave.Texto = string.Empty;

            // Nadie puede quitarse el rol ni desactivarse a sí mismo.
            bool esYo = usuario.IdUsuario == SesionActual.Instancia.IdUsuario;
            comboRol.Enabled = !esYo;
            chkActivo.Enabled = !esYo;
            botonEstado.Enabled = !esYo;
            botonEstado.Text = usuario.Estado ? "Desactivar" : "Activar";
            botonClave.Enabled = true;
        }

        private void AlGuardar(object sender, EventArgs e)
        {
            string nombre = campoNombre.Texto.Trim();
            string correo = campoCorreo.Texto.Trim();
            string clave = campoClave.Texto;
            bool esNuevo = _seleccionado == null;
            CampoTexto primerError = null;

            if (nombre.Length == 0)
            {
                campoNombre.MostrarError(errores, "Ingrese el nombre del usuario.");
                primerError = campoNombre;
            }

            if (correo.Length == 0)
            {
                campoCorreo.MostrarError(errores, "Ingrese el correo electrónico.");
                primerError = primerError ?? campoCorreo;
            }
            else if (!Validaciones.CorreoValido(correo))
            {
                campoCorreo.MostrarError(errores, "Indique un correo electrónico válido.");
                primerError = primerError ?? campoCorreo;
            }

            if (esNuevo && clave.Length < LongitudMinimaClave)
            {
                campoClave.MostrarError(errores,
                    "La contraseña debe tener al menos " + LongitudMinimaClave + " caracteres.");
                primerError = primerError ?? campoClave;
            }

            if (primerError != null)
            {
                primerError.Enfocar();
                return;
            }

            Usuario usuario = new Usuario
            {
                IdUsuario = esNuevo ? 0 : _seleccionado.IdUsuario,
                Nombre = nombre,
                Correo = correo,
                Rol = Convert.ToString(comboRol.SelectedItem),
                Estado = chkActivo.Checked
            };

            ResultadoOperacion resultado;
            int idGuardado = usuario.IdUsuario;

            if (esNuevo)
            {
                ResultadoOperacion<int> alta = Llamar(() => new UsuarioService().RegistrarUsuario(usuario, clave));
                if (alta != null && alta.Exito)
                {
                    idGuardado = alta.Datos;
                }

                resultado = alta;
            }
            else
            {
                resultado = Llamar(() => new UsuarioService().ActualizarUsuario(usuario));
            }

            if (resultado == null)
            {
                return;
            }

            Mensajes.Mostrar(this, resultado);
            if (!resultado.Exito)
            {
                return;
            }

            if (esNuevo)
            {
                Nuevo();
            }

            CargarLista(idGuardado);
        }

        private void AlCambiarEstado(object sender, EventArgs e)
        {
            if (_seleccionado == null)
            {
                return;
            }

            bool nuevoEstado = !_seleccionado.Estado;
            if (!nuevoEstado && !Mensajes.Confirmar(FindForm(),
                "¿Desactivar a \"" + _seleccionado.Nombre + "\"? No podrá iniciar sesión."))
            {
                return;
            }

            int id = _seleccionado.IdUsuario;
            ResultadoOperacion resultado =
                Llamar(() => new UsuarioService().CambiarEstadoUsuario(id, nuevoEstado));

            if (resultado == null)
            {
                return;
            }

            Mensajes.Mostrar(this, resultado);
            if (resultado.Exito)
            {
                CargarLista(id);
            }
        }

        private void AlRestablecerClave(object sender, EventArgs e)
        {
            if (_seleccionado == null)
            {
                return;
            }

            using (FrmClaveNueva dialogo = new FrmClaveNueva(_seleccionado))
            {
                dialogo.ShowDialog(FindForm());
            }
        }
    }
}
