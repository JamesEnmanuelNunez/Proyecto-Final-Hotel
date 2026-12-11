# Análisis del Proyecto Final — Programación (C#.NET + SQL Server)

**Entrega:** sábado 12 de diciembre de 2026 (verificado: es sábado).
**Hoy:** miércoles 9 de diciembre → quedan **3 días**.
**Valor:** 17 pts código/funcionalidad + 3 pts video = 20 pts.

---

## 1. Lectura del enunciado: qué es obligatorio y qué es decisión libre

| Elemento | Estado |
|---|---|
| C# + Windows Forms | Obligatorio |
| SQL Server + SPs (`sp_RegistrarReserva`, `sp_ModificarReserva`, `sp_ReporteReservas`) | Obligatorio, 5 pts |
| Capas UI / BL / DAL / Entities separadas | Obligatorio, 5 pts |
| ≥1 patrón de diseño (Repository / Factory / Singleton) | Obligatorio, dentro de los 5 pts de arquitectura |
| Login + hash + 2 roles | Obligatorio |
| CRUD servicios, CRUD usuarios, reservas con bloqueo real, email, reportes + gráfico | Obligatorio, 5 pts |
| UI profesional + DataGridView estilizado + chart | Obligatorio, 2 pts |
| Video 5–8 min | Obligatorio, 3 pts |
| Dominio (gimnasio / hotel / consultorio) | Libre — **decisión que afecta todo lo demás** |
| .NET Framework 4.7.2 vs .NET 6/8 | Libre |
| SHA-256 vs BCrypt | Libre (el enunciado permite SHA-256) |
| SMTP real vs Mailtrap/Papercut | Libre |

Nada está "de más": los 17 puntos se reparten casi todo en BD+SPs, arquitectura y funcionalidad.
La UI solo vale 2, pero es lo que el profesor **ve primero**.

---

## 2. Decisiones recomendadas (y por qué)

### 2.1 Dominio: **consultorio médico**
El esquema obligatorio **no tiene columna de cupo/capacidad**. Eso significa que la única
forma de "evitar sobrecarga" que el esquema soporta es **1 servicio = 1 recurso exclusivo**.

- Consultorio: una consulta general o una silla de odontología = un recurso. El traslape 1:1 es
  exactamente lo que pide el SP. **Encaja sin tocar el diseño de tablas.**
- Hotel: la "noche" son 1440 minutos; funciona, pero la UI tiene que mostrar rangos de días y
  el reporte de ingresos se complica.
- Gimnasio con clases de 20 personas: **rompe el esquema**. Habría que agregar `Cupo INT` y
  cambiar la lógica del SP obligatorio (contar reservas < cupo). Es desviarse del enunciado y
  arriesgar puntos en "Base de datos y procedimientos almacenados".

Si el equipo ya eligió gimnasio, la salida es modelar servicios 1:1 (entrenador personal,
evaluación física, sesión de spinning privada) y **no** venderlo como clase grupal.

### 2.2 Framework: **.NET Framework 4.7.2**
El control de gráfico (`System.Windows.Forms.DataVisualization.Charting`) viene **incluido** ahí
(solo hay que agregar la referencia). En .NET 8 hay que instalar un paquete NuGet y si el aula o
la máquina de la presentación no tiene internet, el gráfico no compila → 2 puntos de UI y parte
del video en riesgo. 4.7.2 es la opción de menor riesgo. (Visual Studio 2022 lo soporta sin problema.)

### 2.3 Hash: SHA-256 **con sal por usuario** o BCrypt
El enunciado permite SHA-256 liso, así que no es obligatorio BCrypt. Pero SHA-256 sin sal es
trivial de atacar con rainbow tables y eso se nota en la defensa. Dos opciones seguras:

- **BCrypt.Net-Next** (NuGet): `BCrypt.HashPassword(pwd)` / `BCrypt.Verify(pwd, hash)`. 60 chars,
  cabe en `NVARCHAR(256)`. Es la más defendible.
- **SHA-256 + sal**: sin campo `Sal` en el esquema, la sal se concatena al hash guardado
  (`salt$hash`) o se usa el `Correo` como sal. Menos elegante pero cero dependencias.

⚠️ **Trampa crítica:** el hash del usuario semilla del script `.sql` tiene que generarse con
**exactamente** el mismo algoritmo y codificación que el C# (`Encoding.UTF8.GetBytes` → SHA256 →
hex en **minúsculas** o **mayúsculas**, pero consistente). Si no coincide, en la demo no se puede
entrar y se cae el video entero. Documentar las credenciales en un comentario del script.

### 2.4 Correo: **Papercut/Mailtrap para el video, Gmail para la entrega**
Gmail exige contraseña de aplicación (2FA activo) y muchos firewalls de aula bloquean el puerto
587 → el correo falla justo en la demostración. Estrategia:

