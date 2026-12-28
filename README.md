# Business Square

Platform for operating serviced offices and commercial property. This repository holds the foundation: identity,
organizations, tenants, properties, units, ownership, and the staff admin dashboard. Arabic (right to left) and English.

| Part | Technology |
|---|---|
| API | .NET 10, ASP.NET Core, modular monolith, CQRS with MediatR, EF Core, PostgreSQL 17 |
| Admin dashboard | Next.js, React, TypeScript, TanStack Query (pnpm workspace, Turborepo) |

## Run it locally

You need the .NET 10 SDK, Node.js 22 or newer, pnpm 9 and Docker.

```powershell
./scripts/init-dev.ps1                  # once: creates this machine's secrets, never committed
docker compose up -d --wait             # PostgreSQL on localhost:5434
dotnet run --project src/Hosts/BusinessSquare.Api --urls http://localhost:5080
```

In development the API applies its migrations at startup. API reference: http://localhost:5080/swagger

```powershell
cd frontend
pnpm install
copy apps/admin-dashboard/.env.example apps/admin-dashboard/.env.development
pnpm dev                                # http://localhost:3001
```

The first administrator's email and password are in `src/Hosts/BusinessSquare.Api/appsettings.Development.local.json`.

## Test it

```powershell
dotnet test tests/BusinessSquare.UnitTests          # domain rules, architecture rules
dotnet test tests/BusinessSquare.IntegrationTests   # the real API on a disposable PostgreSQL (needs Docker)

cd frontend
pnpm type-check
pnpm build
pnpm test:e2e                                        # real browser, API and database; run both builds first
```

The browser tests use Microsoft Edge. Set `E2E_BROWSER=chrome` to use Chrome. They create a database of their own on the
development server and drop it afterwards.

## Layout

```
src/BuildingBlocks    base types, request pipeline, persistence shared by all modules
src/Shared            contracts between modules, translated messages
src/Modules/<Name>    Api, Application, Domain, Infrastructure for each module
src/Hosts             the API: composition, middleware, the dashboard query
tests                 unit, architecture and integration tests
frontend/apps         admin-dashboard; the public website and portals are placeholders
frontend/packages     api-client (generated), auth, localization, ui
docs/adr              why things are the way they are
```

## Add a feature

Every command or query has a folder of its own holding the request, its handler and its validator, one class per file:

```
Features/Units/Commands/CreateUnit/
    CreateUnitCommand.cs
    CreateUnitCommandHandler.cs
    CreateUnitCommandValidator.cs       where there is input to check
```

The architecture tests fail the build when this, the module boundaries, or the dependency direction is broken.
See [ADR 2](docs/adr/0002-code-structure.md).

After changing an endpoint, export the API description from the running API and regenerate the client:

```powershell
curl.exe http://localhost:5080/openapi/v1.json -o frontend/packages/api-client/openapi.json
cd frontend; pnpm generate:api
```

After changing an entity, add a migration to its module:

```powershell
dotnet ef migrations add <Name> -p src/Modules/Inventory/BusinessSquare.Modules.Inventory.Infrastructure -s src/Hosts/BusinessSquare.Api -c InventoryDbContext
```

## Before production

- Supply `ConnectionStrings__Default`, `Jwt__Secret`, `AdminSeed__Email` and `AdminSeed__Password` from a secret store.
- Set `AllowedHosts` to the real host names.
- Apply migrations as a deployment step (`Database:MigrateOnStartup` is off by default).
- Put a reverse proxy in front that **overwrites** `X-Forwarded-For`, and list the proxies in `TrustedProxies`.
  Sign-in rate limits rely on that address.
- Keep the .NET runtime patched: 10.0.16 or later.
- Replace local file storage before running more than one instance ([ADR 7](docs/adr/0007-file-storage.md)).
