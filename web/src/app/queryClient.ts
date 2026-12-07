import { QueryClient } from '@tanstack/react-query'
import { ApiError } from '../api/apiError'

export const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      refetchOnWindowFocus: false,
      retry: (failureCount, error) => !(error instanceof ApiError && error.isClientError) && failureCount < 1,
    },
  },
})
