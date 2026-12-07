# Imagen del frontal en dos etapas (decisión 154): Node compila la SPA y nginx sirve los archivos estáticos.
# Se construye desde la carpeta web: docker build web

# ── Etapa 1: compilar con Node LTS ──
FROM node:24-alpine AS build
WORKDIR /app

# Primero solo las dependencias: Docker cachea esta capa mientras package-lock.json no cambie.
COPY package.json package-lock.json ./
RUN npm ci

COPY . .
# §8.1: URL de la Api por entorno. Vite la incrusta al compilar (decisión 134), por eso es un argumento de build.
ARG VITE_API_BASE_URL=http://localhost:5192
ENV VITE_API_BASE_URL=$VITE_API_BASE_URL
RUN npm run build

# ── Etapa 2: nginx con lo compilado (sin Node ni código fuente) ──
FROM nginx:alpine AS final
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist /usr/share/nginx/html
EXPOSE 80
