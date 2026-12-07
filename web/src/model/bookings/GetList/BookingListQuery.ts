export type BookingSortField = 'resourceId' | 'status' | 'start' | 'end'
export type SortDirection = 'asc' | 'desc'

export interface BookingListQuery {
  resourceId?: string
  from?: string
  to?: string
  page: number
  pageSize: number
  sortField: BookingSortField
  sortDirection: SortDirection
}
