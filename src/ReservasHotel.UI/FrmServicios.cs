using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using ReservasHotel.BL;
using ReservasHotel.Entities;
using ReservasHotel.UI.Controles;

namespace ReservasHotel.UI
{
    /// <summary>
    /// Administración de habitaciones (tabla Servicios): alta, edición, activación y baja.
    /// Solo el administrador; la BL vuelve a validar el permiso en cada operación.
    /// </summary>
    public partial class FrmServicios : FrmModulo
    {
        private const string UnidadNoches = "Noches";
        private const string UnidadHoras = "Horas";
        private const string UnidadMinutos = "Minutos";

        private List<Servicio> _lista = new List<Servicio>();
        private Servicio _seleccionado;
        private bool _cargando = true;

        public FrmServicios()
        {
            InitializeComponent();
            encabezado.Acciones.Controls.Add(botonNuevo);
            ConfigurarGrid();
            ConfigurarFormulario();
            ConfigurarEventos();
        }

        /// <summary>
        /// Fila del grid: el mismo servicio con la duración y el estado ya legibles.
        /// </summary>
        private sealed class FilaServicio
        {
            public Servicio Origen { get; set; }
            public string Nombre { get; set; }
            public string Descripcion { get; set; }
            public decimal Precio { get; set; }
            public string DuracionTexto { get; set; }
            public string EstadoTexto { get; set; }
        }

        private void ConfigurarGrid()
        {
            EstiloGrid.Aplicar(gridServicios, false);
            EstiloGrid.Columna(gridServicios, "Nombre", "Nombre", 24);
            EstiloGrid.Columna(gridServicios, "Descripcion", "Descripción", 30);
            EstiloGrid.Columna(gridServicios, "Precio", "Precio", EstiloGrid.FormatoMoneda, 14,
                DataGridViewContentAlignment.MiddleRight);
            EstiloGrid.Columna(gridServicios, "DuracionTexto", "Duración", 14);
            EstiloGrid.Columna(gridServicios, "EstadoTexto", "Estado", 14);
            EstiloGrid.PintarEstado(gridServicios, "EstadoTexto");
        }

        private void ConfigurarFormulario()
        {
            comboFiltroEstado.Items.AddRange(new object[] { "Todas", "Activas", "Inactivas" });
            comboFiltroEstado.SelectedIndex = 0;
            comboUnidad.Items.AddRange(new object[] { UnidadNoches, UnidadHoras, UnidadMinutos });
            new ToolTip().SetToolTip(campoBuscar, "Buscar por nombre o descripción");
            Nuevo();
        }

        private void ConfigurarEventos()
        {
            botonNuevo.Click += delegate { Nuevo(); };
            botonGuardar.Click += AlGuardar;
            botonEstado.Click += AlCambiarEstado;
            botonEliminar.Click += AlEliminar;

            campoBuscar.TextoCambiado += delegate { AplicarFiltro(null); };
            comboFiltroEstado.SelectedIndexChanged += delegate
            {
                if (!_cargando)
                {
                    AplicarFiltro(null);
                }
            };

            gridServicios.SelectionChanged += AlCambiarSeleccion;
            campoNombre.TextoCambiado += delegate { campoNombre.LimpiarError(errores); };
        }

        public override void Recargar()
        {
            CargarLista(null);
        }

        private void CargarLista(int? idParaSeleccionar)
        {
            ResultadoOperacion<List<Servicio>> resultado =
                Llamar(() => new ServicioService().Listar(false));

            if (resultado == null)
            {
                return;
            }

            if (!resultado.Exito)
            {
                Mensajes.Mostrar(this, resultado);
                return;
            }

            _lista = resultado.Datos.OrderBy(s => s.Nombre).ToList();
            _cargando = false;
            AplicarFiltro(idParaSeleccionar);
        }

