/* =====================================================================================
   PROYECTO FINAL - PROGRAMACIÓN
   Sistema de Gestión de Reservas - HOTEL
   Autor: James Núñez
   Script ÚNICO y REPRODUCIBLE (creación de BD, tablas, índices, procedimientos y semilla)

   Cómo ejecutar: abrir en SQL Server Management Studio (o Azure Data Studio),
   conectarse a la instancia local y ejecutar el archivo completo (F5).
   No requiere pasos manuales: se puede correr sobre una instancia limpia.

   ESQUEMA: exactamente el entregado por el profesor. No se agregaron columnas.
   Modelo de negocio: cada fila de Servicios es UNA unidad física reservable
   (una habitación o una suite). La Duración del servicio (en minutos) define el
   bloque que ocupa cada reserva; para hotel se usa 1440 minutos = 1 noche.
   Regla del modelo: una reserva = una noche. Una estadía de N noches son N
   reservas consecutivas (ver NOTAS AL FINAL).

   CONTRASEÑAS DE PRUEBA (texto plano -> se guarda SOLO el hash SHA-256 en MAYÚSCULAS):
       Administrador : admin@gestion.test   / Admin123
       Cliente       : cliente@gestion.test / Cliente123

   CÓDIGOS DE ERROR de los procedimientos (los mapea la capa de negocio en C#):
       50001  Servicio inactivo
       50002  Parámetro obligatorio vacío
       50003  Fecha/hora en el pasado
       50004  Servicio (habitación) inexistente
       50005  Conflicto de disponibilidad (rango ocupado)
       50006  Reserva inexistente
       50007  Estado inválido
       50008  Transición de estado no permitida
       50009  Correo duplicado
       50010  El servicio tiene reservas y no se puede eliminar
       50011  Usuario inexistente o inactivo
       50012  Credenciales inválidas
       50013  No se puede cambiar la duración de un servicio con reservas
   ===================================================================================== */

USE master;   -- imprescindible para poder recrear la base aunque el contexto sea ReservasHotel
GO


SET NOCOUNT ON;
GO

/* -------------------------------------------------------------------------------------
   1. BASE DE DATOS
   ------------------------------------------------------------------------------------- */
IF DB_ID('ReservasHotel') IS NOT NULL
BEGIN
    ALTER DATABASE ReservasHotel SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE ReservasHotel;
END
GO

CREATE DATABASE ReservasHotel;
GO

ALTER DATABASE ReservasHotel SET RECOVERY SIMPLE;
GO

USE ReservasHotel;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* -------------------------------------------------------------------------------------
   2. TABLAS
   ------------------------------------------------------------------------------------- */

-- 2.1 Usuarios ------------------------------------------------------------------------
CREATE TABLE dbo.Usuarios
(
    IdUsuario  INT           IDENTITY(1,1) NOT NULL,
    Nombre     NVARCHAR(100) NOT NULL,
    Correo     NVARCHAR(120) NOT NULL,
    Contrasena NVARCHAR(256) NOT NULL,   -- Contraseña almacenada con hash (SHA-256 hex)
    Rol        NVARCHAR(20)  NOT NULL,
    Estado     BIT           NOT NULL CONSTRAINT DF_Usuarios_Estado DEFAULT (1),
    CONSTRAINT PK_Usuarios              PRIMARY KEY (IdUsuario),
    CONSTRAINT UQ_Usuarios_Correo       UNIQUE (Correo),
    CONSTRAINT CK_Usuarios_Rol          CHECK (Rol IN ('Administrador', 'Cliente')),
    CONSTRAINT CK_Usuarios_Correo_Form  CHECK (Correo LIKE '%_@_%._%')
);
GO

-- 2.2 Servicios (cada registro = una habitación/unidad reservable) ---------------------
CREATE TABLE dbo.Servicios
(
    IdServicio  INT           IDENTITY(1,1) NOT NULL,
    Nombre      NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(250) NULL,
    Precio      DECIMAL(10,2) NOT NULL,
    Duracion    INT           NOT NULL,          -- minutos (1440 = 1 noche)
    Estado      BIT           NOT NULL CONSTRAINT DF_Servicios_Estado DEFAULT (1),
    CONSTRAINT PK_Servicios             PRIMARY KEY (IdServicio),
    CONSTRAINT CK_Servicios_Precio      CHECK (Precio >= 0),
    CONSTRAINT CK_Servicios_Duracion    CHECK (Duracion > 0),
    CONSTRAINT UQ_Servicios_Nombre      UNIQUE (Nombre)
);
GO