- Implementar con `System.Net.Mail.SmtpClient` leyendo host/puerto/usuario/clave desde `App.config`.
- **El envío va en try-catch y NUNCA revierte la reserva.** Si el correo falla, se registra en un
  log y se avisa "reserva guardada, correo no enviado". (Un `throw` aquí es el error #1 que
  convierte una reserva buena en una pantalla de error en vivo.)
- Para el video, Papercut escuchando en `localhost:25`: el correo aparece en pantalla al instante,
  sin internet. Es la demostración más limpia.

### 2.5 Patrones: implementar los **tres** (es barato y blinda los 5 pts)
- **Repository:** `IUsuarioRepository` / `IservicioRepository` / `IReservaRepository` + clases DAL.
- **Factory:** `RepositorioFactory.CrearReserva()` — centraliza la creación. (Es el que más se
  suele olvidar y el más fácil de demostrar en el video en 20 segundos.)
- **Singleton:** `SesionActual` (usuario, rol) y `Configuracion` (cadena de conexión).
- ❌ **Prohibido:** Singleton que mantenga **una conexión SQL abierta global**. El enunciado lo
  dice explícitamente; si aparece, resta en arquitectura.

---

## 3. Las trampas técnicas que cuestan puntos

### 3.1 Validación de traslape (la más importante del proyecto)
El error típico es comparar solo la hora de inicio (`r.FechaHora = @FechaHora`). Dos reservas
chocan si sus intervalos se cruzan, no si empiezan igual. Condición correcta:

```sql
IF EXISTS (
    SELECT 1
    FROM Reservas r
    INNER JOIN Servicios s ON s.IdServicio = r.IdServicio
    WHERE r.IdServicio = @IdServicio
      AND r.Estado = 'Confirmada'                    -- Cancelada libera el espacio
      AND r.IdReserva <> ISNULL(@IdReservaExcluir, 0) -- reprogramación: no chocar consigo misma
      AND r.FechaHora < DATEADD(MINUTE, s.Duracion, @FechaHora)          -- inicio existente < fin nuevo
      AND DATEADD(MINUTE, s.Duracion, r.FechaHora) > @FechaHora          -- fin existente > inicio nuevo
)
    THROW 50001, 'El horario ya está ocupado para ese servicio.', 1;
```

Nota de diseño del enunciado: el fin de la reserva **no se guarda**, se calcula con
`DATEADD(MINUTE, Duracion, FechaHora)`. Eso está bien y hay que dejarlo así (no agregar columna
`FechaFin`; el esquema se evalúa tal cual).

### 3.2 Concurrencia: dos clics al mismo tiempo
Verificar y luego insertar deja una ventana donde dos usuarios pueden pasar la validación juntos.
Se resuelve con transacción + bloqueo:

```sql
BEGIN TRANSACTION;
    -- el WITH (UPDLOCK, HOLDLOCK) bloquea el rango hasta el COMMIT
    IF EXISTS (SELECT 1 FROM Reservas WITH (UPDLOCK, HOLDLOCK) WHERE IdServicio = @IdServicio AND Estado='Confirmada' AND ...)
        BEGIN ROLLBACK; THROW 50001, 'Horario ocupado', 1; END
    INSERT INTO Reservas (IdUsuario, IdServicio, FechaHora, Estado) VALUES (@IdUsuario, @IdServicio, @FechaHora, 'Confirmada');
COMMIT;
```
No lo pide la rúbrica, pero mencionarlo en el video ("evitamos condición de carrera") suena a
nivel de 5 puntos.

### 3.3 `sp_ModificarReserva`: la ambigüedad del NULL
El enunciado pide `@IdReserva, @NuevaFechaHora (nullable), @NuevoEstado`. Hay que definir la
semántica explícitamente o el formulario se comporta raro:

- `@NuevaFechaHora IS NULL` → conservar la fecha actual (solo cambio de estado).
- `@NuevoEstado = 'Cancelada'` → solo cambia estado, **no** valida disponibilidad (está liberando).
- `@NuevoEstado = 'Confirmada'` → valida disponibilidad **excluyendo su propio `IdReserva`**
  (reprogramar), y también valida que la nueva fecha no esté en el pasado.
- `@NuevoEstado = 'Completada'` → solo admin, solo estado.
- Rechazar transiciones absurdas: de `Cancelada` a `Completada` no tiene sentido operativo.
- Registro inexistente o ya `Cancelada` al reprogramar → error controlado con `THROW`.

