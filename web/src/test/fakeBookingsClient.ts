import { vi } from 'vitest'
import type { BookingsClient } from '../api/BookingsClient'

// Implementación falsa del puerto BookingsClient para los tests (se inyecta con BookingsClientProvider; decisión 148).
// Cada test sobrescribe solo los métodos que usa; los demás fallan si alguien los llama por error.
export function createFakeBookingsClient(overrides: Partial<BookingsClient> = {}): BookingsClient {
  const notExpected = (name: string) => () => Promise.reject(new Error(`${name} no se esperaba en este test`))

  return {
    getBookings: vi.fn(notExpected('getBookings')),
    getBookingById: vi.fn(notExpected('getBookingById')),
    createBooking: vi.fn(notExpected('createBooking')),
    confirmBooking: vi.fn(notExpected('confirmBooking')),
    cancelBooking: vi.fn(notExpected('cancelBooking')),
    ...overrides,
  }
}
