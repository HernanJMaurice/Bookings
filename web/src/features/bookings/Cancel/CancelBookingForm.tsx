import { useState, type ReactElement } from 'react'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { ApiError } from '../../../api/apiError'
import { ErrorAlert } from '../../../components/ErrorAlert/ErrorAlert'
import { errorIdFor } from '../../../components/FormField/errorIdFor'
import { FormField } from '../../../components/FormField/FormField'
import type { CancelBookingRequest } from '../../../model/bookings/Cancel/CancelBookingRequest'
import { useCancelBookingMutation } from '../../../queries/bookings'
import { cancelBookingFormSchema, type CancelBookingFormValues } from './cancelBookingFormSchema'
import styles from './CancelBookingForm.module.css'

interface CancelBookingFormProps {
  bookingId: string
}

export function CancelBookingForm({ bookingId }: CancelBookingFormProps): ReactElement {
  const cancelBooking = useCancelBookingMutation(bookingId)
  const [isOpen, setIsOpen] = useState(false)
  const [generalError, setGeneralError] = useState<unknown>(null)
  const {
    register,
    handleSubmit,
    setError,
    reset,
    formState: { errors, isSubmitting },
  } = useForm<CancelBookingFormValues>({ resolver: zodResolver(cancelBookingFormSchema), defaultValues: { reason: '' } })

  async function submit(values: CancelBookingFormValues): Promise<void> {
    setGeneralError(null)
    const request: CancelBookingRequest = values.reason === '' ? {} : { reason: values.reason }
    try {
      await cancelBooking.mutateAsync(request)
      setIsOpen(false)
    } catch (error) {
      const reasonErrors = error instanceof ApiError ? error.fieldErrors.reason : undefined
      if (reasonErrors !== undefined) {
        setError('reason', { type: 'server', message: reasonErrors.join(' ') })
      } else {
        setGeneralError(error)
      }
    }
  }

  function close(): void {
    reset()
    setGeneralError(null)
    setIsOpen(false)
  }

  if (!isOpen) {
    return (
      <div>
        <button
          type="button"
          className={styles.danger}
          onClick={() => {
            setIsOpen(true)
          }}
        >
          Cancelar reserva
        </button>
      </div>
    )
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

      <FormField id="reason" label="Motivo de la cancelación (opcional)" error={errors.reason?.message}>
        <textarea
          id="reason"
          rows={3}
          aria-invalid={errors.reason !== undefined}
          aria-describedby={errors.reason !== undefined ? errorIdFor('reason') : undefined}
          {...register('reason')}
        />
      </FormField>

      <div className={styles.buttons}>
        <button type="submit" className={styles.danger} disabled={isSubmitting}>
          {isSubmitting ? 'Cancelando…' : 'Confirmar cancelación'}
        </button>
        <button type="button" className={styles.secondary} disabled={isSubmitting} onClick={close}>
          Volver
        </button>
      </div>
    </form>
  )
}