        private void AplicarFiltro(int? idParaSeleccionar)
        {
            string texto = campoBuscar.Texto.Trim();
            CompareInfo comparar = CultureInfo.CurrentCulture.CompareInfo;
            CompareOptions opciones = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;

            IEnumerable<Servicio> filtradas = _lista;
            if (comboFiltroEstado.SelectedIndex == 1)
            {
                filtradas = filtradas.Where(s => s.Estado);
            }
            else if (comboFiltroEstado.SelectedIndex == 2)
            {
                filtradas = filtradas.Where(s => !s.Estado);
            }

            if (texto.Length > 0)
            {
                filtradas = filtradas.Where(s =>
                    comparar.IndexOf(s.Nombre ?? string.Empty, texto, opciones) >= 0 ||
                    comparar.IndexOf(s.Descripcion ?? string.Empty, texto, opciones) >= 0);
            }

            List<FilaServicio> filas = filtradas.Select(s => new FilaServicio
            {
                Origen = s,
                Nombre = s.Nombre,
                Descripcion = s.Descripcion,
                Precio = s.Precio,
                DuracionTexto = TextoDuracion(s.Duracion),
                EstadoTexto = s.Estado ? "Activa" : "Inactiva"
            }).ToList();

            int? idActual = idParaSeleccionar ?? (_seleccionado == null ? (int?)null : _seleccionado.IdServicio);

            _cargando = true;
            gridServicios.DataSource = filas;
            gridServicios.ClearSelection();
            _cargando = false;

            lblContador.Text = filas.Count + (filas.Count == 1 ? " habitación" : " habitaciones");

            if (idActual.HasValue)
            {
                foreach (DataGridViewRow fila in gridServicios.Rows)
                {
                    FilaServicio datos = fila.DataBoundItem as FilaServicio;
                    if (datos != null && datos.Origen.IdServicio == idActual.Value)
                    {
                        fila.Selected = true;
                        break;
                    }
                }
            }
        }

        private static string TextoDuracion(int minutos)
        {
            if (minutos % 1440 == 0)
            {
                int noches = minutos / 1440;
                return noches + (noches == 1 ? " noche" : " noches");
            }

            if (minutos % 60 == 0)
            {
                return (minutos / 60) + " h";
            }

            return minutos + " min";
        }

        // ---- Edición --------------------------------------------------------------------

        private void AlCambiarSeleccion(object sender, EventArgs e)
        {
            if (_cargando || gridServicios.SelectedRows.Count == 0)
            {
                return;
            }

            FilaServicio fila = gridServicios.SelectedRows[0].DataBoundItem as FilaServicio;
            if (fila != null)
            {
                CargarEdicion(fila.Origen);
            }
        }

        private void Nuevo()
        {
            _seleccionado = null;
            lblTituloEdicion.Text = "Nueva habitación";
            campoNombre.Texto = string.Empty;
            campoNombre.LimpiarError(errores);
            txtDescripcion.Text = string.Empty;
            numPrecio.Value = 0;
            numDuracion.Value = 1;
            comboUnidad.SelectedItem = UnidadNoches;
            chkActiva.Checked = true;
            botonEstado.Enabled = false;
            botonEstado.Text = "Desactivar";
            botonEliminar.Enabled = false;

            if (gridServicios.Rows.Count > 0)
            {
                bool previo = _cargando;
                _cargando = true;
                gridServicios.ClearSelection();
                _cargando = previo;
            }

            campoNombre.Enfocar();
        }

