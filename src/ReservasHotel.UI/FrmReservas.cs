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
    /// Reservas: alta de estadías o bloques por horas, reprogramación, cancelación y
    /// consulta. La disponibilidad la decide el procedimiento almacenado, no este formulario.
    /// </summary>
    public partial class FrmReservas : FrmModulo
    {
        private const string TodasLasHabitaciones = "Todas las habitaciones";
        private const int DiasOcupacion = 60;

        private readonly bool _admin = SesionActual.Instancia.EsAdministrador;
        private List<Reserva> _lista = new List<Reserva>();
        private bool _cargando = true;

        public FrmReservas()
        {
            InitializeComponent();
            ConfigurarAcciones();
            ConfigurarGrid();
            ConfigurarFormulario();
            ConfigurarEventos();
        }

        private void ConfigurarAcciones()
        {
            encabezado.Acciones.Controls.Add(botonReprogramar);
            encabezado.Acciones.Controls.Add(botonCancelarReserva);
            if (_admin)
            {
                encabezado.Acciones.Controls.Add(botonCompletar);
            }
        }

        private void ConfigurarGrid()
        {
            EstiloGrid.Aplicar(gridReservas, true);
            EstiloGrid.Columna(gridReservas, "IdReserva", "#", 8);
            EstiloGrid.Columna(gridReservas, "Servicio", "Habitación", 22);
            if (_admin)
            {
                EstiloGrid.Columna(gridReservas, "Cliente", "Cliente", 20);
            }

            EstiloGrid.Columna(gridReservas, "FechaHora", "Entrada", EstiloGrid.FormatoFechaHora, 19);
            EstiloGrid.Columna(gridReservas, "FechaHoraFin", "Salida", EstiloGrid.FormatoFechaHora, 19);
            EstiloGrid.Columna(gridReservas, "Precio", "Precio", EstiloGrid.FormatoMoneda, 14,
                DataGridViewContentAlignment.MiddleRight);
            EstiloGrid.Columna(gridReservas, "Estado", "Estado", 15);
            EstiloGrid.PintarEstado(gridReservas, "Estado");
        }

        private void ConfigurarFormulario()
        {
            comboFiltroEstado.Items.AddRange(new object[]
            {
                "Todos los estados", "Confirmada", "Cancelada", "Completada"
            });
            comboFiltroEstado.SelectedIndex = 0;

            new ToolTip().SetToolTip(campoBuscar, "Buscar por cliente, habitación o número");

            dtpEntrada.MinDate = DateTime.Today;
            dtpEntrada.Value = DateTime.Today;
            dtpHora.Value = DateTime.Today.AddHours(14);

            marcoCliente.Visible = _admin;
            lblClienteFijo.Visible = !_admin;
            lblCliente.Text = _admin ? "Cliente" : "Reserva a nombre de";
            if (!_admin)
            {
                Usuario usuario = SesionActual.Instancia.Usuario;
                lblClienteFijo.Text = usuario == null ? string.Empty : usuario.Nombre;
            }
        }

        private void ConfigurarEventos()
        {
            comboFiltroHabitacion.SelectedIndexChanged += AlCambiarFiltro;
            comboFiltroEstado.SelectedIndexChanged += AlCambiarFiltro;
            chkSoloFuturas.CheckedChanged += AlCambiarFiltro;
            campoBuscar.TextoCambiado += delegate { AplicarBusqueda(); };

            gridReservas.SelectionChanged += delegate { ActualizarAcciones(); };
            gridReservas.CellDoubleClick += delegate (object s, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0 && botonReprogramar.Enabled)
                {
                    AlReprogramar(this, EventArgs.Empty);
                }
            };

            comboHabitacion.SelectedIndexChanged += delegate
            {
                if (!_cargando)
                {
                    ActualizarSegunHabitacion();
                }
            };
            dtpEntrada.ValueChanged += delegate { ActualizarResumen(); };
            dtpHora.ValueChanged += delegate { ActualizarResumen(); };
            numNoches.ValueChanged += delegate { ActualizarResumen(); };

            botonConfirmar.Click += AlConfirmar;
            botonReprogramar.Click += AlReprogramar;
            botonCancelarReserva.Click += AlCancelar;
            botonCompletar.Click += AlCompletar;
        }

        public override void Recargar()
        {
            _cargando = true;
            try
            {
                CargarClientes();
                CargarHabitaciones();
            }
            finally
            {
                _cargando = false;
            }

            CargarReservas();
            ActualizarSegunHabitacion();
        }

        // ---- Carga de datos -------------------------------------------------------------

        private void CargarClientes()
        {
            if (!_admin)
            {
                return;
            }

            ResultadoOperacion<List<Usuario>> resultado = Llamar(() => new UsuarioService().ObtenerClientes());
            if (resultado == null)
            {
                return;
            }

            if (!resultado.Exito)
            {
                Mensajes.Mostrar(this, resultado);
                return;
            }

            Usuario anterior = comboCliente.SelectedItem as Usuario;
            comboCliente.DataSource = null;
            comboCliente.DisplayMember = "Nombre";
            comboCliente.DataSource = resultado.Datos;
            if (anterior != null)
            {
                Usuario igual = resultado.Datos.FirstOrDefault(u => u.IdUsuario == anterior.IdUsuario);
                if (igual != null)
                {
                    comboCliente.SelectedItem = igual;
                }
            }
        }

        private void CargarHabitaciones()
        {
            ServicioService servicios = new ServicioService();

            ResultadoOperacion<List<Servicio>> activas = Llamar(() => servicios.ListarActivos());
            if (activas == null)
            {
                return;
            }

            if (!activas.Exito)
            {
                Mensajes.Mostrar(this, activas);
                return;
            }

            Servicio anterior = comboHabitacion.SelectedItem as Servicio;
            comboHabitacion.DataSource = null;
            comboHabitacion.DisplayMember = "Nombre";
            comboHabitacion.DataSource = activas.Datos;
            if (anterior != null)
            {
                Servicio igual = activas.Datos.FirstOrDefault(s => s.IdServicio == anterior.IdServicio);
                if (igual != null)
                {
                    comboHabitacion.SelectedItem = igual;
                }
            }

            // El administrador filtra también por habitaciones ya desactivadas (historial).
            List<Servicio> paraFiltro = activas.Datos;
            if (_admin)
            {
                ResultadoOperacion<List<Servicio>> todas = Llamar(() => servicios.Listar(false));
                if (todas != null && todas.Exito)
                {
                    paraFiltro = todas.Datos;
                }
            }

            Servicio filtroAnterior = comboFiltroHabitacion.SelectedItem as Servicio;
            List<Servicio> opciones = new List<Servicio>();
            opciones.Add(new Servicio { IdServicio = 0, Nombre = TodasLasHabitaciones });
            opciones.AddRange(paraFiltro);

            comboFiltroHabitacion.DataSource = null;
            comboFiltroHabitacion.DisplayMember = "Nombre";
            comboFiltroHabitacion.DataSource = opciones;
            if (filtroAnterior != null)
            {
                Servicio igual = opciones.FirstOrDefault(s => s.IdServicio == filtroAnterior.IdServicio);
                if (igual != null)
                {
                    comboFiltroHabitacion.SelectedItem = igual;
                }
            }
        }

        private void CargarReservas()
        {
            Servicio filtro = comboFiltroHabitacion.SelectedItem as Servicio;
            int? idServicio = filtro != null && filtro.IdServicio > 0 ? (int?)filtro.IdServicio : null;
            string estado = comboFiltroEstado.SelectedIndex > 0
                ? Convert.ToString(comboFiltroEstado.SelectedItem)
                : null;
            bool soloFuturas = chkSoloFuturas.Checked;

            ResultadoOperacion<List<Reserva>> resultado =
                Llamar(() => new ReservaService().Listar(idServicio, estado, soloFuturas));

            if (resultado == null)
            {
                return;
            }

            if (!resultado.Exito)
            {
                Mensajes.Mostrar(this, resultado);
                return;
            }

            _lista = resultado.Datos.OrderByDescending(r => r.IdReserva).ToList();
            AplicarBusqueda();
        }

        private void AplicarBusqueda()
        {
            string texto = campoBuscar.Texto.Trim();
            List<Reserva> visibles = _lista;
            if (texto.Length > 0)
            {
                CompareInfo comparar = CultureInfo.CurrentCulture.CompareInfo;
                CompareOptions opciones = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;
                visibles = _lista.Where(r =>
                    comparar.IndexOf(r.Cliente ?? string.Empty, texto, opciones) >= 0 ||
                    comparar.IndexOf(r.Servicio ?? string.Empty, texto, opciones) >= 0 ||
                    r.IdReserva.ToString(CultureInfo.InvariantCulture) == texto).ToList();
            }

            gridReservas.DataSource = visibles;
            gridReservas.ClearSelection();
            lblContador.Text = visibles.Count + (visibles.Count == 1 ? " reserva" : " reservas");
            ActualizarAcciones();
        }

        private void CargarOcupacion()
        {
            listaOcupacion.Items.Clear();
            Servicio servicio = comboHabitacion.SelectedItem as Servicio;
            if (servicio == null)
            {
                return;
            }

            ResultadoOperacion<List<RangoDisponibilidad>> resultado = Llamar(() =>
                new ReservaService().ConsultarDisponibilidad(
                    servicio.IdServicio, DateTime.Today, DateTime.Today.AddDays(DiasOcupacion)));

            if (resultado == null || !resultado.Exito)
            {
                listaOcupacion.Items.Add("No se pudo consultar la ocupación.");
                return;
            }

            bool porDia = servicio.Duracion % 1440 == 0;
            List<RangoDisponibilidad> ocupados = resultado.Datos
                .Where(r => r.Estado != "Cancelada")
                .OrderBy(r => r.Entrada)
                .ToList();

            if (ocupados.Count == 0)
            {
                listaOcupacion.Items.Add("Libre durante los próximos " + DiasOcupacion + " días");
                return;
            }

            foreach (RangoDisponibilidad rango in ocupados)
            {
                string fechas = porDia
                    ? rango.Entrada.ToString("dd/MM", CultureInfo.CurrentCulture) + " → " +
                      rango.Salida.ToString("dd/MM", CultureInfo.CurrentCulture)
                    : rango.Entrada.ToString("dd/MM HH:mm", CultureInfo.CurrentCulture) + " → " +
                      rango.Salida.ToString("HH:mm", CultureInfo.CurrentCulture);

                // Un cliente no ve los nombres de otros clientes.
                string quien = _admin ? rango.Cliente : "Ocupada";
                listaOcupacion.Items.Add(fechas + " · " + quien);
            }
        }

        // ---- Formulario de nueva reserva ------------------------------------------------

        private void ActualizarSegunHabitacion()
        {
            Servicio servicio = comboHabitacion.SelectedItem as Servicio;
            botonConfirmar.Enabled = servicio != null;

            if (servicio == null)
            {
                lblDetalle.Text = "No hay habitaciones activas disponibles.";
                ActualizarResumen();
                listaOcupacion.Items.Clear();
                return;
            }

            bool porDia = servicio.Duracion % 1440 == 0;
            lblNoches.Visible = porDia;
            marcoNoches.Visible = porDia;
            lblHora.Visible = !porDia;
            marcoHora.Visible = !porDia;
            if (!porDia)
            {
                numNoches.Value = 1;
            }

            string precio = servicio.Precio.ToString(EstiloGrid.FormatoMoneda, CultureInfo.CurrentCulture);
            string unidad = porDia
                ? precio + " por noche"
                : precio + " por bloque de " +
                  (servicio.Duracion / 60.0).ToString("0.##", CultureInfo.CurrentCulture) + " h";
            lblDetalle.Text = string.IsNullOrWhiteSpace(servicio.Descripcion)
                ? unidad
                : unidad + " · " + servicio.Descripcion;

            ActualizarResumen();
            CargarOcupacion();
        }

        private void ActualizarResumen()
        {
            Servicio servicio = comboHabitacion.SelectedItem as Servicio;
            if (servicio == null)
            {
                lblResEntrada.Text = string.Empty;
                lblResSalida.Text = string.Empty;
                lblResTotal.Text = string.Empty;
                return;
            }

            bool porDia = servicio.Duracion % 1440 == 0;
            DateTime entrada = dtpEntrada.Value.Date;
            DateTime salida;
            decimal total;

            if (porDia)
            {
                int noches = (int)numNoches.Value;
                salida = entrada.AddDays(noches);
                total = servicio.Precio * noches;
                lblResEntrada.Text = entrada.ToString("dd/MM/yyyy", CultureInfo.CurrentCulture);
                lblResSalida.Text = salida.ToString("dd/MM/yyyy", CultureInfo.CurrentCulture);
            }
            else
            {
                entrada = entrada.Add(dtpHora.Value.TimeOfDay);
                salida = entrada.AddMinutes(servicio.Duracion);
                total = servicio.Precio;
                lblResEntrada.Text = entrada.ToString("dd/MM/yyyy HH:mm", CultureInfo.CurrentCulture);
                lblResSalida.Text = salida.ToString("dd/MM/yyyy HH:mm", CultureInfo.CurrentCulture);
            }

            lblResTotal.Text = total.ToString(EstiloGrid.FormatoMoneda, CultureInfo.CurrentCulture);
        }

        private void AlConfirmar(object sender, EventArgs e)
        {
            Servicio servicio = comboHabitacion.SelectedItem as Servicio;
            if (servicio == null)
            {
                Mensajes.Aviso(this, "Seleccione una habitación.");
                return;
            }

            int idCliente = 0;
            if (_admin)
            {
                Usuario cliente = comboCliente.SelectedItem as Usuario;
                if (cliente == null)
                {
                    Mensajes.Aviso(this, "Seleccione el cliente para la reserva.");
                    return;
                }

                idCliente = cliente.IdUsuario;
            }

            bool porDia = servicio.Duracion % 1440 == 0;
            DateTime entrada = dtpEntrada.Value.Date;
            int noches = (int)numNoches.Value;
            DateTime inicio = entrada.Add(dtpHora.Value.TimeOfDay);

            ResultadoOperacion resultado;
            if (porDia)
            {
                resultado = Llamar(() => new ReservaService().RegistrarEstadia(
                    idCliente, servicio.IdServicio, entrada, noches));
            }
            else
            {
                resultado = Llamar(() => new ReservaService().Registrar(
                    idCliente, servicio.IdServicio, inicio));
            }

            if (resultado == null)
            {
                return;
            }

            Mensajes.Mostrar(this, resultado);
            if (resultado.Exito)
            {
                CargarReservas();
                CargarOcupacion();
            }
            else if (resultado.Codigo == CodigosError.RangoOcupado)
            {
                // El rango ocupado ya se ve en "Ocupación próxima": se refresca por si cambió.
                CargarOcupacion();
            }
        }

        // ---- Acciones sobre reservas ----------------------------------------------------

        private List<Reserva> Seleccionadas()
        {
            return gridReservas.SelectedRows
                .Cast<DataGridViewRow>()
                .Select(f => f.DataBoundItem as Reserva)
                .Where(r => r != null)
                .ToList();
        }

        private void ActualizarAcciones()
        {
            List<Reserva> seleccion = Seleccionadas();
            bool unaConfirmada = seleccion.Count == 1 && seleccion[0].Estado == "Confirmada";

            botonReprogramar.Enabled = unaConfirmada;
            botonCancelarReserva.Enabled = seleccion.Any(r => r.Estado == "Confirmada");
            botonCompletar.Enabled = _admin && unaConfirmada;
        }

        private void AlReprogramar(object sender, EventArgs e)
        {
            List<Reserva> seleccion = Seleccionadas();
            if (seleccion.Count != 1 || seleccion[0].Estado != "Confirmada")
            {
                return;
            }

            using (FrmReprogramar dialogo = new FrmReprogramar(seleccion[0]))
            {
                if (dialogo.ShowDialog(FindForm()) == DialogResult.OK)
                {
                    CargarReservas();
                    CargarOcupacion();
                }
            }
        }

        private void AlCancelar(object sender, EventArgs e)
        {
            List<int> ids = Seleccionadas()
                .Where(r => r.Estado == "Confirmada")
                .Select(r => r.IdReserva)
                .ToList();

            if (ids.Count == 0)
            {
                return;
            }

            string pregunta = ids.Count == 1
                ? "¿Cancelar la reserva seleccionada? El horario quedará libre."
                : "¿Cancelar las " + ids.Count + " reservas seleccionadas? Los horarios quedarán libres.";
            if (!Mensajes.Confirmar(FindForm(), pregunta))
            {
                return;
            }

            ResultadoOperacion resultado;
            if (ids.Count == 1)
            {
                int id = ids[0];
                resultado = Llamar(() => new ReservaService().Cancelar(id));
            }
            else
            {
                resultado = Llamar(() => new ReservaService().CancelarVarias(ids));
            }

            if (resultado == null)
            {
                return;
            }

            Mensajes.Mostrar(this, resultado);
            CargarReservas();
            CargarOcupacion();
        }

        private void AlCompletar(object sender, EventArgs e)
        {
            List<Reserva> seleccion = Seleccionadas();
            if (seleccion.Count != 1 || seleccion[0].Estado != "Confirmada")
            {
                return;
            }

            if (!Mensajes.Confirmar(FindForm(), "¿Marcar la reserva como completada?"))
            {
                return;
            }

            int id = seleccion[0].IdReserva;
            ResultadoOperacion<Reserva> resultado = Llamar(() => new ReservaService().Completar(id));
            if (resultado == null)
            {
                return;
            }

            Mensajes.Mostrar(this, resultado);
            CargarReservas();
            CargarOcupacion();
        }

        private void AlCambiarFiltro(object sender, EventArgs e)
        {
            if (!_cargando)
            {
                CargarReservas();
            }
        }
    }
}
