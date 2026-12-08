# ADR 5 · Diseño de la tabla genérica en React

**Estado:** aceptada

## Contexto
El §8.2.1 pide `GenericTable<T>`, una tabla que no conozca el dominio de reservas. Sus filas se tienen que poder activar con teclado (Enter) y tiene que tener tests propios. Las props están fijadas: `items`, `header`, `renderRow`, `onRowClick?`, `getRowKey`, `emptyText?` y `loading?`. CA7: renderiza cabecera y filas, sin datos muestra `emptyText`, y el click o el Enter en una fila navega al detalle.

## Decisión
- **Componente genérico de función** (`GenericTable<T>`) con exactamente esas props. El tipo de la fila se infiere de `items`, así que `renderRow` y `onRowClick` quedan tipados sin `any`.
- **Render props:** quien la usa decide qué se pinta y la tabla decide cómo se comporta.
  - `header` son las `<th>`, y la tabla las envuelve en `<thead><tr>`;
  - `renderRow` devuelve **las celdas**, y la tabla pone el `<tr>` con su `key` (`getRowKey`).
- **Activación:** solo si se pasa `onRowClick`. En ese caso la fila tiene `tabIndex=0`, responde a click, Enter y barra espaciadora, y muestra el foco. Sin `onRowClick`, las filas no son enfocables.
- **Cargando y vacío:** un mensaje con `role="status"` debajo de la cabecera ("Cargando…" o `emptyText`, que por defecto es "Sin datos"), más `aria-busy` en la tabla.
- La tabla **no ordena ni pagina**: el orden (`SortableHeader`) y la paginación (`Pagination`) son componentes genéricos aparte que la página combina, y el estado vive en la URL.
- **Tests (6):**
  - cabecera y filas;
  - texto vacío;
  - click emite el item;
  - Enter emite el item;
  - cargando;
  - filas no enfocables sin `onRowClick`.

## Alternativas
- **`renderRow` devuelve la fila entera (`<tr>`):** más libertad, pero la tabla tendría que clonarla para agregarle los eventos y el foco.
- **Definición de columnas** (`columns: { header, cell }[]`): cómodo para tablas simples, pero no es la API que pide el enunciado.
- **Fila vacía con `colSpan`:** obliga a la tabla a saber cuántas columnas hay.
- **Librería (TanStack Table):** más potencia, pero oculta justo lo que se quiere evaluar.

## Consecuencias
- La tabla no sabe nada de reservas: el listado le pasa las celdas, la clave y la navegación.
- Se reutiliza para cualquier tipo `T`; los tests lo prueban con un tipo de ejemplo que no es una reserva.
- La accesibilidad de la fila activable (rol, foco y teclado) queda resuelta en un solo lugar.
