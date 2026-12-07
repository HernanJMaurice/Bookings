import { useContext } from 'react'
import type { BookingsClient } from './BookingsClient'
import { BookingsClientContext } from './bookingsClientContext'

export function useBookingsClient(): BookingsClient {
  const client = useContext(BookingsClientContext)
  if (client === null) {
    throw new Error('useBookingsClient necesita un <BookingsClientProvider> más arriba en el árbol de componentes.')
  }
  return client
}
