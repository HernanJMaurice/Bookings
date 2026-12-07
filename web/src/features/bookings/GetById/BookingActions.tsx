import type { ReactElement } from 'react'
import type { BookingDetails } from '../../../model/bookings/GetById/BookingDetails'
import { CancelBookingForm } from '../Cancel/CancelBookingForm'
import { ConfirmBookingButton } from '../Confirm/ConfirmBookingButton'

interface BookingActionsProps {
  booking: BookingDetails
}

export function BookingActions({ booking }: BookingActionsProps): ReactElement | null {
  const canConfirm = booking.status === 'Pending'
  const canCancel = booking.status !== 'Cancelled'

  if (!canConfirm && !canCancel) {
    return null
  }

  return (
    <>
      {canConfirm && <ConfirmBookingButton bookingId={booking.id} />}
      {canCancel && <CancelBookingForm bookingId={booking.id} />}
    </>
  )
}
