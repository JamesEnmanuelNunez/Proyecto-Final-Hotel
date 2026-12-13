# Contrato del backend para Windows Forms

El backend de las fases 1–3 está implementado en tres bibliotecas compatibles con
**.NET Framework 4.8**. La UI no necesita conocer `SqlConnection`, `SqlCommand` ni ningún
procedimiento almacenado.

```text
src/
├── ReservasHotel.Backend.sln
├── ReservasHotel.Entities/   POCO, resultados, sesión y reportes
├── ReservasHotel.DAL/        repositorios, Factory y conexión
├── ReservasHotel.BL/         reglas, permisos, hash, correo y reportes
└── ReservasHotel.Tests/      pruebas unitarias e integración
```

## 1. Conectar la UI

En la solución de Visual Studio del frontend:

1. Agregar los proyectos existentes:
   - `src/ReservasHotel.Entities/ReservasHotel.Entities.csproj`
   - `src/ReservasHotel.DAL/ReservasHotel.DAL.csproj`
   - `src/ReservasHotel.BL/ReservasHotel.BL.csproj`
2. En el proyecto `ReservasHotel.UI` agregar referencias a **Entities** y **BL**.
3. Copiar `src/App.config.ejemplo` como `App.config` del proyecto UI y ajustar la conexión y el SMTP.

La cadena se lee una sola vez; nunca se abre una conexión global. También se puede definir la
variable de entorno `RESERVAS_HOTEL_CONNECTION` para sobrescribir `App.config`.

## 2. Regla de uso

Todas las operaciones devuelven `ResultadoOperacion` o `ResultadoOperacion<T>`:

```csharp
public bool Exito { get; }
public string Mensaje { get; }   // texto listo para MessageBox
public int Codigo { get; }       // 0 = éxito; 500xx = error de negocio
public T Datos { get; }          // solo en ResultadoOperacion<T>
```

La UI siempre debe comprobar `Exito`; nunca mostrar excepciones ni el detalle técnico:

```csharp
var resultado = servicio.Metodo(...);
if (!resultado.Exito)
{
    MessageBox.Show(resultado.Mensaje, "Reservas Hotel",
        MessageBoxButtons.OK, MessageBoxIcon.Warning);
    return;
}
```

## 3. Login, registro y sesión

Clase: `ReservasHotel.BL.UsuarioService`.

```csharp
var usuarios = new UsuarioService();

ResultadoOperacion<Usuario> acceso =
    usuarios.IniciarSesion(correoTextBox.Text, contrasenaTextBox.Text);

if (!acceso.Exito)
{
    MessageBox.Show(acceso.Mensaje);
    return;
}

// La sesión ya quedó guardada en SesionActual.Instancia.
MessageBox.Show("Bienvenido, " + acceso.Datos.Nombre);
```

| Método | Uso |
|---|---|
| `IniciarSesion(correo, contrasena)` | Valida hash SHA-256, estado y abre la sesión. |
| `CerrarSesion()` | Limpia `SesionActual`. Llamar desde el botón Salir. |
| `RegistrarCliente(nombre, correo, contrasena)` | Autorregistro público; el rol siempre es Cliente. |
| `RegistrarUsuario(Usuario, contrasena)` | Solo Administrador. |
| `ActualizarUsuario(Usuario)` | Solo Administrador; no cambia contraseña. |
| `CambiarEstadoUsuario(id, bool)` | Activa/desactiva; solo Administrador. |
| `CambiarContrasena(id, nueva)` | Administrador o el propio usuario. |
| `Listar(filtro, rol, estado)` | Solo Administrador. |
| `ObtenerClientes()` | Clientes activos para el combo del administrador. |

Para ocultar módulos:

```csharp
if (SesionActual.Instancia.EsAdministrador)
{
    botonUsuarios.Visible = true;
    botonServicios.Visible = true;
    botonReportes.Visible = true;
}
else
{
    botonUsuarios.Visible = false;
    botonServicios.Visible = false;
}

usuarioLabel.Text = SesionActual.Instancia.Usuario.Nombre;
rolLabel.Text = SesionActual.Instancia.Rol;
```

