import type { ReactElement } from 'react'
import { Link, useNavigate, useSearchParams } from 'react-router'
import { ErrorAlert } from '../../../components/ErrorAlert/ErrorAlert'
import { GenericTable } from '../../../components/GenericTable/GenericTable'
import { Pagination } from '../../../components/Pagination/Pagination'
import { SortableHeader } from '../../../components/SortableHeader/SortableHeader'
import type { BookingSortField } from '../../../model/bookings/GetList/BookingListQuery'
import type { BookingListItem } from '../../../model/bookings/GetList/BookingListItem'
import { useBookingsQuery } from '../../../queries/bookings'
import { formatLocalDateTime } from '../../../utils/dates'
import { StatusBadge } from '../shared/StatusBadge'
import { BookingFilters } from './BookingFilters'
import {
  defaultBookingListFilters,
  filtersFromSearchParams,
  filtersToSearchParams,
  toBookingListQuery,
  type BookingListFilters,
} from './bookingListSearchParams'
import styles from './BookingsListPage.module.css'

export function BookingsListPage(): ReactElement {
  const [searchParams, setSearchParams] = useSearchParams()
  const navigate = useNavigate()
  const filters = filtersFromSearchParams(searchParams)
  const bookings = useBookingsQuery(toBookingListQuery(filters))

  function update(next: BookingListFilters): void {
    setSearchParams(filtersToSearchParams(next))
  }

  function sortBy(field: BookingSortField): void {
    const direction = filters.sortField === field && filters.sortDirection === 'asc' ? 'desc' : 'asc'
    update({ ...filters, sortField: field, sortDirection: direction, page: 1 })
  }

  const header = (
    <>
      <SortableHeader label="Recurso" field="resourceId" activeField={filters.sortField} direction={filters.sortDirection} onSort={sortBy} />
      <th scope="col">Cliente</th>
      <SortableHeader label="Inicio" field="start" activeField={filters.sortField} direction={filters.sortDirection} onSort={sortBy} />
      <SortableHeader label="Fin" field="end" activeField={filters.sortField} direction={filters.sortDirection} onSort={sortBy} />
      <SortableHeader label="Estado" field="status" activeField={filters.sortField} direction={filters.sortDirection} onSort={sortBy} />
    </>
  )

  function renderRow(booking: BookingListItem): ReactElement {
    return (
      <>
        <td>{booking.resourceId}</td>
        <td>{booking.customerName}</td>
        <td>{formatLocalDateTime(booking.start)}</td>
        <td>{formatLocalDateTime(booking.end)}</td>
        <td>
          <StatusBadge status={booking.status} />
        </td>
      </>
    )
  }

  return (
    <section>
      <div className={styles.title}>
        <h1>Reservas</h1>
        <Link to="/bookings/new">Nueva reserva</Link>
      </div>

      <BookingFilters
        key={`${filters.resourceId}|${filters.fromDay}|${filters.toDay}`}
        initial={{ resourceId: filters.resourceId, fromDay: filters.fromDay, toDay: filters.toDay }}
        onSearch={(values) => {
          update({ ...filters, ...values, page: 1 })
        }}
        onClear={() => {
          update({ ...defaultBookingListFilters, sortField: filters.sortField, sortDirection: filters.sortDirection })
        }}
      />

      {bookings.isError ? (
        <ErrorAlert error={bookings.error} />
      ) : (
        <>
          <GenericTable
            items={bookings.data?.items ?? []}
            header={header}
            renderRow={renderRow}
            getRowKey={(booking) => booking.id}
            onRowClick={(booking) => {
              void navigate(`/bookings/${booking.id}`)
            }}
            emptyText="No hay reservas con estos filtros."
            loading={bookings.isPending}
          />
          {bookings.data !== undefined && (
            <Pagination
              page={bookings.data.page}
              pageSize={bookings.data.pageSize}
              totalCount={bookings.data.totalCount}
              onPageChange={(page) => {
                update({ ...filters, page })
              }}
            />
          )}
        </>
      )}
    </section>
  )
}
