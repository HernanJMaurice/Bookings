import type { ReactElement } from 'react'
import { ApiError } from '../../api/apiError'
import { messageFor } from '../../api/errorMessages'
import styles from './ErrorAlert.module.css'

interface ErrorAlertProps {
  error: unknown
}

export function ErrorAlert({ error }: ErrorAlertProps): ReactElement {
  const correlationId = error instanceof ApiError ? error.correlationId : null

  return (
    <div role="alert" className={styles.alert}>
      <p className={styles.message}>{messageFor(error)}</p>
      {correlationId !== null && <p className={styles.correlation}>Referencia: {correlationId}</p>}
    </div>
  )
}
