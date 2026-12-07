import { z } from 'zod'

// Equivalente al servidor: motivo opcional, como máximo 250 caracteres tras recortar espacios (Booking.CancellationReasonMaxLength).
export const CancellationReasonMaxLength = 250

export const cancelBookingFormSchema = z.object({
  reason: z
    .string()
    .trim()
    .max(CancellationReasonMaxLength, `El motivo de cancelación debe tener como máximo ${String(CancellationReasonMaxLength)} caracteres.`),
})

export type CancelBookingFormValues = z.infer<typeof cancelBookingFormSchema>
