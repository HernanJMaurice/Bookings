import { useState, type ReactElement, type SubmitEvent } from 'react'
import { errorIdFor } from '../../../components/FormField/errorIdFor'
import { FormField } from '../../../components/FormField/FormField'
import styles from './BookingFilters.module.css'

export interface BookingFilterValues {
  resourceId: string
  fromDay: string
  toDay: string
}

interface BookingFiltersProps {
  initial: BookingFilterValues
  onSearch: (values: BookingFilterValues) => void
  onClear: () => void
}

interface FilterErrors {
  resourceId?: string
  toDay?: string
}

const ResourceIdMaxLength = 25

export function BookingFilters({ initial, onSearch, onClear }: BookingFiltersProps): ReactElement {
  const [values, setValues] = useState<BookingFilterValues>(initial)
  const [errors, setErrors] = useState<FilterErrors>({})

  function submit(event: SubmitEvent<HTMLFormElement>): void {
    event.preventDefault()
    const resourceId = values.resourceId.trim()
    const nextErrors: FilterErrors = {}
    if (resourceId.length > ResourceIdMaxLength) {
      nextErrors.resourceId = `El recurso debe tener como máximo ${String(ResourceIdMaxLength)} caracteres.`
    }
    if (values.fromDay !== '' && values.toDay !== '' && values.fromDay > values.toDay) {
      nextErrors.toDay = "La fecha 'hasta' no puede ser anterior a 'desde'."
    }
    setErrors(nextErrors)
    if (nextErrors.resourceId === undefined && nextErrors.toDay === undefined) {
      onSearch({ ...values, resourceId })
    }
  }

  return (
    <form noValidate className={styles.filters} onSubmit={submit} aria-label="Filtros">
      <FormField id="filter-resource" label="Recurso" error={errors.resourceId}>
        <input
          id="filter-resource"
          type="text"
          value={values.resourceId}
          aria-invalid={errors.resourceId !== undefined}
          aria-describedby={errors.resourceId !== undefined ? errorIdFor('filter-resource') : undefined}
          onChange={(event) => {
            setValues({ ...values, resourceId: event.target.value })
          }}
        />
      </FormField>

      <FormField id="filter-from" label="Desde">
        <input
          id="filter-from"
          type="date"
          value={values.fromDay}
          onChange={(event) => {
            setValues({ ...values, fromDay: event.target.value })
          }}
        />
      </FormField>

      <FormField id="filter-to" label="Hasta" error={errors.toDay}>
        <input
          id="filter-to"
          type="date"
          value={values.toDay}
          aria-invalid={errors.toDay !== undefined}
          aria-describedby={errors.toDay !== undefined ? errorIdFor('filter-to') : undefined}
          onChange={(event) => {
            setValues({ ...values, toDay: event.target.value })
          }}
        />
      </FormField>

      <div className={styles.buttons}>
        <button type="submit" className={styles.primary}>
          Buscar
        </button>
        <button type="button" className={styles.secondary} onClick={onClear}>
          Limpiar
        </button>
      </div>
    </form>
  )
}
