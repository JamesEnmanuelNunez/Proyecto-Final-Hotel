# Variante Airbnb / alquiler por noche — adaptación al proyecto final

**Fecha:** 2026-12-09 · **Entrega:** sábado 12 de diciembre de 2026 (23:59 si no dicen otra cosa)
**Documento base:** `2026-12-09_analisis_proyecto_final_programacion.md`

---

## 1. Veredicto

**Sí es viable y se ve mejor en el video que el consultorio.** Pero hay una condición técnica
que decide los 5 puntos de base de datos, y una condición de forma que decide si el profesor lo
acepta.

- **Forma:** la rúbrica dice "gimnasio, hotel o consultorio médico". Airbnb es **alojamiento por
  noche = dominio hotel**. Llamarlo en el proyecto *"Gestión de reservas de alquiler turístico
  (dominio: hotel)"* y listo. No lo presentes como "un Airbnb", preséntalo como hotel con
  propiedades en lugar de habitaciones.
- **Técnica:** el esquema obligatorio **no tiene noches**. La reserva guarda solo `FechaHora` y el
  fin se calcula con `Servicios.Duración`. En Airbnb cada reserva tiene una duración elegida por
  el huésped (2 noches, 5 noches), no fija por el servicio. Eso hay que resolverlo explícitamente
  o el sistema solo puede vender una noche a la vez.

---

## 2. Las tres formas de modelarlo

| Opción | Cómo funciona | Ventaja | Costo |
|---|---|---|---|
| A. Una reserva = una noche | `Duración = 1440`, cada reserva es 1 noche; 3 noches = 3 reservas | Cero desviación del esquema | Demo pobre, el huésped no puede reservar una semana de un tirón, la cancelación parcial se vuelve un infierno |
| **B. Noches por reserva (recomendada)** | `Servicios.Duración = 1440` (una noche); `Reservas.Noches INT`; fin = `DATEADD(MINUTE, Duracion * Noches, FechaHora)`; `@Noches` entra al SP como **parámetro opcional con valor 1** | Producto real, `sp_RegistrarReserva` conserva la firma obligatoria (`@IdUsuario, @IdServicio, @FechaHora` sigue funcionando) | 1 columna extra en `Reservas`, justificable en un comentario del script |
| C. Paquetes fijos ("Apartamento — 3 noches") | Un servicio por combinación propiedad+noches | Cero desviación | Se multiplican los servicios y el calendario se vuelve inservible |

**Recomendación: opción B.** El argumento para la defensa es de una línea: *"el fin de la reserva
se sigue calculando con `Servicios.Duración`, solo que multiplicada por el número de noches que
elige el huésped; la firma obligatoria del procedimiento no cambia porque el parámetro nuevo es
opcional."*

### Columnas adicionales en `Reservas` (y por qué)

```sql
Noches INT NOT NULL CONSTRAINT DF_Reservas_Noches DEFAULT (1)
    CONSTRAINT CK_Reservas_Noches CHECK (Noches BETWEEN 1 AND 90),
Total DECIMAL(10,2) NOT NULL
    CONSTRAINT CK_Reservas_Total CHECK (Total >= 0)
```

- `Noches` — sin ella no se puede recalcular el fin, ni revalidar una reprogramación, ni mostrar
  "salida: 23/12" en el grid.
- `Total` — **se guarda al momento de reservar** (precio × noches). Si el administrador cambia el
  precio de la propiedad en enero, los ingresos de diciembre no se mueven. Es auditoría de precio:
  suena a nivel de 5 puntos y evita que el reporte mienta.
- Ambas van con un comentario en el script: `-- Columnas adicionales por el dominio hotel (noches
  por reserva y precio congelado al momento de la reserva).`

Si el equipo prefiere **no tocar el esquema**, se cae a la opción A y se acepta la demo de una
noche por reserva. Funciona, pero se nota.

---

## 3. Reglas de negocio del dominio (las que hacen la diferencia)

1. `Servicios` pasa a ser **Propiedades/Alojamientos**: nombre ("Apartamento 2 hab — Malecón"),
   descripción (capacidad, amenidades), `Precio` = **precio por noche**, `Duración = 1440`
   (una noche en minutos), `Estado` = activa/inactiva (una propiedad en mantenimiento no se
   puede reservar — exactamente la regla de negocio del enunciado).
2. **Entrada y salida**: `FechaHora` = fecha de check-in normalizada a medianoche
   (`CAST(CAST(@FechaHora AS date) AS datetime)`). El fin es `FechaHora + Noches días`.
3. **Intervalos semiabiertos `[entrada, salida)`** → el día de salida **sí** se puede recibir otro
   huésped. Es el comportamiento real de hotel y es gratis si la comparación está bien escrita.
