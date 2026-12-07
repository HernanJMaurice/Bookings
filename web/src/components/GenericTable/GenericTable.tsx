import type { KeyboardEvent, ReactElement, ReactNode } from 'react'
import styles from './GenericTable.module.css'

export interface GenericTableProps<T> {
  items: T[]
  header: ReactNode
  renderRow: (item: T) => ReactNode
  onRowClick?: (item: T) => void
  getRowKey: (item: T) => string
  emptyText?: string
  loading?: boolean
}

export function GenericTable<T>({
  items,
  header,
  renderRow,
  onRowClick,
  getRowKey,
  emptyText = 'Sin datos',
  loading = false,
}: GenericTableProps<T>): ReactElement {
  const isInteractive = onRowClick !== undefined
  const showStatus = loading || items.length === 0

  function activate(item: T): void {
    onRowClick?.(item)
  }

  function handleKeyDown(event: KeyboardEvent<HTMLTableRowElement>, item: T): void {
    if (event.key === 'Enter' || event.key === ' ') {
      event.preventDefault()
      activate(item)
    }
  }

  return (
    <div className={styles.wrapper}>
      <table className={styles.table} aria-busy={loading}>
        <thead>
          <tr>{header}</tr>
        </thead>
        {!showStatus && (
          <tbody>
            {items.map((item) => (
              <tr
                key={getRowKey(item)}
                className={isInteractive ? styles.interactive : undefined}
                tabIndex={isInteractive ? 0 : undefined}
                onClick={
                  isInteractive
                    ? () => {
                        activate(item)
                      }
                    : undefined
                }
                onKeyDown={
                  isInteractive
                    ? (event) => {
                        handleKeyDown(event, item)
                      }
                    : undefined
                }
              >
                {renderRow(item)}
              </tr>
            ))}
          </tbody>
        )}
      </table>
      {showStatus && (
        <p role="status" className={styles.status}>
          {loading ? 'Cargando…' : emptyText}
        </p>
      )}
    </div>
  )
}
