import { ApiError } from './apiError'

// Códigos que genera el propio frontal (los demás vienen en el "code" del ProblemDetails de la Api).
export const ClientErrorCodes = {
  Network: 'network',
  InvalidResponse: 'response.invalid',
} as const

// Catálogo "code → mensaje" (§8.1: "mensaje por code"; decisión 133). El frontal decide sus textos;
// un código que no está aquí usa el "title" que mandó la Api (ya viene en castellano).
const messagesByCode: Readonly<Record<string, string>> = {
  'validation': 'Revisa los campos marcados.',
  'booking.invalid_resource': 'Revisa los campos marcados.',
  'booking.invalid_name': 'Revisa los campos marcados.',
  'booking.invalid_email': 'Revisa los campos marcados.',
  'booking.start_in_past': 'Revisa los campos marcados.',
  'booking.invalid_date_range': 'Revisa los campos marcados.',
  'booking.invalid_cancellation_reason': 'Revisa los campos marcados.',
  'booking.overlap': 'No se puede confirmar: el recurso ya tiene una reserva confirmada que se solapa con estas fechas.',
  'booking.invalid_transition': 'La reserva ya no admite este cambio de estado. Recarga para ver su estado actual.',
  'booking.concurrency_conflict': 'Otra persona modificó esta reserva al mismo tiempo. Recarga e inténtalo de nuevo.',
  'booking.not_found': 'La reserva no existe.',
  'booking.invalid_id': 'El identificador de la reserva no es válido.',
  'unexpected': 'Ha ocurrido un error inesperado en el servidor. Inténtalo de nuevo más tarde.',
  [ClientErrorCodes.Network]: 'No se pudo conectar con el servidor. Comprueba que la Api está en marcha.',
  [ClientErrorCodes.InvalidResponse]: 'La respuesta del servidor no tiene el formato esperado.',
}

const fallbackMessage = 'No se pudo completar la operación.'

// Mensaje legible para cualquier error que llegue a una vista.
export function messageFor(error: unknown): string {
  if (error instanceof ApiError) {
    return messagesByCode[error.code] ?? (error.message !== '' ? error.message : fallbackMessage)
  }
  return fallbackMessage
}
