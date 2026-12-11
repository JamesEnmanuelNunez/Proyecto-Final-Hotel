# Lógica del proyecto — Sistema de Reservas de Hotel

**Proyecto final de Programación · C# Windows Forms + SQL Server**
**Entrega:** sábado 12 de diciembre de 2026 · **Dominio:** hotel
**Documento de lógica:** es la fuente única de verdad del sistema: qué se guarda, qué regla se
aplica, qué capa la aplica y qué pasa cuando algo falla.

---

## 0. Resumen ejecutivo

Se construye una aplicación de escritorio en capas (UI → BL → DAL → SQL Server) para administrar
reservas de habitaciones. El profesor fijó el esquema de la base de datos y la firma de tres
procedimientos almacenados; **no se modifican**: el modelo de negocio se adapta para caber en ellos.

La decisión que sostiene todo:

> **Una fila de `Servicios` es una unidad física reservable (una habitación). Una reserva ocupa esa
> unidad durante `Servicios.Duración` minutos. Para el dominio hotel la duración es 1440 minutos
> = una noche.**

Todo lo demás (bloqueo de disponibilidad, liberación al cancelar, reportes, correo) se deriva de esa
decisión sin agregar una sola columna al esquema.

---

## 1. Alcance

| Módulo | Rol que lo usa | Qué hace |
|---|---|---|
| Login / registro | Todos | Autentica con correo + contraseña hasheada; autorregistro siempre crea rol Cliente |
| Principal | Todos | Menú lateral filtrado por rol, muestra usuario y rol activo |
| Reservas | Admin (todas) · Cliente (propias) | Crear, reprogramar, cancelar, completar; valida disponibilidad |
| Habitaciones (Servicios) | Admin | CRUD del inventario, precio por noche, activar/desactivar |
| Usuarios | Admin | CRUD, asignación de rol, activar/desactivar |
| Reportes | Admin (global) · Cliente (propias) | Filtros, indicadores, dos gráficos |
| Correo | Sistema | Notifica confirmación, reprogramación y cancelación |

Fuera de alcance (y por qué): pagos, huéspedes por unidad, reseñas, fotos, tarifas por temporada,
cancelación escalonada. No están en la rúbrica y cada uno consume medio día de los tres disponibles.

---

## 2. Modelo de datos

```
Usuarios (1) ──────< Reservas >────── (1) Servicios
     │                                    │
     └── Rol: Administrador | Cliente     └── Duración (min) define el bloque reservado
```

**Tablas (idénticas al enunciado)**

- `Usuarios`: `IdUsuario`, `Nombre`, `Correo` (UNIQUE), `Contrasena` (hash), `Rol` (CHECK), `Estado`
- `Servicios`: `IdServicio`, `Nombre`, `Descripcion`, `Precio` (CHECK ≥ 0), `Duracion` (CHECK > 0, minutos), `Estado`
- `Reservas`: `IdReserva`, `IdUsuario` (FK), `IdServicio` (FK), `FechaHora`, `Estado` (CHECK)

**Adiciones permitidas (no son columnas):** dos índices de apoyo (`(IdServicio, FechaHora)` para la
validación de disponibilidad y `(IdUsuario, Estado)` para reportes) y `UNIQUE (Nombre)` en `Servicios`
para que no existan dos filas de la misma unidad física — dos filas del mismo cuarto permitirían
doble reserva, porque la disponibilidad se valida por `IdServicio`.

**Invariantes del modelo**

1. El fin de una reserva **no se almacena**: `FechaHoraFin = DATEADD(MINUTE, Servicios.Duración, Reservas.FechaHora)`.
2. Un servicio inactivo no puede generar reservas nuevas, pero conserva su historial.
3. Las reservas nunca se borran: se cancelan (el historial y los reportes dependen de ellas).
4. `IdUsuario` de una reserva es siempre el cliente que la disfruta, no necesariamente quien la creó.

---

## 3. Reglas de negocio