-- 2.3 Reservas ------------------------------------------------------------------------
CREATE TABLE dbo.Reservas
(
    IdReserva  INT          IDENTITY(1,1) NOT NULL,
    IdUsuario  INT          NOT NULL,
    IdServicio INT          NOT NULL,
    FechaHora  DATETIME     NOT NULL,
    Estado     NVARCHAR(20) NOT NULL CONSTRAINT DF_Reservas_Estado DEFAULT ('Confirmada'),
    CONSTRAINT PK_Reservas              PRIMARY KEY (IdReserva),
    CONSTRAINT FK_Reservas_Usuarios     FOREIGN KEY (IdUsuario)  REFERENCES dbo.Usuarios (IdUsuario),
    CONSTRAINT FK_Reservas_Servicios    FOREIGN KEY (IdServicio) REFERENCES dbo.Servicios (IdServicio),
    CONSTRAINT CK_Reservas_Estado       CHECK (Estado IN ('Confirmada', 'Cancelada', 'Completada'))
);
GO

-- Índice de apoyo para la validación de disponibilidad (búsqueda por habitación + fecha)
CREATE NONCLUSTERED INDEX IX_Reservas_Servicio_Fecha
    ON dbo.Reservas (IdServicio, FechaHora)
    INCLUDE (Estado, IdUsuario);
GO

-- Índice de apoyo para reportes por usuario y estado
CREATE NONCLUSTERED INDEX IX_Reservas_Usuario_Estado
    ON dbo.Reservas (IdUsuario, Estado)
    INCLUDE (IdServicio, FechaHora);
GO

/* -------------------------------------------------------------------------------------
   3. PROCEDIMIENTOS ALMACENADOS
   ------------------------------------------------------------------------------------- */

-- 3.1 LOGIN ---------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.sp_Login
    @Correo     NVARCHAR(120),
    @Contrasena NVARCHAR(256)   -- hash SHA-256 en MAYÚSCULAS generado en C#
AS
BEGIN
    SET NOCOUNT ON;

    IF @Correo IS NULL OR @Contrasena IS NULL
        THROW 50002, 'Debe indicar correo y contraseña.', 1;

    SELECT  IdUsuario,
            Nombre,
            Correo,
            Rol,
            Estado
    FROM    dbo.Usuarios
    WHERE   Correo     = LTRIM(RTRIM(@Correo))
      AND   Contrasena = UPPER(LTRIM(RTRIM(@Contrasena)));

    -- Si devuelve 0 filas -> credenciales inválidas
    -- Si devuelve Estado = 0 -> el usuario está inactivo (lo decide la capa de negocio)
END;
GO

-- 3.2 USUARIOS ------------------------------------------------------------------------

-- Registro desde el módulo de administración (permite cualquier rol)
CREATE OR ALTER PROCEDURE dbo.sp_RegistrarUsuario
    @Nombre     NVARCHAR(100),
    @Correo     NVARCHAR(120),
    @Contrasena NVARCHAR(256),   -- hash ya calculado en C#
    @Rol        NVARCHAR(20) = 'Cliente',
    @Estado     BIT = 1,
    @IdUsuario  INT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF LTRIM(RTRIM(ISNULL(@Nombre, ''))) = '' OR LTRIM(RTRIM(ISNULL(@Correo, ''))) = ''
        THROW 50002, 'Nombre y correo son obligatorios.', 1;
    IF LTRIM(RTRIM(ISNULL(@Contrasena, ''))) = ''
        THROW 50002, 'La contraseña es obligatoria.', 1;
    IF @Rol NOT IN ('Administrador', 'Cliente')
        THROW 50007, 'Rol inválido. Use Administrador o Cliente.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Usuarios WHERE Correo = LTRIM(RTRIM(@Correo)))
        THROW 50009, 'Ya existe un usuario registrado con ese correo.', 1;

    INSERT INTO dbo.Usuarios (Nombre, Correo, Contrasena, Rol, Estado)
    VALUES (LTRIM(RTRIM(@Nombre)),
            LTRIM(RTRIM(@Correo)),
            UPPER(LTRIM(RTRIM(@Contrasena))),
            @Rol,
            ISNULL(@Estado, 1));

    SET @IdUsuario = CAST(SCOPE_IDENTITY() AS INT);
END;
GO

