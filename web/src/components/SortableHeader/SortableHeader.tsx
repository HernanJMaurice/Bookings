import type { ReactElement } from 'react'
import styles from './SortableHeader.module.css'

type Direction = 'asc' | 'desc'

interface SortableHeaderProps<TField extends string> {
  label: string
  field: TField
  activeField: TField
  direction: Direction
  onSort: (field: TField) => void
}

export function SortableHeader<TField extends string>({ label, field, activeField, direction, onSort }: SortableHeaderProps<TField>): ReactElement {
  const isActive = field === activeField
  const ariaSort = isActive ? (direction === 'asc' ? 'ascending' : 'descending') : 'none'
  const arrow = isActive ? (direction === 'asc' ? '▲' : '▼') : ''

  return (
    <th scope="col" aria-sort={ariaSort}>
      <button
        type="button"
        className={styles.button}
        onClick={() => {
          onSort(field)
        }}
      >
        {label}
        <span aria-hidden="true" className={styles.arrow}>
          {arrow}
        </span>
      </button>
    </th>
  )
}
