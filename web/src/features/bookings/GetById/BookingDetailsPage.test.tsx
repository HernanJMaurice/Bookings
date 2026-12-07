import { screen } from '@testing-library/react'
import { describe, expect, it, vi, type Mock } from 'vitest'
import { ApiError } from '../../../api/apiError'
import type { BookingDetails } from '../../../model/bookings/GetById/BookingDetails'
import { createFakeBookingsClient } from '../../../test/fakeBookingsClient'
import { renderPage } from '../../../test/renderWithProviders'
import { formatLocalDateTime } from '../../../utils/dates'
import { BookingDetailsPage } from './BookingDetailsPage'

const bookingId = '6f1c2a3b-4d5e-4f60-8a7b-9c0d1e2f3a4b'

const confirmedBooking: BookingDetails = {
  id: bookingId,
  resourceId: 'Room-A',
  customerName: 'Ana Pérez',
  customerEmail: 'ana@example.com',
  start: '2027-01-15T09:00:00+00:00',
  end: '2027-01-15T10:00:00+00:00',
  status: 'Confirmed',
  cancellationReason: null,
  createdAt: '2026-12-01T08:00:00+00:00',
  confirmedAt: '2026-12-02T08:30:00+00:00',
  cancelledAt: null,
}

function renderDetails(getBookingById: (id: string) => Promise<BookingDetails>): Mock<(id: string) => Promise<BookingDetails>> {
  const getBookingByIdMock = vi.fn(getBookingById)
  renderPage(<BookingDetailsPage />, createFakeBookingsClient({ getBookingById: getBookingByIdMock }), {
    path: '/bookings/:id',
    url: `/bookings/${bookingId}`,
  })
  return getBookingByIdMock
}

describe('BookingDetailsPage', () => {
  it('muestra el estado de carga mientras llega la reserva', () => {
    renderDetails(() => new Promise<BookingDetails>(() => undefined))

    expect(screen.getByRole('status')).toHaveTextContent('Cargando la reserva…')
  })

  it('muestra recurso, cliente, rango en hora local, estado y timestamps (§8.2.2)', async () => {
    const getBookingById = renderDetails(() => Promise.resolve(confirmedBooking))

    expect(await screen.findByRole('heading', { name: 'Reserva de Room-A' })).toBeInTheDocument()
    expect(getBookingById).toHaveBeenCalledWith(bookingId, expect.anything())
    expect(screen.getByText('Ana Pérez (ana@example.com)')).toBeInTheDocument()
    expect(screen.getByText(`${formatLocalDateTime(confirmedBooking.start)} – ${formatLocalDateTime(confirmedBooking.end)}`)).toBeInTheDocument()
    expect(screen.getByText('Confirmada')).toBeInTheDocument()
    expect(screen.getByText(formatLocalDateTime(confirmedBooking.createdAt))).toBeInTheDocument()
    expect(screen.getByText(formatLocalDateTime('2026-12-02T08:30:00+00:00'))).toBeInTheDocument()
    expect(screen.getByText('—')).toBeInTheDocument()
    expect(screen.queryByText('Motivo de cancelación')).not.toBeInTheDocument()
  })

  it('una reserva cancelada muestra el motivo', async () => {
    renderDetails(() =>
      Promise.resolve({
        ...confirmedBooking,
        status: 'Cancelled' as const,
        cancellationReason: 'Cambio de planes',
        cancelledAt: '2026-12-03T10:00:00+00:00',
      }),
    )

    expect(await screen.findByText('Cancelada')).toBeInTheDocument()
    expect(screen.getByText('Cambio de planes')).toBeInTheDocument()
  })

  it('si la reserva no existe (404) lo dice', async () => {
    renderDetails(() => Promise.reject(new ApiError(404, 'booking.not_found', 'La reserva no existe')))

    expect(await screen.findByRole('heading', { name: 'La reserva no existe' })).toBeInTheDocument()
  })

  it('si falla por otro motivo muestra el error', async () => {
    renderDetails(() => Promise.reject(new ApiError(0, 'network', '')))

    expect(await screen.findByRole('alert')).toHaveTextContent('No se pudo conectar con el servidor.')
  })
})