-- Autorregistro público: el rol SIEMPRE se fuerza a Cliente dentro del procedimiento
CREATE OR ALTER PROCEDURE dbo.sp_RegistrarCliente
    @Nombre     NVARCHAR(100),
    @Correo     NVARCHAR(120),
    @Contrasena NVARCHAR(256),
    @IdUsuario  INT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    EXEC dbo.sp_RegistrarUsuario
         @Nombre = @Nombre, @Correo = @Correo, @Contrasena = @Contrasena,
         @Rol = 'Cliente', @Estado = 1, @IdUsuario = @IdUsuario OUTPUT;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_ActualizarUsuario
    @IdUsuario INT,
    @Nombre    NVARCHAR(100),
    @Correo    NVARCHAR(120),
    @Rol       NVARCHAR(20),
    @Estado    BIT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE IdUsuario = @IdUsuario)
        THROW 50011, 'El usuario no existe.', 1;
    IF @Rol NOT IN ('Administrador', 'Cliente')
        THROW 50007, 'Rol inválido. Use Administrador o Cliente.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Usuarios WHERE Correo = LTRIM(RTRIM(@Correo)) AND IdUsuario <> @IdUsuario)
        THROW 50009, 'Ya existe otro usuario con ese correo.', 1;

    UPDATE dbo.Usuarios
       SET Nombre = LTRIM(RTRIM(@Nombre)),
           Correo = LTRIM(RTRIM(@Correo)),
           Rol    = @Rol,
           Estado = @Estado
     WHERE IdUsuario = @IdUsuario;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_CambiarContrasena
    @IdUsuario      INT,
    @ContrasenaNueva NVARCHAR(256)   -- hash ya calculado en C#
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE IdUsuario = @IdUsuario)
        THROW 50011, 'El usuario no existe.', 1;
    IF LTRIM(RTRIM(ISNULL(@ContrasenaNueva, ''))) = ''
        THROW 50002, 'La contraseña nueva es obligatoria.', 1;

    UPDATE dbo.Usuarios
       SET Contrasena = UPPER(LTRIM(RTRIM(@ContrasenaNueva)))
     WHERE IdUsuario = @IdUsuario;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_ListarUsuarios
    @Filtro NVARCHAR(120) = NULL,   -- busca en nombre o correo
    @Rol    NVARCHAR(20)  = NULL,
    @Estado BIT           = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  IdUsuario, Nombre, Correo, Rol, Estado
    FROM    dbo.Usuarios
    WHERE   (@Filtro IS NULL OR Nombre LIKE '%' + @Filtro + '%' OR Correo LIKE '%' + @Filtro + '%')
      AND   (@Rol    IS NULL OR Rol    = @Rol)
      AND   (@Estado IS NULL OR Estado = @Estado)
    ORDER BY Nombre;
END;
GO

-- 3.3 SERVICIOS -----------------------------------------------------------------------

CREATE OR ALTER PROCEDURE dbo.sp_ListarServicios
    @SoloActivos BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  IdServicio, Nombre, Descripcion, Precio, Duracion, Estado
    FROM    dbo.Servicios
    WHERE   (@SoloActivos = 0 OR Estado = 1)
    ORDER BY Nombre;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_InsertarServicio
    @Nombre      NVARCHAR(100),
    @Descripcion NVARCHAR(250) = NULL,
    @Precio      DECIMAL(10,2),
    @Duracion    INT,
    @Estado      BIT = 1,
    @IdServicio  INT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF LTRIM(RTRIM(ISNULL(@Nombre, ''))) = ''
        THROW 50002, 'El nombre del servicio es obligatorio.', 1;
    IF @Precio IS NULL OR @Precio < 0
        THROW 50002, 'El precio debe ser mayor o igual a cero.', 1;
    IF @Duracion IS NULL OR @Duracion <= 0
        THROW 50002, 'La duración debe ser mayor que cero minutos.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Servicios WHERE Nombre = LTRIM(RTRIM(@Nombre)))
        THROW 50007, 'Ya existe un servicio con ese nombre.', 1;

    INSERT INTO dbo.Servicios (Nombre, Descripcion, Precio, Duracion, Estado)
    VALUES (LTRIM(RTRIM(@Nombre)), @Descripcion, @Precio, @Duracion, ISNULL(@Estado, 1));

    SET @IdServicio = CAST(SCOPE_IDENTITY() AS INT);
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_ActualizarServicio
    @IdServicio  INT,
    @Nombre      NVARCHAR(100),
    @Descripcion NVARCHAR(250) = NULL,
    @Precio      DECIMAL(10,2),
    @Duracion    INT,
    @Estado      BIT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Servicios WHERE IdServicio = @IdServicio)
        THROW 50004, 'El servicio no existe.', 1;
    IF @Precio IS NULL OR @Precio < 0
        THROW 50002, 'El precio debe ser mayor o igual a cero.', 1;
    IF @Duracion IS NULL OR @Duracion <= 0
        THROW 50002, 'La duración debe ser mayor que cero minutos.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Servicios WHERE Nombre = LTRIM(RTRIM(@Nombre)) AND IdServicio <> @IdServicio)
        THROW 50007, 'Ya existe otro servicio con ese nombre.', 1;

    /* La duración define el rango que ocupa cada reserva: cambiarla con reservas ya registradas
       crearía solapamientos retroactivos (dos reservas que antes no chocaban, ahora sí).
       El precio sí se puede actualizar; los reportes mostrarán el precio vigente.            */
    IF EXISTS (SELECT 1 FROM dbo.Reservas WHERE IdServicio = @IdServicio)
       AND EXISTS (SELECT 1 FROM dbo.Servicios WHERE IdServicio = @IdServicio AND Duracion <> @Duracion)
        THROW 50013, 'La habitación tiene reservas registradas: no se puede cambiar la duración. Puede cambiar nombre, descripción, precio y estado.', 1;

    UPDATE dbo.Servicios
       SET Nombre      = LTRIM(RTRIM(@Nombre)),
           Descripcion = @Descripcion,
           Precio      = @Precio,
           Duracion    = @Duracion,
           Estado      = @Estado
     WHERE IdServicio = @IdServicio;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_CambiarEstadoServicio
    @IdServicio INT,
    @Estado     BIT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Servicios WHERE IdServicio = @IdServicio)
        THROW 50004, 'El servicio no existe.', 1;

    UPDATE dbo.Servicios SET Estado = @Estado WHERE IdServicio = @IdServicio;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_EliminarServicio
    @IdServicio INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Servicios WHERE IdServicio = @IdServicio)
        THROW 50004, 'El servicio no existe.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Reservas WHERE IdServicio = @IdServicio)
        THROW 50010, 'El servicio tiene reservas asociadas. Desactívelo en lugar de eliminarlo.', 1;

    DELETE FROM dbo.Servicios WHERE IdServicio = @IdServicio;
