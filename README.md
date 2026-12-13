# Proyecto Final — Sistema de Reservas de Hotel

Aplicación de escritorio **C# Windows Forms + SQL Server** para la gestión de reservas de habitaciones:
login con roles, CRUD de habitaciones y usuarios, control estricto de disponibilidad por procedimientos
almacenados, notificaciones por correo y reportes con indicadores y barras de ingresos. La interfaz usa
la marca **Claria**.

**Entrega:** sábado 12 de diciembre de 2026.

---

## Estado

| Fase | Contenido | Estado |
|---|---|---|
| 0 | Script SQL + procedimientos + batería de pruebas | ✅ completo |
| 1 | Backend en capas: Entities, DAL, BL, login, usuarios, habitaciones | ✅ completo |
| 1 | Formularios: login, principal, usuarios, habitaciones | ✅ implementados (pendiente de prueba visual en VS) |
| 2 | Backend de reservas: crear, reprogramar, cancelar, completar | ✅ completo |
| 2 | Formulario de reservas (+ reprogramar) | ✅ implementado (pendiente de prueba visual en VS) |
| 3 | Backend de correo + reportes con indicadores y agrupaciones | ✅ completo |
| 3 | Formulario de reportes con indicadores y barras | ✅ implementado (pendiente de prueba visual en VS) |
| 4 | Congelamiento, zip y video | ⬜ pendiente |

La documentación de lógica (`docs/01-logica-del-proyecto.md`) es la fuente única de verdad: si el código
y el documento no coinciden, el documento manda y el código se corrige.

---

## Puesta en marcha de la base de datos

Requisitos: SQL Server Express, Developer o Standard; SSMS o `sqlcmd`.

```bat
:: 1) Crear todo: base, tablas, restricciones, SPs y datos de prueba
sqlcmd -S .\SQLEXPRESS -E -i sql\01-ReservasHotel-script.sql

:: 2) Verificar el comportamiento (20 comprobaciones)
sqlcmd -S .\SQLEXPRESS -E -i sql\02-ReservasHotel-pruebas.sql
```

El script es **reejecutable**: borra y recrea `ReservasHotel` desde cero, así que se puede correr
las veces que haga falta sin limpiar nada a mano.

### Usuarios de prueba

| Rol | Correo | Contraseña |
|---|---|---|
| Administrador | `admin@gestion.test` | `Admin123` |
| Cliente | `cliente@gestion.test` | `Cliente123` |

Las contraseñas se guardan como `SHA-256` en hexadecimal mayúsculas. El script inserta los hashes ya
calculados y la capa de negocio usa exactamente el mismo algoritmo.

### Datos sembrados

5 habitaciones (Suite Junior, Habitación Doble, Habitación Sencilla, Suite Presidencial, Salón de
eventos) y 7 reservas de ejemplo en estados distintos, para que los reportes tengan
contenido desde la primera ejecución.

---

## Decisiones que sostienen el diseño

1. **Una fila de `Servicios` es una unidad reservable.** Una reserva ocupa esa unidad durante
   `Servicios.Duración` minutos; en hotel, 1440 minutos = una noche.
2. **El fin de la reserva no se almacena:** se calcula con `DATEADD(MINUTE, Duracion, FechaHora)`.
   Así el esquema del enunciado queda intacto.
3. **La disponibilidad se valida en el procedimiento almacenado**, dentro de una transacción y con
   `UPDLOCK`, no en el formulario: la regla no se puede saltar llamando al SP directamente.
4. **Cancelar libera el rango** sin borrar la fila; el historial y los reportes dependen de ella.
5. **El esquema del profesor no se modifica.** Todo lo que no cabe (noches múltiples, capacidad de
   grupo) se resuelve en la capa de negocio y se documenta como limitación.

---

## Diseño de la interfaz

La UI de Windows Forms usa la identidad visual **Claria**, definida en `src/ReservasHotel.UI/Controles/`:

- **Paleta** (`Paleta.cs`): fondo `#F5F8FC`, superficies blancas, bordes `#C7D5E8`, azul Claria
  `#2F7CF6` y menta `#5CC8B8`. Los indicadores usan pasteles (menta, cielo, ámbar y rosa), cada uno
  con su color de texto.
- **Tipografía** (`Tipografia.cs`): Segoe UI y Segoe UI Semibold para textos y títulos; Consolas para
  números, fechas y montos.
- **Logo**: `Recursos/claria-logo.png` y `claria-marca.png` van incrustados como recurso; el icono de
  la aplicación es `Recursos/claria.ico`.
