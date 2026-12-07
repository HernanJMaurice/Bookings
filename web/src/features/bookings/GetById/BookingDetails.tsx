import type { ReactElement, ReactNode } from 'react'
import type { BookingDetails as BookingDetailsDto } from '../../../model/bookings/GetById/BookingDetails'
import { formatLocalDateTime } from '../../../utils/dates'
import { StatusBadge } from '../shared/StatusBadge'
import styles from './BookingDetails.module.css'

interface BookingDetailsProps {
  booking: BookingDetailsDto
  actions?: ReactNode
}

export function BookingDetails({ booking, actions }: BookingDetailsProps): ReactElement {
  return (
    <article className={styles.details}>
      <header className={styles.header}>
        <h1>Reserva de {booking.resourceId}</h1>
        <StatusBadge status={booking.status} />
      </header>

      <dl className={styles.list}>
        <dt>Recurso</dt>
        <dd>{booking.resourceId}</dd>

        <dt>Cliente</dt>
        <dd>
          {booking.customerName} ({booking.customerEmail})
        </dd>

        <dt>Rango (hora local)</dt>
        <dd>
          {formatLocalDateTime(booking.start)} – {formatLocalDateTime(booking.end)}
        </dd>

        <dt>Fecha de creación</dt>
        <dd>{formatLocalDateTime(booking.createdAt)}</dd>

        <dt>Fecha de confirmación</dt>
        <dd>{formatOptional(booking.confirmedAt)}</dd>

        <dt>Fecha de cancelación</dt>
        <dd>{formatOptional(booking.cancelledAt)}</dd>

        {booking.cancellationReason !== null && (
          <>
            <dt>Motivo de cancelación</dt>
            <dd>{booking.cancellationReason}</dd>
          </>
        )}
      </dl>

      {actions !== undefined && <div className={styles.actions}>{actions}</div>}
    </article>
  )
}

function formatOptional(iso: string | null): string {
  return iso === null ? '—' : formatLocalDateTime(iso)
}
