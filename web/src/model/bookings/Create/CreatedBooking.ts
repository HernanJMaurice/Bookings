import { z } from 'zod'

export const createdBookingSchema = z.object({ id: z.string() })
export type CreatedBooking = z.infer<typeof createdBookingSchema>
