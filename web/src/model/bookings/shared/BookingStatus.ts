import { z } from 'zod'

export const bookingStatusSchema = z.enum(['Pending', 'Confirmed', 'Cancelled'])
export type BookingStatus = z.infer<typeof bookingStatusSchema>