### 3.4 "No permitir fechas pasadas": validar en el servidor
`DateTime.Now` en el formulario es solo cosmético (el `DateTimePicker` con `MinDate` ayuda, pero no
es la regla). La regla va en el SP: `IF @FechaHora < SYSDATETIME() THROW 50002, 'No se puede reservar en el pasado', 1;`
Ventaja extra: sobrevive si cambian el reloj de la máquina o si prueban llamando el SP directo.

### 3.5 Rango de fechas en el reporte (error clásico de "me faltan datos")
`@FechaFin` llega como medianoche (00:00) y un `BETWEEN` deja fuera todo el último día. Usar:

```sql
WHERE r.FechaHora >= @FechaInicio
  AND r.FechaHora <  DATEADD(DAY, 1, @FechaFin)
```
En la UI, el segundo `DateTimePicker` debe entregar la fecha (el SP suma 1 día). Si se usa
`BETWEEN ... '23:59:59'` se pierden las reservas de 23:59:59.500.

### 3.6 Ingresos estimados: definir la regla y mostrarla
`SUM(s.Precio)` solo de `Confirmada` + `Completada` (una cancelada no factura). Escribirlo como
texto en el reporte ("ingresos estimados = reservas no canceladas") evita que el profesor asuma
otra cosa.

### 3.7 Gráfico en reportes
- `Chart` con un `Series` de tipo `Column` o `Pie`: "reservas por servicio" es el más fácil de
  llenar y el más visual.
- Se llena desde el **mismo DataTable** del `DataGridView` (agrupar con LINQ en la BL, no en el
  formulario) → refuerza la separación de capas.
- Si no hay datos en el rango, mostrar mensaje y limpiar el gráfico (un chart vacío se ve como
  error en el video).

### 3.8 DataGridView "estilizado" con puntos reales
Lo que el profesor mira: `ReadOnly = true`, `SelectionMode = FullRowSelect`,
`AutoSizeColumnsMode = Fill`, `ColumnHeadersDefaultCellStyle` con color de la paleta,
`DefaultCellStyle.Format = "C2"` para precio e `"dd/MM/yyyy HH:mm"` para fechas, filas alternas,
`RowHeadersVisible = false`, y un `TextBox` de búsqueda que filtre con `DataView.RowFilter`
(filtro dinámico sin volver a la base).

### 3.9 "Sin SQL en los formularios" se verifica con un grep
El profesor (o un asistente) buscará `SqlConnection`, `SqlCommand`, `SELECT` y cadenas de conexión
en los `Frm*.cs`. Precauciones:
- Cadena de conexión **solo** en `App.config`, leída por la DAL (o `Configuracion` singleton).
- Ningún `using System.Data.SqlClient;` en la capa UI.
- Los `try-catch` de los formularios capturan `Exception` y muestran `MessageBox` con mensaje
  amigable + log; el detalle técnico no se muestra al usuario.

### 3.10 Registro de cliente: forzar el rol en el SP
En `sp_RegistrarUsuario`, si es autorregistro el rol debe fijarse a `'Cliente'` **dentro del SP**,
no venir de la UI. Si el parámetro `@Rol` llega de la interfaz, cualquiera puede registrarse como
Administrador. Mencionarlo como "autorización en servidor" suma.

### 3.11 Índice de apoyo (detalle de calidad)
```sql
CREATE NONCLUSTERED INDEX IX_Reservas_Servicio_Fecha
    ON Reservas (IdServicio, FechaHora) INCLUDE (Estado, IdUsuario);
```
Justifica la validación de disponibilidad en el video sin costo.

---

## 4. Riesgos por criterio de evaluación

| Criterio | Pts | Cómo se pierden |
|---|---|---|
| BD y SPs | 5.0 | Un solo `SELECT` en el C# que no pase por SP; script que no corre de inicio a fin; SPs que comparan solo hora de inicio; falta de `CHECK`/`UNIQUE`/FK |
| Arquitectura y patrón | 5.0 | SQL en un formulario; patrón "de nombre" pero no aplicado; Singleton de conexión SQL global; DAL con `SELECT` literal en vez de `CommandType.StoredProcedure` |
| Funcionalidad | 5.0 | Correo que revienta la reserva; cancelar borrando el registro; reprogramar sin revalidar; reportes que no filtran por los 3 criterios; roles que no restringen de verdad |
| UI | 2.0 | Chart ausente o vacío; grid editable; fechas/moneda sin formato; mensajes técnicos en pantalla |
| Video | 3.0 | Pasa de 8 minutos; falta la prueba de choque de horario; audio malo; no muestra el correo llegando |

---

## 5. Plan de 3 días

**Miércoles 9 (noche) — Base de datos cerrada**
1. Script `.sql` completo: `DROP/CREATE DATABASE`, tablas con constraints, índice, los 3 SPs
   obligatorios + `sp_Login`, `sp_CRUD Usuarios/Servicios`, `sp_ReporteReservas`.
