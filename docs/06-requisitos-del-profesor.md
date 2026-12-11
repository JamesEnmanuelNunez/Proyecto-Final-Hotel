# Requisitos oficiales del proyecto final

**Fuente:** enunciado entregado por el profesor.
**Fecha de registro:** 2026-12-11.
**Uso:** este documento se conserva como referencia literal. Toda decisión del proyecto debe poder
trazarse contra estos requisitos.

---

## Objetivo

Desarrollar una aplicación de escritorio funcional, segura y mantenible en C#.NET (Windows Forms)
conectada a Microsoft SQL Server, orientada a la gestión de reservas en un gimnasio, hotel o
consultorio médico. El sistema debe controlar estrictamente la disponibilidad para evitar
sobrecargas o choques de horario, aplicando arquitectura en capas, procedimientos almacenados,
patrones de diseño y una interfaz gráfica profesional.

## Requisitos técnicos y arquitectura obligatoria

- **Lenguaje y framework:** C# con Windows Forms (.NET Framework 4.7.2+ o .NET 6/8 Windows).
- **IDE:** Visual Studio 2019 o superior.
- **Base de datos:** Microsoft SQL Server (Express, Developer o Standard).
- **Arquitectura en capas con separación estricta:**
  - **Presentación (UI):** formularios `Frm...`; captura datos, muestra mensajes y delega en BL.
    Prohibido escribir consultas SQL o conexiones directamente en los formularios.
  - **Negocio (BL):** reglas de negocio, validación de horarios, cálculo del fin según duración,
    permisos por rol, envío de correos y validaciones de entrada.
  - **Datos (DAL):** conexión a SQL Server y ejecución exclusiva de procedimientos almacenados con
    parámetros tipados (`SqlParameter`) para prevenir inyección SQL.
  - **Entidades/Modelos:** clases POCO (`Usuario`, `Servicio`, `Reserva`) y sesión activa.
- **Patrón de diseño (mínimo uno implementado correctamente):**
  - Repository: interfaz y clase concreta por entidad.
  - Factory: creación centralizada de repositorios, conexiones o servicios de notificación.
  - Singleton: sesión del usuario o lectura única de configuración. No usar una conexión SQL
    abierta global.
- **Seguridad básica:**
  - Autenticación por correo/usuario y contraseña en `FrmLogin`.
  - Contraseñas con hash (SHA-256, BCrypt, etc.), nunca texto plano.
  - Control de acceso por roles Administrador y Cliente, restringiendo formularios y acciones.
- **Interfaz gráfica y controles avanzados:**
  - Diseño limpio y uniforme, paleta consistente, iconografía, estados claros, validaciones
    visuales y manejo de excepciones con `try-catch`.
  - `DataGridView` estilizado (solo lectura, selección por fila, formato de fechas y moneda,
    filtros dinámicos/paginación).
  - Al menos un gráfico estadístico en reportes.

## Alcance funcional

### 1. Gestión de usuarios y roles (`FrmLogin`, `FrmUsuarios`)

**Administrador:**
- Acceso completo a todos los módulos.
- Crea, edita, activa/desactiva usuarios y asigna roles Administrador o Cliente.
- Visualiza y administra todas las reservas y reportes globales.

**Cliente:**
- Puede registrarse o iniciar sesión.
- Consulta servicios disponibles y activos.
- Crea, reprograma o cancela únicamente sus propias reservas y consulta su historial.

### 2. Administración de servicios (`FrmServicios`)

- CRUD completo.
- Cada servicio define Nombre, Descripción, Precio, Duración (minutos u horas) y Estado.
- Un servicio Inactivo no aparece disponible para nuevas reservas.

### 3. Gestión de reservas (`FrmReservas`)

**Registro:**
- Selección de servicio activo, cliente (el administrador elige; el cliente usa su propio ID) y
  fecha/hora de inicio.
- Validación de disponibilidad en `[FechaHoraInicio, FechaHoraInicio + Duración]`.
- No permitir fechas u horas pasadas.

**Modificación y cancelación:**
- Cambiar fecha/hora de una reserva activa revalidando disponibilidad sin chocar consigo misma.
- Cancelar cambiando el estado a `Cancelada` y liberando el espacio, sin borrar el registro.

### 4. Notificaciones por correo

- Al confirmar, reprogramar o cancelar, enviar correo con servicio, fecha, hora, duración, precio y
  estado.
- Implementado con `System.Net.Mail.SmtpClient` o MailKit; credenciales desde
  `App.config`/`appsettings.json`; Gmail, Outlook, Mailtrap o Papercut.

### 5. Reportes de uso y cancelaciones (`FrmReportes`)