END;
GO

-- 3.4 RESERVAS ------------------------------------------------------------------------

/* sp_RegistrarReserva  (OBLIGATORIO)
   Valida: usuario activo, servicio existente y activo, fecha no pasada, y que
   [FechaHora, FechaHora + Duracion) no se cruce con otra reserva no cancelada
   de la MISMA habitación. Inserta o lanza error controlado.                      */
CREATE OR ALTER PROCEDURE dbo.sp_RegistrarReserva
    @IdUsuario       INT,
    @IdServicio      INT,
    @FechaHora       DATETIME,
    @IdReservaCreada INT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @FechaHora IS NULL
        THROW 50002, 'La fecha de entrada es obligatoria.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Usuarios WHERE IdUsuario = @IdUsuario AND Estado = 1)
        THROW 50011, 'El usuario no existe o está inactivo.', 1;

    DECLARE @Duracion INT, @ServicioActivo BIT;
    SELECT  @Duracion = Duracion, @ServicioActivo = Estado
    FROM    dbo.Servicios
    WHERE   IdServicio = @IdServicio;

    IF @Duracion IS NULL
        THROW 50004, 'El servicio no existe.', 1;
    IF @ServicioActivo = 0
        THROW 50001, 'El servicio está inactivo y no admite nuevas reservas.', 1;

    /* Normalización condicional:
       - Bloque de días completos (1440 min = 1 noche, 2880 = 2 noches...): la reserva se maneja
         por FECHA DE ENTRADA y se normaliza a medianoche, lo que habilita el check-out/check-in
         del mismo día (turnover).
       - Bloque por horas (duración menor a un día): se CONSERVA la hora. Normalizar siempre haría
         que las 09:00 y las 15:00 del mismo día fueran la misma reserva y se bloquearan entre sí. */
    IF @Duracion % 1440 = 0
    BEGIN
        SET @FechaHora = CAST(CAST(@FechaHora AS date) AS datetime);
        IF @FechaHora < CAST(CAST(SYSDATETIME() AS date) AS datetime)
            THROW 50003, 'No se puede reservar en una fecha pasada.', 1;
    END
    ELSE
    BEGIN
        -- Servicio por horas: se compara fecha Y hora completas
        IF @FechaHora < SYSDATETIME()
            THROW 50003, 'No se puede reservar en una fecha u hora pasada.', 1;
    END

    DECLARE @FechaFin DATETIME = DATEADD(MINUTE, @Duracion, @FechaHora);

    BEGIN TRY
        BEGIN TRANSACTION;

            /* Validación de cruce de intervalos: [Inicio, Fin)
               Dos rangos se cruzan si  inicioExistente < finNuevo  Y  finExistente > inicioNuevo.
               El bloqueo (UPDLOCK, HOLDLOCK) evita que dos transacciones simultáneas
               pasen ambas la validación (condición de carrera).                        */
            IF EXISTS (
                SELECT 1
                FROM   dbo.Reservas AS r WITH (UPDLOCK, HOLDLOCK)
                INNER JOIN dbo.Servicios AS s ON s.IdServicio = r.IdServicio
                WHERE  r.IdServicio  = @IdServicio
                  AND  r.Estado     <> 'Cancelada'              -- una reserva cancelada libera el rango
                  AND  r.FechaHora   < @FechaFin
                  AND  DATEADD(MINUTE, s.Duracion, r.FechaHora) > @FechaHora
            )
                THROW 50005, 'La habitación ya está ocupada en el rango de fechas solicitado.', 1;

            INSERT INTO dbo.Reservas (IdUsuario, IdServicio, FechaHora, Estado)
            VALUES (@IdUsuario, @IdServicio, @FechaHora, 'Confirmada');

            SET @IdReservaCreada = CAST(SCOPE_IDENTITY() AS INT);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH

    -- Detalle de la reserva creada (lo usa la capa de negocio para armar el correo)
    SELECT  r.IdReserva, r.FechaHora,
            DATEADD(MINUTE, s.Duracion, r.FechaHora) AS FechaHoraFin,
            r.IdUsuario, u.Nombre AS Cliente, u.Correo,
            r.IdServicio, s.Nombre AS Servicio, s.Precio, s.Duracion, r.Estado
    FROM    dbo.Reservas  AS r
    INNER JOIN dbo.Usuarios  AS u ON u.IdUsuario  = r.IdUsuario
    INNER JOIN dbo.Servicios AS s ON s.IdServicio = r.IdServicio
    WHERE   r.IdReserva = @IdReservaCreada;