| # | Regla | La aplica | Si no se aplica |
|---|---|---|---|
| RN-01 | La contraseña nunca se guarda en claro: SHA-256 UTF-8 → hex **MAYÚSCULAS** | BL | Seguridad y puntos de "Seguridad Básica" |
| RN-02 | Usuario con `Estado = 0` no inicia sesión, aunque la contraseña sea correcta | BL | Acceso indebido |
| RN-03 | El autorregistro crea siempre rol `Cliente` (fijado dentro del SP, no en la UI) | SP | Escalada de privilegios trivial |
| RN-04 | Solo el Administrador ve y ejecuta `FrmHabitaciones`, `FrmUsuarios` y el reporte global | UI + BL | Fuga de datos y pérdida de puntos de roles |
| RN-05 | El Cliente solo opera **sus** reservas: reprogramar, cancelar y completar validan `IdUsuario == SesionActual` en la BL | BL | Cliente modificando reservas ajenas con la ventana abierta |
| RN-06 | El servicio debe existir y estar activo para crear una reserva | SP | Reservas sobre habitaciones en mantenimiento |
| RN-07 | No se reserva en el pasado: fecha completa para bloques por horas, fecha del día para bloques de día completo | SP | Reservas inválidas creadas por llamada directa al SP |
| RN-08 | Dos reservas no canceladas de la misma unidad no pueden solaparse (ver §5) | SP | El error central del proyecto: sobreventa |
| RN-09 | Un bloque de días completos se normaliza a medianoche; uno por horas conserva la hora | SP | 09:00 y 15:00 del mismo día se bloquean entre sí |
| RN-10 | Cancelar cambia el estado a `Cancelada` y libera el rango de inmediato | SP | Slots fantasma ocupados para siempre |
| RN-11 | Reprogramar revalida disponibilidad **excluyendo la propia reserva** | SP | La reserva choca consigo misma y el cambio legal falla |
| RN-12 | Una reserva `Cancelada` no se reactiva: se crea una nueva | SP | Estados inconsistentes |
| RN-13 | Una reserva `Completada` no se edita ni se le cambia la fecha | SP | Historial alterado |
| RN-14 | Solo desde `Confirmada` se puede pasar a `Completada`, y lo hace el Administrador | BL + SP | Reservas completadas sin haber ocurrido |
| RN-15 | La duración de una habitación no se puede cambiar si ya tiene reservas (rompe la disponibilidad histórica) | SP | Solapamientos retroactivos |
| RN-16 | El precio puede actualizarse: los reportes muestran el precio vigente, no el histórico (limitación documentada) | SP | — (se informa en la UI) |
| RN-17 | Un servicio con reservas no se elimina: se desactiva | SP | Error de FK o pérdida de historial |
| RN-18 | El correo se envía después del commit y **nunca** revierte la operación | BL | Una reserva buena se convierte en pantalla de error |
| RN-19 | Una estadía de N noches se registra como N reservas consecutivas y **un solo** correo agregado | BL | Correos contradictorios por noche |
| RN-20 | Los filtros de fecha del reporte usan rango semiabierto `>= inicio AND < fin + 1 día` | SP | El último día del rango desaparece del reporte |
| RN-21 | Los indicadores del reporte se calculan en la BL a partir del mismo `DataTable` del grid | BL | Números del resumen que no cuadran con la tabla |
| RN-22 | Toda la UI usa try-catch y muestra mensajes amigables; el detalle técnico va al log | UI | Mensajes con stack trace en pantalla |

---

## 4. Máquina de estados de la reserva

```
                 ┌──────────────┐
      crear ───▶ │  Confirmada  │
                 └──────┬───────┘
                        │        └────────────▶ Cancelada (terminal)
                        │                         ▲
                        │                         │ cancelar (desde Confirmada)
                        ▼
                   Completada (terminal)
```

| Desde | Hacia | Permitido | Nota |
|---|---|---|---|
| — | Confirmada | Sí | Estado inicial al registrar |
| Confirmada | Confirmada | Sí | Solo si cambia `FechaHora` (reprogramar) |
| Confirmada | Cancelada | Sí | Libera el rango, no valida disponibilidad |
| Confirmada | Completada | Sí | Lo hace el Administrador |
| Cancelada | Cancelada | Sí | Sin efecto |
| Cancelada | Confirmada / Completada | **No** | Error 50008 |
| Completada | cualquier otro | **No** | Error 50008, incluido cambio de fecha |

---

## 5. Lógica de disponibilidad (el corazón del sistema)

### 5.1 Definición formal

Una reserva ocupa el intervalo **semiabierto** `[inicio, inicio + duración)`.
Dos intervalos se cruzan si y solo si:

