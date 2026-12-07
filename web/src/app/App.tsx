import type { ReactElement } from 'react'
import { QueryClientProvider } from '@tanstack/react-query'
import { BrowserRouter } from 'react-router'
import { createApiAxios } from '../api/apiAxios'
import { BookingsApiClient } from '../api/BookingsApiClient'
import { BookingsClientProvider } from '../api/BookingsClientProvider'
import { AppRoutes } from './AppRoutes'
import { queryClient } from './queryClient'

// Composition root del frontal: aquí se crea el cliente real de la Api y se entrega por Context (decisión 148).
const bookingsClient = new BookingsApiClient(createApiAxios())

// Raíz de la app: cliente de la Api + caché de datos (TanStack Query) + navegación del lado del cliente (React Router).
export function App(): ReactElement {
  return (
    <BookingsClientProvider client={bookingsClient}>
      <QueryClientProvider client={queryClient}>
        <BrowserRouter>
          <AppRoutes />
        </BrowserRouter>
      </QueryClientProvider>
    </BookingsClientProvider>
  )
}
