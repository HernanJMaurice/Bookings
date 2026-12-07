import type { ReactElement } from 'react'
import { Link } from 'react-router'

// Cualquier URL que no sea una ruta de la app.
export function NotFoundPage(): ReactElement {
  return (
    <section>
      <h1>Página no encontrada</h1>
      <p>
        La dirección no existe. <Link to="/bookings">Volver al listado</Link>
      </p>
    </section>
  )
}
