import { fireEvent, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it, vi } from 'vitest'
import { ApiError } from '../../../api/apiError'
import type { BookingsClient } from '../../../api/BookingsClient'
import type { BookingDetails } from '../../../model/bookings/GetById/BookingDetails'
import { createFakeBookingsClient } from '../../../test/fakeBookingsClient'
import { renderPage } from '../../../test/renderWithProviders'
import { BookingDetailsPage } from './BookingDetailsPage'

const bookingId = '6f1c2a3b-4d5e-4f60-8a7b-9c0d1e2f3a4b'

const pendingBooking: BookingDetails = {
  id: bookingId,
  resourceId: 'Room-A',
  customerName: 'Luis Gómez',
  customerEmail: 'luis@example.com',
  start: '2027-01-15T09:30:00+00:00',
  end: '2027-01-15T10:30:00+00:00',
  status: 'Pending',
  cancellationReason: null,
  createdAt: '2026-12-01T08:00:00+00:00',
  confirmedAt: null,
  cancelledAt: null,
}

const confirmedBooking: BookingDetails = { ...pendingBooking, status: 'Confirmed', confirmedAt: '2026-12-02T08:00:00+00:00' }
const cancelledBooking: BookingDetails = { ...pendingBooking, status: 'Cancelled', cancelledAt: '2026-12-02T08:00:00+00:00' }

function renderDetails(client: BookingsClient): void {
  renderPage(<BookingDetailsPage />, client, { path: '/bookings/:id', url: `/bookings/${bookingId}` })
}

describe('Acciones del detalle', () => {
  it('una Pending permite confirmar y cancelar', async () => {
    renderDetails(createFakeBookingsClient({ getBookingById: () => Promise.resolve(pendingBooking) }))

    expect(await screen.findByRole('button', { name: 'Confirmar' })).toBeInTheDocument()
    expect(screen.getByRole('button', { name: 'Cancelar reserva' })).toBeInTheDocument()
  })

  it('una Confirmed solo permite cancelar', async () => {
    renderDetails(createFakeBookingsClient({ getBookingById: () => Promise.resolve(confirmedBooking) }))

    expect(await screen.findByRole('button', { name: 'Cancelar reserva' })).toBeInTheDocument()
    expect(screen.queryByRole('button', { name: 'Confirmar' })).not.toBeInTheDocument()
  })

  it('una Cancelled no tiene acciones', async () => {
    renderDetails(createFakeBookingsClient({ getBookingById: () => Promise.resolve(cancelledBooking) }))

    expect(await screen.findByText('Cancelada')).toBeInTheDocument()
    expect(screen.queryByRole('button')).not.toBeInTheDocument()
  })

  it('CA8: si confirmar falla por solape, muestra el error y el estado no cambia', async () => {
    const getBookingById = vi.fn(() => Promise.resolve(pendingBooking))
    const confirmBooking = vi.fn(() =>
      Promise.reject(new ApiError(409, 'booking.overlap', 'El recurso ya tiene una reserva confirmada que se solapa con estas fechas')),
    )
    renderDetails(createFakeBookingsClient({ getBookingById, confirmBooking }))
    const user = userEvent.setup()

    await user.click(await screen.findByRole('button', { name: 'Confirmar' }))

    expect(await screen.findByRole('alert')).toHaveTextContent('No se puede confirmar: el recurso ya tiene una reserva confirmada')
    expect(confirmBooking).toHaveBeenCalledWith(bookingId)
    expect(screen.getByText('Pendiente')).toBeInTheDocument()
    expect(getBookingById).toHaveBeenCalledTimes(1)
  })

  it('si confirmar sale bien, vuelve a pedir la reserva y muestra el nuevo estado', async () => {
    const getBookingById = vi.fn<(id: string) => Promise<BookingDetails>>().mockResolvedValueOnce(pendingBooking).mockResolvedValue(confirmedBooking)
    renderDetails(createFakeBookingsClient({ getBookingById, confirmBooking: () => Promise.resolve() }))
    const user = userEvent.setup()

    await user.click(await screen.findByRole('button', { name: 'Confirmar' }))

    expect(await screen.findByText('Confirmada')).toBeInTheDocument()
    expect(screen.queryByRole('button', { name: 'Confirmar' })).not.toBeInTheDocument()
  })

  it('cancelar envía el motivo recortado y muestra la reserva cancelada', async () => {
    const getBookingById = vi
      .fn<(id: string) => Promise<BookingDetails>>()
      .mockResolvedValueOnce(pendingBooking)
      .mockResolvedValue({ ...cancelledBooking, cancellationReason: 'Cambio de planes' })
    const cancelBooking = vi.fn(() => Promise.resolve())
    renderDetails(createFakeBookingsClient({ getBookingById, cancelBooking }))
    const user = userEvent.setup()

    await user.click(await screen.findByRole('button', { name: 'Cancelar reserva' }))
    await user.type(screen.getByLabelText('Motivo de la cancelación (opcional)'), '  Cambio de planes  ')
    await user.click(screen.getByRole('button', { name: 'Confirmar cancelación' }))

    expect(await screen.findByText('Cancelada')).toBeInTheDocument()
    expect(cancelBooking).toHaveBeenCalledWith(bookingId, { reason: 'Cambio de planes' })
  })

  it('un motivo de más de 250 caracteres se marca junto al campo y no se envía', async () => {
    const cancelBooking = vi.fn(() => Promise.resolve())
    renderDetails(createFakeBookingsClient({ getBookingById: () => Promise.resolve(pendingBooking), cancelBooking }))
    const user = userEvent.setup()

    await user.click(await screen.findByRole('button', { name: 'Cancelar reserva' }))
    fireEvent.change(screen.getByLabelText('Motivo de la cancelación (opcional)'), { target: { value: 'm'.repeat(251) } })
    await user.click(screen.getByRole('button', { name: 'Confirmar cancelación' }))

    await waitFor(() => {
      expect(screen.getByLabelText('Motivo de la cancelación (opcional)')).toHaveAccessibleDescription(
        'El motivo de cancelación debe tener como máximo 250 caracteres.',
      )
    })
    expect(cancelBooking).not.toHaveBeenCalled()
  })

  it('si cancelar falla (422), muestra el error y el estado no cambia', async () => {
    renderDetails(
      createFakeBookingsClient({
        getBookingById: () => Promise.resolve(pendingBooking),
        cancelBooking: () => Promise.reject(new ApiError(422, 'booking.invalid_transition', 'La reserva no admite este cambio de estado')),
      }),
    )
    const user = userEvent.setup()

    await user.click(await screen.findByRole('button', { name: 'Cancelar reserva' }))
    await user.click(screen.getByRole('button', { name: 'Confirmar cancelación' }))

    expect(await screen.findByRole('alert')).toHaveTextContent('La reserva ya no admite este cambio de estado.')
    expect(screen.getByText('Pendiente')).toBeInTheDocument()
  })
})
