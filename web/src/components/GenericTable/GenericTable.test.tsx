import type { ReactNode } from 'react'
import { render, screen, within } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it, vi } from 'vitest'
import { GenericTable } from './GenericTable'

// Datos inventados, sin nada de reservas: si se puede testear así, la tabla no depende del dominio (§8.2.1).
interface Fruit {
  id: string
  name: string
  color: string
}

const fruits: Fruit[] = [
  { id: 'f1', name: 'Manzana', color: 'Roja' },
  { id: 'f2', name: 'Banana', color: 'Amarilla' },
]

const header = (
  <>
    <th>Fruta</th>
    <th>Color</th>
  </>
)

function renderRow(fruit: Fruit): ReactNode {
  return (
    <>
      <td>{fruit.name}</td>
      <td>{fruit.color}</td>
    </>
  )
}

function getRowKey(fruit: Fruit): string {
  return fruit.id
}

function bodyRows(): HTMLElement[] {
  return screen.getAllByRole('row').slice(1)
}

describe('GenericTable', () => {
  it('dibuja la cabecera y una fila por item (CA7)', () => {
    render(<GenericTable items={fruits} header={header} renderRow={renderRow} getRowKey={getRowKey} />)

    expect(screen.getByRole('columnheader', { name: 'Fruta' })).toBeInTheDocument()
    expect(screen.getByRole('columnheader', { name: 'Color' })).toBeInTheDocument()
    expect(bodyRows()).toHaveLength(2)
    expect(within(bodyRows()[0] ?? document.body).getByText('Manzana')).toBeInTheDocument()
    expect(within(bodyRows()[1] ?? document.body).getByText('Amarilla')).toBeInTheDocument()
  })

  it('sin items muestra el texto vacío: "Sin datos" por defecto o el que se le pase (CA7)', () => {
    const { rerender } = render(<GenericTable items={[]} header={header} renderRow={renderRow} getRowKey={getRowKey} />)

    expect(screen.getByRole('status')).toHaveTextContent('Sin datos')
    expect(screen.getByRole('columnheader', { name: 'Fruta' })).toBeInTheDocument()

    rerender(<GenericTable items={[]} header={header} renderRow={renderRow} getRowKey={getRowKey} emptyText="No hay frutas" />)

    expect(screen.getByRole('status')).toHaveTextContent('No hay frutas')
  })

  it('click en una fila emite su item (CA7)', async () => {
    const onRowClick = vi.fn<(fruit: Fruit) => void>()
    render(<GenericTable items={fruits} header={header} renderRow={renderRow} getRowKey={getRowKey} onRowClick={onRowClick} />)

    await userEvent.click(screen.getByText('Banana'))

    expect(onRowClick).toHaveBeenCalledTimes(1)
    expect(onRowClick).toHaveBeenCalledWith(fruits[1])
  })

  it('con el teclado: Tab llega a la fila y Enter (o espacio) emite su item (CA7)', async () => {
    const onRowClick = vi.fn<(fruit: Fruit) => void>()
    const user = userEvent.setup()
    render(<GenericTable items={fruits} header={header} renderRow={renderRow} getRowKey={getRowKey} onRowClick={onRowClick} />)

    await user.tab()
    expect(bodyRows()[0]).toHaveFocus()
    await user.keyboard('{Enter}')
    expect(onRowClick).toHaveBeenLastCalledWith(fruits[0])

    await user.tab()
    await user.keyboard(' ')
    expect(onRowClick).toHaveBeenLastCalledWith(fruits[1])
    expect(onRowClick).toHaveBeenCalledTimes(2)
  })

  it('cargando muestra "Cargando…" y no dibuja filas', () => {
    render(<GenericTable items={fruits} header={header} renderRow={renderRow} getRowKey={getRowKey} loading />)

    expect(screen.getByRole('status')).toHaveTextContent('Cargando…')
    expect(bodyRows()).toHaveLength(0)
    expect(screen.getByRole('table')).toHaveAttribute('aria-busy', 'true')
  })

  it('sin onRowClick las filas no son enfocables ni clickeables', () => {
    render(<GenericTable items={fruits} header={header} renderRow={renderRow} getRowKey={getRowKey} />)

    for (const row of bodyRows()) {
      expect(row).not.toHaveAttribute('tabindex')
    }
  })
})
