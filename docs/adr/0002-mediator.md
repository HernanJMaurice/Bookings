# ADR 2 · Elección del mediator

**Estado:** aceptada

## Contexto
El §5.3 pide CQRS con un mediator (MediatR, Mediator u otro propio), justificando la elección por licencia, rendimiento y simplicidad. También pide dos behaviors obligatorios: `ValidationBehavior` y `LoggingBehavior`.

## Decisión
Se usa **`Mediator`** de martinothamar (paquetes `Mediator.Abstractions` y `Mediator.SourceGenerator`, versión 3.0.2).

- **Licencia:** MIT, sin condiciones ni claves.
- **Rendimiento:** el *source generator* genera el despacho al compilar. No hay reflexión ni búsqueda de handlers en tiempo de ejecución.
- **Seguridad:** si un command o una query no tiene handler, el compilador avisa al compilar, no en producción.
- **Simplicidad:** la API es casi la misma que la de MediatR (`IRequest`, `IRequestHandler`, `IPipelineBehavior`), así que se aprende rápido.

Los behaviors se registran explícitamente en Application, en este orden: Logging → Validation → handler.

## Alternativas
- **MediatR 12.x** (Apache 2.0): muy conocido, pero ya no recibe actualizaciones.
- **MediatR 13+:** licencia comercial (la edición Community es gratuita pero pide clave).
- **Mediator propio:** sin dependencias, pero hay más código que mantener y probar (registro de handlers, pipeline).

## Consecuencias
- Los handlers devuelven `ValueTask`, no `Task`.
- Los eventos de dominio **no** usan el mediator. Domain no depende de ningún paquete (`IDomainEvent` es propia) y el Unit of Work los despacha con una interfaz propia, `IDomainEventHandler<T>`, resuelta por DI.
- Es una librería menos conocida que MediatR. La semántica es la misma, así que cambiarla solo afecta a las firmas.
