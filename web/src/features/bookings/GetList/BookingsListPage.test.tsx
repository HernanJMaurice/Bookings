import type { ReactElement } from 'react'
import { screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { useParams } from 'react-router'
import { describe, expect, it, vi, type Mock } from 'vitest'
import { ApiError } from '../../../api/apiError'
import type { BookingListQuery } from '../../../model/bookings/GetList/BookingListQuery'
import type { BookingListItem } from '../../../model/bookings/GetList/BookingListItem'
import type { BookingPage } from '../../../model/bookings/GetList/BookingPage'
import { createFakeBookingsClient } from '../../../test/fakeBookingsClient'
import { renderPage } from '../../../test/renderWithProviders'
import { startOfLocalDayToIso, startOfNextLocalDayToIso } from '../../../utils/dates'
import { BookingsListPage } from './BookingsListPage'

type GetBookingsMock = Mock<(query: BookingListQuery) => Promise<BookingPage>>

const ana: BookingListItem = {
  id: 'a1',
  resourceId: 'Room-A',
  customerName: 'Ana Pérez',
  start: '2027-01-15T09:00:00+00:00',
  end: '2027-01-15T10:00:00+00:00',
  status: 'Confirmed',
}
const luis: BookingListItem = { ...ana, id: 'l1', customerName: 'Luis Gómez', status: 'Pending' }

function pageOf(items: BookingListItem[], totalCount = items.length, page = 1): BookingPage {
  return { items, page, pageSize: 20, totalCount }
}

function DetailStub(): ReactElement {
  const { id } = useParams()
  return <p>Detalle de {id}</p>
}

function renderList(url: string, getBookings: GetBookingsMock): void {
  renderPage(<BookingsListPage />, createFakeBookingsClient({ getBookings }), { path: '/bookings', url }, [
    { path: '/bookings/:id', element: <DetailStub /> },
  ])
}

function lastQuery(getBookings: GetBookingsMock): BookingListQuery | undefined {
  return getBookings.mock.lastCall?.[0]
}

describe('BookingsListPage', () => {
  it('CA9: lee los filtros de la URL (persisten al recargar) y los manda a la Api', async () => {
    const getBookings: GetBookingsMock = vi.fn<(query: BookingListQuery) => Promise<BookingPage>>(() => Promise.resolve(pageOf([ana])))

    renderList('/bookings?resourceId=Room-A&from=2027-01-10&to=2027-01-12&page=2&sort=resourceId:desc', getBookings)

    expect(await screen.findByText('Ana Pérez')).toBeInTheDocument()
    expect(lastQuery(getBookings)).toEqual({
      resourceId: 'Room-A',
      from: startOfLocalDayToIso('2027-01-10'),
      to: startOfNextLocalDayToIso('2027-01-12'),
      page: 2,
      pageSize: 20,
      sortField: 'resourceId',
      sortDirection: 'desc',
    })
    expect(screen.getByLabelText('Recurso')).toHaveValue('Room-A')
    expect(screen.getByLabelText('Desde')).toHaveValue('2027-01-10')
    expect(screen.getByLabelText('Hasta')).toHaveValue('2027-01-12')
  })

  it('sin filtros pide la primera página ordenada por inicio', async () => {
    const getBookings: GetBookingsMock = vi.fn<(query: BookingListQuery) => Promise<BookingPage>>(() => Promise.resolve(pageOf([ana, luis])))

    renderList('/bookings', getBookings)

    expect(await screen.findByText('Luis Gómez')).toBeInTheDocument()
    expect(lastQuery(getBookings)).toEqual({ page: 1, pageSize: 20, sortField: 'start', sortDirection: 'asc' })
    expect(screen.getAllByText('Room-A')).toHaveLength(2)
    expect(screen.getByText('Confirmada')).toBeInTheDocument()
    expect(screen.getByText('Pendiente')).toBeInTheDocument()
  })

  it('CA7: click en una fila lleva al detalle', async () => {
    renderList('/bookings', vi.fn<(query: BookingListQuery) => Promise<BookingPage>>(() => Promise.resolve(pageOf([ana, luis]))))
    const user = userEvent.setup()

    await user.click(await screen.findByText('Luis Gómez'))

    expect(await screen.findByText('Detalle de l1')).toBeInTheDocument()
  })

  it('CA7: Enter en una fila lleva al detalle', async () => {
    renderList('/bookings', vi.fn<(query: BookingListQuery) => Promise<BookingPage>>(() => Promise.resolve(pageOf([ana]))))
    const user = userEvent.setup()

    await screen.findByText('Ana Pérez')
    const row = screen.getAllByRole('row')[1]
    row?.focus()
    await user.keyboard('{Enter}')

    expect(await screen.findByText('Detalle de a1')).toBeInTheDocument()
  })

  it('"Buscar" aplica los filtros y vuelve a la página 1', async () => {
    const getBookings: GetBookingsMock = vi.fn<(query: BookingListQuery) => Promise<BookingPage>>(() => Promise.resolve(pageOf([ana], 60, 3)))
    renderList('/bookings?page=3', getBookings)
    const user = userEvent.setup()

    await screen.findByText('Ana Pérez')
    await user.type(screen.getByLabelText('Recurso'), '  Room-B  ')
    await user.click(screen.getByRole('button', { name: 'Buscar' }))

    await waitFor(() => {
      expect(lastQuery(getBookings)).toEqual({ resourceId: 'Room-B', page: 1, pageSize: 20, sortField: 'start', sortDirection: 'asc' })
    })
  })

  it('"desde" posterior a "hasta" muestra el error y no busca', async () => {
    const getBookings: GetBookingsMock = vi.fn<(query: BookingListQuery) => Promise<BookingPage>>(() => Promise.resolve(pageOf([ana])))
    renderList('/bookings?from=2027-01-20&to=2027-01-10', getBookings)
    const user = userEvent.setup()

    await screen.findByText('Ana Pérez')
    const callsBefore = getBookings.mock.calls.length
    await user.click(screen.getByRole('button', { name: 'Buscar' }))

    expect(screen.getByLabelText('Hasta')).toHaveAccessibleDescription("La fecha 'hasta' no puede ser anterior a 'desde'.")
    expect(getBookings.mock.calls.length).toBe(callsBefore)
  })

  it('ordena al hacer click en una cabecera: primero ascendente y luego descendente', async () => {
    const getBookings: GetBookingsMock = vi.fn<(query: BookingListQuery) => Promise<BookingPage>>(() => Promise.resolve(pageOf([ana])))
    renderList('/bookings', getBookings)
    const user = userEvent.setup()

    await screen.findByText('Ana Pérez')
    await user.click(screen.getByRole('button', { name: 'Recurso' }))
    await waitFor(() => {
      expect(lastQuery(getBookings)).toMatchObject({ sortField: 'resourceId', sortDirection: 'asc', page: 1 })
    })
    expect(screen.getByRole('columnheader', { name: /Recurso/ })).toHaveAttribute('aria-sort', 'ascending')

    await user.click(screen.getByRole('button', { name: /Recurso/ }))
    await waitFor(() => {
      expect(lastQuery(getBookings)).toMatchObject({ sortField: 'resourceId', sortDirection: 'desc' })
    })
  })

  it('pagina en servidor: muestra el total y "Siguiente" pide la página 2', async () => {
    const getBookings: GetBookingsMock = vi.fn<(query: BookingListQuery) => Promise<BookingPage>>((query: BookingListQuery) => Promise.resolve(pageOf([ana], 45, query.page)))
    renderList('/bookings', getBookings)
    const user = userEvent.setup()

    expect(await screen.findByText('Página 1 de 3 · 45 resultados')).toBeInTheDocument()
    expect(screen.getByRole('button', { name: 'Anterior' })).toBeDisabled()

    await user.click(screen.getByRole('button', { name: 'Siguiente' }))

    expect(await screen.findByText('Página 2 de 3 · 45 resultados')).toBeInTheDocument()
    expect(lastQuery(getBookings)).toMatchObject({ page: 2 })
  })

  it('sin resultados muestra el texto vacío', async () => {
    renderList('/bookings?resourceId=Nada', vi.fn<(query: BookingListQuery) => Promise<BookingPage>>(() => Promise.resolve(pageOf([]))))

    expect(await screen.findByText('No hay reservas con estos filtros.')).toBeInTheDocument()
  })

  it('si la Api falla muestra el error', async () => {
    renderList('/bookings', vi.fn<(query: BookingListQuery) => Promise<BookingPage>>(() => Promise.reject(new ApiError(0, 'network', ''))))

    expect(await screen.findByRole('alert')).toHaveTextContent('No se pudo conectar con el servidor.')
  })
})
