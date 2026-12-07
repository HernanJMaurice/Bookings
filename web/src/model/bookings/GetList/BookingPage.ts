import { z } from 'zod'
import { bookingListItemSchema } from './BookingListItem'

export const bookingPageSchema = z.object({
  items: z.array(bookingListItemSchema),
  page: z.number().int(),
  pageSize: z.number().int(),
  totalCount: z.number().int(),
})
export type BookingPage = z.infer<typeof bookingPageSchema>
