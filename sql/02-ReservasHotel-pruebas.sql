/* =====================================================================================
   BATERÍA DE PRUEBAS - Procedimientos almacenados (ReservasHotel)
   Ejecutar DESPUÉS del script principal:  sqlcmd -S .\SQLEXPRESS -E -i 02_..._pruebas.sql
   Cada sección imprime OK o FALLA. Al final borra las reservas creadas: la semilla queda intacta.
   Resultado esperado: 20 líneas 'OK' y ninguna 'FALLA'.
   Nota T-SQL: un procedimiento NO se puede usar como tabla en un FROM
   (SELECT * FROM dbo.sp_X ... es error de sintaxis). Se usa INSERT ... EXEC en una tabla
   variable cuya estructura coincide con el result set del procedimiento.
   ===================================================================================== */

USE ReservasHotel;
GO
SET NOCOUNT ON;
GO

DECLARE @Hoy   DATE = CAST(SYSDATETIME() AS date);
DECLARE @IdCli INT  = (SELECT IdUsuario  FROM dbo.Usuarios  WHERE Correo = 'cliente@gestion.test');
DECLARE @Hab   INT  = (SELECT IdServicio FROM dbo.Servicios WHERE Nombre = 'Suite Junior');
DECLARE @Salon INT  = (SELECT IdServicio FROM dbo.Servicios WHERE Nombre = 'Salón de eventos');
DECLARE @HashOK VARCHAR(64) = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', CONVERT(VARCHAR(100), 'Admin123')), 2);
DECLARE @HashKO VARCHAR(64) = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', CONVERT(VARCHAR(100), 'otra')), 2);
DECLARE @Creadas TABLE (IdReserva INT);
DECLARE @R1 INT, @R2 INT;

-- Las funciones no se pueden pasar directamente como argumento de EXEC;
-- se calculan una vez en variables y se reutilizan en las pruebas.
DECLARE @Dia40    DATETIME = DATEADD(DAY, 40, @Hoy);
DECLARE @Dia41    DATETIME = DATEADD(DAY, 41, @Hoy);
DECLARE @Dia50    DATETIME = DATEADD(DAY, 50, @Hoy);
DECLARE @Dia60    DATETIME = DATEADD(DAY, 60, @Hoy);
DECLARE @Dia70    DATETIME = DATEADD(DAY, 70, CAST(@Hoy AS DATETIME));
DECLARE @Dia80    DATETIME = DATEADD(DAY, 80, @Hoy);
DECLARE @Dia90    DATETIME = DATEADD(DAY, 90, @Hoy);
DECLARE @Ayer     DATETIME = DATEADD(DAY, -1, @Hoy);
DECLARE @Hace5    DATETIME = DATEADD(DAY, -5, @Hoy);
DECLARE @Salon09  DATETIME = DATEADD(HOUR, 9, @Dia70);
DECLARE @Salon15  DATETIME = DATEADD(HOUR, 15, @Dia70);
DECLARE @Salon0930 DATETIME = DATEADD(MINUTE, 570, @Dia70);
DECLARE @RepDesde DATE = DATEADD(DAY, -60, @Hoy);
DECLARE @RepHasta DATE = DATEADD(DAY, 90, @Hoy);

PRINT '========== 1. LOGIN ==========';
DECLARE @Login TABLE (IdUsuario INT, Nombre NVARCHAR(100), Correo NVARCHAR(120), Rol NVARCHAR(20), Estado BIT);
INSERT INTO @Login EXEC dbo.sp_Login @Correo = 'admin@gestion.test', @Contrasena = @HashOK;
IF EXISTS (SELECT 1 FROM @Login WHERE Rol = 'Administrador' AND Estado = 1)
    PRINT 'OK   Login del administrador con hash correcto.';
ELSE
    PRINT 'FALLA login del administrador.';

PRINT '========== 2. CONTRASEÑA INCORRECTA ==========';
DELETE FROM @Login;
INSERT INTO @Login EXEC dbo.sp_Login @Correo = 'admin@gestion.test', @Contrasena = @HashKO;
IF NOT EXISTS (SELECT 1 FROM @Login)
    PRINT 'OK   Contraseña incorrecta devuelve 0 filas.';
ELSE
    PRINT 'FALLA: una contraseña incorrecta devolvió un usuario.';


