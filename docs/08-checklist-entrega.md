# Checklist de entrega contra el enunciado

**Fecha de revisión:** 2026-12-12.
**Referencia:** `docs/06-requisitos-del-profesor.md`.
**Estado:** backend e interfaz implementados y compilando; falta la prueba visual en Visual Studio, el video y el zip.

## 1. Base de datos y procedimientos — ✅ completo

- [x] Base `ReservasHotel` creada por script reproducible.
- [x] Tablas `Usuarios`, `Servicios` y `Reservas` con PK, FK, `CHECK` y `UNIQUE`.
- [x] 16 procedimientos almacenados, incluidos los 3 obligatorios.
- [x] `sp_RegistrarReserva` valida servicio activo, fecha y disponibilidad.
- [x] `sp_ModificarReserva` reprograma/cancela/completa y excluye la propia reserva.
- [x] `sp_ReporteReservas` hace `JOIN` y aplica los filtros.
- [x] Semilla: 5 servicios, 2 usuarios y 7 reservas.
- [x] Batería SQL: **20 comprobaciones `OK`, 0 `FALLA`**.
- [x] La batería deja la semilla intacta: **7 reservas** al final.

**Evidencia:** `sql/01-ReservasHotel-script.sql`, `sql/02-ReservasHotel-pruebas.sql`.

## 2. Arquitectura en capas y patrones — ✅ backend completo

- [x] Entities: POCO, resultados, reportes y `SesionActual`.
- [x] DAL: repositorios con interfaces y `CommandType.StoredProcedure`.
- [x] DAL: `SqlParameter` con tipos explícitos; sin SQL concatenado.
- [x] BL: reglas, permisos, hash, correo y cálculos de reportes.
- [x] Repository: `IUsuarioRepository`, `IServicioRepository`, `IReservaRepository`.
- [x] Factory: `RepositorioFactory`.
- [x] Singleton: `SesionActual` y `Configuracion`.
- [x] Ninguna conexión SQL global abierta.
- [x] Compilación Release: **0 errores, 0 warnings**.
- [x] Backend compatible con la UI en **.NET Framework 4.8**.
- [x] 11 pruebas automatizadas pasan, incluidas integración real con SQL Server.
- [x] UI sin SQL: `grep -rn "SqlConnection\|System.Data.SqlClient\|ReservasHotel.DAL" src/ReservasHotel.UI` devuelve 0 resultados.

**Evidencia:** `src/ReservasHotel.Entities`, `src/ReservasHotel.DAL`,
`src/ReservasHotel.BL`, `src/ReservasHotel.Tests`.

## 3. Seguridad y roles — ✅ backend completo

- [x] Login por correo y contraseña.
- [x] Contraseña con SHA-256 UTF-8 en hexadecimal mayúsculas.
- [x] Usuario inactivo no inicia sesión.
- [x] Autorregistro forzado a Cliente dentro del SP.
- [x] Permisos de Administrador revalidados en BL.
- [x] Cliente solo lista y modifica sus propias reservas.
- [x] Solo Administrador completa reservas.
- [x] Ocultar/mostrar módulos en la UI: `FrmPrincipal` oculta Habitaciones y Usuarios al Cliente (la BL lo revalida).

## 4. Funcionalidad — ✅ backend completo

### Usuarios

- [x] Login, autorregistro y cierre de sesión.
- [x] Listado de usuarios y clientes activos.
- [x] Alta, edición, activación/desactivación y cambio de contraseña.
- [x] Roles Administrador y Cliente.

### Servicios

- [x] Listado general y listado de activos.
- [x] Alta, edición, activación/desactivación y eliminación.
- [x] Validación de nombre, precio y duración.
- [x] Error controlado si tiene reservas y se intenta eliminar o cambiar duración.

### Reservas

- [x] Crear reserva individual.
- [x] Crear estadía de 1–30 noches con compensación si falla una noche.
- [x] Bloqueo real de solapamientos mediante SQL.
- [x] Reprogramación con revalidación y exclusión propia.
- [x] Cancelación que libera el rango sin borrar filas.
- [x] Completar reserva (solo Administrador).
- [x] Consulta de disponibilidad.
- [x] Cliente nunca puede reservar ni modificar para otro usuario.
- [x] Formularios y grid operativo: `FrmReservas` (alta, reprogramar, cancelar, completar). Pendiente de prueba visual.

### Correo

- [x] Confirmación, reprogramación y cancelación.
- [x] Estadía de N noches con un solo correo agregado.
- [x] Duración, fechas, precio, total y estado en el cuerpo.
- [x] Fallo SMTP registrado sin revertir la reserva.
- [x] Plantilla `App.config` con Papercut/Gmail/Outlook.
- [ ] Prueba visual del correo en Papercut: pendiente de la demo.

### Reportes

- [x] Filtros por usuario, fecha y estado.
- [x] Cliente limitado automáticamente a sus reservas.
- [x] Total, canceladas, confirmadas, completadas y porcentaje.
- [x] Ingresos estimados y noches vendidas.
- [x] Agrupación por servicio para gráfico de barras.
- [x] Agrupación por estado para gráfico circular.
- [x] `DataGridView` y gráficos: `FrmReportes` (barras por habitación y dona por estado). Pendiente de prueba visual.

## 5. Formularios requeridos — ✅ implementados (prueba visual pendiente)

- [x] `FrmLogin`.
- [x] `FrmPrincipal` (con `FrmInicio`).
- [x] `FrmReservas` (con `FrmReprogramar`).
- [x] `FrmServicios` (menú: Habitaciones).
- [x] `FrmUsuarios` (con `FrmClaveNueva`).
- [x] `FrmReportes`.

Contrato de integración: `docs/07-contrato-backend.md`.
Configuración: `src/App.config.ejemplo`.

## 6. Interfaz gráfica profesional — ✅ implementada (prueba visual pendiente)

- [x] Paleta y diseño uniforme (`Controles/Paleta.cs`, `Tipografia.cs`).
- [x] `DataGridView` solo lectura, fila completa, formato de fecha/moneda (`Controles/EstiloGrid.cs`).
- [x] `ErrorProvider` y `try-catch` en formularios (`FrmModulo.Llamar`).
- [x] Al menos un gráfico con datos (dos).
- [x] Mensajes amigables usando `ResultadoOperacion.Mensaje` (`Mensajes.cs`).

## 7. Entrega — ⬜ pendiente

- [x] Proyecto UI agregado a la solución y compilando.
- [ ] Zip sin `bin/` ni `obj/`, o repositorio con acceso.
- [ ] Video de 5–8 minutos.
- [ ] Verificación final de los tres SPs obligatorios en SSMS.

## Comandos de aceptación

```bat
sqlcmd -S .\SQLEXPRESS -E -i sql\01-ReservasHotel-script.sql
sqlcmd -S .\SQLEXPRESS -E -i sql\02-ReservasHotel-pruebas.sql
dotnet build src\ReservasHotel.Backend.sln -c Release
dotnet test  src\ReservasHotel.Backend.sln
```

Para la separación de capas, cuando exista la UI:

```bat
findstr /S /I /C:"SqlConnection" /C:"System.Data.SqlClient" src\ReservasHotel.UI\*.cs
```

El resultado debe ser vacío.
