# ADR 1 · Validación: FluentValidation y dónde se valida cada cosa

**Estado:** aceptada

## Contexto
CA6 exige errores **por campo**, y el formulario los muestra junto a cada input. Las reglas de negocio tienen que vivir en el dominio (§5.1), pero una excepción de dominio corta en el primer error y no dice qué campo falló. El frontal tiene que validar lo mismo que el servidor (§8.2.3), aunque el servidor sigue siendo la fuente de verdad.

## Decisión
Se valida en tres capas, cada una con un objetivo distinto:

| Capa | Qué valida | Para qué |
|---|---|---|
| **VOs y agregado** | Todo (`ResourceId` ≤ 25, `Name` ≤ 100, `Email` con regex ≤ 254, `Start < End`, inicio futuro, motivo ≤ 250, transiciones) | Invariantes: nunca existe un objeto inválido. Es la red de seguridad. |
| **FluentValidation** sobre el command (`ValidationBehavior`) | Las mismas reglas de entrada, **todas a la vez** | 400 `validation` con `errors` por campo (CA6) |
| **Frontal** (Zod) | Las mismas reglas, con la misma regex de email que el dominio | Respuesta inmediata al usuario |

- Los validadores usan los **mensajes y códigos del dominio** (`BookingErrors`): el mismo error dice lo mismo venga de donde venga.
- Miden igual que el dominio: después del `Trim`.
- La hora sale de `TimeProvider` en cada validación (`Must`), no se fija al crear el validador.
- Si una regla solo la rechaza el dominio (un email que pasa `.EmailAddress()` pero no la regex), la Api agrega igual `errors` por campo a partir de su `code` (`DomainErrorFields`).
- Formato de fechas: sin offset → 400 antes de llegar al command (converter JSON propio).
- **Errores de dominio:** con excepciones, no con un tipo `Result`. Un único manejador global (`IExceptionHandler`) los traduce a ProblemDetails, sin propagar resultados capa por capa.

## Alternativas
- **Solo el dominio**, mapeando códigos a campos: no hay duplicación, pero corta en el primer error.
- **Campo `Field` en el error de dominio:** el dominio conocería los nombres del JSON.
- **Tipo `Result`/`ErrorOr`:** más explícito, pero hay que propagarlo en cada capa.

## Consecuencias
- Las reglas se repiten en tres lugares. Lo mitigan las constantes compartidas (`X.MaxLength`), los mensajes del dominio y los tests de cada capa.
- El validador de `.EmailAddress()` es más permisivo que el dominio. Se acepta porque el dominio decide y la Api devuelve el campo igual.
