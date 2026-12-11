## 1. Tabla de cumplimiento

Valoración sobre la **evidencia actual** —diseño y SQL—, no sobre funcionalidades todavía prometidas.

| Rúbrica | Veredicto | Riesgo residual |
|---|---|---|
| **BD y procedimientos — 5,0** | **Cumple con riesgo** | Hay esquema, restricciones, índices, semilla y SP suficientes, pero nada se ejecutó realmente; la batería contiene sintaxis inválida y existen defectos en disponibilidad/reprogramación. |
| **Arquitectura y patrón — 5,0** | **Cumple con riesgo** | La división y Repository/Factory/Singleton están bien planteados, pero no hay proyectos C# que lo evidencien; además, la frase “UI → RepositorioFactory” permitiría saltarse la BL. |
| **Funcionalidad completa — 5,0** | **No cumple todavía** | No existe evidencia ejecutable de login, roles, CRUD, reservas, correo o reportes; tener SP no equivale a tener la funcionalidad integrada. |
| **Interfaz profesional — 2,0** | **No cumple todavía** | La tabla de controles es sólo diseño: faltan formularios, grillas configuradas, validaciones visuales y gráficos con datos. |
| **Video: explicación y demostración — 2,0** | **No cumple todavía** | El guion cubre casi todo lo importante, pero no demuestra ninguna ejecución ni sustituye el video. |
| **Video: calidad y concisión — 1,0** | **No cumple todavía** | Sin archivo no pueden verificarse audio, resolución, duración ni permisos de acceso. |

## 2. Huecos lógicos y contradicciones, ordenados por impacto

1. **Servicio frente a recurso físico.** El enunciado mezcla “servicio” con “servicio/recurso”. La interpretación de una habitación física por fila es defendible, pero `UQ_Servicios_Nombre` impide modelar, por ejemplo, diez habitaciones sencillas independientes. Debe explicarse como inventario de unidades, no como catálogo de tipos de habitación.

2. **La estadía de N noches no es atómica.** El bucle de `sp_RegistrarReserva` más cancelaciones compensatorias puede dejar noches confirmadas si la aplicación se cierra, se pierde conexión o falla una compensación. Tampoco existe identidad de estadía: reprogramar, cancelar y enviar correos se convierten en operaciones parciales fila por fila. Es alcance adicional, no exigido expresamente, y puede consumir el tiempo necesario para lo obligatorio.

3. **La propiedad de las reservas no está cerrada en BL.** Se especifica que el cliente crea con `SesionActual.IdUsuario` y lista sólo lo suyo, pero no se define la misma comprobación al reprogramar, cancelar o completar. Ocultar botones o filtrar el grid no basta para garantizar “únicamente sus propias reservas”.

4. **Precio y duración son retroactivos.** `sp_ActualizarServicio` permite cambiarlos aunque existan reservas. Como disponibilidad, `FechaHoraFin` e ingresos usan siempre `Servicios.Duracion` y `Precio` actuales, editar un servicio puede crear traslapes retroactivos y reescribir el historial económico.

5. **Correo de estadías indeterminado.** No se define si se envía uno por noche, uno agregado o qué ocurre cuando las primeras noches ya notificaron éxito y una posterior falla. En vivo puede producir confirmaciones contradictorias.

## 3. Errores técnicos concretos en T-SQL

1. **La batería de pruebas no es ejecutable.** Las pruebas 1 y 12 usan procedimientos como si fueran funciones con tabla: `FROM dbo.sp_Login ...`, `SELECT * FROM dbo.sp_ReporteReservas ...` y otro `FROM dbo.sp_ReporteReservas ...`. SQL Server no permite esa sintaxis para procedimientos almacenados; por tanto, la afirmación de “13 pruebas” todavía no tiene respaldo.

