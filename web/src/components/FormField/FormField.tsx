import type { ReactElement } from 'react'
import { errorIdFor } from './errorIdFor'
import styles from './FormField.module.css'

interface FormFieldProps {
  id: string
  label: string
  error?: string | undefined
  children: ReactElement
}

export function FormField({ id, label, error, children }: FormFieldProps): ReactElement {
  return (
    <div className={styles.field}>
      <label htmlFor={id} className={styles.label}>
        {label}
      </label>
      {children}
      {error !== undefined && (
        <p id={errorIdFor(id)} className={styles.error}>
          {error}
        </p>
      )}
    </div>
  )
}