4. No reservar en el pasado (validado en el SP, no solo en la UI).
5. Cliente solo reserva a su nombre; administrador reserva para cualquier cliente.
6. Cancelar = `Estado = 'Cancelada'`, nunca `DELETE`; libera el rango de inmediato.
7. Reprogramar revalida disponibilidad **excluyendo la propia reserva**.
8. `Completada`: la marca el administrador cuando el huésped ya salió (o automático si la salida
   ya pasó — se puede resolver con un `UPDATE` al abrir el módulo de reportes; documentarlo).

---

## 4. Validación de traslape (el corazón del proyecto)

Condición de cruce de dos intervalos `[a1, a2)` y `[b1, b2)`:
**se cruzan si `a1 < b2` y `a2 > b1`.** En términos de la base:

```sql
IF EXISTS (
    SELECT 1
    FROM dbo.Reservas r WITH (UPDLOCK, HOLDLOCK)
    INNER JOIN dbo.Servicios s ON s.IdServicio = r.IdServicio
    WHERE r.IdServicio      = @IdServicio
      AND r.Estado         <> 'Cancelada'                       -- cancelada libera el rango
      AND r.IdReserva      <> ISNULL(@IdReservaExcluir, 0)      -- reprogramación: no chocar consigo misma
      AND r.FechaHora       < @Fin                              -- entra antes de que el otro salga
      AND DATEADD(MINUTE, s.Duracion * r.Noches, r.FechaHora) > @FechaHora  -- el otro sale después de que entra
)
    THROW 50006, 'La propiedad ya está ocupada en ese rango de fechas.', 1;
```

Casos que **tienen** que dar bien (probados con un simulador sobre la condición de intervalos, §8):

| Caso | Resultado |
|---|---|
| Reserva 20/12 (3 noches) y se intenta 21/12 (2 noches) | **Bloquea** (se cruzan) |
| Reserva 20/12 (3 noches) y se intenta 23/12 (2 noches) | **Permite** (turnover el mismo día de salida) |
| Reserva 20/12 (3 noches) y se intenta 19/12 (1 noche) | **Permite** (termina justo al empezar la otra) |
| Reserva 20/12 (3 noches) y se intenta 22/12 (1 noche) | **Bloquea** (última noche ocupada) |
| Reserva 20/12 (3 noches) y se intenta 20/12 (3 noches iguales) | **Bloquea** (duplicado exacto) |
| Reserva 20/12 (3 noches) y se intenta 20/12 (1 noche) | **Bloquea** (misma entrada) |
| Reserva cancelada 15/12-17/12 y se intenta 15/12 | **Permite** (cancelar libera) |
| Reprogramar la misma reserva a su misma fecha | **Permite** (se excluye a sí misma) |

Y el `WITH (UPDLOCK, HOLDLOCK)` dentro de una transacción evita que dos huéspedes que reservan al
mismo segundo pasen los dos por la validación. Sin eso queda una condición de carrera.

---

## 5. Procedimientos almacenados: cambios mínimos sobre los obligatorios

```sql
-- OBLIGATORIO, firma intacta: los 3 primeros parámetros siguen siendo los del enunciado
CREATE OR ALTER PROCEDURE dbo.sp_RegistrarReserva
    @IdUsuario INT,
    @IdServicio INT,
    @FechaHora DATETIME,
    @Noches INT = 1,                       -- adicional, opcional
    @IdReservaCreada INT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;

    IF @Noches IS NULL OR @Noches < 1 THROW 50001, 'La cantidad de noches debe ser al menos 1.', 1;
    IF @FechaHora IS NULL THROW 50002, 'Debe indicar la fecha de entrada.', 1;

    SET @FechaHora = CAST(CAST(@FechaHora AS date) AS datetime);   -- normalizar a medianoche

    IF @FechaHora < CAST(CAST(SYSDATETIME() AS date) AS datetime)
        THROW 50003, 'No se puede reservar en una fecha pasada.', 1;

    DECLARE @Duracion INT, @Precio DECIMAL(10,2), @Activo BIT;
    SELECT @Duracion = Duracion, @Precio = Precio, @Activo = Estado
    FROM dbo.Servicios WHERE IdServicio = @IdServicio;

    IF @Duracion IS NULL THROW 50004, 'El servicio no existe.', 1;
    IF @Activo = 0     THROW 50005, 'El servicio está inactivo y no admite reservas.', 1;

    DECLARE @Fin DATETIME = DATEADD(MINUTE, @Duracion * @Noches, @FechaHora);

    BEGIN TRY
        BEGIN TRANSACTION;
            IF EXISTS ( /* validación de cruce del §4 */ )
                THROW 50006, 'La propiedad ya está ocupada en ese rango de fechas.', 1;

            INSERT INTO dbo.Reservas (IdUsuario, IdServicio, FechaHora, Noches, Total, Estado)
            VALUES (@IdUsuario, @IdServicio, @FechaHora, @Noches, @Precio * @Noches, 'Confirmada');

            SET @IdReservaCreada = SCOPE_IDENTITY();
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
```

- `sp_ModificarReserva @IdReserva, @NuevaFechaHora = NULL, @NuevoEstado = NULL, @NuevasNoches = NULL`
  — mismos tres parámetros obligatorios, más uno opcional. Revalida solo si el estado destino es
  `Confirmada`; cancelar no valida nada.
