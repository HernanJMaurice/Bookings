import type { ReactElement } from 'react'
import { Link, NavLink, Outlet } from 'react-router'
import styles from './Layout.module.css'

// Marco común de todas las vistas: cabecera con navegación y el contenido de la ruta actual (<Outlet />).
export function Layout(): ReactElement {
  return (
    <div className={styles.layout}>
      <header className={styles.header}>
        <Link to="/bookings" className={styles.brand}>
          Reservas
        </Link>
        <nav className={styles.nav}>
          <NavLink to="/bookings" end>
            Listado
          </NavLink>
          <NavLink to="/bookings/new">Nueva reserva</NavLink>
        </nav>
      </header>
      <main className={styles.main}>
        <Outlet />
      </main>
    </div>
  )
}
