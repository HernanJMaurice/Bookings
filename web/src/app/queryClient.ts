import { QueryClient } from '@tanstack/react-query'

// Caché de TanStack Query para toda la app (decisión 132).
// Sin recargas al volver a la pestaña: los datos se refrescan al invalidar tras crear, confirmar o cancelar.
// (En el paso 2 se ajusta "retry" para no reintentar los 4xx, que no se arreglan reintentando.)
export const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      refetchOnWindowFocus: false,
      retry: 1,
    },
  },
})