La BL vuelve a validar el rol en cada operación, aunque el botón esté visible.

## 4. Servicios / habitaciones

Clase: `ReservasHotel.BL.ServicioService`.

| Método | Permiso / uso |
|---|---|
| `Listar(soloActivos)` | Administrador puede ver todo; Cliente solo con `true`. |
| `ListarActivos()` | Llena el combo de reservas. |
| `Insertar(Servicio)` | Solo Administrador; devuelve el id. |
| `Actualizar(Servicio)` | Solo Administrador. |
| `CambiarEstado(id, bool)` | Solo Administrador. |
| `Eliminar(id)` | Solo Administrador; falla con 50010 si tiene reservas. |

Modelo `Servicio`: `IdServicio`, `Nombre`, `Descripcion`, `Precio`, `Duracion` (minutos),
`Estado`.

## 5. Reservas

Clase: `ReservasHotel.BL.ReservaService`.

| Método | Uso |
|---|---|
| `Listar(idServicio?, estado?, soloFuturas)` | Admin ve todo; Cliente ve solo lo suyo automáticamente. |
| `Registrar(idCliente, idServicio, fechaHora)` | Un bloque de reserva (sirve para salón por horas). |
| `RegistrarEstadia(idCliente, idServicio, entrada, noches)` | 1–30 noches; un solo correo agregado. |
| `Reprogramar(idReserva, nuevaFechaHora)` | Revalida disponibilidad en SQL. |
| `Cancelar(idReserva)` | Cambia a Cancelada; libera el rango. |
| `CancelarVarias(ids)` | Cancelación de una estadía seleccionada en el grid. |
| `Completar(idReserva)` | Solo Administrador. |
| `ConsultarDisponibilidad(idServicio, desde?, hasta?)` | Rangos ocupados para mostrar al usuario. |

El `idCliente` que envía el formulario se **ignora** si el usuario conectado es Cliente: la BL usa
`SesionActual.IdUsuario`. Si es Administrador, debe seleccionar un cliente activo.

### Reservar una estadía

```csharp
int noches = (int)nochesNumeric.Value;
DateTime entrada = fechaDateTimePicker.Value.Date;

ResultadoOperacion<ResultadoEstadia> alta =
    new ReservaService().RegistrarEstadia(
        idClienteSeleccionado,
        ((Servicio)servicioCombo.SelectedItem).IdServicio,
        entrada,
        noches);

MessageBox.Show(alta.Mensaje);
if (alta.Exito)
{
    etiquetaSalida.Text = alta.Datos.Salida.ToString("dd/MM/yyyy");
    etiquetaTotal.Text = alta.Datos.Total.ToString("C2");
    CargarGrid();
}
```

La etiqueta en vivo puede calcular el total sin llamar a la BL:
`precio × noches`. La salida es `entrada.AddDays(noches)`.

### Datos del grid

`Listar` y `Registrar*` devuelven `List<Reserva>` / `Reserva` con:

```text
IdReserva, FechaHora, FechaHoraFin, IdUsuario, Cliente, Correo, Rol,
IdServicio, Servicio, Precio, Duracion, Estado, Ingreso
```

Para el grid:

```csharp
var resultado = new ReservaService().Listar();
if (resultado.Exito)
    reservasGrid.DataSource = resultado.Datos;
```

Seleccione una fila y pase `IdReserva` a `Reprogramar`, `Cancelar` o `Completar`.
Para cancelar una estadía completa, recoja todos los `IdReserva` seleccionados:

```csharp
var ids = reservasGrid.SelectedRows
    .Cast<DataGridViewRow>()
    .Select(f => (int)f.Cells["IdReserva"].Value)
    .ToList();

var resultado = new ReservaService().CancelarVarias(ids);
MessageBox.Show(resultado.Mensaje);
```

## 6. Reportes y gráficos

Clase: `ReservasHotel.BL.ReporteService`.

