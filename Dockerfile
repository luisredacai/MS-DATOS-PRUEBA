FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copias por proyecto para cachear el restore
COPY api/*.csproj api/
COPY domain/*.csproj domain/
COPY infrastructure/*.csproj infrastructure/
RUN dotnet restore api/api.csproj

# Copia del resto y publish
COPY . .
RUN dotnet publish api/api.csproj -c Release -o /out /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /out ./

# Usuario no-root y puerto 8080
RUN if id -u app >/dev/null 2>&1; then \
      echo "user app exists"; \
    else \
      adduser --disabled-password --gecos "" --uid 10001 app; \
    fi \
    && chown -R app:app /app
USER app

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENV DOTNET_ENVIRONMENT=Development
ENTRYPOINT ["dotnet", "api.dll"]
