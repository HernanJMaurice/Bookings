# Bookings · micro-MVP de reservas de recursos

Gestión de reservas de recursos (salas, puestos, vehículos…) con un backend .NET 8 en arquitectura hexagonal (DDD táctico, CQRS + Mediator, Repository + Unit of Work, Specification), eventos de integración por RabbitMQ con *Transactional Outbox*, un Worker consumidor independiente y una SPA en React + TypeScript.

## Cómo ejecutar

**Requisitos:** Docker (con Docker Compose). Para compilar o correr los tests fuera de Docker: .NET 8 SDK y Node LTS.

```bash
git clone https://github.com/HernanJMaurice/Bookings.git
cd Bookings
docker compose up --build
```

Un solo comando levanta todo: PostgreSQL, RabbitMQ, la Api, el Worker y la web. La Api y el Worker esperan a que la base y el broker estén sanos, aplican sus migraciones al arrancar y la Api carga los datos semilla si la base está vacía.

| Qué | URL |
|---|---|
| Web (SPA) | http://localhost:5173 |
| Api · Swagger | http://localhost:5192/swagger |
| Health check | http://localhost:5192/health |
| Consola de RabbitMQ | http://localhost:15672 (usuario `bookings`, contraseña `bookings`) |
| PostgreSQL | `localhost:5432`, base `bookings` (usuario y contraseña `bookings`) |

- Para empezar de cero (borra la base): `docker compose down -v`.
- El compose es **de desarrollo/demo**: credenciales en claro y Api en entorno `Development` (para que Swagger esté visible).

**Desarrollo sin Docker para las aplicaciones** (solo la infraestructura en Docker):

```bash
docker compose up -d postgres rabbitmq
dotnet run --project src/Bookings.Api                     # http://localhost:5192
dotnet run --project src/Bookings.Notifications.Worker
cd web && npm ci && npm run dev                            # http://localhost:5173
```

## Datos semilla

Con la base vacía, la Api crea cuatro reservas pensadas para probar los criterios de aceptación a mano. Las fechas son relativas al día de arranque:

| Recurso | Cliente | Estado | Horario (UTC) | Para probar |
|---|---|---|---|---|
| Room-A | Ana Pérez | Confirmed | mañana 10:00–11:00 | la reserva que bloquea |
| Room-A | Luis Gómez | Pending | mañana 10:30–11:30 | confirmar → 409 `booking.overlap` (CA3, CA8) |
| Room-A | Marta Ruiz | Pending | mañana 11:00–12:00 | confirmar → 200, adyacente (CA4) |
| Room-B | Carlos Díaz | Cancelled ("Cambio de planes") | pasado mañana 09:00–10:00 | cancelar → 422 `booking.invalid_transition` (CA5) |

Las reservas semilla se crean con el dominio, pero se guardan sin pasar por el Unit of Work, así que no generan eventos ni filas en la Outbox.

## Tests

```bash
dotnet test                       # dominio, aplicación, integración y arquitectura
cd web && npm ci && npm test      # frontal (Vitest + Testing Library)
npm run lint && npm run build     # ESLint (strictTypeChecked) y compilación TypeScript strict
```

| Proyecto | Qué cubre |
|---|---|
| `Bookings.Domain.Tests` | Transiciones válidas e inválidas, VOs, `DateRange` y solape con adyacencia, Specifications |
| `Bookings.Application.Tests` | `ConfirmBookingHandler` con y sin solape, `ValidationBehavior`, cancelar, consultas y validadores |
| `Bookings.Api.IntegrationTests` | `WebApplicationFactory` + PostgreSQL real (Testcontainers) + test harness de MassTransit: confirmar publica `BookingConfirmedV1` y cancelar publica `BookingCancelledV1`; un 409 no publica nada |
| `Bookings.Architecture.Tests` | Reglas de dependencia entre capas (NetArchTest) |
| `web` | `GenericTable` (cabecera y filas, vacío, cargando, click/Enter), formulario de alta, detalle y acciones, listado |

Los tests de integración **necesitan Docker en marcha** (Testcontainers levanta un PostgreSQL 16).

## Arquitectura

Arquitectura hexagonal: las dependencias apuntan siempre hacia el dominio. Domain no conoce a nadie; Application define los puertos; Infrastructure los implementa; la Api solo orquesta y registra dependencias.