END;
GO

/* sp_ModificarReserva  (OBLIGATORIO)
   - @NuevaFechaHora NULL  -> conserva la fecha actual (solo cambio de estado)
   - @NuevoEstado   NULL   -> conserva el estado actual (solo reprogramación)
   - Estado destino 'Confirmada' -> revalida disponibilidad EXCLUYENDO la propia reserva
   - Estado destino 'Cancelada'  -> no valida nada: libera el rango
   - Estado destino 'Completada' -> solo desde 'Confirmada'                         */
CREATE OR ALTER PROCEDURE dbo.sp_ModificarReserva
    @IdReserva      INT,
    @NuevaFechaHora DATETIME     = NULL,
    @NuevoEstado    NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @IdUsuarioActual  INT,
            @IdServicioActual INT,
            @FechaActual      DATETIME,
            @EstadoActual     NVARCHAR(20),
            @Duracion         INT,
            @ServicioActivo   BIT;

    /* Toda la operación va en una transacción y la reserva se lee con bloqueo (UPDLOCK, HOLDLOCK):
       si dos personas modifican la misma reserva a la vez, la segunda espera y luego trabaja con
       el estado actualizado, no con el que leyó antes de entrar.                             */
    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT  @IdUsuarioActual    = r.IdUsuario,
                @IdServicioActual   = r.IdServicio,
                @FechaActual        = r.FechaHora,
                @EstadoActual       = r.Estado,
                @Duracion           = s.Duracion,
                @ServicioActivo     = s.Estado
        FROM    dbo.Reservas   AS r WITH (UPDLOCK, HOLDLOCK)
        INNER JOIN dbo.Servicios AS s ON s.IdServicio = r.IdServicio
        WHERE   r.IdReserva = @IdReserva;

        IF @IdUsuarioActual IS NULL
            THROW 50006, 'La reserva no existe.', 1;

        -- Estado destino
        IF @NuevoEstado IS NULL
            SET @NuevoEstado = @EstadoActual;
        IF @NuevoEstado NOT IN ('Confirmada', 'Cancelada', 'Completada')
            THROW 50007, 'Estado inválido. Use Confirmada, Cancelada o Completada.', 1;

        -- Transiciones permitidas (ver máquina de estados en el documento de lógica)
        IF @EstadoActual = 'Completada' AND @NuevoEstado <> 'Completada'
            THROW 50008, 'Una reserva completada no se puede modificar.', 1;
        IF @EstadoActual = 'Cancelada' AND @NuevoEstado = 'Completada'
            THROW 50008, 'Una reserva cancelada no se puede marcar como completada.', 1;
        IF @EstadoActual = 'Cancelada' AND @NuevoEstado = 'Confirmada'
            THROW 50008, 'Una reserva cancelada no se puede reactivar. Cree una reserva nueva.', 1;

        -- Fecha destino
        IF @NuevaFechaHora IS NOT NULL
        BEGIN
            IF @EstadoActual IN ('Cancelada', 'Completada')
                THROW 50008, 'No se puede cambiar la fecha de una reserva cancelada o completada.', 1;

            IF @Duracion % 1440 = 0
            BEGIN
                -- Bloque de días completos: se trabaja por fecha de entrada
                SET @FechaActual = CAST(CAST(@NuevaFechaHora AS date) AS datetime);
                IF @FechaActual < CAST(CAST(SYSDATETIME() AS date) AS datetime)
                    THROW 50003, 'No se puede reprogramar a una fecha pasada.', 1;
            END
            ELSE
            BEGIN
                -- Bloque por horas: se conserva y se valida la hora exacta
                SET @FechaActual = @NuevaFechaHora;
                IF @FechaActual < SYSDATETIME()
                    THROW 50003, 'No se puede reprogramar a una fecha u hora pasada.', 1;
            END
        END

        /* Revalidación de disponibilidad: solo cuando el estado destino ocupa la habitación.
           Se excluye @IdReserva para que la reserva no choque consigo misma.                  */
        IF @NuevoEstado IN ('Confirmada', 'Completada')
        BEGIN
            IF @ServicioActivo = 0 AND @NuevoEstado = 'Confirmada'
                THROW 50001, 'El servicio está inactivo y no admite reservas confirmadas.', 1;

            DECLARE @FechaFin DATETIME = DATEADD(MINUTE, @Duracion, @FechaActual);

            IF EXISTS (
                SELECT 1
                FROM   dbo.Reservas AS r WITH (UPDLOCK, HOLDLOCK)
                INNER JOIN dbo.Servicios AS s ON s.IdServicio = r.IdServicio
                WHERE  r.IdServicio   = @IdServicioActual
                  AND  r.IdReserva   <> @IdReserva
                  AND  r.Estado      <> 'Cancelada'
                  AND  r.FechaHora    < @FechaFin
                  AND  DATEADD(MINUTE, s.Duracion, r.FechaHora) > @FechaActual
            )
                THROW 50005, 'La nueva fecha se cruza con otra reserva de la misma habitación.', 1;
        END

        -- Cancelar no valida disponibilidad: libera el rango. El UPDATE es el mismo en ambos casos.
        UPDATE dbo.Reservas
           SET FechaHora = @FechaActual,
               Estado    = @NuevoEstado
         WHERE IdReserva = @IdReserva;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH

    -- Detalle de la reserva modificada (para el correo)
    SELECT  r.IdReserva, r.FechaHora,
            DATEADD(MINUTE, s.Duracion, r.FechaHora) AS FechaHoraFin,
            r.IdUsuario, u.Nombre AS Cliente, u.Correo,
            r.IdServicio, s.Nombre AS Servicio, s.Precio, s.Duracion, r.Estado
    FROM    dbo.Reservas  AS r
    INNER JOIN dbo.Usuarios  AS u ON u.IdUsuario  = r.IdUsuario
    INNER JOIN dbo.Servicios AS s ON s.IdServicio = r.IdServicio
    WHERE   r.IdReserva = @IdReserva;