PRINT '========== 3. RESERVA EXITOSA ==========';
BEGIN TRY
    EXEC dbo.sp_RegistrarReserva @IdUsuario = @IdCli, @IdServicio = @Hab,
                                 @FechaHora = @Dia40, @IdReservaCreada = @R1 OUTPUT;
    INSERT INTO @Creadas VALUES (@R1);
    PRINT 'OK   Reserva creada con IdReserva = ' + CAST(@R1 AS VARCHAR(10)) + '.';
END TRY
BEGIN CATCH
    PRINT 'FALLA reserva exitosa: ' + ERROR_MESSAGE();
END CATCH


PRINT '========== 4. CONFLICTO: MISMA FECHA, MISMA HABITACIÓN ==========';
BEGIN TRY
    EXEC dbo.sp_RegistrarReserva @IdUsuario = @IdCli, @IdServicio = @Hab,
                                 @FechaHora = @Dia40, @IdReservaCreada = @R2 OUTPUT;
    PRINT 'FALLA: se permitió una segunda reserva en la misma fecha (error 50005 esperado).';
END TRY
BEGIN CATCH
    PRINT 'OK   Bloqueado con el error ' + CAST(ERROR_NUMBER() AS VARCHAR(10)) + ': ' + ERROR_MESSAGE();
END CATCH


PRINT '========== 5. TURNOVER: DÍA SIGUIENTE (SALIDA/ENTRADA) ==========';
BEGIN TRY
    EXEC dbo.sp_RegistrarReserva @IdUsuario = @IdCli, @IdServicio = @Hab,
                                 @FechaHora = @Dia41, @IdReservaCreada = @R2 OUTPUT;
    INSERT INTO @Creadas VALUES (@R2);
    PRINT 'OK   Se permitió reservar el día siguiente (IdReserva = ' + CAST(@R2 AS VARCHAR(10)) + ').';
END TRY
BEGIN CATCH
    PRINT 'FALLA turnover: ' + ERROR_MESSAGE();
END CATCH


PRINT '========== 6. FECHA EN EL PASADO ==========';
BEGIN TRY
    EXEC dbo.sp_RegistrarReserva @IdUsuario = @IdCli, @IdServicio = @Hab,
                                 @FechaHora = @Ayer;
    PRINT 'FALLA: se permitió reservar en el pasado (error 50003 esperado).';
END TRY
BEGIN CATCH
    PRINT 'OK   Bloqueado con el error ' + CAST(ERROR_NUMBER() AS VARCHAR(10)) + ': ' + ERROR_MESSAGE();
END CATCH


PRINT '========== 7. SERVICIO INACTIVO ==========';
BEGIN TRY
    EXEC dbo.sp_CambiarEstadoServicio @IdServicio = @Hab, @Estado = 0;
    BEGIN TRY
        EXEC dbo.sp_RegistrarReserva @IdUsuario = @IdCli, @IdServicio = @Hab,
                                     @FechaHora = @Dia60;
        PRINT 'FALLA: se permitió reservar un servicio inactivo (error 50001 esperado).';
    END TRY
    BEGIN CATCH
        PRINT 'OK   Bloqueado con el error ' + CAST(ERROR_NUMBER() AS VARCHAR(10)) + ': ' + ERROR_MESSAGE();
    END CATCH
    EXEC dbo.sp_CambiarEstadoServicio @IdServicio = @Hab, @Estado = 1;   -- se reactiva
END TRY
BEGIN CATCH
    PRINT 'FALLA prueba de servicio inactivo: ' + ERROR_MESSAGE();
END CATCH


PRINT '========== 8. REPROGRAMAR A FECHA OCUPADA ==========';
BEGIN TRY
    EXEC dbo.sp_ModificarReserva @IdReserva = @R1, @NuevaFechaHora = @Dia41;
    PRINT 'FALLA: se reprogramó sobre una fecha ocupada (error 50005 esperado).';
END TRY
BEGIN CATCH
    PRINT 'OK   Bloqueado con el error ' + CAST(ERROR_NUMBER() AS VARCHAR(10)) + ': ' + ERROR_MESSAGE();
END CATCH


PRINT '========== 9. REPROGRAMAR A FECHA LIBRE ==========';
BEGIN TRY
    EXEC dbo.sp_ModificarReserva @IdReserva = @R1, @NuevaFechaHora = @Dia50;
    IF EXISTS (SELECT 1 FROM dbo.Reservas WHERE IdReserva = @R1
                 AND FechaHora = @Dia50 AND Estado = 'Confirmada')
        PRINT 'OK   Reprogramación aplicada y validada.';
    ELSE
        PRINT 'FALLA: la reprogramación no se aplicó.';
