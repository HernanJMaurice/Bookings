import type { ReactElement } from 'react'
import { useNavigate } from 'react-router'
import type { CreateBookingRequest } from '../../../model/bookings/Create/CreateBookingRequest'
import { useCreateBookingMutation } from '../../../queries/bookings'
import { BookingForm } from './BookingForm'

export function NewBookingPage(): ReactElement {
  const navigate = useNavigate()
  const createBooking = useCreateBookingMutation()

  async function handleSubmit(request: CreateBookingRequest): Promise<void> {
    const created = await createBooking.mutateAsync(request)
    await navigate(`/bookings/${created.id}`)
  }

  return (
    <section>
      <h1>Nueva reserva</h1>
      <BookingForm onSubmit={handleSubmit} />
    </section>
  )
}
