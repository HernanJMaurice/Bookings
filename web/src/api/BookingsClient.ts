import type { BookingListQuery } from '../model/bookings/GetList/BookingListQuery'
import type { CancelBookingRequest } from '../model/bookings/Cancel/CancelBookingRequest'
import type { CreateBookingRequest } from '../model/bookings/Create/CreateBookingRequest'
import type { BookingDetails } from '../model/bookings/GetById/BookingDetails'
import type { BookingPage } from '../model/bookings/GetList/BookingPage'
import type { CreatedBooking } from '../model/bookings/Create/CreatedBooking'

export interface BookingsClient {
  getBookings(query: BookingListQuery, signal?: AbortSignal): Promise<BookingPage>
  getBookingById(id: string, signal?: AbortSignal): Promise<BookingDetails>
  createBooking(request: CreateBookingRequest): Promise<CreatedBooking>
  confirmBooking(id: string): Promise<void>
  cancelBooking(id: string, request: CancelBookingRequest): Promise<void>
}
