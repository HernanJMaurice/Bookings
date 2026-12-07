/// <reference types="vite/client" />

// Variables de entorno tipadas (§8.1: URL base de la Api configurable por entorno; decisión 134).
interface ImportMetaEnv {
  readonly VITE_API_BASE_URL: string
}

interface ImportMeta {
  readonly env: ImportMetaEnv
}