```
inicioExistente < finNuevo   Y   finExistente > inicioNuevo
```

La forma semiabierta es lo que permite el *turnover* hotelero: quien sale el día 23 y quien entra el
día 23 no se cruzan (`finExistente == inicioNuevo` → la segunda condición es falsa).

### 5.2 Condición real en T-SQL

```sql
IF EXISTS (
    SELECT 1
    FROM   dbo.Reservas AS r WITH (UPDLOCK, HOLDLOCK)
    INNER JOIN dbo.Servicios AS s ON s.IdServicio = r.IdServicio
    WHERE  r.IdServicio  = @IdServicio
      AND  r.Estado     <> 'Cancelada'                            -- cancelada libera el rango
      AND  r.IdReserva  <> ISNULL(@IdReservaExcluir, 0)           -- reprogramación: no chocar consigo misma
      AND  r.FechaHora   < @FechaFin
      AND  DATEADD(MINUTE, s.Duracion, r.FechaHora) > @FechaHora
)
    THROW 50005, 'La habitación ya está ocupada en el rango de fechas solicitado.', 1;
```

### 5.3 Casos verificados (simulados, 8/8 correctos)

| Caso (reserva 20/12, 3 noches) | Resultado |
|---|---|
| Intento 21/12, 2 noches | Bloquea |
| Intento 23/12, 2 noches (día de salida) | Permite (turnover) |
| Intento 19/12, 1 noche (termina al empezar) | Permite |
| Intento 22/12, 1 noche (última noche ocupada) | Bloquea |
| Intento 20/12, 3 noches (duplicado exacto) | Bloquea |
| Intento 20/12, 1 noche (misma entrada) | Bloquea |
| Intento sobre una reserva cancelada | Permite |
| Reprogramar la misma reserva a su misma fecha | Permite |

### 5.4 Concurrencia

Verificar y luego insertar deja una ventana en la que dos usuarios pueden pasar la validación.
Solución: la comprobación y el `INSERT` van dentro de **una transacción** y la lectura usa
`WITH (UPDLOCK, HOLDLOCK)`, que bloquea el rango de claves de esa habitación hasta el `COMMIT`.
Dos llamadas simultáneas al mismo rango: exactamente una inserta.

---

## 6. Contratos de los procedimientos

### 6.1 `sp_RegistrarReserva` (obligatorio)

```
@IdUsuario       INT            (obligatorio)
@IdServicio      INT            (obligatorio)
@FechaHora       DATETIME       (obligatorio)
@IdReservaCreada INT OUTPUT     (opcional; devuelve el id insertado)
```

Orden de validación: usuario activo (50011) → servicio existente (50004) → servicio activo (50001) →
fecha no pasada (50003) → cruce de disponibilidad (50005) → `INSERT`.
Devuelve una fila con el detalle de la reserva creada (cliente, correo, habitación, precio, duración,
fecha fin, estado) para que la BL arme el correo sin otra consulta.

### 6.2 `sp_ModificarReserva` (obligatorio)

```
@IdReserva      INT
@NuevaFechaHora DATETIME     = NULL
@NuevoEstado    NVARCHAR(20) = NULL
```

Semántica de los `NULL`: `@NuevaFechaHora NULL` conserva la fecha (cambio de estado);
`@NuevoEstado NULL` conserva el estado (reprogramación). Todo el cuerpo corre en una transacción y
la fila se lee con `UPDLOCK` **antes** de validar, para que dos modificaciones simultáneas no trabajen
con estado obsoleto.

### 6.3 `sp_ReporteReservas` (obligatorio)

```
@IdUsuario   INT          = NULL   (NULL = todos)
@FechaInicio DATE         = NULL   (NULL = sin límite inferior)
@FechaFin    DATE         = NULL   (NULL = sin límite superior)
@Estado      NVARCHAR(20) = NULL   (NULL = todos)
```

`JOIN` de Reservas + Usuarios + Servicios; devuelve `IdReserva`, `FechaHora`, `FechaHoraFin`,
`IdUsuario`, `Cliente`, `Correo`, `Rol`, `IdServicio`, `Servicio`, `Precio`, `Duracion`, `Estado` e
`Ingreso` (0 si está cancelada). Filtro de fecha semiabierto (RN-20).

### 6.4 Procedimientos de apoyo

