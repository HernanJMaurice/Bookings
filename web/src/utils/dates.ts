// Conversión de fechas entre lo que maneja el usuario (hora local) y lo que exige la Api (ISO 8601 con offset; §3).
// Toda conversión pasa por aquí: si se manda una fecha sin offset, la Api responde 400.
// Se envía en UTC ("Z" = +00:00): es ISO 8601 con offset y en la URL no hay "+" que codificar.

export function localDateTimeToIso(value: string): string {
  return toValidDate(new Date(value), value).toISOString()
}

export function startOfLocalDayToIso(day: string): string {
  return toValidDate(localMidnight(day, 0), day).toISOString()
}

export function startOfNextLocalDayToIso(day: string): string {
  return toValidDate(localMidnight(day, 1), day).toISOString()
}

export function formatLocalDateTime(iso: string): string {
  return dateTimeFormat.format(new Date(iso))
}

export function isoToLocalDateTimeInput(iso: string): string {
  const date = new Date(iso)
  return `${String(date.getFullYear())}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}T${pad(date.getHours())}:${pad(date.getMinutes())}`
}

const dateTimeFormat = new Intl.DateTimeFormat('es-ES', { dateStyle: 'medium', timeStyle: 'short' })

const dayPattern = /^(\d{4})-(\d{2})-(\d{2})$/

function localMidnight(day: string, addDays: number): Date {
  const match = dayPattern.exec(day)
  if (match === null) {
    return new Date(Number.NaN)
  }
  const [, year, month, date] = match
  return new Date(Number(year), Number(month) - 1, Number(date) + addDays)
}

function toValidDate(date: Date, original: string): Date {
  if (Number.isNaN(date.getTime())) {
    throw new RangeError(`Fecha no válida: "${original}"`)
  }
  return date
}

function pad(value: number): string {
  return String(value).padStart(2, '0')
}
