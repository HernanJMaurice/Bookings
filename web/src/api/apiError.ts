export type FieldErrors = Readonly<Record<string, readonly string[]>>

export class ApiError extends Error {
  readonly status: number
  readonly code: string
  readonly fieldErrors: FieldErrors
  readonly correlationId: string | null

  constructor(status: number, code: string, message: string, fieldErrors: FieldErrors = {}, correlationId: string | null = null) {
    super(message)
    this.name = 'ApiError'
    this.status = status
    this.code = code
    this.fieldErrors = fieldErrors
    this.correlationId = correlationId
  }

  get isClientError(): boolean {
    return this.status >= 400 && this.status < 500
  }
}