- Filtros por rango de fechas, usuario y estado.
- `DataGridView` con indicadores: total de reservas, cantidad/porcentaje de cancelaciones e
  ingresos estimados.
- Al menos un gráfico estadístico.

## Base de datos

### Tablas

**Usuarios**
- `IdUsuario INT IDENTITY(1,1) PRIMARY KEY`
- `Nombre NVARCHAR(100) NOT NULL`
- `Correo NVARCHAR(120) NOT NULL UNIQUE`
- `Contraseña NVARCHAR(256) NOT NULL` (hash)
- `Rol NVARCHAR(20) NOT NULL CHECK (Rol IN ('Administrador', 'Cliente'))`
- `Estado BIT NOT NULL DEFAULT 1`

**Servicios**
- `IdServicio INT IDENTITY(1,1) PRIMARY KEY`
- `Nombre NVARCHAR(100) NOT NULL`
- `Descripción NVARCHAR(250) NULL`
- `Precio DECIMAL(10,2) NOT NULL CHECK (Precio >= 0)`
- `Duración INT NOT NULL CHECK (Duración > 0)` en minutos
- `Estado BIT NOT NULL DEFAULT 1`

**Reservas**
- `IdReserva INT IDENTITY(1,1) PRIMARY KEY`
- `IdUsuario INT NOT NULL FOREIGN KEY REFERENCES Usuarios(IdUsuario)`
- `IdServicio INT NOT NULL FOREIGN KEY REFERENCES Servicios(IdServicio)`
- `FechaHora DATETIME NOT NULL`
- `Estado NVARCHAR(20) NOT NULL DEFAULT 'Confirmada' CHECK (Estado IN ('Confirmada', 'Cancelada', 'Completada'))`

### Procedimientos obligatorios

- `sp_RegistrarReserva`: valida servicio activo, calcula el rango con la duración y evita traslapes
  con reservas confirmadas. Inserta o devuelve error controlado.
- `sp_ModificarReserva`: cancela, completa o reprograma; al reprogramar revalida disponibilidad
  excluyendo la propia reserva.
- `sp_ReporteReservas`: `JOIN` de Reservas, Usuarios y Servicios; filtros por usuario, rango de
  fechas y estado.
- Se permiten SP adicionales para login y CRUD manteniendo el acceso estandarizado.

## Formularios requeridos

| Formulario | Responsabilidad |
|---|---|
| `FrmLogin` | Autenticación, validación y redirección según rol; registro rápido de cliente. |
| `FrmPrincipal` | Menú de navegación, usuario/rol conectado y opciones según permisos. |
| `FrmReservas` | Servicio y fecha/hora, disponibilidad, creación, reprogramación y cancelación. |
| `FrmServicios` | CRUD de servicios, precios, duración y activación/desactivación; solo Administrador. |
| `FrmUsuarios` | CRUD de usuarios, roles y activación/desactivación; solo Administrador. |
| `FrmReportes` | Filtros, `DataGridView`, resumen y gráfico estadístico. |

## Evaluación (20 puntos)

### Parte A: código y funcionalidad (17 puntos)

| Criterio | Detalle | Puntos |
|---|---|---:|
| Base de datos y SPs | Tablas normalizadas, PK/FK/CHECK/UNIQUE, script reproducible, tres SPs obligatorios correctos. | 5.0 |
| Arquitectura y patrón | Separación real UI/BL/DAL, sin SQL en formularios, parámetros tipados y patrón funcional. | 5.0 |
| Funcionalidad completa | Login por roles, CRUD, bloqueo real de choques, modificación/cancelación, correo y reportes. | 5.0 |
| Interfaz gráfica profesional | Diseño coherente, `DataGridView` con formato/filtros, mensajes claros y gráfico. | 2.0 |

### Parte B: video demostrativo (3 puntos)

| Criterio | Detalle | Puntos |
|---|---|---:|
| Explicación y demostración | Arquitectura/BD, login por rol, crear/modificar/cancelar, disponibilidad, correo y reportes. | 2.0 |
| Calidad, estructura y concisión | Audio claro, buena resolución, secuencia ordenada y duración de 5 a 8 minutos. | 1.0 |

## Entrega

- Fecha: **sábado 12 de diciembre**.
- Código fuente: `.zip` de la solución sin `bin/` ni `obj/`, o enlace a GitHub con acceso.
- Script SQL ejecutable de principio a fin con base, tablas, relaciones, SPs y datos iniciales
  (mínimo 1 Administrador, 1 Cliente y 3 Servicios).
- Video `.mp4` o enlace de YouTube público/no listado con permisos verificados.
