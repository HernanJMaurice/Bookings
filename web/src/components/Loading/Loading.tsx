import type { ReactElement } from 'react'
import styles from './Loading.module.css'

interface LoadingProps {
  text?: string
}

// Estado de carga de una vista (§8.1). role="status": los lectores de pantalla lo anuncian.
export function Loading({ text = 'Cargando…' }: LoadingProps): ReactElement {
  return (
    <p role="status" className={styles.loading}>
      {text}
    </p>
  )
}
