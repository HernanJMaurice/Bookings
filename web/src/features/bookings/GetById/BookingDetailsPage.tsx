import type { ReactElement } from 'react'
import { Link, useParams } from 'react-router'
import { ApiError } from '../../../api/apiError'
import { ErrorAlert } from '../../../components/ErrorAlert/ErrorAlert'
import { Loading } from '../../../components/Loading/Loading'
import { useBookingQuery } from '../../../queries/bookings'
import { BookingActions } from './BookingActions'
import { BookingDetails } from './BookingDetails'

export function BookingDetailsPage(): ReactElement {
  const { id = '' } = useParams()
  const booking = useBookingQuery(id)

  return (
    <section>
      <p>
        <Link to="/bookings">← Volver al listado</Link>
      </p>
      {booking.isPending && <Loading text="Cargando la reserva…" />}
      {booking.isError && (isNotFound(booking.error) ? <h1>La reserva no existe</h1> : <ErrorAlert error={booking.error} />)}
      {booking.isSuccess && <BookingDetails booking={booking.data} actions={<BookingActions booking={booking.data} />} />}
    </section>
  )
}

function isNotFound(error: Error): boolean {
  return error instanceof ApiError && error.status === 404
}