END;
GO

-- Listado operativo para el DataGridView de FrmReservas
CREATE OR ALTER PROCEDURE dbo.sp_ListarReservas
    @IdUsuario  INT         = NULL,
    @IdServicio INT         = NULL,
    @Estado     NVARCHAR(20)= NULL,
    @SoloFuturas BIT        = 0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  r.IdReserva,
            r.FechaHora,
            DATEADD(MINUTE, s.Duracion, r.FechaHora) AS FechaHoraFin,
            r.IdUsuario, u.Nombre AS Cliente, u.Correo,
            r.IdServicio, s.Nombre AS Servicio, s.Precio, s.Duracion,
            r.Estado
    FROM    dbo.Reservas   AS r
    INNER JOIN dbo.Usuarios  AS u ON u.IdUsuario  = r.IdUsuario
    INNER JOIN dbo.Servicios AS s ON s.IdServicio = r.IdServicio
    WHERE   (@IdUsuario  IS NULL OR r.IdUsuario  = @IdUsuario)
      AND   (@IdServicio IS NULL OR r.IdServicio = @IdServicio)
      AND   (@Estado     IS NULL OR r.Estado     = @Estado)
      AND   (@SoloFuturas = 0 OR r.FechaHora >= CAST(CAST(SYSDATETIME() AS date) AS datetime))
    ORDER BY r.FechaHora DESC;
END;
GO