`sp_Login`, `sp_RegistrarUsuario`, `sp_RegistrarCliente`, `sp_ActualizarUsuario`,
`sp_CambiarContrasena`, `sp_ListarUsuarios`, `sp_ListarServicios`, `sp_InsertarServicio`,
`sp_ActualizarServicio`, `sp_CambiarEstadoServicio`, `sp_EliminarServicio`, `sp_ListarReservas`,
`sp_ConsultarDisponibilidad`. Todos con parámetros tipados, sin SQL dinámico.

---

## 7. Códigos de error y su mensaje al usuario

| Código | Causa | Mensaje en pantalla |
|---|---|---|
| 50001 | Servicio inactivo | "Esa habitación está fuera de servicio." |
| 50002 | Dato obligatorio vacío | "Complete los campos marcados." |
| 50003 | Fecha/hora pasada | "No puede reservar en una fecha u hora que ya pasó." |
| 50004 | Servicio inexistente | "La habitación seleccionada no existe." |
| 50005 | **Rango ocupado** | "Esa habitación ya está ocupada en esas fechas." |
| 50006 | Reserva inexistente | "La reserva ya no existe. Actualice la lista." |
| 50007 | Estado o rol inválido | "Valor no permitido." |
| 50008 | Transición no permitida | "Esa reserva no se puede modificar en su estado actual." |
| 50009 | Correo duplicado | "Ya hay un usuario con ese correo." |
| 50010 | Servicio con reservas | "Tiene reservas: desactívela en lugar de eliminarla." |
| 50011 | Usuario inactivo/inexistente | "El usuario está inactivo." |
| 50012 | Credenciales inválidas | "Correo o contraseña incorrectos." |
| 50013 | Duración con reservas | "La habitación tiene reservas: no se puede cambiar su duración." |

La BL traduce `SqlException.Number` con un `switch`; cualquier otro número cae en
"Ocurrió un error inesperado" + log.

---

## 8. Arquitectura en capas

| Capa | Responsabilidad | Prohibido |
|---|---|---|
| **UI** (`Frm...`) | Capturar datos, validar formato, mostrar mensajes, delegar | SQL, `SqlConnection`, cadenas de conexión, `using System.Data.SqlClient` |
| **BL** | Reglas, validaciones, permisos, hash, correo, cálculos de reporte, mapeo de errores | Conocer controles de formulario |
| **DAL** | Conexión + `CommandType.StoredProcedure` + `SqlParameter` | Lógica de negocio, SQL embebido, `CommandType.Text` |
| **Entities** | POCO + `SesionActual` | Lógica, acceso a datos |

**Prueba objetiva de la separación** (la que hace un revisor):

```bash
grep -rn "SqlConnection\|System.Data.SqlClient\|CommandType.Text\|SELECT " --include=*.cs src/*.UI/
# debe devolver cero líneas
```

**Flujo de una llamada:** `FrmReservas` → `ReservaService.Registrar(...)` → `RepositorioFactory.CrearReservaRepository()`
→ `sp_RegistrarReserva` → `ResultadoOperacion` → mensaje en pantalla.

---

## 9. Patrones de diseño

| Patrón | Implementación | Por qué ahí |
|---|---|---|
| **Repository** | `IUsuarioRepository`, `IServicioRepository`, `IReservaRepository` + clases DAL | Aísla el acceso a datos y permite cambiar la fuente sin tocar la BL |
| **Factory** | `RepositorioFactory` | Un solo punto de creación de repositorios; se demuestra en 20 segundos en el video |
| **Singleton** | `SesionActual` (usuario y rol), `Configuracion` (cadena de conexión leída una vez) | Estado global legítimo |
| **Prohibido** | Singleton con `SqlConnection` abierta compartida | El enunciado lo prohíbe: bloquea la app y rompe la concurrencia |

---

## 10. Seguridad y autorización

1. **Hash:** `SHA256(UTF8(password))` → `BitConverter.ToString(...).Replace("-","")` (MAYÚSCULAS).
   La semilla del script calcula el mismo hash con `CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', @pwd), 2)`.
   Verificación previa al login: comparar el valor almacenado con el hex esperado.