        private void CargarEdicion(Servicio servicio)
        {
            _seleccionado = servicio;
            lblTituloEdicion.Text = "Editar habitación";
            campoNombre.Texto = servicio.Nombre ?? string.Empty;
            campoNombre.LimpiarError(errores);
            txtDescripcion.Text = servicio.Descripcion ?? string.Empty;
            numPrecio.Value = Math.Min(numPrecio.Maximum, Math.Max(numPrecio.Minimum, servicio.Precio));

            if (servicio.Duracion % 1440 == 0)
            {
                numDuracion.Value = Math.Max(1, servicio.Duracion / 1440);
                comboUnidad.SelectedItem = UnidadNoches;
            }
            else if (servicio.Duracion % 60 == 0)
            {
                numDuracion.Value = Math.Max(1, servicio.Duracion / 60);
                comboUnidad.SelectedItem = UnidadHoras;
            }
            else
            {
                numDuracion.Value = Math.Min(numDuracion.Maximum, Math.Max(1, servicio.Duracion));
                comboUnidad.SelectedItem = UnidadMinutos;
            }

            chkActiva.Checked = servicio.Estado;
            botonEstado.Enabled = true;
            botonEstado.Text = servicio.Estado ? "Desactivar" : "Activar";
            botonEliminar.Enabled = true;
        }

        private int DuracionEnMinutos()
        {
            int cantidad = (int)numDuracion.Value;
            switch (Convert.ToString(comboUnidad.SelectedItem))
            {
                case UnidadNoches: return cantidad * 1440;
                case UnidadHoras: return cantidad * 60;
                default: return cantidad;
            }
        }

        private void AlGuardar(object sender, EventArgs e)
        {
            string nombre = campoNombre.Texto.Trim();
            if (nombre.Length == 0)
            {
                campoNombre.MostrarError(errores, "Ingrese el nombre de la habitación.");
                campoNombre.Enfocar();
                return;
            }

            string descripcion = txtDescripcion.Text.Trim();
            Servicio servicio = new Servicio
            {
                IdServicio = _seleccionado == null ? 0 : _seleccionado.IdServicio,
                Nombre = nombre,
                Descripcion = descripcion.Length == 0 ? null : descripcion,
                Precio = numPrecio.Value,
                Duracion = DuracionEnMinutos(),
                Estado = chkActiva.Checked
            };

            ResultadoOperacion resultado;
            int idGuardado = servicio.IdServicio;

            if (_seleccionado == null)
            {
                ResultadoOperacion<int> alta = Llamar(() => new ServicioService().Insertar(servicio));
                if (alta != null && alta.Exito)
                {
                    idGuardado = alta.Datos;
                }

                resultado = alta;
            }
            else
            {
                resultado = Llamar(() => new ServicioService().Actualizar(servicio));
            }

            if (resultado == null)
            {
                return;
            }

            Mensajes.Mostrar(this, resultado);
            if (resultado.Exito)
            {
                CargarLista(idGuardado);
            }
        }

        private void AlCambiarEstado(object sender, EventArgs e)
        {
            if (_seleccionado == null)
            {
                return;
            }

            bool nuevoEstado = !_seleccionado.Estado;
            if (!nuevoEstado && !Mensajes.Confirmar(FindForm(),
                "¿Desactivar \"" + _seleccionado.Nombre + "\"? Dejará de aparecer para nuevas reservas."))
            {
                return;
            }

            int id = _seleccionado.IdServicio;
            ResultadoOperacion resultado = Llamar(() => new ServicioService().CambiarEstado(id, nuevoEstado));
            if (resultado == null)
            {
                return;
            }

            Mensajes.Mostrar(this, resultado);
            if (resultado.Exito)
            {
                CargarLista(id);
                Servicio actualizado = _lista.FirstOrDefault(s => s.IdServicio == id);
                if (actualizado != null)
                {
                    CargarEdicion(actualizado);
                }
            }
        }

        private void AlEliminar(object sender, EventArgs e)
        {
            if (_seleccionado == null)
            {
                return;
            }

            if (!Mensajes.Confirmar(FindForm(),
                "¿Eliminar \"" + _seleccionado.Nombre + "\" de forma definitiva?"))
            {
                return;
            }

            int id = _seleccionado.IdServicio;
            ResultadoOperacion resultado = Llamar(() => new ServicioService().Eliminar(id));
            if (resultado == null)
            {
                return;
            }

            Mensajes.Mostrar(this, resultado);
            if (resultado.Exito)
            {
                Nuevo();
                CargarLista(null);
            }
        }
    }
}
