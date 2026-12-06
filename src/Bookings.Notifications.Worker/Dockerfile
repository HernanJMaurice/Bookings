# Imagen del Worker en dos etapas (decisión 119).
# Se construye desde la raíz del repo: docker build -f src/Bookings.Notifications.Worker/Dockerfile .

# ── Etapa 1: compilar con el SDK de .NET 8 ──
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# §4: el Worker solo depende de Contracts.
COPY global.json ./
COPY src/Bookings.Contracts/Bookings.Contracts.csproj src/Bookings.Contracts/
COPY src/Bookings.Notifications.Worker/Bookings.Notifications.Worker.csproj src/Bookings.Notifications.Worker/
RUN dotnet restore src/Bookings.Notifications.Worker/Bookings.Notifications.Worker.csproj

COPY src/Bookings.Contracts/ src/Bookings.Contracts/
COPY src/Bookings.Notifications.Worker/ src/Bookings.Notifications.Worker/
RUN dotnet publish src/Bookings.Notifications.Worker/Bookings.Notifications.Worker.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

# ── Etapa 2: runtime de .NET (sin ASP.NET: el Worker no expone HTTP) ──
FROM mcr.microsoft.com/dotnet/runtime:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
USER app
ENTRYPOINT ["dotnet", "Bookings.Notifications.Worker.dll"]
