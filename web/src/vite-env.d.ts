/// <reference types="vite/client" />

// Variables de entorno tipadas (§8.1: URL base de la Api configurable por entorno; decisión 134).
// "| undefined" porque puede faltar en el entorno: el cliente HTTP lo comprueba y avisa con un error claro.
interface ImportMetaEnv {
  readonly VITE_API_BASE_URL: string | undefined
}

interface ImportMeta {
  readonly env: ImportMetaEnv
}
