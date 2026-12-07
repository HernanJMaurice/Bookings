import { fireEvent, render, screen, waitFor } from '@testing-library/react'
import userEvent, { type UserEvent } from '@testing-library/user-event'
import { describe, expect, it, vi, type Mock } from 'vitest'
import { ApiError } from '../../../api/apiError'
import type { CreateBookingRequest } from '../../../model/bookings/Create/CreateBookingRequest'
import { isoToLocalDateTimeInput, localDateTimeToIso } from '../../../utils/dates'
import { BookingForm } from './BookingForm'

type SubmitMock = Mock<(request: CreateBookingRequest) => Promise<void>>

interface FormInput {
  resourceId: string
  customerName: string
  customerEmail: string
  start: string
  end: string
}

// Valor de <input type="datetime-local"> a "days" días de hoy, a la hora indicada (hora local).
function localInput(days: number, hour: number): string {
  const date = new Date()
  date.setDate(date.getDate() + days)
  date.setHours(hour, 0, 0, 0)
  return isoToLocalDateTimeInput(date.toISOString())
}

const validInput: FormInput = {
  resourceId: '  Room-A  ',
  customerName: 'Ana Pérez',
  customerEmail: 'ana@example.com',
  start: localInput(10, 10),
  end: localInput(10, 11),
}

function renderForm(onSubmit: SubmitMock = vi.fn<(request: CreateBookingRequest) => Promise<void>>().mockResolvedValue(undefined)): {
  onSubmit: SubmitMock
  user: UserEvent
} {
  render(<BookingForm onSubmit={onSubmit} />)
  return { onSubmit, user: userEvent.setup() }
}

async function fill(user: UserEvent, input: FormInput): Promise<void> {
  await user.type(screen.getByLabelText('Recurso'), input.resourceId)
  await user.type(screen.getByLabelText('Nombre del cliente'), input.customerName)
  await user.type(screen.getByLabelText('Email del cliente'), input.customerEmail)
  // jsdom no permite escribir en datetime-local tecla a tecla: se cambia el valor directamente.
  fireEvent.change(screen.getByLabelText('Inicio (hora local)'), { target: { value: input.start } })
  fireEvent.change(screen.getByLabelText('Fin (hora local)'), { target: { value: input.end } })
}

async function submit(user: UserEvent): Promise<void> {
  await user.click(screen.getByRole('button', { name: 'Crear reserva' }))
}

describe('BookingForm', () => {
  it('con todo vacío muestra un error junto a cada campo y no envía', async () => {
    const { onSubmit, user } = renderForm()

    await submit(user)

    expect(await screen.findByText('El recurso es obligatorio.')).toBeInTheDocument()
    expect(screen.getByLabelText('Recurso')).toHaveAccessibleDescription('El recurso es obligatorio.')
    expect(screen.getByLabelText('Nombre del cliente')).toHaveAccessibleDescription('El nombre es obligatorio.')
    expect(screen.getByLabelText('Email del cliente')).toHaveAccessibleDescription('El email es obligatorio.')
    expect(onSubmit).not.toHaveBeenCalled()
  })

  it('con datos válidos envía los valores recortados y las fechas en ISO con offset', async () => {
    const { onSubmit, user } = renderForm()

    await fill(user, validInput)
    await submit(user)

    await waitFor(() => {
      expect(onSubmit).toHaveBeenCalledWith({
        resourceId: 'Room-A',
        customerName: 'Ana Pérez',
        customerEmail: 'ana@example.com',
        start: localDateTimeToIso(validInput.start),
        end: localDateTimeToIso(validInput.end),
      })
    })
  })

  it('valida las fechas como el servidor: inicio en el pasado y fin anterior al inicio', async () => {
    const { onSubmit, user } = renderForm()

    await fill(user, { ...validInput, start: localInput(-1, 10), end: localInput(-1, 9) })
    await submit(user)

    expect(await screen.findByText('La fecha de inicio debe ser posterior a la fecha y hora actuales.')).toBeInTheDocument()
    expect(screen.getByLabelText('Fin (hora local)')).toHaveAccessibleDescription('La fecha de fin debe ser posterior a la fecha de inicio.')
    expect(onSubmit).not.toHaveBeenCalled()
  })

  it('valida el email con la misma regla que el dominio ("a@b" no es válido)', async () => {
    const { onSubmit, user } = renderForm()

    await fill(user, { ...validInput, customerEmail: 'a@b' })
    await submit(user)

    await waitFor(() => {
      expect(screen.getByLabelText('Email del cliente')).toHaveAccessibleDescription('El email no tiene un formato válido.')
    })
    expect(onSubmit).not.toHaveBeenCalled()
  })

  it('CA6: los errores por campo que devuelve la Api (400) se muestran junto a cada input', async () => {
    const serverError = new ApiError(400, 'validation', 'La petición tiene errores de validación', {
      start: ['La fecha de inicio debe ser posterior a la fecha y hora actuales'],
      customerEmail: ['El email es obligatorio, debe tener un formato válido y como máximo 254 caracteres'],
    })
    const { user } = renderForm(vi.fn<(request: CreateBookingRequest) => Promise<void>>().mockRejectedValue(serverError))

    await fill(user, validInput)
    await submit(user)

    await waitFor(() => {
      expect(screen.getByLabelText('Inicio (hora local)')).toHaveAccessibleDescription('La fecha de inicio debe ser posterior a la fecha y hora actuales')
    })
    expect(screen.getByLabelText('Email del cliente')).toHaveAccessibleDescription(
      'El email es obligatorio, debe tener un formato válido y como máximo 254 caracteres',
    )
    expect(screen.queryByRole('alert')).not.toBeInTheDocument()
  })

  it('un error que no es de un campo (sin conexión) se muestra arriba del formulario', async () => {
    const { user } = renderForm(vi.fn<(request: CreateBookingRequest) => Promise<void>>().mockRejectedValue(new ApiError(0, 'network', '')))

    await fill(user, validInput)
    await submit(user)

    expect(await screen.findByRole('alert')).toHaveTextContent('No se pudo conectar con el servidor.')
  })
})
