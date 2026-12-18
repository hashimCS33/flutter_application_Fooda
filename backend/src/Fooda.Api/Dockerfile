# Build context is the repo root (see docker-compose.yml).
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

# Restore first so the layer is cached until a project file changes.
COPY src/Fooda.Api/Fooda.Api.csproj src/Fooda.Api/
COPY src/Fooda.Application/Fooda.Application.csproj src/Fooda.Application/
COPY src/Fooda.Domain/Fooda.Domain.csproj src/Fooda.Domain/
COPY src/Fooda.Infrastructure/Fooda.Infrastructure.csproj src/Fooda.Infrastructure/
RUN dotnet restore src/Fooda.Api/Fooda.Api.csproj

COPY src/ src/
RUN dotnet publish src/Fooda.Api/Fooda.Api.csproj -c Release --no-restore -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
# Uploads are written here; the app runs as a non-root user.
RUN mkdir -p wwwroot/storage && chown -R $APP_UID wwwroot/storage
ENV ASPNETCORE_HTTP_PORTS=8000
EXPOSE 8000
USER $APP_UID
ENTRYPOINT ["dotnet", "Fooda.Api.dll"]