END TRY
BEGIN CATCH
    PRINT 'FALLA reprogramación: ' + ERROR_MESSAGE();
END CATCH


PRINT '========== 10. REPROGRAMAR A SU MISMA FECHA (NO CHOQUE CONSIGO MISMA) ==========';
BEGIN TRY
    EXEC dbo.sp_ModificarReserva @IdReserva = @R1, @NuevaFechaHora = @Dia50;
    PRINT 'OK   La reserva no se detecta a sí misma como conflicto.';
END TRY
BEGIN CATCH
    PRINT 'FALLA: chocó consigo misma: ' + ERROR_MESSAGE();
END CATCH


PRINT '========== 11. CANCELAR LIBERA EL RANGO ==========';
BEGIN TRY
    EXEC dbo.sp_ModificarReserva @IdReserva = @R2, @NuevoEstado = 'Cancelada';

    DECLARE @Nueva INT;
    EXEC dbo.sp_RegistrarReserva @IdUsuario = @IdCli, @IdServicio = @Hab,
                                 @FechaHora = @Dia41, @IdReservaCreada = @Nueva OUTPUT;
    INSERT INTO @Creadas VALUES (@Nueva);
    PRINT 'OK   Tras cancelar, la misma fecha quedó libre y se pudo reservar (IdReserva = '
          + CAST(@Nueva AS VARCHAR(10)) + ').';
END TRY
BEGIN CATCH
    PRINT 'FALLA liberación de rango: ' + ERROR_MESSAGE();
END CATCH


PRINT '========== 12. TRANSICIÓN PROHIBIDA ==========';
BEGIN TRY
    EXEC dbo.sp_ModificarReserva @IdReserva = @R2, @NuevoEstado = 'Completada';
    PRINT 'FALLA: se completó una reserva cancelada (error 50008 esperado).';
END TRY
BEGIN CATCH
    PRINT 'OK   Bloqueado con el error ' + CAST(ERROR_NUMBER() AS VARCHAR(10)) + ': ' + ERROR_MESSAGE();
END CATCH


PRINT '========== 13. REPORTE CON FILTROS (JOIN de las 3 tablas) ==========';
DECLARE @Rep TABLE (IdReserva INT, FechaHora DATETIME, FechaHoraFin DATETIME, IdUsuario INT,
                    Cliente NVARCHAR(100), Correo NVARCHAR(120), Rol NVARCHAR(20), IdServicio INT,
                    Servicio NVARCHAR(100), Precio DECIMAL(10,2), Duracion INT, Estado NVARCHAR(20),
                    Ingreso DECIMAL(10,2));
INSERT INTO @Rep EXEC dbo.sp_ReporteReservas
     @IdUsuario = NULL, @FechaInicio = @RepDesde, @FechaFin = @RepHasta, @Estado = NULL;

DECLARE @TotalReporte INT = (SELECT COUNT(*) FROM @Rep);
IF @TotalReporte > 0
    PRINT 'OK   El reporte devolvió ' + CAST(@TotalReporte AS VARCHAR(10)) + ' filas con detalle completo.';
ELSE
    PRINT 'FALLA: el reporte no devolvió filas.';

-- Mismos datos que alimentan los indicadores y los gráficos de FrmReportes
SELECT  Estado,
        COUNT(*)                                              AS Reservas,
        CAST(100.0 * SUM(CASE WHEN Estado = 'Cancelada' THEN 1 ELSE 0 END)
             / NULLIF(COUNT(*), 0) AS DECIMAL(5,1))           AS PorcentajeCancelacion,
        SUM(Ingreso)                                          AS IngresosEstimados
FROM    @Rep
GROUP BY Estado;

SELECT  Servicio, COUNT(*) AS Reservas, SUM(Ingreso) AS Ingresos
FROM    @Rep
GROUP BY Servicio
ORDER BY Reservas DESC;


PRINT '========== 14. SERVICIO POR HORAS: DOS RESERVAS EL MISMO DÍA ==========';
BEGIN TRY
    DECLARE @H1 INT, @H2 INT;
    EXEC dbo.sp_RegistrarReserva @IdUsuario = @IdCli, @IdServicio = @Salon,
                                 @FechaHora = @Salon09,
                                 @IdReservaCreada = @H1 OUTPUT;
    INSERT INTO @Creadas VALUES (@H1);
    PRINT 'OK   Salón reservado a las 09:00 (IdReserva = ' + CAST(@H1 AS VARCHAR(10)) + ').';
