import { z } from 'zod'

// Fecha ISO 8601 que devuelve la Api (siempre con offset).
export const isoDateTime = z.string().refine((value) => !Number.isNaN(Date.parse(value)), 'Fecha ISO 8601 no válida')
