# Build (Alpine)
FROM mcr.microsoft.com/dotnet/sdk:9.0-alpine AS build
WORKDIR /src

# Cacheo de restore por proyectos
COPY api/*.csproj api/
COPY domain/*.csproj domain/
COPY infrastructure/*.csproj infrastructure/
RUN dotnet restore api/api.csproj

# Copia y publish (sin símbolos ni apphost)
COPY . .
RUN dotnet publish api/api.csproj -c Release -o /out \
  /p:UseAppHost=false \
  /p:DebugType=None \
  /p:DebugSymbols=false

# Runtime (Alpine)
FROM mcr.microsoft.com/dotnet/aspnet:9.0-alpine AS final
WORKDIR /app

# Copia con propietario por nombre (sin hardcodear UID)
COPY --chown=app:app --from=build /out ./

# Ejecutar como usuario no root por nombre
USER app

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENV DOTNET_ENVIRONMENT=Development
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false
ENTRYPOINT ["dotnet", "api.dll"]