2. **Sesión:** `SesionActual` guarda `IdUsuario`, `Nombre`, `Correo`, `Rol` al autenticar y se limpia al cerrar sesión.
3. **Autorización en dos niveles:** la UI oculta módulos y la **BL vuelve a validar** antes de cada
   operación (RN-04, RN-05). Ocultar un botón no es control de acceso.
4. **`IdUsuario` de la reserva:** si el rol es Cliente se toma de `SesionActual` (ignorando cualquier
   valor del formulario); si es Administrador, del combo de clientes.
5. **Autorregistro:** `sp_RegistrarCliente` fuerza `'Cliente'` dentro del procedimiento.

---

## 11. Lógica de correo

- Se dispara **después** de que el SP confirma el cambio: confirmación, reprogramación, cancelación.
- Contenido: cliente, habitación, entrada, salida, noches, precio por noche, total y estado.
- Configuración en `App.config` (`smtpHost`, `smtpPuerto`, `smtpUsuario`, `smtpClave`, `smtpSsl`, `correoRemitente`).
- `SmtpClient` dentro de `try/catch`: si falla, se escribe en `logs/correo.log` y la UI informa
  "Reserva guardada. El correo no se pudo enviar." La reserva **no** se revierte (RN-18).
- Estadía de N noches: **un correo agregado** con el rango completo, no N correos (RN-19).
- Para el video: Papercut escuchando en `localhost:25` hace que el correo aparezca en pantalla sin
  depender de red ni de contraseñas de aplicación.

---

## 12. Lógica de reportes

Filtros: rango de fechas (semiabierto), usuario (`NULL` = todos), estado (`NULL` = todos).

| Indicador | Fórmula |
|---|---|
| Total de reservas | `COUNT(*)` sobre el resultado filtrado |
| Canceladas | `COUNT(*) WHERE Estado = 'Cancelada'` |
| % de cancelación | `Canceladas / Total * 100` (0 si Total = 0) |
| Confirmadas / Completadas | conteo por estado |
| Ingresos estimados | `SUM(Ingreso)` — suma de precios de reservas no canceladas |
| Noches vendidas | `COUNT(*)` de bloques de 1440 min no cancelados |

**Gráficos:** columnas = reservas por habitación; circular = confirmadas vs canceladas vs completadas.
Ambos se alimentan del mismo `DataTable` del grid (RN-21), agrupado con LINQ en la BL.

---

## 13. Lógica de la interfaz

| Formulario | Permiso | Elementos clave |
|---|---|---|
| `FrmLogin` | público | correo, contraseña enmascarada, botón Ingresar, enlace "Crear cuenta" |
| `FrmRegistro` | público | usa `sp_RegistrarCliente` (rol forzado) |
| `FrmPrincipal` | sesión | menú lateral con módulos filtrados por rol, barra con usuario y rol, Salir |
| `FrmReservas` | ambos | combo de habitaciones activas, entrada, noches (1–30), etiqueta en vivo de salida y total, grid, botones Reservar / Reprogramar / Cancelar / Completar |
| `FrmHabitaciones` | Admin | grid + alta/edición (nombre, descripción, precio, duración, estado) |
| `FrmUsuarios` | Admin | grid + alta/edición (nombre, correo, contraseña, rol, estado) |
| `FrmReportes` | Admin global / Cliente propio | 3 filtros, 4 tarjetas de indicadores, grid formateado, 2 gráficos |

**DataGridView (2 puntos de UI):** `ReadOnly = true`, `SelectionMode = FullRowSelect`,
`MultiSelect = true` en reservas, `AutoSizeColumnsMode = Fill`, sin row headers, filas alternas,
`Format = "dd/MM/yyyy"` en fechas, `"C2"` en moneda, encabezados con el color de la paleta.
Validación visual: `ErrorProvider` en los campos obligatorios; el botón Guardar se deshabilita
mientras hay una operación en curso.

---

## 14. Decisiones y limitaciones reconocidas (para la defensa)

1. **Una reserva = una noche.** El esquema no tiene cantidad de noches; el fin se calcula con
   `Servicios.Duración`. Una estadía larga se registra como noches consecutivas (RN-19).
2. **No hay identidad de estadía.** Reprogramar o cancelar una estadía de 3 noches se hace noche por
   noche desde el grid. Consecuencia aceptada del esquema fijo.
3. **La estadía multi-noche no es atómica.** Si una noche falla, la BL cancela las anteriores
   (compensación) e informa. Se documenta como limitación; no se resuelve con transacción distribuida.
