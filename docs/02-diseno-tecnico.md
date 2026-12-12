# Diseño final — Hotel, esquema intacto (sin columnas extra)

**Fecha:** 2026-12-09 · **Entrega:** sábado 12 de diciembre de 2026
**Decisión tomada:** dominio **hotel** con **el esquema exacto del profesor**: 3 tablas, las
columnas que él definió y nada más.
**Artefactos generados:**
- `sql/01-ReservasHotel-script.sql` — crea la base de datos completa (tablas, índices, 16 SPs, semilla)
- `sql/02-ReservasHotel-pruebas.sql` — batería de 20 comprobaciones de los procedimientos
- `2026-12-09_analisis_proyecto_final_programacion.md` — análisis de requisitos y riesgos
- ~~`2026-12-09_variante_airbnb_hotel.md`~~ — descartado: proponía 2 columnas extra

---

## 1. El modelo en una frase

> **Una fila de `Servicios` es una habitación reservable; una reserva ocupa esa habitación durante
> `Servicios.Duración` minutos; para hotel la duración es 1440 minutos = una noche.**

Con eso, el control de disponibilidad del enunciado ("que no exista conflicto de horario ni
sobrecarga para ese servicio/recurso en el rango [FechaHoraInicio, FechaHoraInicio + Duración]") se
cumple literalmente, sin inventar columnas.

### Consecuencia que hay que saber defender

Una estadía de 3 noches = **3 reservas consecutivas** (una fila por noche). Es la única forma de
hacerlo con este esquema, porque el fin se calcula con `Servicios.Duración` y la tabla `Reservas`
no tiene campo de noches.

- Al reservar 3 noches, la capa de negocio llama `sp_RegistrarReserva` 3 veces (día +1, +2, +3).
- Si la noche 2 está ocupada, esa llamada falla con el error 50005 y las anteriores **se cancelan**
  (acción compensatoria) para no dejar una estadía partida.
- Al cancelar una estadía se cancelan sus filas, una por una, desde el grid con selección múltiple.
- En el video se dice así: *"el esquema del curso modela el bloque de una noche por reserva; una
  estadía larga se registra como noches consecutivas y cada una se valida contra la disponibilidad"*.
  Es una limitación del modelo, reconocerla suma.

Nada de esto rompe la rúbrica: los tres SPs obligatorios conservan su firma exacta.

---

## 2. Base de datos

### Tablas (idénticas al enunciado)

`Usuarios` — IdUsuario, Nombre, Correo (UNIQUE), Contrasena (hash), Rol (CHECK), Estado (BIT)
`Servicios` — IdServicio, Nombre, Descripcion, Precio (CHECK ≥ 0), Duracion (CHECK > 0), Estado
`Reservas` — IdReserva, IdUsuario (FK), IdServicio (FK), FechaHora, Estado (CHECK)

Extras permitidos y sin riesgo (no son columnas nuevas):
- Índice `IX_Reservas_Servicio_Fecha` → la validación de disponibilidad por habitación y fecha.
- Índice `IX_Reservas_Usuario_Estado` → reportes por cliente y estado.
- `UQ_Servicios_Nombre` → cada unidad reservable tiene nombre único (evita dos filas para la misma
  habitación, que provocarían doble reserva porque la validación es por `IdServicio`).

⚠️ **Nota de nombre de columna:** se usa `Contrasena` sin ñ para evitar problemas de codificación
entre SSMS y C#. Es la misma columna `Contraseña` del enunciado.

### Procedimientos (16)

**Obligatorios (firma intacta):**
- `sp_RegistrarReserva @IdUsuario, @IdServicio, @FechaHora, @IdReservaCreada OUTPUT`
- `sp_ModificarReserva @IdReserva, @NuevaFechaHora = NULL, @NuevoEstado = NULL`
- `sp_ReporteReservas @IdUsuario = NULL, @FechaInicio = NULL, @FechaFin = NULL, @Estado = NULL`

**De apoyo:** `sp_Login`, `sp_RegistrarUsuario`, `sp_RegistrarCliente` (fuerza rol Cliente),
`sp_ActualizarUsuario`, `sp_CambiarContrasena`, `sp_ListarUsuarios`, `sp_ListarServicios`,
`sp_InsertarServicio`, `sp_ActualizarServicio`, `sp_CambiarEstadoServicio`, `sp_EliminarServicio`,
`sp_ListarReservas`, `sp_ConsultarDisponibilidad`.

**Códigos de error** (el BL los traduce a mensajes de usuario):

| Código | Significado |
|---|---|
| 50001 | Servicio inactivo |
| 50002 | Falta un dato obligatorio |
| 50003 | Fecha en el pasado |
| 50004 | Servicio inexistente |
| 50005 | **Rango ocupado (conflicto de disponibilidad)** |
| 50006 | Reserva inexistente |
| 50007 | Estado o rol inválido |
| 50008 | Transición de estado no permitida |
| 50009 | Correo duplicado |
| 50010 | El servicio tiene reservas: no se puede eliminar |
| 50011 | Usuario inexistente o inactivo |
| 50012 | Credenciales inválidas |

### Semilla

- **Usuarios:** `admin@gestion.test / Admin123` (Administrador) · `cliente@gestion.test / Cliente123` (Cliente)
- **Servicios (habitaciones):** Habitación Sencilla RD$65 · Habitación Doble RD$95 · Suite Junior RD$150 ·
  Suite Presidencial RD$320 (todas 1440 min) · Salón de eventos RD$45 (60 min, para demostrar que la
  duración variable funciona igual)
- **Reservas:** 3 noches consecutivas en la Habitación Doble (+5, +6, +7), una cancelada (+2),
  una Suite Presidencial (+15), un salón de eventos (+3) y una Suite Junior **Completada** hace 30
  días para que la barra de ingresos tenga historia. Fechas relativas a `SYSDATETIME()`: el script
  sirve de demo se ejecute cuando se ejecute.

---

## 3. Hash de contraseña: la única línea que puede tumbar la demo

El script siembra el hash con `HASHBYTES('SHA2_256', ...)` en MAYÚSCULAS. El C# tiene que producir
exactamente lo mismo:

```csharp
public static string Hash(string password)
{
    using (var sha = System.Security.Cryptography.SHA256.Create())
    {
        byte[] bytes = System.Text.Encoding.UTF8.GetBytes(password);
        return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", string.Empty); // MAYÚSCULAS
    }
}
```

Los hashes del script son (verificados con SHA-256 sobre UTF-8):

```
Admin123    -> 3B612C75A7B5048A435FB6EC81E52FF92D6D795A8B5A9C17070F6A63C97A53B2
Cliente123  -> 34E422278EA745B5D87BA6592F0EA3FE32A2EB7593F5960AC72D7094FB121F3D
```

Si al probar el login falla: `SELECT Contrasena FROM Usuarios WHERE Correo='admin@gestion.test'`
y comparar carácter por carácter. Ese es el 90 % de los "no me deja entrar".

---

## 4. Estructura de la solución (lo que va en cada capa)

```
ReservasHotel.sln
├── ReservasHotel.Entities      (Class Library)
│   ├── Usuario.cs      IdUsuario, Nombre, Correo, Rol, Estado
│   ├── Servicio.cs     IdServicio, Nombre, Descripcion, Precio, Duracion, Estado
│   ├── Reserva.cs      IdReserva, IdUsuario, IdServicio, FechaHora, Estado,
│   │                   Cliente, Correo, Servicio, Precio, Duracion, FechaHoraFin (solo lectura)
│   ├── ResumenReporte.cs   Total, Canceladas, Confirmadas, Completadas, PorcentajeCancelacion, Ingresos
│   ├── ResultadoOperacion.cs   Exito, Mensaje, Codigo   (para no lanzar excepciones a la UI)
│   └── SesionActual.cs     **Singleton**: IdUsuario, Nombre, Rol, Correo
│
├── ReservasHotel.DAL           (Class Library)
│   ├── Conexion.cs             lee App.config; Factory de SqlConnection
│   ├── RepositorioBase.cs      ExecuteReader / ExecuteNonQuery / parámetros tipados
│   ├── IUsuarioRepository.cs   + UsuarioRepository.cs
│   ├── IServicioRepository.cs  + ServicioRepository.cs
│   ├── IReservaRepository.cs   + ReservaRepository.cs
│   └── RepositorioFactory.cs   **Factory**: CrearReservaRepository(), CrearServicioRepository()...
│
├── ReservasHotel.BL            (Class Library)
│   ├── UsuarioService.cs       login, hash, reglas de rol
│   ├── ServicioService.cs      validaciones de entrada
│   ├── ReservaService.cs       disponibilidad, estadías de N noches, cancelación, reprogramación
│   ├── ReporteService.cs       indicadores + agrupaciones para las barras
│   ├── CorreoService.cs        SmtpClient, plantilla, try-catch
│   └── ErrorMapper.cs          SqlException.Number -> mensaje amigable
│
└── ReservasHotel.UI            (Windows Forms)
    ├── FrmLogin / FrmRegistro / FrmPrincipal
    ├── FrmReservas / FrmServicios / FrmUsuarios / FrmReportes
    └── Recursos/ (logo Claria, icono de la app)
```

Reglas duras de la arquitectura:
- **Cero** `SqlConnection`, `SqlCommand`, `SELECT`, cadenas de conexión o `using System.Data.SqlClient`
  en `*UI*`. Todo por `RepositorioFactory` → `IAlgoRepository` → `sp_...`.
- Toda la DAL usa `CommandType.StoredProcedure` y `SqlParameter` (nada de concatenar SQL).
- `Singleton` en `SesionActual` (usuario y rol) y en `Conexion` (cadena leída una vez). **Nunca** una
  conexión SQL abierta global (el enunciado lo prohíbe explícitamente).
- `Factory` crea los repositorios; `Repository` es la interfaz de cada entidad. Tres patrones, cinco
  puntos de arquitectura asegurados.

---

## 5. Reglas de negocio (BL) que la UI no puede saltarse

1. Login: hash de la contraseña → `sp_Login`; si devuelve 0 filas → "Correo o contraseña incorrectos";
   si `Estado = 0` → "Usuario inactivo, contacte al administrador".
2. Cliente: el `IdUsuario` que se manda al SP **sale de `SesionActual`**, nunca del combo del
   formulario. El admin sí elige cliente.
3. Servicios: el combo de `FrmReservas` se llena con `sp_ListarServicios @SoloActivos = 1`.
4. Fecha: el `DateTimePicker` con `MinDate = DateTime.Today`; además el SP vuelve a validar.
5. Estadía: `RegistrarEstadia(cliente, servicio, entrada, noches)` → bucle de llamadas; si una falla,
   cancela las anteriores y devuelve `ResultadoOperacion` con el mensaje del error mapeado.
6. Reprogramar: `sp_ModificarReserva` con la nueva fecha; el SP excluye la propia reserva.
7. Cancelar: `sp_ModificarReserva` con `@NuevoEstado = 'Cancelada'`. Nunca `DELETE`.
8. Permisos: `FrmServicios` y `FrmUsuarios` solo si `SesionActual.Rol == "Administrador"`; un Cliente
   solo ve reservas propias (`sp_ListarReservas @IdUsuario = SesionActual.IdUsuario`).
9. Correo: se dispara después de que el SP confirma el cambio, **dentro de try-catch**; si falla, se
   registra en `Bitacora` (archivo) y se informa "reserva guardada, correo no enviado". La reserva
   **nunca** se revierte por un fallo de correo.

---

## 6. Formularios

| Formulario | Controles clave |
|---|---|
| **FrmLogin** | correo, contraseña (`UseSystemPasswordChar`), botón Ingresar, link "Crear cuenta" → FrmRegistro (usa `sp_RegistrarCliente`) |
| **FrmPrincipal** | panel lateral con botones por módulo, ocultos según rol; barra inferior con usuario y rol; botón Salir |
| **FrmReservas** | combo de habitaciones activas (muestra precio/noche), `DateTimePicker` de entrada, `NumericUpDown` de noches (1–30), etiqueta en vivo con **fecha de salida y total** (`precio × noches`), grid con las reservas, botones Reservar / Reprogramar / Cancelar / Marcar completada |
| **FrmServicios** | grid + formulario de alta/edición (nombre, descripción, precio, duración, activo) + botón Desactivar |
| **FrmUsuarios** | grid + alta/edición (nombre, correo, contraseña, rol, estado) + activar/desactivar |
| **FrmReportes** | fecha desde/hasta, combo usuario, combo estado, botón Buscar, 4 indicadores en tarjetas (`TarjetaIndicador`), `DataGridView`, `BarrasProgreso` de ingresos por habitación, tarjetas de estado con porcentaje (confirmadas, completadas, canceladas) y botón **Exportar resumen** |

Detalles del `DataGridView` (los 2 puntos de UI): `ReadOnly = true`, `FullRowSelect`,
`MultiSelect = true` en reservas (para cancelar una estadía), `AutoSizeColumnsMode = Fill`,
`RowHeadersVisible = false`, filas alternas, `Format = "dd/MM/yyyy"` en fechas y `"C2"` en moneda,
`ColumnHeadersDefaultCellStyle` con el color de la paleta.

### Interfaz Claria (controles propios en GDI+)

La UI usa la marca **Claria** y no depende de `System.Windows.Forms.DataVisualization`: no hay
`Chart`. Los controles viven en `src/ReservasHotel.UI/Controles/`:

| Control | Función |
|---|---|
| `Paleta` / `Tipografia` | Tokens de color (fondo `#F5F8FC`, borde `#C7D5E8`, azul `#2F7CF6`, menta `#5CC8B8`, pasteles para indicadores) y fuentes (Segoe UI, Segoe UI Semibold; Consolas para números y fechas) |
| `Medidas` | Radios, espacios y alturas, escalados con `Dpi` |
| `Iconos` | Iconos vectoriales dibujados con `Trazados` (sin imágenes externas) |
| `LogoClaria` | Logo de la marca en el encabezado, a partir de `Recursos/claria-logo.png` |
| `MarcoEntrada` | Marco redondeado de los campos de entrada |
| `TarjetaIndicador` | Tarjeta de KPI con icono, valor y pastel de color |
| `BarrasProgreso` | Lista de barras horizontales con etiqueta, valor en Consolas y pista; reemplaza el gráfico de barras de `Chart` |

Recursos: `Recursos/claria-logo.png`, `Recursos/claria-marca.png` y `Recursos/claria.ico` (icono de la
aplicación), incrustados con `EmbeddedResource` en el `.csproj`.

**Exportar resumen** (en `FrmReportes`) escribe un archivo **CSV** con las filas del detalle del reporte
y las columnas visibles del grid, con el nombre `reporte-claria-AAAAMMDD.csv`. Las fechas salen como
`dd/MM/yyyy HH:mm`, los montos con punto decimal y los campos se escapan.

---

## 7. Correo

- `App.config`: `smtpHost`, `smtpPuerto`, `smtpUsuario`, `smtpClave`, `smtpSsl`, `correoRemitente`.
- Gmail: contraseña de aplicación (requiere 2FA). **Papercut** en `localhost` puerto 25 para el video:
  el correo aparece en pantalla al instante y no depende de internet del aula.
- Asunto: `Reserva confirmada — Habitación Doble — 20/12/2026`.
- Cuerpo en HTML con tabla: cliente, habitación, entrada, salida, noches, precio por noche, total y estado.

---

## 8. Validación del script (2 minutos en SSMS)

1. Abrir `sql/01-ReservasHotel-script.sql` → F5. Al final debe imprimir el resumen y no mostrar
   ningún error en rojo.
2. Abrir `sql/02-ReservasHotel-pruebas.sql` → F5. Deben salir **20 comprobaciones `OK`**, el reporte
   con sus filas y la limpieza final. Cualquier `FALLA` indica un procedimiento mal escrito.
3. `SELECT * FROM dbo.Reservas` → 7 filas de semilla (3 noches de la Doble, 1 cancelada, 1 Suite
   Presidencial, 1 salón, 1 Suite Junior completada).

En este servidor no hay SQL Server ni daemon de Docker, así que el `.sql` **no se pudo ejecutar aquí**:
se validó estáticamente (lotes `GO`, `BEGIN/END` y `BEGIN TRY / END TRY` balanceados en los 28 lotes,
16 procedimientos detectados) y la lógica de intervalos se probó por separado en 8 casos. La
ejecución real es el paso 1 y 2 de arriba, en tu máquina, antes de tocar el C#.

---

## 9. Plan ajustado

| Día | Trabajo |
|---|---|
| **Mié 9 (hoy)** | Ejecutar el script + las pruebas en SSMS. Si todo pasa, la parte de 5 puntos de BD está cerrada. |
| **Jue 10** | Solución en 4 proyectos, `Entities`, `DAL` (Factory + Repository + Conexion), `BL` de usuarios y servicios, `FrmLogin`, `FrmPrincipal`, `FrmServicios`, `FrmUsuarios`. |
| **Vie 11** | `FrmReservas` (reservar, reprogramar, cancelar, estadía de N noches), `FrmReportes` con indicadores, barras y tarjetas de estado, `CorreoService` con Papercut, pruebas de humo de los dos roles. |
| **Sáb 12** | Zip sin `bin/` ni `obj/`, guion y grabación del video (6 min), entrega. |

---

## 10. Guion del video (hotel, 6 min)

| Tiempo | Qué se muestra |
|---|---|
| 0:00–0:30 | Dominio hotel y los 4 proyectos de la solución en el Explorador de soluciones |
| 0:30–1:10 | SSMS: tablas con PK/FK/CHECK/UNIQUE y los 3 SPs obligatorios |
| 1:10–1:50 | Login Administrador (menú completo) y login Cliente (menú restringido, solo sus reservas) |
| 1:50–2:30 | Alta de una habitación y desactivación → ya no aparece en el combo de reservas |
| 2:30–3:20 | Reserva de 3 noches en una habitación libre → correo en pantalla (Papercut) |
| 3:20–4:00 | **Intento de reservar una noche ya ocupada → mensaje de bloqueo** (la prueba que más vale) |
| 4:00–4:40 | Reprogramar a fecha libre y cancelar → la fecha vuelve a quedar libre y se puede reservar |
| 4:40–5:30 | Reportes: filtros por fecha/usuario/estado, indicadores, barras de ingresos y **Exportar resumen** (CSV) |
| 5:30–6:00 | Cierre: capas, Repository + Factory + Singleton de sesión, y que todo el acceso a datos pasa por SPs |

---

## 11. Recordatorio de lo que resta puntos (revisar antes de entregar)

- [ ] Ningún SQL, `SqlConnection` ni cadena de conexión en los formularios
- [ ] Los tres SPs obligatorios llamados con `CommandType.StoredProcedure`
- [ ] Choque de horario bloqueado de verdad (probado en vivo, no solo en el código)
- [ ] Cancelar cambia estado, no borra
- [ ] Reprogramar excluye la propia reserva
- [ ] Correo en try-catch (que un fallo de red no tumbe la reserva)
- [ ] Barras con datos (la semilla ya trae 7 reservas para que no salga vacío)
- [ ] Zip sin `bin/` ni `obj/`
- [ ] Video entre 5 y 8 minutos, con la secuencia de arriba
