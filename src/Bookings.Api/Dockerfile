# Imagen de la Api en dos etapas (decisión 119).
# Se construye desde la raíz del repo: docker build -f src/Bookings.Api/Dockerfile .

# ── Etapa 1: compilar con el SDK de .NET 8 (comprueba el CA12 con el SDK 8) ──
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Primero solo los .csproj y el restore: Docker cachea esta capa y, si no cambian los paquetes, no vuelve a descargarlos.
COPY global.json ./
COPY src/Bookings.Domain/Bookings.Domain.csproj src/Bookings.Domain/
COPY src/Bookings.Contracts/Bookings.Contracts.csproj src/Bookings.Contracts/
COPY src/Bookings.Application/Bookings.Application.csproj src/Bookings.Application/
COPY src/Bookings.Infrastructure/Bookings.Infrastructure.csproj src/Bookings.Infrastructure/
COPY src/Bookings.Api/Bookings.Api.csproj src/Bookings.Api/
RUN dotnet restore src/Bookings.Api/Bookings.Api.csproj

# Después el código.
COPY src/Bookings.Domain/ src/Bookings.Domain/
COPY src/Bookings.Contracts/ src/Bookings.Contracts/
COPY src/Bookings.Application/ src/Bookings.Application/
COPY src/Bookings.Infrastructure/ src/Bookings.Infrastructure/
COPY src/Bookings.Api/ src/Bookings.Api/
RUN dotnet publish src/Bookings.Api/Bookings.Api.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

# ── Etapa 2: solo el runtime de ASP.NET Core (imagen chica, sin SDK ni código fuente) ──
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
# Sin root: el usuario "app" ya viene en las imágenes de .NET 8.
USER app
# .NET 8 escucha por defecto en el 8080 dentro del contenedor.
EXPOSE 8080
ENTRYPOINT ["dotnet", "Bookings.Api.dll"]