```mermaid
flowchart LR
    web["web<br/>(React SPA)"] -- HTTP/JSON --> api
    subgraph Proceso de la Api
        api["Bookings.Api<br/>endpoints, ProblemDetails,<br/>composition root"]
        app["Bookings.Application<br/>commands, queries, handlers,<br/>puertos, behaviors"]
        dom["Bookings.Domain<br/>agregado, VOs, eventos,<br/>Specifications"]
        infra["Bookings.Infrastructure<br/>EF Core, repositorio, UoW,<br/>Outbox, MassTransit"]
    end
    contracts["Bookings.Contracts<br/>eventos de integración V1"]
    worker["Bookings.Notifications.Worker<br/>(proceso independiente)"]
    pg[(PostgreSQL<br/>bookings + notifications)]
    mq{{RabbitMQ}}

    api --> app
    api --> infra
    infra --> app
    app --> dom
    app --> contracts
    worker --> contracts
    infra --> pg
    infra -- publica --> mq
    mq -- consume --> worker
    worker --> pg
```

- **Domain:** `Booking` es el Aggregate Root, con `Create`, `Confirm` y `Cancel` y sin setters públicos. Tiene los VOs `BookingId`, `ResourceId`, `Customer`, `Name`, `Email` y `DateRange` (con `Overlaps`), los errores de dominio con código estable y las Specifications `ConfirmedOverlappingBookingSpec` y `BookingsInRangeSpec`. La hora entra como parámetro: los handlers la obtienen de `TimeProvider`.
- **Application:** commands y queries con el mediator `Mediator` (source generator); behaviors `LoggingBehavior` y `ValidationBehavior` (FluentValidation). Las queries leen con un puerto de lectura (`AsNoTracking` y proyección a DTOs).
- **Application → Contracts:** el enunciado se contradice. Por un lado (§6.1/§6.2), los handlers de eventos de dominio viven en Application y traducen a eventos de integración, que se definen en Contracts. Por otro (§4), Application solo depende de Domain. Se eligió que Application referencie Contracts, un *Published Language* sin dependencias, y un test de arquitectura vigila que Contracts siga sin dependencias.
- **Worker:** depende solo de Contracts. Tiene su propio acceso a datos en el esquema `notifications`.

## Flujo de eventos al confirmar

```mermaid
sequenceDiagram
    autonumber
    participant W as Web
    participant A as Api
    participant H as ConfirmBookingHandler
    participant D as Booking (dominio)
    participant U as UnitOfWork
    participant DB as PostgreSQL
    participant P as OutboxPublisher
    participant R as RabbitMQ
    participant N as Notifications.Worker

    W->>A: POST /api/bookings/{id}/confirm (X-Correlation-Id)
    A->>H: ConfirmBookingCommand (Logging → Validation)
    H->>DB: AnyAsync(ConfirmedOverlappingBookingSpec)
    H->>D: Confirm(hasOverlap, now)
    D-->>D: registra BookingConfirmed
    H->>U: SaveChangesAsync
    U->>U: despacha BookingConfirmed → handler en Application → BookingConfirmedV1 a la Outbox
    U->>DB: un solo commit: UPDATE bookings + INSERT outbox_messages
    A-->>W: 200
    loop cada 2 s
        P->>DB: pendientes (lotes de 20)
        P->>R: Publish BookingConfirmedV1 (MessageId = EventId, X-Correlation-Id)
        P->>DB: marca como procesado
    end
    R->>N: notifications-booking-confirmed
    N->>DB: INSERT notifications ON CONFLICT (event_id) DO NOTHING
    N-->>N: log estructurado (CorrelationId, EventId, BookingId)
```

Si hay solape, `Confirm` lanza `OverlapException`: no hay commit, no hay fila en la Outbox y no se publica nada (CA3). Ante dos confirmaciones simultáneas, la restricción de exclusión de PostgreSQL rechaza la segunda (ver ADR c).

## Outbox

La Outbox es propia, no la de MassTransit (ver ADR d):

1. **Guardado.** El handler del evento de dominio deja el evento de integración en la tabla `outbox_messages` (la `OutboxMessages` del enunciado; los nombres de la base siguen la convención `snake_case` de PostgreSQL). Se guarda en la **misma transacción** que el cambio del agregado, así que nunca se publica dentro del handler.
2. **Publicación.** `OutboxPublisher` es un `BackgroundService` de Infrastructure que corre dentro de la Api. Cada 2 s toma hasta 20 pendientes por orden de creación, los publica con MassTransit y los marca como procesados (`processed_at`).
3. **Fallos.** Depende de quién tiene la culpa:
   - **Broker caído o lento** (timeout de 5 s): no cuenta como intento y se reintenta en la siguiente vuelta, sin límite. Por eso, con RabbitMQ parado, confirmar devuelve 200 y el evento sale cuando el broker vuelve (CA10).
   - **Mensaje roto** (no se puede leer): se reintenta a los 10 s, 30 s y 90 s y, tras 3 intentos, queda en la tabla con `last_error` para revisarlo.

La entrega es *at-least-once*: el consumidor es idempotente.

## Topología de RabbitMQ

MassTransit crea la topología automáticamente. Todos los exchanges son de tipo fanout.

