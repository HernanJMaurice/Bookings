import { keepPreviousData, useMutation, useQuery, useQueryClient, type UseMutationResult, type UseQueryResult } from '@tanstack/react-query'
import { useBookingsClient } from '../api/useBookingsClient'
import type { BookingListQuery } from '../model/bookings/GetList/BookingListQuery'
import type { BookingPage } from '../model/bookings/GetList/BookingPage'
import type { BookingDetails } from '../model/bookings/GetById/BookingDetails'
import type { CreateBookingRequest } from '../model/bookings/Create/CreateBookingRequest'
import type { CreatedBooking } from '../model/bookings/Create/CreatedBooking'
import type { CancelBookingRequest } from '../model/bookings/Cancel/CancelBookingRequest'

const bookingKeys = {
  all: ['bookings'] as const,
  lists: () => [...bookingKeys.all, 'list'] as const,
  list: (query: BookingListQuery) => [...bookingKeys.lists(), query] as const,
  detail: (id: string) => [...bookingKeys.all, 'detail', id] as const,
}

export function useBookingsQuery(query: BookingListQuery): UseQueryResult<BookingPage> {
  const bookingsClient = useBookingsClient()

  return useQuery({
    queryKey: bookingKeys.list(query),
    queryFn: ({ signal }) => bookingsClient.getBookings(query, signal),
    // Al cambiar de página, filtro u orden, la tabla sigue mostrando la página anterior hasta que llega la nueva.
    placeholderData: keepPreviousData,
  })
}

export function useBookingQuery(id: string): UseQueryResult<BookingDetails> {
  const bookingsClient = useBookingsClient()

  return useQuery({
    queryKey: bookingKeys.detail(id),
    queryFn: ({ signal }) => bookingsClient.getBookingById(id, signal),
  })
}

export function useCreateBookingMutation(): UseMutationResult<CreatedBooking, Error, CreateBookingRequest> {
  const bookingsClient = useBookingsClient()
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (request: CreateBookingRequest) => bookingsClient.createBooking(request),
    // CA1: la nueva reserva tiene que aparecer en el listado.
    onSuccess: () => queryClient.invalidateQueries({ queryKey: bookingKeys.lists() }),
  })
}

export function useConfirmBookingMutation(id: string): UseMutationResult<void, Error, void> {
  const bookingsClient = useBookingsClient()
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: () => bookingsClient.confirmBooking(id),
    // La Api responde 200 sin cuerpo: se vuelven a pedir el detalle y los listados.
    // Si falla (409, 422…), no se invalida nada y la vista sigue mostrando el estado anterior (CA8).
    onSuccess: () => queryClient.invalidateQueries({ queryKey: bookingKeys.all }),
  })
}

export function useCancelBookingMutation(id: string): UseMutationResult<void, Error, CancelBookingRequest> {
  const bookingsClient = useBookingsClient()
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (request: CancelBookingRequest) => bookingsClient.cancelBooking(id, request),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: bookingKeys.all }),
  })
}
