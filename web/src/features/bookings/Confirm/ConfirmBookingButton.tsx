import type { ReactElement } from 'react'
import { ErrorAlert } from '../../../components/ErrorAlert/ErrorAlert'
import { useConfirmBookingMutation } from '../../../queries/bookings'
import styles from './ConfirmBookingButton.module.css'

interface ConfirmBookingButtonProps {
  bookingId: string
}

export function ConfirmBookingButton({ bookingId }: ConfirmBookingButtonProps): ReactElement {
  const confirmBooking = useConfirmBookingMutation(bookingId)

  return (
    <div>
      {confirmBooking.isError && <ErrorAlert error={confirmBooking.error} />}
      <button
        type="button"
        className={styles.button}
        disabled={confirmBooking.isPending}
        onClick={() => {
          confirmBooking.mutate()
        }}
      >
        {confirmBooking.isPending ? 'Confirmando…' : 'Confirmar'}
      </button>
    </div>
  )
}