2. **Se destruye la hora de inicio.** Tanto `sp_RegistrarReserva` como `sp_ModificarReserva` convierten `@FechaHora` a fecha a medianoche. En “Salón de eventos”, reservas a las 09:00 y 15:00 del mismo día se vuelven idénticas y se bloquean incorrectamente. Además, la validación de pasado sólo compara fechas: una hora ya transcurrida de hoy queda normalizada y puede aceptarse.

3. **`sp_ModificarReserva` permite reprogramar al pasado.** No reproduce la validación 50003 de registro. También permite modificar la fecha de una cancelada conservando `Cancelada`, y cambiar la de una completada si se envía nuevamente `Completada`; contradice el mensaje “una reserva completada no se puede modificar”.

4. **La ocupación no coincide literalmente con el SP obligatorio.** Las comprobaciones usan `Estado <> 'Cancelada'`, por lo que una `Completada` también bloquea. El enunciado exige contrastar contra reservas **Confirmada**; una completada futura puede dejar ocupación artificial.

5. **Lectura inicial no protegida en modificación.** Reserva, estado, servicio y duración se leen antes de abrir la transacción. Dos modificaciones concurrentes pueden trabajar con estado obsoleto y producir sobrescritura; los bloqueos posteriores sólo protegen la comprobación de disponibilidad.

6. **Reejecución no garantizada.** El script elimina la base sin establecer antes un contexto independiente. Al repetirlo desde una ventana cuyo contexto quedó en `ReservasHotel`, el `DROP DATABASE` puede fallar por estar usando esa misma base, contradiciendo “reproducible de principio a fin”.

## 4. Plan de ejecución para las próximas 60 horas

| Fase | Artefacto | Criterio de aceptación verificable |
|---|---|---|
| **0–6 h: cerrar BD** | Script principal y batería ejecutados en SSMS | Ejecución limpia y reejecución; pruebas reales de conflicto, turnover, liberación, autorreferencia, pasado, salón por horas y estados. Dos llamadas concurrentes al mismo rango: exactamente una inserta. |
| **6–20 h: esqueleto y administración** | Solución compilable con cuatro capas, login, usuarios y servicios | UI referencia BL, no DAL; búsqueda sin SQL ni `SqlConnection` en formularios; ambos usuarios semilla entran; roles e inactivos se comportan correctamente; CRUD obligatorio funciona. |
| **20–34 h: núcleo de reservas** | Reserva individual, reprogramación y cancelación integradas | Choque bloqueado, cancelación libera, reprogramación no choca consigo misma, cliente no puede operar una reserva ajena y admin puede reservar para otro. Dejar multi-noche como secundario. |
| **34–44 h: correo, reportes y UI** | Papercut, indicadores, grid y gráficos | Correo verificable en confirmar/reprogramar/cancelar; fallo SMTP no revierte datos; filtros combinan correctamente; totales reconcilian con el grid; gráfico no vacío y formatos/readonly/selección configurados. |
| **44–52 h: congelamiento** | Checklist de humo y paquete candidato | Recorrido completo con ambos roles sobre BD recién creada; sin errores no controlados; credenciales reales fuera del fuente; solución limpia y compilable. |
| **52–60 h: entrega y video** | ZIP/repositorio, SQL final y MP4/enlace | ZIP sin `bin/` ni `obj/`; script ejecutado desde cero; video ensayado y grabado en 6–7 minutos, incluyendo bloqueo y correo; enlace probado en sesión privada. |

## 5. Las tres mayores fuentes de pérdida de puntos

1. **No convertir el diseño en una aplicación ejecutable:** deja sin evidencia arquitectura, funcionalidad e interfaz, es decir, **12 puntos**.
2. **Confiar en la batería actual y en la disponibilidad sin ejecutarla:** la prueba central de la rúbrica puede fallar por sintaxis de pruebas, truncamiento horario o reprogramación defectuosa.
3. **Priorizar estadías multi-noche sobre correo, reportes, empaquetado y video:** una compensación parcial complica la demo mientras lo obligatorio y los **3 puntos del video** quedan descubiertos.