- **Controles propios en GDI+**: botones, campos, tarjetas, tablas y barras se dibujan a mano. No se
  usa `System.Windows.Forms.DataVisualization`, así que no hay gráficos `Chart`.

---

## Estructura

```
Proyecto-Final-Hotel/
├── sql/
│   ├── 01-ReservasHotel-script.sql      base, tablas, 16 SPs, semilla
│   └── 02-ReservasHotel-pruebas.sql     20 comprobaciones de los SPs
├── docs/
│   ├── 01-logica-del-proyecto.md        reglas, estados, disponibilidad, errores
│   ├── 02-diseno-tecnico.md             arquitectura, patrones, formularios, guion del video
│   ├── 03-auditoria-externa.md          revisión independiente y hallazgos aplicados
│   ├── 04-analisis-de-requisitos.md     lectura crítica del enunciado
│   ├── 05-variante-airbnb.md            alternativa evaluada y descartada
│   ├── 06-requisitos-del-profesor.md    enunciado oficial guardado como checklist
│   ├── 07-contrato-backend.md           API y App.config para conectar los formularios
│   └── 08-checklist-entrega.md          comparación final contra el enunciado
├── src/
│   ├── ReservasHotel.Backend.sln
│   ├── ReservasHotel.Entities/          POCO, resultados y sesión
│   ├── ReservasHotel.DAL/               repositorios, Factory y conexión
│   ├── ReservasHotel.BL/                reglas, permisos, hash, correo y reportes
│   ├── ReservasHotel.Tests/             pruebas unitarias e integración
│   ├── ReservasHotel.UI/                Windows Forms (.NET Framework 4.8): login, principal y módulos
│   └── App.config.ejemplo               conexión SQL Server y SMTP
```

Cuando exista la solución, el `.gitignore` ya excluye `bin/`, `obj/`, `.vs/` y los archivos de
usuario, que es justo lo que pide la entrega.

---

## Arquitectura

```
UI (Frm...)  →  BL (servicios, reglas, permisos)  →  DAL (Repository + Factory)  →  sp_* en SQL Server
                                  ↓
                          Entities (POCO + SesionActual)
```

- **Repository:** `IUsuarioRepository`, `IServicioRepository`, `IReservaRepository`.
- **Factory:** `RepositorioFactory`, punto único de creación.
- **Singleton:** `SesionActual` y `Configuracion` (nunca una `SqlConnection` global).
- **Prueba de la separación:** `grep -rn "SqlConnection\|System.Data.SqlClient" src/ReservasHotel.UI/` debe devolver 0.

### Compilar y probar el backend

Requisito: .NET SDK 8 o superior (Visual Studio 2022 lo incluye). La UI sigue siendo
**.NET Framework 4.8**.

```bat
dotnet build src\ReservasHotel.Backend.sln
dotnet test  src\ReservasHotel.Backend.sln
```

La prueba de integración solo se ejecuta si existe la variable de entorno
`RESERVAS_HOTEL_CONNECTION`; no modifica la base si no está definida.

### Conectar los formularios

La API completa para la UI (servicios, sesión, resultados, grid, barras y `App.config`) está en
`docs/07-contrato-backend.md`. El proyecto UI solo debe referenciar **Entities** y **BL**; nunca
debe importar `System.Data.SqlClient` ni escribir SQL.

---

## Checklist de entrega

- [x] Repositorio con el código y la documentación
- [x] Script `.sql` reproducible de principio a fin
- [x] Solución C# compilando sin warnings (`dotnet build -c Release`: 0 errores, 0 warnings)
- [ ] Zip sin `bin/` ni `obj/` (o enlace a este repositorio con acceso habilitado)
- [ ] Video de 6–7 minutos con login por rol, reserva, choque bloqueado, cancelación, correo y reporte

### Correo con Gmail

El `App.config` trae la configuración de Papercut (`localhost:25`). Para enviar por Gmail:

1. Active la verificación en 2 pasos de la cuenta y cree una *contraseña de aplicación* en
   myaccount.google.com/apppasswords (la contraseña normal no sirve).
2. Copie `src/smtp.secrets.config.ejemplo` a `src/ReservasHotel.UI/smtp.secrets.config` y complete
   la cuenta y la contraseña de aplicación. Git ignora ese archivo, así que la clave no se sube.
3. Recompile (F5).
4. Reserve con un cliente cuyo correo sea real: los `@gestion.test` de prueba no reciben nada.

Si el envío falla, el mensaje de la app indica el motivo y el detalle queda en `logs/correo.log`.