```mermaid
flowchart LR
    xc["exchange<br/>Bookings.Contracts.V1:BookingConfirmedV1"] --> qxc["exchange<br/>notifications-booking-confirmed"] --> qc[["cola<br/>notifications-booking-confirmed"]]
    xx["exchange<br/>Bookings.Contracts.V1:BookingCancelledV1"] --> qxx["exchange<br/>notifications-booking-cancelled"] --> qx[["cola<br/>notifications-booking-cancelled"]]
    xc --> xi["exchange<br/>Bookings.Contracts:IIntegrationEvent"]
    xx --> xi
    qc -. "falla tras 3 reintentos" .-> ec[["notifications-booking-confirmed_error"]]
    qx -. "falla tras 3 reintentos" .-> ex[["notifications-booking-cancelled_error"]]
```

| Elemento | Detalle |
|---|---|
| Exchanges de los contratos | Uno por tipo y versión (`…V1:BookingConfirmedV1`, `…V1:BookingCancelledV1`); la Api publica ahí |
| Colas del Worker | `notifications-booking-confirmed` y `notifications-booking-cancelled`. El prefijo `notifications` permite que otro servicio consuma los mismos eventos con sus propias colas, sin competir por los mensajes |
| Reintentos | En el Worker, 3 reintentos a 1 s, 5 s y 10 s (`UseMessageRetry`) |
| DLQ | `<cola>_error`: MassTransit la crea cuando un mensaje agota los reintentos, con la excepción en las cabeceras (`MT-Fault-*`) |
| Cabeceras | `MessageId = EventId`; cabecera `X-Correlation-Id` (además del `CorrelationId` dentro del cuerpo) |

## Notificaciones (Worker)

- Consume `BookingConfirmedV1` y `BookingCancelledV1` y registra una notificación simulada: un log estructurado (consola JSON, con el email enmascarado) y una fila en `notifications.notifications`.
- **Idempotente:** tiene un índice único sobre `event_id` y hace `INSERT … ON CONFLICT DO NOTHING`. Si el mismo evento llega dos veces, se registra una sola notificación; el duplicado se loguea como "duplicada ignorada" y el mensaje se confirma (CA11).
- Usa su propio esquema y su propia tabla de historial de migraciones dentro de la misma base PostgreSQL.

## API

| Endpoint | Respuestas |
|---|---|
| `POST /api/bookings` | 201 + `Location` · 400 |
| `GET /api/bookings?resourceId=&from=&to=&page=&pageSize=&sort=` | 200 `{ items, page, pageSize, totalCount }` · 400 |
| `GET /api/bookings/{id}` | 200 · 404 |
| `POST /api/bookings/{id}/confirm` | 200 · 404 · 409 (`booking.overlap`) · 422 (`booking.invalid_transition`) |
| `POST /api/bookings/{id}/cancel` (body opcional `{ "reason": "…" }`) | 200 · 404 · 422 · 400 (motivo de más de 250 caracteres) |

- **Fechas:** ISO 8601 **con offset** (`Z` o `±hh:mm`); sin offset → 400. Se guardan y se devuelven en UTC.
- **Listado:**
  - el filtro de fechas devuelve las reservas que **intersectan** `[from, to)`;
  - `sort=campo:dirección` con los campos `resourceId`, `status`, `start` y `end`; por defecto `start:asc`, con desempate por id;
  - `pageSize` 20 por defecto, máximo 100.
- **Errores:** siempre ProblemDetails (RFC 7807), con la extensión `code` y, en validación, `errors` por campo (también para los errores de dominio que corresponden a un campo, como el email). Algunos códigos: `validation`, `booking.overlap`, `booking.invalid_transition`, `booking.start_in_past`, `booking.not_found`, `booking.concurrency_conflict`, `request.invalid_body`, `request.invalid_query`.
- **Correlación:** la cabecera `X-Correlation-Id` se acepta (máximo 64 caracteres) o se genera. Se devuelve en todas las respuestas y viaja en los logs de la Api, en el evento (cuerpo y cabecera) y en los logs del Worker.
- **Otros:** CORS configurable (`Cors:AllowedOrigins`); `/health` comprueba PostgreSQL y RabbitMQ.

## Frontal

**Variante elegida: React.** La elegimos por la experiencia previa con React y porque el stack recomendado (TanStack Query, React Hook Form + Zod, Vitest) encaja con lo que pide la prueba.

