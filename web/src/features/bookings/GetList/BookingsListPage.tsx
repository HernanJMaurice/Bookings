import type { ReactElement } from 'react'
import { Link } from 'react-router'

// /bookings — PROVISORIA: el listado (GenericTable, filtros en la URL, paginación) se hace al final (decisión 146).
export function BookingsListPage(): ReactElement {
  return (
    <section>
      <h1>Reservas</h1>
      <p>El listado llega en un paso posterior.</p>
      <Link to="/bookings/new">Nueva reserva</Link>
    </section>
  )
}
