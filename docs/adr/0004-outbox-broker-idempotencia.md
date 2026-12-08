# ADR 4 · Outbox, broker e idempotencia del consumidor

**Estado:** aceptada

## Contexto
Al confirmar o cancelar hay que publicar un evento de integración en RabbitMQ sin doble escritura (§6.3): si se guarda y se publica por separado, uno de los dos puede fallar. Con RabbitMQ caído, confirmar tiene que devolver 200 y el evento tiene que salir cuando el broker vuelva (CA10). El consumidor tiene que ser idempotente y resiliente, con reintentos y DLQ (§6.4, CA11).

## Decisión
- **Cliente:** MassTransit 8 (Apache 2.0), fijado en `8.*`. Aporta la topología automática, los reintentos, la cola `_error` y el test harness.
- **Outbox propia:**
  - el handler del evento de dominio (Application) deja `BookingConfirmedV1`/`BookingCancelledV1` en `outbox_messages` mediante el puerto `IIntegrationEventOutbox`, en el **mismo commit** que el agregado;
  - un `BackgroundService` de Infrastructure publica los pendientes cada 2 s (lotes de 20) y los marca como procesados;
  - con el broker caído o lento (timeout de 5 s), el envío no cuenta como intento y se reintenta sin límite (CA10);
  - un mensaje roto se reintenta a los 10 s, 30 s y 90 s y, tras 3 intentos, queda visible con `last_error`.
- **Mensaje:** `MessageId = EventId` y cabecera `X-Correlation-Id`, además del `CorrelationId` en el cuerpo.
- **Consumidor idempotente:**
  - índice único sobre `event_id` en `notifications.notifications`, con `INSERT … ON CONFLICT (event_id) DO NOTHING`;
  - un duplicado se registra en el log y se confirma, sin error ni reintento.
- **Resiliencia:** 3 reintentos (1 s, 5 s y 10 s); después, la cola `<cola>_error` (DLQ).

## Alternativas
- **Outbox de EF Core de MassTransit:** menos código, pero el publicador queda en una caja negra y Application tendría que publicar con su `IPublishEndpoint`.
- **RabbitMQ.Client:** control total, pero mucho más código propio (topología, reintentos, DLQ).
- **MassTransit 9:** licencia comercial.
- **Idempotencia con "consultar antes de insertar":** falla con dos entregas simultáneas.
- **Inbox de MassTransit:** deduplica por `MessageId`, pero es una caja negra.

## Consecuencias
- **Entrega at-least-once:** la Outbox puede publicar dos veces si se cae entre publicar y marcar, y el consumidor lo absorbe.
- El publicador asume **una sola instancia** de la Api; con varias haría falta `FOR UPDATE SKIP LOCKED`.
- MassTransit 8 deja de tener mantenimiento oficial después de 2026. El plan de salida es licencia v9, fork comunitario o RabbitMQ.Client.
- El `INSERT … ON CONFLICT` es SQL específico de PostgreSQL.
