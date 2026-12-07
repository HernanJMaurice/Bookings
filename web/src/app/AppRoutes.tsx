import type { ReactElement } from 'react'
import { Navigate, Route, Routes } from 'react-router'
import { BookingsListPage } from '../features/bookings/GetList/BookingsListPage'
import { BookingDetailsPage } from '../features/bookings/GetById/BookingDetailsPage'
import { NewBookingPage } from '../features/bookings/Create/NewBookingPage'
import { Layout } from './Layout'
import { NotFoundPage } from './NotFoundPage'

// Las tres rutas del §8.1 (decisión 126: cada una es una página dentro del mismo Layout).
export function AppRoutes(): ReactElement {
  return (
    <Routes>
      <Route element={<Layout />}>
        <Route index element={<Navigate to="/bookings" replace />} />
        <Route path="bookings" element={<BookingsListPage />} />
        <Route path="bookings/new" element={<NewBookingPage />} />
        <Route path="bookings/:id" element={<BookingDetailsPage />} />
        <Route path="*" element={<NotFoundPage />} />
      </Route>
    </Routes>
  )
}