- `sp_ReporteReservas @IdUsuario = NULL, @FechaInicio, @FechaFin, @Estado = NULL` — devuelve
  `Noches`, `Total`, `DiasEstancia` calculado y hace `JOIN` con `Usuarios` y `Servicios`. Rango con
  `r.FechaHora >= @FechaInicio AND r.FechaHora < DATEADD(DAY, 1, @FechaFin)`.
- Extras: `sp_Login`, `sp_RegistrarUsuario` (fuerza `Rol='Cliente'`), CRUD de usuarios y
  servicios, `sp_ObtenerDiasOcupados @IdServicio, @Desde, @Hasta` (alimenta el calendario).

---

## 6. Datos de prueba (semilla)

**Usuarios** (hash documentado en un comentario del script):
`admin@gestion.test` / Administrador · `cliente@gestion.test` / Cliente

**Propiedades** (`Duración = 1440`, `Precio` = por noche):

| Propiedad | Precio/noche | Descripción |
|---|---|---|
| Apartamento Estudio — Zona Colonial | 45.00 | 2 huéspedes, wifi, aire |
| Apartamento 2 habitaciones — Malecón | 85.00 | 4 huéspedes, balcón, parqueo |
| Cabaña frente al mar — Las Terrenas | 120.00 | 6 huéspedes, playa privada |
| Villa con piscina — Casa de Campo | 250.00 | 8 huéspedes, piscina, BBQ |

**Reservas de ejemplo con fechas relativas** (`@Hoy = CAST(SYSDATETIME() AS date)`) para que
el script sirva de demo sin importar cuándo se ejecute:

| Reserva | Fechas | Estado | Para qué sirve |
|---|---|---|---|
| Cliente · Apartamento 2 hab | `@Hoy + 5`, 3 noches | Confirmada | Demo de bloqueo (intentar `@Hoy + 6`) |
| Cliente · Apartamento 2 hab | `@Hoy + 8`, 2 noches | Confirmada | Demo de **turnover** (entrar el mismo día que el otro sale = `@Hoy + 8`) |
| Cliente · Estudio | `@Hoy + 2`, 2 noches | Cancelada | Demo de "cancelar libera": reintentar la misma fecha |
| Cliente · Cabaña | `@Hoy - 30`, 4 noches | Completada | Ingresos históricos en el gráfico |
| Cliente · Villa | `@Hoy + 15`, 5 noches | Confirmada | Volumen para el reporte y el pie chart |

---

## 7. Interfaz (los 2 puntos, ahora más fáciles de ganar)

- **FrmReservas:** combo de propiedades activas + `DateTimePicker` de entrada + `NumericUpDown`
  de noches (1–90) + etiqueta en vivo con **precio total y fecha de salida** que se recalcula al
  cambiar noches. Un `MonthCalendar` con los días ocupados en **negrita** (desde `sp_ObtenerDiasOcupados`)
  es lo que más impresiona y cuesta poco.
- **FrmServicios → "Propiedades":** nombre, descripción, precio por noche, duración fija 1440
  (oculta o de solo lectura), estado activa/inactiva.
- **FrmReportes:** filtros fecha/usuario/estado + indicadores (total de reservas, % de
  cancelación, **noches vendidas**, **ingresos = SUM(Total)**) + gráfico **Column** de ingresos por
  propiedad y **Pie** de confirmadas vs canceladas. Con `Total` guardado, los ingresos salen
  exactos en vez de estimados.
- **FrmLogin / FrmPrincipal:** sin cambios respecto al plan original.

---

## 8. Verificación hecha

- **Lógica de intervalos:** probada con un simulador sobre los 6 casos de la tabla §4 — los
  resultados coinciden con lo esperado (bloquea lo que debe bloquear, permite el turnover y la
  reprogramación sobre sí misma).
- **T-SQL:** en este servidor no hay SQL Server ni daemon de Docker, así que el script **no se
  puede ejecutar aquí**. Se valida en SSMS sobre una base limpia con la batería de `EXEC` que va al
  final del `.sql` (caso feliz, choque, turnover, cancelada, reprogramación, fecha pasada,
  propiedad inactiva). Ese bloque de pruebas es lo que garantiza que corre de principio a fin.

---

## 9. Alcance que **no** se debe tocar (3 días)

Huéspedes por unidad, pagos/tarjeta, reseñas y estrellas, fotos, mensajería con el anfitrión,
tarifas por temporada, política de cancelación escalonada, cupones. Nada de eso está en la rúbrica
y cada uno se come medio día.

---

## 10. Pregunta de una línea para el profesor

> "Profesor, para el dominio de hotel voy a modelar alquiler de propiedades completas por noche
> (tipo Airbnb: cada propiedad es un servicio con precio por noche y la reserva guarda la cantidad
> de noches). ¿Está bien así o prefiere el modelo de habitaciones por noche suelta?"