/* sp_ReporteReservas  (OBLIGATORIO)
   Filtros: usuario (NULL = todos), rango de fechas (NULL = sin límite) y estado.
   Devuelve el detalle completo; la capa de negocio calcula los indicadores
   (total de reservas, % de cancelación, ingresos) con esos datos.                */
CREATE OR ALTER PROCEDURE dbo.sp_ReporteReservas
    @IdUsuario   INT          = NULL,
    @FechaInicio DATE         = NULL,
    @FechaFin    DATE         = NULL,
    @Estado      NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  r.IdReserva,
            r.FechaHora,
            DATEADD(MINUTE, s.Duracion, r.FechaHora) AS FechaHoraFin,
            r.IdUsuario,
            u.Nombre AS Cliente,
            u.Correo,
            u.Rol,
            r.IdServicio,
            s.Nombre AS Servicio,
            s.Precio,
            s.Duracion,
            r.Estado,
            CASE WHEN r.Estado = 'Cancelada' THEN CAST(0 AS DECIMAL(10,2))
                 ELSE s.Precio END AS Ingreso
    FROM    dbo.Reservas   AS r
    INNER JOIN dbo.Usuarios  AS u ON u.IdUsuario  = r.IdUsuario
    INNER JOIN dbo.Servicios AS s ON s.IdServicio = r.IdServicio
    WHERE   (@IdUsuario   IS NULL OR r.IdUsuario = @IdUsuario)
      AND   (@Estado      IS NULL OR r.Estado    = @Estado)
      -- Rango [FechaInicio, FechaFin + 1 día) para no dejar fuera el último día completo
      AND   (@FechaInicio IS NULL OR r.FechaHora >= @FechaInicio)
      AND   (@FechaFin    IS NULL OR r.FechaHora <  DATEADD(DAY, 1, @FechaFin))
    ORDER BY r.FechaHora DESC, s.Nombre;
END;
GO

-- Rango ocupado de una habitación (para mostrar "próximas fechas libres" en la UI)
CREATE OR ALTER PROCEDURE dbo.sp_ConsultarDisponibilidad
    @IdServicio INT,
    @Desde      DATE = NULL,
    @Hasta      DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  r.IdReserva,
            r.FechaHora AS Entrada,
            DATEADD(MINUTE, s.Duracion, r.FechaHora) AS Salida,
            u.Nombre AS Cliente,
            r.Estado
    FROM    dbo.Reservas   AS r
    INNER JOIN dbo.Usuarios  AS u ON u.IdUsuario  = r.IdUsuario
    INNER JOIN dbo.Servicios AS s ON s.IdServicio = r.IdServicio
    WHERE   r.IdServicio = @IdServicio
      AND   r.Estado    <> 'Cancelada'
      AND   (@Desde IS NULL OR DATEADD(MINUTE, s.Duracion, r.FechaHora) > @Desde)
      AND   (@Hasta IS NULL OR r.FechaHora < DATEADD(DAY, 1, @Hasta))
    ORDER BY r.FechaHora;
END;
GO

/* -------------------------------------------------------------------------------------
   4. DATOS INICIALES DE PRUEBA
   El hash se calcula con HASHBYTES sobre VARCHAR (1 byte por carácter ASCII), que es
   exactamente lo que produce C# con Encoding.UTF8.GetBytes para contraseñas ASCII.
   En C#: BitConverter.ToString(SHA256.HashData(bytes)).Replace("-","")  -> MAYÚSCULAS
   ------------------------------------------------------------------------------------- */

DECLARE @PwdAdmin   VARCHAR(100) = 'Admin123';
DECLARE @PwdCliente VARCHAR(100) = 'Cliente123';