```csharp
ResultadoOperacion<ReporteHotel> resultado =
    new ReporteService().Consultar(idUsuario, desde, hasta, estado);

if (!resultado.Exito)
{
    MessageBox.Show(resultado.Mensaje);
    return;
}

ReporteHotel reporte = resultado.Datos;
reportesGrid.DataSource = reporte.Detalle;

totalLabel.Text = reporte.Resumen.Total.ToString();
canceladasLabel.Text = reporte.Resumen.Canceladas.ToString();
porcentajeLabel.Text = reporte.Resumen.PorcentajeCancelacion.ToString("0.0") + " %";
ingresosLabel.Text = reporte.Resumen.Ingresos.ToString("C2");
nochesLabel.Text = reporte.Resumen.NochesVendidas.ToString();
```

Los dos gráficos se llenan con el mismo resultado que el grid:

```csharp
graficoServicios.Series[0].Points.DataBindXY(
    reporte.ReservasPorServicio, "Clave", reporte.ReservasPorServicio, "Cantidad");

graficoEstados.Series[0].Points.DataBindXY(
    reporte.ReservasPorEstado, "Clave", reporte.ReservasPorEstado, "Cantidad");
```

`ReporteHotel` expone:

- `Detalle`: `DataTable` con las mismas columnas del SP de reporte.
- `Resumen`: total, canceladas, confirmadas, completadas, porcentaje, ingresos y noches vendidas.
- `ReservasPorServicio`: lista de `DatoAgrupado` (`Clave`, `Cantidad`, `Ingreso`).
- `ReservasPorEstado`: confirmadas, canceladas y completadas, incluso en cero.

Si el usuario conectado es Cliente, cualquier `idUsuario` que envíe el formulario se ignora y el
reporte se limita a su propio id.

## 7. Correo

`CorreoService` se ejecuta automáticamente después de confirmar, reprogramar o cancelar. Un fallo
SMTP no revierte la reserva; la operación devuelve éxito con el mensaje
`"Reserva registrada. El correo no se pudo enviar."` y el detalle se escribe en `logs/correo.log`.

Para la demo configure Papercut en `localhost:25` o complete las claves SMTP del `App.config`.
Una estadía de N noches genera **un solo** correo con el total.

### Correo con Gmail

El `App.config` trae la configuración de Papercut (`localhost:25`). Para enviar por Gmail:

1. Active la verificación en 2 pasos de la cuenta y cree una *contraseña de aplicación* en
   myaccount.google.com/apppasswords (la contraseña normal no sirve).
2. Copie `src/smtp.secrets.config.ejemplo` a `src/ReservasHotel.UI/smtp.secrets.config` y complete
   la cuenta y la contraseña de aplicación. Git ignora ese archivo, así que la clave no se sube.
3. Recompile (F5).
4. Reserve con un cliente cuyo correo sea real: los `@gestion.test` de prueba no reciben nada.

Si el envío falla, el mensaje de la app indica el motivo y el detalle queda en `logs/correo.log`.

## 8. Reglas ya implementadas que la UI no debe duplicar

- Cliente solo opera sus reservas; el filtro se aplica en la BL.
- Solo Administrador marca reservas como completadas.
- Servicio inactivo no admite reservas.
- Una estadía de N noches se compensa si una noche falla.
- Cancelar no borra filas y libera disponibilidad inmediatamente.
- La duración de una habitación con reservas no se puede cambiar (código 50013).
- Fechas, precios y moneda del grid pueden formatearse en la UI con
  `"dd/MM/yyyy"` y `"C2"`.

## 9. Códigos de error

| Código | Significado |
|---|---|
| 50001 | Servicio inactivo |
| 50002 | Dato obligatorio |
| 50003 | Fecha pasada |
| 50004 | Servicio inexistente |
| 50005 | Rango ocupado |
| 50006 | Reserva inexistente |
| 50007 | Valor no permitido |
| 50008 | Transición no permitida |
| 50009 | Correo duplicado |
| 50010 | Servicio con reservas: desactivar |
| 50011 | Usuario inactivo/inexistente |
| 50012 | Credenciales inválidas |
| 50013 | Duración con reservas |
| 40100 | Sin sesión |
| 40300 | Sin permisos |
| 40301 | Reserva de otro cliente |
