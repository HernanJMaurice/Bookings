import axios, { type AxiosInstance } from 'axios'
import { z } from 'zod'
import { ApiError } from './apiError'
import { ClientErrorCodes } from './errorMessages'

// Instancia de axios para la Api de reservas (decisión 147):
export function createApiAxios(): AxiosInstance {
  const baseURL = import.meta.env.VITE_API_BASE_URL
  if (baseURL === undefined || baseURL === '') {
    throw new Error('Falta VITE_API_BASE_URL: la URL de la Api se configura por entorno (.env.development o argumento de build).')
  }

  const instance = axios.create({ baseURL, headers: { Accept: 'application/json' } })
  instance.interceptors.response.use((response) => response, (error: unknown) => Promise.reject(toApiError(error)))
  return instance
}

const CorrelationIdHeader = 'x-correlation-id'

// Forma de un ProblemDetails de la Api (RFC 7807 + "code", "errors" y "correlationId"). Todo opcional: se lee lo que venga.
const problemDetailsSchema = z.object({
  title: z.string().optional(),
  code: z.string().optional(),
  errors: z.record(z.string(), z.array(z.string())).optional(),
  correlationId: z.string().optional(),
})

function toApiError(error: unknown): Error {
  if (axios.isCancel(error)) {
    return error instanceof Error ? error : new Error('Petición cancelada')
  }
  if (!axios.isAxiosError<unknown>(error)) {
    return error instanceof Error ? error : new Error(String(error))
  }
  if (error.response === undefined) {
    return new ApiError(0, ClientErrorCodes.Network, '')
  }

  const { status, data, headers } = error.response
  const parsed = problemDetailsSchema.safeParse(data)
  const problem = parsed.success ? parsed.data : {}
  const header: unknown = headers[CorrelationIdHeader]
  const correlationId = typeof header === 'string' ? header : (problem.correlationId ?? null)
  const code = problem.code ?? (status >= 500 ? 'unexpected' : 'request.failed')

  return new ApiError(status, code, problem.title ?? '', problem.errors ?? {}, correlationId)
}
