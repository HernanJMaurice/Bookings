import type { BookingListQuery, BookingSortField, SortDirection } from '../../../model/bookings/GetList/BookingListQuery'
import { startOfLocalDayToIso, startOfNextLocalDayToIso } from '../../../utils/dates'

export const BookingListPageSize = 20

export interface BookingListFilters {
  resourceId: string
  fromDay: string
  toDay: string
  page: number
  sortField: BookingSortField
  sortDirection: SortDirection
}

export const defaultBookingListFilters: BookingListFilters = {
  resourceId: '',
  fromDay: '',
  toDay: '',
  page: 1,
  sortField: 'start',
  sortDirection: 'asc',
}

const sortFields: readonly BookingSortField[] = ['resourceId', 'status', 'start', 'end']
const dayPattern = /^\d{4}-\d{2}-\d{2}$/

export function filtersFromSearchParams(params: URLSearchParams): BookingListFilters {
  const page = Number(params.get('page'))
  const [field, direction] = (params.get('sort') ?? '').split(':')

  return {
    resourceId: params.get('resourceId') ?? '',
    fromDay: validDay(params.get('from')),
    toDay: validDay(params.get('to')),
    page: Number.isInteger(page) && page >= 1 ? page : 1,
    sortField: isSortField(field) ? field : defaultBookingListFilters.sortField,
    sortDirection: direction === 'desc' ? 'desc' : 'asc',
  }
}

export function filtersToSearchParams(filters: BookingListFilters): URLSearchParams {
  const params = new URLSearchParams()
  if (filters.resourceId !== '') params.set('resourceId', filters.resourceId)
  if (filters.fromDay !== '') params.set('from', filters.fromDay)
  if (filters.toDay !== '') params.set('to', filters.toDay)
  if (filters.page > 1) params.set('page', String(filters.page))
  if (filters.sortField !== defaultBookingListFilters.sortField || filters.sortDirection !== defaultBookingListFilters.sortDirection) {
    params.set('sort', `${filters.sortField}:${filters.sortDirection}`)
  }
  return params
}

export function toBookingListQuery(filters: BookingListFilters): BookingListQuery {
  const query: BookingListQuery = {
    page: filters.page,
    pageSize: BookingListPageSize,
    sortField: filters.sortField,
    sortDirection: filters.sortDirection,
  }
  if (filters.resourceId !== '') query.resourceId = filters.resourceId
  if (filters.fromDay !== '') query.from = startOfLocalDayToIso(filters.fromDay)
  if (filters.toDay !== '') query.to = startOfNextLocalDayToIso(filters.toDay)
  return query
}

function validDay(value: string | null): string {
  return value !== null && dayPattern.test(value) ? value : ''
}

function isSortField(value: string | undefined): value is BookingSortField {
  return sortFields.some((field) => field === value)
}
