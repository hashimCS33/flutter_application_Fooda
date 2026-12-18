# Fooda API

ASP.NET Core 10 Web API built with Clean Architecture (Domain / Application / Infrastructure / Api),
re-implementing the original Laravel "sonic" backend with the **exact same HTTP contract** (routes,
request/response JSON shapes, status codes, and messages) so the existing Flutter app
(`flutter_application_hungray`) keeps working without any client-side changes. Only the backend
technology stack changed: PHP/Laravel/MySQL → C#/ASP.NET Core/PostgreSQL.

## Architecture

```
Fooda.slnx
├── src/
│   ├── Fooda.Domain          # Entities, enums, domain exceptions/invariants. No dependencies.
│   ├── Fooda.Application     # CQRS (MediatR) commands/queries, validators (FluentValidation),
│   │                         # DTOs, and ports (interfaces) consumed by Infrastructure/Api.
│   ├── Fooda.Infrastructure  # EF Core (PostgreSQL) persistence, JWT auth, password hashing,
│   │                         # local file storage — implements the Application-layer ports.
│   └── Fooda.Api             # ASP.NET Core Web API: controllers, middleware, composition root.
└── tests/
    ├── Fooda.Domain.Tests
    └── Fooda.Application.Tests
```

Dependency rule: `Api → Infrastructure → Application → Domain` (Domain has no outward dependencies).

## Prerequisites

- .NET SDK 10.0+
- Docker (for the PostgreSQL in `docker-compose.yml`), or any reachable PostgreSQL 17 server with ICU
- `dotnet-ef` global tool: `dotnet tool install --global dotnet-ef`

## Configuration

See `src/Fooda.Api/appsettings.json`:

- `ConnectionStrings:DefaultConnection` — PostgreSQL connection string. `appsettings.json` holds it
  without a password; supply the full string through user-secrets or the
  `ConnectionStrings__DefaultConnection` environment variable.
- `Jwt` — issuer/audience/expiry for bearer tokens (replaces Laravel Sanctum).
- `Jwt:Secret` — signing secret, at least 32 bytes. It is not stored in `appsettings.json`, and the
  API will not start without it. For development, run once in `src\Fooda.Api`:
  `dotnet user-secrets set Jwt:Secret "<long random value>"`. Elsewhere, set the `Jwt__Secret`
  environment variable.
- `FileStorage:PublicBaseUrl` — base URL used to build absolute image URLs
  (`http://127.0.0.1:8000` by default, matching the Flutter app's emulator URL-rewriting logic).

The API listens on **port 8000** (`http://0.0.0.0:8000`, see `Properties/launchSettings.json`)
to match the Flutter client's hardcoded `http://10.0.2.2:8000/api` base URL.

## Database setup (first time)

1. Create a `.env` file next to `docker-compose.yml` containing `POSTGRES_PASSWORD=<password>`
   and `JWT_SECRET=<random value, at least 32 bytes>` (ignored by git).
2. Store the matching connection string:

```powershell
dotnet user-secrets set ConnectionStrings:DefaultConnection "Host=localhost;Port=5432;Database=fooda;Username=fooda;Password=<password>" --project src\Fooda.Api
```

## Running

To run both the API and PostgreSQL in Docker (API on port 8000):

```powershell
docker compose up -d --build
```

The container reads its settings from `.env` (not user-secrets) and defaults to `ASPNETCORE_ENVIRONMENT=Development`
so Swagger is served locally; set `ASPNETCORE_ENVIRONMENT=Production` to disable Swagger. Uploaded files persist in the
`api-storage` volume.

To run the API on the host instead (stop the `api` service first if it is running):

```powershell
docker compose up -d --wait postgres
cd src\Fooda.Api
dotnet run --launch-profile http
```

On startup the app automatically applies any pending EF Core migrations (`Database.Migrate()`),
creating the database and seeding categories/products/toppings/side options if they don't exist yet.

Swagger UI is available at `http://localhost:8000/` in the `Development` environment.

## Database migrations (manual)

```powershell
# Add a new migration after changing entities/configurations
dotnet ef migrations add <Name> -p src\Fooda.Infrastructure -s src\Fooda.Api

# Apply migrations manually (optional — the app also does this automatically at startup)
dotnet ef database update -p src\Fooda.Infrastructure -s src\Fooda.Api
```

## Roles and admin endpoints

Every user has a `Role`: `Customer` (the default) or `Admin`. The token carries it as the `role` claim.
These endpoints are new in this backend (not part of the Laravel contract) and need an admin's
token: no token gives 401, a customer gives 403.

- `GET /api/users` — all users, ordered by ID, without paging.
- `GET /api/users/{id}` — one user, 404 if there is none.
- `PUT /api/admin/users/{id}/role` — body `{"role": "Admin"}` or `{"role": "Customer"}`. 422 for any
  other value, 404 for an unknown user, 409 if it would demote the last admin.

Visa and password hash are never returned. A demoted admin loses access on the next request. A
promoted user must log in again to get a token with the new role.

### The first admin

While no user is an admin, startup uses the `Admin` configuration section:

- `Admin:Email` — if a user has this email, that user is promoted.
- `Admin:Password` — otherwise, an account is created with this password (8 characters or more).

Once any admin exists, these settings are ignored. Registration does not verify email ownership, so
check that an existing account with that email is yours.

```powershell
# dotnet run
dotnet user-secrets set Admin:Email "you@example.com" --project src\Fooda.Api
dotnet user-secrets set Admin:Password "<password>" --project src\Fooda.Api
```

With Docker, set `ADMIN_EMAIL` and `ADMIN_PASSWORD` in `.env`. Restart the API afterwards (a hot
reload does not run startup again).

## API contract notes (parity with the original Laravel backend)

- Standard response envelope: `{ "status": bool, "message": string, "data": ... }`.
- **Exception**: `POST /api/cart/add` and `GET /api/cart` use a different envelope:
  `{ "code": int, "message": string, "data": ... }` (matches the original hand-written Laravel
  controller code and the Flutter `GetCartResponse` model, which reads `code` instead of `status`).
- Validation failures return HTTP 422 with `{ "message": "The given data was invalid.", "errors": { field: [messages] } }`.
- Money and rating values are serialized as fixed-point strings (e.g. `"5.99"`, `"4.5"`), not raw
  JSON numbers, matching Laravel's `number_format()`/decimal casts.
- JSON properties use snake_case (e.g. `image_url`, `category_id`) via a global naming policy.
- JWT bearer tokens replace Laravel Sanctum; `POST /api/logout` is a no-op (stateless JWTs can't be
  server-side revoked) but preserves the same request/response contract.

## Known minor divergences from the original Laravel backend

These were deliberate, documented trade-offs that do not affect the Flutter client:

- FluentValidation error property names (e.g. `Items[0].ProductId`) differ in format from Laravel's
  dot-notation (`items.0.product_id`); the client doesn't parse validation error details.
- `OrderItem → Product` uses `DeleteBehavior.Restrict` instead of Laravel's cascade delete, as an
  extra safety margin against deleting products referenced by historical orders.
- Catalog DTOs only expose `image_url` (always populated), omitting the raw `image` path field that
  Laravel also returned — the Flutter client already prefers `image_url` when present.