2. Semilla: 1 Administrador, 1 Cliente, 3 servicios (Consulta General 30 min, Odontología 45 min,
   Laboratorio 20 min) y **4 reservas de ejemplo** con estados distintos (para que el reporte y el
   gráfico salgan llenos en el video).
3. Probar cada SP con `EXEC` en SSMS: caso bueno, caso de choque, reprogramación, cancelación.

**Jueves 10 — Arquitectura + módulos**
4. Solución con 4 proyectos (`Entities`, `DAL`, `BL`, `UI`), `App.config`, `RepositorioFactory`,
   `SesionActual`.
5. `FrmLogin` + `FrmPrincipal` con permisos por rol.
6. `FrmServicios` y `FrmUsuarios` (CRUD, activar/desactivar).

**Viernes 11 — Reservas, reportes, correo**
7. `FrmReservas`: combo de servicios activos, `DateTimePicker`, botones crear / reprogramar /
   cancelar, y el mensaje de choque de horario.
8. `FrmReportes`: 3 filtros, grid formateado, indicadores y `Chart`.
9. Servicio de correo con plantilla HTML y manejo de fallo.
10. Pruebas de humo: login ambos roles, reserva feliz, choque, reprogramar, cancelar, reporte.

**Sábado 12 (mañana) — Cierre**
11. Zip sin `bin/` ni `obj/` + script `.sql` + ensayo del video.
12. Grabar el video (guion abajo), revisar audio y duración, subir a YouTube (no listado) o
    adjuntar `.mp4`.
13. Entregar antes de la hora límite (confirmarla con el profesor: el enunciado no la especifica).

---

## 6. Guion del video (6–7 min, alineado a la rúbrica)

| Tiempo | Contenido |
|---|---|
| 0:00–0:30 | Presentación: dominio elegido y los 4 proyectos de la solución |
| 0:30–1:10 | Diagrama/tablas en SSMS: PK, FK, CHECK, UNIQUE, y los 3 SPs |
| 1:10–1:50 | Login como Administrador → menú completo; login como Cliente → menú restringido |
| 1:50–2:40 | Crear servicio (CRUD) y desactivarlo → comprobar que ya no aparece en reservas |
| 2:40–3:40 | **Reserva exitosa** → correo llega (Papercut en pantalla) |
| 3:40–4:20 | **Intento de reserva en el mismo horario → bloqueo** (la prueba que más vale) |
| 4:20–5:00 | Reprogramar a un horario libre y cancelar → el espacio se libera y se puede reservar |
| 5:00–5:50 | Reportes: filtros por fecha/usuario/estado, indicadores y gráfico |
| 5:50–6:30 | Cierre: patrón usado (Repository + Factory + Singleton de sesión), capas, y que el acceso a datos es solo por SPs |

Reglas de grabación: 1080p, audio con micrófono (no el del portátil a 2 m), una sola toma
ensayada, sin abrir el código a media demo (la arquitectura se explica con el Explorador de
soluciones, no con scroll en archivos).

---

## 7. Checklist de entrega

- [ ] `.sql` corre de inicio a fin en una instancia limpia (probarlo en una base nueva)
- [ ] Semilla: 1 admin + 1 cliente + 3 servicios + reservas de ejemplo; credenciales en comentario
- [ ] Los 3 SPs obligatorios existen y se llaman solo con `CommandType.StoredProcedure`
- [ ] Ningún `SqlConnection`/SQL en `Frm*.cs`
- [ ] Hash de contraseña (no texto plano) y coincide con el del script
- [ ] Roles: Cliente no ve `FrmServicios`/`FrmUsuarios` ni reservas ajenas
- [ ] Choque de horario bloqueado (probado en vivo)
- [ ] Cancelar cambia estado, no borra
- [ ] Reprogramar revalida sin chocar consigo misma
- [ ] Correo al confirmar/reprogramar/cancelar, y el fallo de correo no rompe la reserva
- [ ] Reportes con 3 filtros + indicadores + gráfico
- [ ] Zip sin `bin/` ni `obj/` (o repo GitHub con acceso)
- [ ] Video 5–8 min con la secuencia de la tabla 6

---

## 8. Preguntas para el profesor (valen puntos y evitan reprocesos)

1. ¿Hora exacta límite del sábado 12?
2. ¿Se acepta `.NET Framework 4.7.2` con VS 2022?
3. ¿"Completada" la marca el administrador o debe ser automática por fecha pasada?
4. ¿El correo debe llegar a una cuenta real o se acepta un servidor de pruebas (Papercut/Mailtrap)?
5. ¿Gimnasio con clases grupales exige capacidad? (si sí, el esquema necesita `Cupo`)
