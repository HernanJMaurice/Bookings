import type { ReactElement } from 'react'
import { render, type RenderResult } from '@testing-library/react'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { MemoryRouter, Route, Routes } from 'react-router'
import type { BookingsClient } from '../api/BookingsClient'
import { BookingsClientProvider } from '../api/BookingsClientProvider'

interface RouteOptions {
  path: string
  url: string
}

// Monta una página como en la app (cliente de la Api, caché y router), pero con un cliente falso
// y una caché nueva por test, sin reintentos (un fallo se ve enseguida).
export function renderPage(page: ReactElement, client: BookingsClient, route: RouteOptions): RenderResult {
  const queryClient = new QueryClient({ defaultOptions: { queries: { retry: false }, mutations: { retry: false } } })

  return render(
    <BookingsClientProvider client={client}>
      <QueryClientProvider client={queryClient}>
        <MemoryRouter initialEntries={[route.url]}>
          <Routes>
            <Route path={route.path} element={page} />
          </Routes>
        </MemoryRouter>
      </QueryClientProvider>
    </BookingsClientProvider>,
  )
}
