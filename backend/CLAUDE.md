# Fooda backend

ASP.NET Core 10 API, EF Core 10, PostgreSQL (Npgsql). It serves an existing Flutter app, so the
HTTP contract must not change. See `README.md` for setup.

## Layers
`Api → Infrastructure → Application → Domain`. No Npgsql types in Application or Domain.

## Commands (from the repo root)
```powershell
docker compose up -d --build                     # API + PostgreSQL (needs .env with POSTGRES_PASSWORD, JWT_SECRET)
docker compose up -d --wait postgres             # PostgreSQL only, for dotnet run
dotnet run --project src\Fooda.Api --launch-profile http
dotnet test
dotnet ef migrations add <Name> -p src\Fooda.Infrastructure -s src\Fooda.Api
```
The app applies migrations at startup. `docker compose down -v` erases the database and uploaded files.

## Docker
- The `api` service (`src/Fooda.Api/Dockerfile`, build context = repo root) listens on port 8000, so
  stop it (`docker compose stop api`) before `dotnet run`. It defaults to `ASPNETCORE_ENVIRONMENT=Development`
  (Swagger enabled) and uses `pull_policy: build` so Compose stays in sync with local source changes; set
  `ASPNETCORE_ENVIRONMENT=Production` to disable Swagger.
- Optional `ADMIN_EMAIL` / `ADMIN_PASSWORD` in `.env` (`Admin:Email` / `Admin:Password` for
  `dotnet run`) create the first admin at startup; see `README.md`.
- It reads `.env`, not user-secrets. Uploads persist in the `api-storage` volume, which copies the
  repo's `wwwroot/storage` only when first created; later seed images are not added to it.
- A new project reference needs its `.csproj` added to the Dockerfile's restore `COPY` lines.

## Database rules
- `DateTime` columns are `timestamp with time zone`: save UTC only (`DateTime.UtcNow`), never
  `DateTime.Now` or an unspecified kind. Do not enable `Npgsql.EnableLegacyTimestampBehavior`.
- `==` and `LIKE` are case-sensitive. Only `User.Email` is case-insensitive (collation
  `case_insensitive`, which does not support `LIKE`). For other text searches, lowercase both sides.
- Never put passwords or secrets in `appsettings.json`; use user-secrets or environment variables.

## Keeping docs current
A change to the database provider, packages, configuration keys, migration workflow or commands
updates `CLAUDE.md` and `README.md` in the same change.