END TRY
BEGIN CATCH
    PRINT 'FALLA reserva de las 09:00: ' + ERROR_MESSAGE();
END CATCH

BEGIN TRY
    DECLARE @H3 INT;
    EXEC dbo.sp_RegistrarReserva @IdUsuario = @IdCli, @IdServicio = @Salon,
                                 @FechaHora = @Salon15,
                                 @IdReservaCreada = @H3 OUTPUT;
    INSERT INTO @Creadas VALUES (@H3);
    PRINT 'OK   Salón reservado a las 15:00 del MISMO día (no se pisan).';
END TRY
BEGIN CATCH
    PRINT 'FALLA reserva de las 15:00 (la normalización a medianoche sigue activa): ' + ERROR_MESSAGE();
END CATCH

BEGIN TRY
    EXEC dbo.sp_RegistrarReserva @IdUsuario = @IdCli, @IdServicio = @Salon,
                                 @FechaHora = @Salon0930;
    PRINT 'FALLA: se permitió 09:30 sobre un bloque 09:00-10:00 (error 50005 esperado).';
END TRY
BEGIN CATCH
    PRINT 'OK   Bloqueado con el error ' + CAST(ERROR_NUMBER() AS VARCHAR(10)) + ': ' + ERROR_MESSAGE();
END CATCH


PRINT '========== 15. REPROGRAMAR AL PASADO ==========';
BEGIN TRY
    EXEC dbo.sp_ModificarReserva @IdReserva = @R1, @NuevaFechaHora = @Hace5;
    PRINT 'FALLA: se reprogramó a una fecha pasada (error 50003 esperado).';
END TRY
BEGIN CATCH
    PRINT 'OK   Bloqueado con el error ' + CAST(ERROR_NUMBER() AS VARCHAR(10)) + ': ' + ERROR_MESSAGE();
END CATCH


PRINT '========== 16. CAMBIAR LA FECHA DE UNA RESERVA CANCELADA ==========';
BEGIN TRY
    EXEC dbo.sp_ModificarReserva @IdReserva = @R2, @NuevaFechaHora = @Dia80;
    PRINT 'FALLA: se movió una reserva cancelada (error 50008 esperado).';
END TRY
BEGIN CATCH
    PRINT 'OK   Bloqueado con el error ' + CAST(ERROR_NUMBER() AS VARCHAR(10)) + ': ' + ERROR_MESSAGE();
END CATCH


PRINT '========== 17. CAMBIAR LA DURACIÓN DE UNA HABITACIÓN CON RESERVAS ==========';
BEGIN TRY
    EXEC dbo.sp_ActualizarServicio @IdServicio = @Hab, @Nombre = 'Suite Junior',
         @Descripcion = 'Cama king, balcón, desayuno incluido', @Precio = 7500.00,
         @Duracion = 2880, @Estado = 1;
    PRINT 'FALLA: se cambió la duración con reservas existentes (error 50013 esperado).';
END TRY
BEGIN CATCH
    PRINT 'OK   Bloqueado con el error ' + CAST(ERROR_NUMBER() AS VARCHAR(10)) + ': ' + ERROR_MESSAGE();
END CATCH


PRINT '========== 18. UNA RESERVA COMPLETADA NO SE EDITA ==========';
BEGIN TRY
    EXEC dbo.sp_ModificarReserva @IdReserva = @R1, @NuevoEstado = 'Completada';
    EXEC dbo.sp_ModificarReserva @IdReserva = @R1, @NuevaFechaHora = @Dia90;
    PRINT 'FALLA: se reprogramó una reserva completada (error 50008 esperado).';
END TRY
BEGIN CATCH
    PRINT 'OK   Bloqueado con el error ' + CAST(ERROR_NUMBER() AS VARCHAR(10)) + ': ' + ERROR_MESSAGE();
END CATCH


PRINT '========== LIMPIEZA DE LAS RESERVAS CREADAS POR LAS PRUEBAS ==========';
DELETE FROM dbo.Reservas WHERE IdReserva IN (SELECT IdReserva FROM @Creadas);
SELECT COUNT(*) AS ReservasRestantes FROM dbo.Reservas;
PRINT 'Listo. La semilla quedó como estaba.';
GO