4. **El precio es el vigente, no el del momento de reservar.** Cambiarlo reescribe los ingresos
   históricos del reporte. Se advierte en la UI. La duración sí está bloqueada (RN-15) porque
   afectaría la disponibilidad.
5. **La autorización real vive en la BL.** La base usa un único login de aplicación: el SP no sabe
   qué rol lo invoca. Es la limitación honesta de una app de escritorio de un solo usuario por sesión.
6. **Zona horaria:** el servidor y el cliente deben estar en la misma zona (America/Santo_Domingo en
   la máquina de la demo). Las fechas se guardan en hora local.

---

## 15. Trazabilidad rúbrica → artefacto

| Criterio (pts) | Artefacto que lo evidencia |
|---|---|
| BD y SPs (5.0) | `sql/01_ReservasHotel_script.sql` + `sql/02_ReservasHotel_pruebas.sql` |
| Arquitectura y patrón (5.0) | 4 proyectos, `RepositorioFactory`, `SesionActual`, grep limpio en UI |
| Funcionalidad (5.0) | Los 6 formularios + `CorreoService` + `sp_RegistrarReserva` bloqueando en vivo |
| Interfaz (2.0) | Paleta única, grid estilizado, 2 gráficos con datos de la semilla |
| Video explicación (2.0) | Guion minuto a minuto de `docs/02-diseno-tecnico.md` §10 |
| Video calidad (1.0) | Grabación 1080p, 6–7 min, audio con micrófono externo |

---

## 16. Plan de ejecución

| Fase | Horas | Artefacto | Criterio de aceptación |
|---|---|---|---|
| 0 | 1 h | `.sql` corregido + batería ejecutable | 20 comprobaciones en `OK` en SSMS sobre base limpia; reejecución del script sin errores |
| 1 | 8 h | Solución de 4 proyectos, login, usuarios, habitaciones | `grep` de SQL en UI vacío; los dos usuarios semilla entran; roles e inactivos correctos |
| 2 | 10 h | `FrmReservas` con reservar/reprogramar/cancelar/completar | Choque bloqueado, cancelada libera, reprogramación no choca consigo misma, Cliente no toca reservas ajenas |
| 3 | 8 h | `CorreoService` + `FrmReportes` | Correo visible en Papercut; fallo SMTP no revierte; totales del grid cuadran con los indicadores |
| 4 | 4 h | Congelamiento + video | Zip sin `bin/`/`obj/`; video 6–7 min con choque y correo en pantalla |

---

## 17. Auditoría externa aplicada

Revisión independiente con `kimi-k3.1-pro` sobre el enunciado, el script y la batería
(`docs/03-auditoria-externa.md`). Hallazgos y cierre:

| Hallazgo | Estado | Cómo se cerró |
|---|---|---|
| La batería no compila: `SELECT ... FROM dbo.sp_X(...)` no existe en T-SQL | Corregido | `INSERT ... EXEC` en tabla variable |
| Normalizar a medianoche rompe los servicios por horas | Corregido | Normaliza solo si `Duracion % 1440 = 0` |
| El chequeo de "pasado" compara solo fechas | Corregido | Fecha completa para bloques < 1 día |
| Reprogramar no valida fecha pasada | Corregido | Validación 50003 en `sp_ModificarReserva` |
| Se puede cambiar la fecha de una reserva cancelada/completada | Corregido | Transición bloqueada (50008) |
| Lectura de la reserva fuera de la transacción (dato obsoleto) | Corregido | `SELECT ... WITH (UPDLOCK, HOLDLOCK)` dentro de `BEGIN TRAN` |
| `DROP DATABASE` falla si el contexto está en la base | Corregido | `USE master;` al inicio |
| Cliente podría operar reservas ajenas (control solo en el grid) | Corregido en diseño | RN-05 en `ReservaService`, no en el formulario |
| Cambiar la duración crea solapamientos retroactivos | Corregido | Error 50013 si existen reservas |
| La estadía multi-noche no es atómica | Aceptado | Compensación en BL + limitación documentada (§14.3) |
| `Estado <> 'Cancelada'` difiere del texto "otra reserva Confirmada" | Aceptado | RN-10: cancelar libera; `Completada` conserva su fecha histórica. Se explica en el video |