- **Stack:** React 19 + Vite, React Router, TanStack Query, axios, React Hook Form + Zod, Vitest + Testing Library, CSS Modules.
- **TypeScript lo más estricto posible:** `strict`, `noUncheckedIndexedAccess`, `exactOptionalPropertyTypes` y `noImplicitOverride`. ESLint con `strictTypeChecked`, sin `any`.
- **URL de la Api:** se configura con `VITE_API_BASE_URL`. Va en `.env.development` y, en Docker, como argumento de build.
- **Rutas:** `/bookings` (listado con filtros, orden y paginación en la URL), `/bookings/new` (alta) y `/bookings/:id` (detalle con confirmar y cancelar).
- **Capa de datos:** los componentes no llaman a HTTP; la cadena es:
  - `BookingsApiClient` implementa la interfaz `BookingsClient`, valida cada respuesta con Zod y convierte cualquier fallo en `ApiError` con un interceptor de axios;
  - un Context de React lo inyecta (`useBookingsClient`);
  - los hooks de TanStack Query de `queries/` lo usan.
- **Errores:** mensaje por `code` (catálogo en `api/errorMessages.ts`) y errores por campo en el formulario. Estados de carga, vacío y error en las vistas.

```
web/src/
  app/           rutas, layout, QueryClient
  api/           cliente HTTP (axios), ApiError, mensajes por code, inyección del cliente
  model/         DTOs tipados, por caso de uso (Create, GetById, GetList, Cancel, shared)
  queries/       hooks de TanStack Query
  components/    genéricos: GenericTable, Pagination, SortableHeader, FormField, ErrorAlert, Loading
  features/bookings/
    GetList/     listado y filtros
    GetById/     detalle y acciones
    Create/      formulario de alta
    Confirm/     botón confirmar
    Cancel/      formulario de cancelación
    shared/      StatusBadge
  utils/         fechas (hora local ↔ ISO con offset)
```

## Estructura de la solución

```
src/
  Bookings.Domain/                 agregado, VOs, eventos de dominio, Specifications, servicio de dominio
  Bookings.Application/            commands, queries, handlers, puertos, behaviors, validadores
  Bookings.Infrastructure/         EF Core (PostgreSQL), repositorio, UoW, Outbox, MassTransit, semillas
  Bookings.Api/                    Minimal APIs, ProblemDetails, OpenAPI, CORS, health, composition root
  Bookings.Contracts/              eventos de integración V1 (sin dependencias)
  Bookings.Notifications.Worker/   consumidor de RabbitMQ (proceso independiente)
web/                               SPA React
tests/
  Bookings.Domain.Tests/
  Bookings.Application.Tests/
  Bookings.Api.IntegrationTests/
  Bookings.Architecture.Tests/     (bonus)
docs/adr/                          los 5 mini-ADR
docker-compose.yml                 PostgreSQL + RabbitMQ (management) + api + worker + web
```

## Decisiones (ADR)

1. [Validación](docs/adr/0001-validacion.md)
2. [Elección del mediator](docs/adr/0002-mediator.md)
3. [Solape y concurrencia](docs/adr/0003-solape-y-concurrencia.md)
4. [Outbox, broker e idempotencia](docs/adr/0004-outbox-broker-idempotencia.md)
5. [Tabla genérica en React](docs/adr/0005-tabla-generica.md)

## Qué haría con más tiempo

- **Catálogo de recursos.** Hoy `ResourceId` es un texto libre. Agregaría un agregado `Resource` y un endpoint que devuelva los recursos disponibles, para que el frontal muestre un desplegable en lugar de un campo de texto. Además, al crear una reserva se validaría que el recurso exista.
- **Diseño visual propio para el frontal.** Una capa de estilos propia (colores, tipografía y componentes base reutilizables) y una interfaz más cuidada y agradable de usar. El enunciado deja el diseño visual fuera de alcance, así que prioricé la funcionalidad.
- **Seguimiento de la mensajería.** Un proyecto para revisar los mensajes publicados y los que fallaron (los pendientes de la Outbox y los que terminan en las colas `_error`), y poder reintentarlos sin entrar a la base ni a la consola de RabbitMQ.

## Uso de herramientas de IA

Usé **Claude** (Anthropic) como herramienta de apoyo durante el desarrollo para organizarme mejor y trabajar más rápido:

- **Organización:** dividir la prueba en funcionalidades verticales (*vertical slicing*: crear, ver detalle, confirmar, cancelar, listar, notificaciones y frontal) para abordarla en entregas más chicas y cerradas.
- **Análisis:** repasar el enunciado, detectar puntos ambiguos o contradictorios (por ejemplo, la dependencia de Application con Contracts) y comprobar que se cumplieran todos los requisitos.
- **Decisiones:** le pedía alternativas con sus pros y contras; las comparaba y elegía yo, a veces con una opción propia. Cada decisión está registrada con su porqué.
- **Código:** generar partes del código a partir del diseño que definía, que después revisaba y ajustaba, sobre todo en el frontal y en los tests.
- **Pruebas y documentación:** armar scripts de prueba de la Api y de la mensajería, y el primer borrador de este README y de los ADR, que revisé y corregí.

El diseño, las decisiones y el criterio son míos; la IA me permitió dedicar más tiempo a pensar y diseñar, y menos a tareas repetitivas.
