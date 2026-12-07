import type { ReactElement } from 'react'
import styles from './Pagination.module.css'

interface PaginationProps {
  page: number
  pageSize: number
  totalCount: number
  onPageChange: (page: number) => void
}

export function Pagination({ page, pageSize, totalCount, onPageChange }: PaginationProps): ReactElement {
  const totalPages = Math.max(1, Math.ceil(totalCount / pageSize))

  return (
    <nav aria-label="Paginación" className={styles.pagination}>
      <button
        type="button"
        disabled={page <= 1}
        onClick={() => {
          onPageChange(page - 1)
        }}
      >
        Anterior
      </button>
      <span>
        Página {page} de {totalPages} · {totalCount} {totalCount === 1 ? 'resultado' : 'resultados'}
      </span>
      <button
        type="button"
        disabled={page >= totalPages}
        onClick={() => {
          onPageChange(page + 1)
        }}
      >
        Siguiente
      </button>
    </nav>
  )
}
