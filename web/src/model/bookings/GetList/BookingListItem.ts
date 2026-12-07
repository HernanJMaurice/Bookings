import { z } from 'zod'
import { bookingStatusSchema } from '../shared/BookingStatus'
import { isoDateTime } from '../shared/isoDateTime'

export const bookingListItemSchema = z.object({
  id: z.string(),
  resourceId: z.string(),
  customerName: z.string(),
  start: isoDateTime,
  end: isoDateTime,
  status: bookingStatusSchema,
})
export type BookingListItem = z.infer<typeof bookingListItemSchema>
