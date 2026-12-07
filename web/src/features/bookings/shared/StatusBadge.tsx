import type { ReactElement } from 'react'
import type { BookingStatus } from '../../../model/bookings/shared/BookingStatus'
import styles from './StatusBadge.module.css'

interface StatusBadgeProps {
  status: BookingStatus
}

const labels: Readonly<Record<BookingStatus, string>> = {
  Pending: 'Pendiente',
  Confirmed: 'Confirmada',
  Cancelled: 'Cancelada',
}

export function StatusBadge({ status }: StatusBadgeProps): ReactElement {
  const className = [styles.badge, styles[status]].filter((name) => name !== undefined).join(' ')
  return <span className={className}>{labels[status]}</span>
}
