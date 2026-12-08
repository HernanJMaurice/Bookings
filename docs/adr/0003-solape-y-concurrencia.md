# ADR 3 · Modelado del solape y estrategia de concurrencia

**Estado:** aceptada

## Contexto
No puede haber dos reservas `Confirmed` solapadas del mismo recurso, con intervalos semiabiertos `[Start, End)`. La regla tiene que ser una Specification evaluable en base de datos (§5.2), sin cargar las reservas en memoria. Además, dos confirmaciones **simultáneas** de reservas solapadas no pueden terminar ambas en `Confirmed` (§5.4). Esas dos reservas son filas distintas, así que un token de versión en la reserva no alcanza.

## Decisión
1. **Modelado:**
   - `ConfirmedOverlappingBookingSpec(resourceId, range, excludeId)` expresa la regla como `Expression<Func<Booking,bool>>`, con `b.Start < range.End && range.Start < b.End`, y EF la traduce a SQL (`AnyAsync(spec)`).
   - El **servicio de dominio** `BookingConfirmationService` consulta la spec y llama a `booking.Confirm(hasOverlap, now)`. La regla cruza varias reservas, así que no cabe dentro de una sola.
   - El agregado decide el error (`booking.overlap`) y valida la transición antes que el solape.
2. **Concurrencia: restricción de exclusión en PostgreSQL** (`btree_gist`):
   `EXCLUDE USING gist (resource_id WITH =, tstzrange(start_utc, end_utc, '[)') WITH &&) WHERE (status = 'Confirmed')`.
   - Si dos transacciones pasan la consulta a la vez, la base rechaza la segunda (`23P01`). El `UnitOfWork` lo traduce a `OverlapException` → 409 `booking.overlap`, la misma respuesta que en el caso normal.
   - Con mucha concurrencia, PostgreSQL puede detectar un *deadlock* (`40P01`). Se reintenta con `EnableRetryOnFailure`, y la perdedora termina en 409.
3. **Dos cambios sobre la misma reserva** (confirmar y cancelar a la vez): token de concurrencia `xmin` → 409 `booking.concurrency_conflict`.

## Alternativas descartadas
- **Solo la consulta previa:** dos confirmaciones simultáneas consultan antes de que la otra guarde, ninguna ve solape y las dos se confirman. Es justo el problema a resolver.
- **Token de versión (`xmin`) en la reserva:** detecta dos cambios sobre **la misma fila**, pero las dos reservas solapadas son filas distintas.
- **Bloqueo por recurso (`pg_advisory_xact_lock`):** cada confirmación pide una "llave" por recurso y la segunda espera. Se descartó porque solo protege al código que se acuerda de pedir la llave (un script o un endpoint nuevo podría saltarla) y obliga a manejar transacciones explícitas.
- **Aislamiento `Serializable`:** PostgreSQL aborta una de las transacciones en conflicto. Se descartó porque obliga a reintentar el command entero y a veces aborta transacciones que no chocaban de verdad.
- **Versión en una fila por recurso:** confirmar incrementa la versión del recurso y la segunda falla. Se descartó porque requiere una tabla o agregado de recursos que hoy no existe, y también obliga a reintentar.

## Consecuencias
- **"Cinturón y tirantes":** el dominio da el buen error en el caso normal y la base garantiza la regla siempre, vengan los datos de la Api, de un script o de un `UPDATE` manual. No hacen falta transacciones explícitas ni bloqueos.
- Queda atado a PostgreSQL. La fórmula de solape vive en tres lugares (`DateRange.Overlaps`, la spec y la restricción); hay tests espejo entre las dos primeras.
- La restricción depende de que el estado se guarde como texto (`'Confirmed'`).
- **Verificado:** pares de confirmaciones simultáneas y 25 rondas de 4 confirmaciones simultáneas terminaron siempre con una sola `Confirmed` y sin errores 500.
