import { z } from 'zod'
import { bookingStatusSchema } from '../shared/BookingStatus'
import { isoDateTime } from '../shared/isoDateTime'

export const bookingDetailsSchema = z.object({
  id: z.string(),
  resourceId: z.string(),
  customerName: z.string(),
  customerEmail: z.string(),
  start: isoDateTime,
  end: isoDateTime,
  status: bookingStatusSchema,
  cancellationReason: z.string().nullable(),
  createdAt: isoDateTime,
  confirmedAt: isoDateTime.nullable(),
  cancelledAt: isoDateTime.nullable(),
})
export type BookingDetails = z.infer<typeof bookingDetailsSchema>
