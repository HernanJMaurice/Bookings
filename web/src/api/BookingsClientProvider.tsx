import type { ReactElement, ReactNode } from 'react'
import type { BookingsClient } from './BookingsClient'
import { BookingsClientContext } from './bookingsClientContext'

interface BookingsClientProviderProps {
  client: BookingsClient
  children: ReactNode
}

export function BookingsClientProvider({ client, children }: BookingsClientProviderProps): ReactElement {
  return <BookingsClientContext value={client}>{children}</BookingsClientContext>
}
