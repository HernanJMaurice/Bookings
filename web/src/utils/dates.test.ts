import { describe, expect, it } from 'vitest'
import { localDateTimeToIso, startOfLocalDayToIso, startOfNextLocalDayToIso, isoToLocalDateTimeInput } from './dates'

// Los esperados se calculan con new Date(año, mes, día…), que usa la zona del equipo: los tests valen en cualquier zona horaria.
describe('dates', () => {
  it('convierte la hora local del input a ISO en UTC (con offset "Z")', () => {
    expect(localDateTimeToIso('2026-12-20T10:00')).toBe(new Date(2026, 11, 20, 10, 0).toISOString())
    expect(localDateTimeToIso('2026-12-20T10:00')).toMatch(/Z$/)
  })

  it('"desde" es las 00:00 locales del día', () => {
    expect(startOfLocalDayToIso('2026-12-20')).toBe(new Date(2026, 11, 20).toISOString())
  })

  it('"hasta" es las 00:00 locales del día siguiente, también a fin de mes y de año', () => {
    expect(startOfNextLocalDayToIso('2026-12-20')).toBe(new Date(2026, 11, 21).toISOString())
    expect(startOfNextLocalDayToIso('2026-12-31')).toBe(new Date(2027, 0, 1).toISOString())
  })

  it('vuelve de ISO a valor de input en hora local', () => {
    expect(isoToLocalDateTimeInput(new Date(2026, 11, 20, 9, 5).toISOString())).toBe('2026-12-20T09:05')
  })

  it('rechaza fechas no válidas', () => {
    expect(() => startOfLocalDayToIso('20/12/2026')).toThrow(RangeError)
    expect(() => localDateTimeToIso('no-es-fecha')).toThrow(RangeError)
  })
})
