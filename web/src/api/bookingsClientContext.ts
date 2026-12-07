import { createContext } from 'react'
import type { BookingsClient } from './BookingsClient'

export const BookingsClientContext = createContext<BookingsClient | null>(null)