-- 4.1 Usuarios ------------------------------------------------------------------------
INSERT INTO dbo.Usuarios (Nombre, Correo, Contrasena, Rol, Estado)
VALUES
('James Corniel', 'admin@gestion.test',
 CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', @PwdAdmin), 2), 'Administrador', 1),
('Ana Pérez', 'cliente@gestion.test',
 CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', @PwdCliente), 2), 'Cliente', 1);

/* Verificación de los hashes (deben coincidir con estos valores):
   Admin123   -> 3B612C75A7B5048A435FB6EC81E52FF92D6D795A8B5A9C17070F6A63C97A53B2
   Cliente123 -> 34E422278EA745B5D87BA6592F0EA3FE32A2EB7593F5960AC72D7094FB121F3D  */

-- 4.2 Servicios (una fila = una habitación reservable; 1440 min = 1 noche) -------------
INSERT INTO dbo.Servicios (Nombre, Descripcion, Precio, Duracion, Estado)
VALUES
('Habitación Sencilla',   '1 cama matrimonial, aire acondicionado, wifi, TV. Capacidad 2 personas.',        65.00, 1440, 1),
('Habitación Doble',      '2 camas queen, balcón, wifi, TV, parqueo. Capacidad 4 personas.',                95.00, 1440, 1),
('Suite Junior',          'Cama king, sala de estar, jacuzzi, desayuno incluido. Capacidad 2 personas.',    150.00, 1440, 1),
('Suite Presidencial',    '2 habitaciones, terraza, piscina privada, servicio a la habitación. Cap. 6.',    320.00, 1440, 1),
('Salón de eventos',      'Salón para reuniones y actividades del hotel, reserva por hora. Cap. 30.',         45.00,   60, 1);

-- 4.3 Reservas de ejemplo -------------------------------------------------------------
/* Fechas RELATIVAS a la fecha en que se ejecuta el script, para que los datos sirvan
   de demo en cualquier momento. La reserva 'Completada' se inserta directo porque el
   procedimiento sp_RegistrarReserva impide reservar en el pasado (regla de negocio).  */
DECLARE @Hoy  DATE = CAST(SYSDATETIME() AS date);
DECLARE @IdCli INT = (SELECT IdUsuario FROM dbo.Usuarios WHERE Correo = 'cliente@gestion.test');

DECLARE @HabSencilla INT = (SELECT IdServicio FROM dbo.Servicios WHERE Nombre = 'Habitación Sencilla');
DECLARE @HabDoble    INT = (SELECT IdServicio FROM dbo.Servicios WHERE Nombre = 'Habitación Doble');
DECLARE @SuiteJunior INT = (SELECT IdServicio FROM dbo.Servicios WHERE Nombre = 'Suite Junior');
DECLARE @SuitePres   INT = (SELECT IdServicio FROM dbo.Servicios WHERE Nombre = 'Suite Presidencial');
DECLARE @Salon       INT = (SELECT IdServicio FROM dbo.Servicios WHERE Nombre = 'Salón de eventos');

INSERT INTO dbo.Reservas (IdUsuario, IdServicio, FechaHora, Estado)
VALUES
-- Estadía de 3 noches consecutivas en la Habitación Doble (una fila por noche)
(@IdCli, @HabDoble,    DATEADD(DAY,  5, @Hoy), 'Confirmada'),
(@IdCli, @HabDoble,    DATEADD(DAY,  6, @Hoy), 'Confirmada'),
(@IdCli, @HabDoble,    DATEADD(DAY,  7, @Hoy), 'Confirmada'),
-- Reserva cancelada: demuestra que el rango vuelve a quedar libre
(@IdCli, @HabSencilla, DATEADD(DAY,  2, @Hoy), 'Cancelada'),
-- Reserva futura en la Suite Presidencial
(@IdCli, @SuitePres,   DATEADD(DAY, 15, @Hoy), 'Confirmada'),
-- Reserva por horas en el salón de eventos
(@IdCli, @Salon,       DATEADD(DAY,  3, @Hoy), 'Confirmada'),
-- Historial: estadía ya disfrutada (alimenta ingresos del reporte)
(@IdCli, @SuiteJunior, DATEADD(DAY, -30, @Hoy), 'Completada');

PRINT '==========================================================';
PRINT ' Base de datos ReservasHotel creada correctamente.';
PRINT ' Servicios: 5 | Usuarios: 2 | Reservas de ejemplo: 7';
PRINT ' Admin   : admin@gestion.test   / Admin123';
PRINT ' Cliente : cliente@gestion.test / Cliente123';
PRINT '==========================================================';
GO

/* -------------------------------------------------------------------------------------
   NOTAS DE MODELO (para la defensa del proyecto)

   1. Una fila de Servicios = una unidad física reservable. Dos servicios que
      representen la MISMA habitación provocarían doble reserva, porque la validación
      de disponibilidad se hace por IdServicio (así lo define el esquema del curso).

   2. Una reserva = una noche (Duracion = 1440). Una estadía de N noches se registra
      como N reservas consecutivas, y el bloqueo de disponibilidad funciona igual:
      si una de las noches está ocupada, esa noche falla con el error 50005.

   3. El fin de la reserva NO se almacena: se calcula con DATEADD(MINUTE, Duracion,
      FechaHora). Por eso las consultas lo devuelven como FechaHoraFin.

   4. El estado 'Cancelada' libera el rango de inmediato porque la validación de
      cruce solo considera reservas con Estado <> 'Cancelada'.

   5. Los procedimientos nunca borran reservas: el historial se conserva.
   ------------------------------------------------------------------------------------- */
