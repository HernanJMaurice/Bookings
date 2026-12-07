import { ApiError } from './apiError'

// Códigos que genera el propio frontal (los demás vienen en el "code" del ProblemDetails de la Api).
export const ClientErrorCodes = {
  Network: 'network',
  InvalidResponse: 'response.invalid',
} as const

// Catálogo "code → mensaje" (§8.1: "mensaje por code"; decisión 133). El frontal decide sus textos;
// un código que no está aquí usa el "title" que mandó la Api (ya viene en castellano).
const messagesByCode: Readonly<Record<string, string>> = {
  'validation': 'Hay campos con datos no válidos.',
  'booking.invalid_resource': 'Hay campos con datos no válidos.',
  'booking.invalid_name': 'Hay campos con datos no válidos.',
  'booking.invalid_email': 'Hay campos con datos no válidos.',
  'booking.start_in_past': 'Hay campos con datos no válidos.',
  'booking.invalid_date_range': 'Hay campos con datos no válidos.',
  'booking.invalid_cancellation_reason': 'Hay campos con datos no válidos.',
  'booking.overlap': 'No se puede confirmar: el recurso ya tiene una reserva confirmada que se solapa con estas fechas.',
  'booking.invalid_transition': 'La reserva ya no admite este cambio de estado. Es posible que su estado haya cambiado; conviene recargar la página.',
  'booking.concurrency_conflict': 'La reserva se modificó al mismo tiempo desde otra operación. Es necesario recargarla antes de volver a intentarlo.',
  'booking.not_found': 'La reserva no existe.',
  'booking.invalid_id': 'El identificador de la reserva no es válido.',
  'unexpected': 'Ocurrió un error inesperado en el servidor. Se puede volver a intentar más tarde.',
  [ClientErrorCodes.Network]: 'No se pudo conectar con el servidor. Es posible que la Api no esté en marcha.',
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
