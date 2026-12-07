import { z } from 'zod'

export const BookingFormLimits = {
  resourceId: 25, // ResourceId.MaxLength
  customerName: 100, // Name.MaxLength
  customerEmail: 254, // Email.MaxLength
} as const

const emailPattern = /^[^@\s]+@[^@\s.]+(\.[^@\s.]+)+$/

export const bookingFormSchema = z
  .object({
    resourceId: z
      .string()
      .trim()
      .min(1, 'El recurso es obligatorio.')
      .max(BookingFormLimits.resourceId, `El recurso debe tener como máximo ${String(BookingFormLimits.resourceId)} caracteres.`),
    customerName: z
      .string()
      .trim()
      .min(1, 'El nombre es obligatorio.')
      .max(BookingFormLimits.customerName, `El nombre debe tener como máximo ${String(BookingFormLimits.customerName)} caracteres.`),
    customerEmail: z
      .string()
      .trim()
      .min(1, 'El email es obligatorio.')
      .max(BookingFormLimits.customerEmail, `El email debe tener como máximo ${String(BookingFormLimits.customerEmail)} caracteres.`)
      .regex(emailPattern, 'El email no tiene un formato válido.'),
    start: z.string().min(1, 'La fecha de inicio es obligatoria.'),
    end: z.string().min(1, 'La fecha de fin es obligatoria.'),
  })
  .superRefine((values, context) => {
    const start = new Date(values.start).getTime()
    const end = new Date(values.end).getTime()

    if (!Number.isNaN(start) && start <= Date.now()) {
      context.addIssue({ code: 'custom', path: ['start'], message: 'La fecha de inicio debe ser posterior a la fecha y hora actuales.' })
    }
    if (!Number.isNaN(start) && !Number.isNaN(end) && end <= start) {
      context.addIssue({ code: 'custom', path: ['end'], message: 'La fecha de fin debe ser posterior a la fecha de inicio.' })
    }
  })

export type BookingFormValues = z.infer<typeof bookingFormSchema>
