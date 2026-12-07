import type { ReactElement } from 'react'
import { useParams } from 'react-router'

// /bookings/:id — PROVISORIA: el detalle (BookingDetails) llega en el paso 4.
export function BookingDetailsPage(): ReactElement {
  const { id } = useParams()

  return (
    <section>
      <h1>Reserva</h1>
      <p>Id: {id}</p>
    </section>
  )
}
