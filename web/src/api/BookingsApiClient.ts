import type { AxiosInstance } from 'axios'
import type { ZodType } from 'zod'
import { ApiError } from './apiError'
import type { BookingsClient } from './BookingsClient'
import { ClientErrorCodes } from './errorMessages'
import type { BookingListQuery } from '../model/bookings/GetList/BookingListQuery'
import type { CancelBookingRequest } from '../model/bookings/Cancel/CancelBookingRequest'
import type { CreateBookingRequest } from '../model/bookings/Create/CreateBookingRequest'
import { bookingDetailsSchema, type BookingDetails } from '../model/bookings/GetById/BookingDetails'
import { bookingPageSchema, type BookingPage } from '../model/bookings/GetList/BookingPage'
import { createdBookingSchema, type CreatedBooking } from '../model/bookings/Create/CreatedBooking'

export class BookingsApiClient implements BookingsClient {
  private readonly axios: AxiosInstance

  constructor(axios: AxiosInstance) {
    this.axios = axios
  }

  async getBookings(query: BookingListQuery, signal?: AbortSignal): Promise<BookingPage> {
    const params = new URLSearchParams()
    if (query.resourceId !== undefined && query.resourceId !== '') params.set('resourceId', query.resourceId)
    if (query.from !== undefined) params.set('from', query.from)
    if (query.to !== undefined) params.set('to', query.to)
    params.set('page', String(query.page))
    params.set('pageSize', String(query.pageSize))
    params.set('sort', `${query.sortField}:${query.sortDirection}`)

    const response = await this.axios.get<unknown>('/api/bookings', { params, ...withSignal(signal) })
    return parseResponse(bookingPageSchema, response.data)
  }

  async getBookingById(id: string, signal?: AbortSignal): Promise<BookingDetails> {
    const response = await this.axios.get<unknown>(`/api/bookings/${encodeURIComponent(id)}`, withSignal(signal))
    return parseResponse(bookingDetailsSchema, response.data)
  }

  async createBooking(request: CreateBookingRequest): Promise<CreatedBooking> {
    const response = await this.axios.post<unknown>('/api/bookings', request)
    return parseResponse(createdBookingSchema, response.data)
  }

  async confirmBooking(id: string): Promise<void> {
    await this.axios.post(`/api/bookings/${encodeURIComponent(id)}/confirm`)
  }

  async cancelBooking(id: string, request: CancelBookingRequest): Promise<void> {
    await this.axios.post(`/api/bookings/${encodeURIComponent(id)}/cancel`, request)
  }
}

// Valida la respuesta con su esquema: si la Api devolviera otra forma, se ve aquí y no como un error raro en una vista.
function parseResponse<T>(schema: ZodType<T>, data: unknown): T {
  const result = schema.safeParse(data)
  if (!result.success) {
    throw new ApiError(200, ClientErrorCodes.InvalidResponse, '')
  }
  return result.data
}

// exactOptionalPropertyTypes: "signal" no se pone si no hay (en lugar de pasar undefined).
function withSignal(signal: AbortSignal | undefined): { signal?: AbortSignal } {
  return signal === undefined ? {} : { signal }
}
