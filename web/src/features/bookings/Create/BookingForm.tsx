import { useState, type ReactElement } from 'react'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { ApiError } from '../../../api/apiError'
import { ErrorAlert } from '../../../components/ErrorAlert/ErrorAlert'
import { errorIdFor } from '../../../components/FormField/errorIdFor'
import { FormField } from '../../../components/FormField/FormField'
import type { CreateBookingRequest } from '../../../model/bookings/Create/CreateBookingRequest'
import { localDateTimeToIso } from '../../../utils/dates'
import { bookingFormSchema, type BookingFormValues } from './bookingFormSchema'
import styles from './BookingForm.module.css'

interface BookingFormProps {
  onSubmit: (request: CreateBookingRequest) => Promise<void>
}

const emptyValues: BookingFormValues = { resourceId: '', customerName: '', customerEmail: '', start: '', end: '' }
const formFields: readonly (keyof BookingFormValues)[] = ['resourceId', 'customerName', 'customerEmail', 'start', 'end']

export function BookingForm({ onSubmit }: BookingFormProps): ReactElement {
  const {
    register,
    handleSubmit,
    setError,
    formState: { errors, isSubmitting },
  } = useForm<BookingFormValues>({ resolver: zodResolver(bookingFormSchema), defaultValues: emptyValues })
  const [generalError, setGeneralError] = useState<unknown>(null)

  async function submit(values: BookingFormValues): Promise<void> {
    setGeneralError(null)
    try {
      await onSubmit({
        resourceId: values.resourceId,
        customerName: values.customerName,
        customerEmail: values.customerEmail,
        start: localDateTimeToIso(values.start),
        end: localDateTimeToIso(values.end),
      })
    } catch (error) {
      if (!showFieldErrors(error)) {
        setGeneralError(error)
      }
    }
  }

  function showFieldErrors(error: unknown): boolean {
    if (!(error instanceof ApiError)) {
      return false
    }
    let shown = false
    for (const [field, messages] of Object.entries(error.fieldErrors)) {
      if (isFormField(field)) {
        setError(field, { type: 'server', message: messages.join(' ') })
        shown = true
      }
    }
    return shown
  }

  return (
    <form
      noValidate
      className={styles.form}
      onSubmit={(event) => {
        void handleSubmit(submit)(event)
      }}
    >
      {generalError !== null && <ErrorAlert error={generalError} />}

      <FormField id="resourceId" label="Recurso" error={errors.resourceId?.message}>
        <input
          id="resourceId"
          type="text"
          aria-invalid={errors.resourceId !== undefined}
          aria-describedby={errors.resourceId !== undefined ? errorIdFor('resourceId') : undefined}
          {...register('resourceId')}
        />
      </FormField>

      <FormField id="customerName" label="Nombre del cliente" error={errors.customerName?.message}>
        <input
          id="customerName"
          type="text"
          aria-invalid={errors.customerName !== undefined}
          aria-describedby={errors.customerName !== undefined ? errorIdFor('customerName') : undefined}
          {...register('customerName')}
        />
      </FormField>

      <FormField id="customerEmail" label="Email del cliente" error={errors.customerEmail?.message}>
        <input
          id="customerEmail"
          type="email"
          aria-invalid={errors.customerEmail !== undefined}
          aria-describedby={errors.customerEmail !== undefined ? errorIdFor('customerEmail') : undefined}
          {...register('customerEmail')}
        />
      </FormField>

      <div className={styles.dates}>
        <FormField id="start" label="Inicio (hora local)" error={errors.start?.message}>
          <input
            id="start"
            type="datetime-local"
            aria-invalid={errors.start !== undefined}
            aria-describedby={errors.start !== undefined ? errorIdFor('start') : undefined}
            {...register('start')}
          />
        </FormField>

        <FormField id="end" label="Fin (hora local)" error={errors.end?.message}>
          <input
            id="end"
            type="datetime-local"
            aria-invalid={errors.end !== undefined}
            aria-describedby={errors.end !== undefined ? errorIdFor('end') : undefined}
            {...register('end')}
          />
        </FormField>
      </div>

      <div className={styles.actions}>
        <button type="submit" disabled={isSubmitting}>
          {isSubmitting ? 'Creando…' : 'Crear reserva'}
        </button>
      </div>
    </form>
  )
}

function isFormField(name: string): name is keyof BookingFormValues {
  return formFields.some((field) => field === name)
}
