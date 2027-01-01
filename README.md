# Business Square

Platform for operating serviced offices and commercial property. This repository holds the foundation: identity,
organizations, tenants, properties, units, ownership, viewing requests, viewings, the public website and the staff admin dashboard. Arabic (right to left) and English.

| Part | Technology |
|---|---|
| API | .NET 10, ASP.NET Core, modular monolith, CQRS with MediatR, EF Core, PostgreSQL 17 |
| Public website, admin dashboard | Next.js, React, TypeScript, TanStack Query (pnpm workspace) |

## Run it locally

You need the .NET 10 SDK, Node.js 22 or newer, pnpm 9 and Docker.

```powershell
./scripts/init-dev.ps1                  # once: creates this machine's secrets, never committed
docker compose up -d --wait             # PostgreSQL on localhost:5434
dotnet run --project src/Hosts/BusinessSquare.Api --urls http://localhost:5080
```

In development the API applies its migrations at startup. API reference: http://localhost:5080/swagger. To try protected
endpoints there, call `POST /api/v1/auth/sign-in`, copy `accessToken` from the answer and paste it under **Authorize**.

```powershell
cd frontend
pnpm install
copy apps/admin-dashboard/.env.example apps/admin-dashboard/.env.development
copy apps/public-website/.env.example apps/public-website/.env.development
pnpm dev                                # website http://localhost:3000, dashboard http://localhost:3001
```

The first administrator's email and password are in `src/Hosts/BusinessSquare.Api/appsettings.Development.local.json`.

A Linux server needs the `tzdata` package: days and appointments follow Egyptian time. Without it, pages with dates answer with an error.

Two settings of the website are in `appsettings.json`: `Website:LargeSpaceSqm`, the area from which a space counts as large, and
`SpaceRequests:CompanyCode`, the company that receives requests without a unit. When it is empty, the first active company does.

## Test it

```powershell
dotnet test tests/BusinessSquare.UnitTests          # every endpoint, handler and validator; domain and architecture rules
dotnet test tests/BusinessSquare.IntegrationTests   # every endpoint of the real API on a disposable PostgreSQL (needs Docker)
dotnet test tests/BusinessSquare.EndToEndTests      # business journeys against the running API, over HTTP (needs Docker)

cd frontend
pnpm type-check
pnpm test:web                                       # builds everything, then tests both web apps in every browser
```

### Web end to end

`frontend/e2e` starts the API, the dashboard and the website with an empty database, and uses them as people do.

| Folder | What it follows |
|---|---|
| `website` | Visitors: the homepage, finding a space, asking for a viewing or for any suitable space, the keyboard, an API that is away. In Chrome or Edge, Firefox, Safari, an Android phone and an iPhone |
| `dashboard` | Employees: signing in, their records, requests, viewings, roles, and what happens when something fails |
| `journeys` | One story across both apps, from a visitor to a tenant who has moved in |
| `support` | What the tests share. Every unit of every test is made in `portfolio.ts` |

`pages.spec.ts` opens every page of an app in both languages, wide and narrow, and looks for script errors, failed requests,
barriers (WCAG 2.2 AA, as far as a tool can tell) and sideways scrolling. It reads the pages from the folders of the app, so a
new page is included by itself. A page about a new kind of record fails until the test prepares one.

```powershell
pnpm exec playwright install firefox webkit         # once
pnpm build:e2e                                      # after every change to the API or the web apps
pnpm test:e2e                                       # everything in Edge; set E2E_BROWSER=chrome for Chrome
pnpm test:e2e:all                                   # and the website in the other browsers
pnpm test:e2e viewings --headed                     # one file, in a window you can watch
pnpm exec playwright show-report                    # the last run, with pictures and a recording of what failed
```

The tests use ports 5190, 3190, 3290 and 3291, and drop their database afterwards. To run them against servers that are already
running, set the addresses. They leave their records behind, so use test servers, never the real ones. Tests that need the
stand-in for HubSpot or a server of their own are left out:

```powershell
$env:E2E_WEBSITE_URL = "https://staging.example.com"; $env:E2E_DASHBOARD_URL = "https://admin.staging.example.com"
$env:E2E_ADMIN_EMAIL = "..."; $env:E2E_ADMIN_PASSWORD = "..."
pnpm test:e2e
```

### Security and edge cases

`tests/BusinessSquare.IntegrationTests/Security` tries every role against every endpoint, forged tokens, other companies' records
and bad values in every field of every request. `EdgeCases` covers limits, dates, searching, languages and simultaneous requests.
A new endpoint that takes JSON needs a sample body in `Samples/RequestSamples.cs`; all of these tests then include it.

### End to end

`tests/BusinessSquare.EndToEndTests` starts the built API as a separate program with an empty database and follows whole
stories, such as leasing an office from an empty company to an occupied unit. To run it against a server that is already
running, set its address. It leaves its records behind, so use a test server:

```powershell
$env:E2E_BASE_URL = "https://staging.example.com"; $env:E2E_ADMIN_EMAIL = "..."; $env:E2E_ADMIN_PASSWORD = "..."
dotnet test tests/BusinessSquare.EndToEndTests --filter "Needs!=OwnServer"
```

### Postman

`tests/postman` holds a collection that calls every endpoint and checks the answers.

- **In Postman:** import `BusinessSquare.postman_collection.json` and `Local.postman_environment.json`, fill in
  `adminPassword`, start the API and run the collection from top to bottom. It adds records to that database.
- **From the command line**, against an API and database of its own that are removed afterwards:

  ```powershell
  dotnet build src/Hosts/BusinessSquare.Api
  cd tests/postman
  pnpm install
  node run.mjs                          # report: reports/postman.html
  ```

### GitHub Actions

Three workflows run on every push to `main`, or on demand with **Actions → (name) → Run workflow**:

| Workflow | What it runs | Downloads |
|---|---|---|
| `ci.yml` | Unit and integration tests, Postman, type-check and build | Test results, Postman report, API description |
| `api-end-to-end.yml` | The journeys through the API | Test results |
| `web-end-to-end.yml` | The browser tests, in three parts at the same time | `web-end-to-end-report`: open its `index.html` |

The two end-to-end workflows can also run against servers you name. Add `E2E_ADMIN_EMAIL` and `E2E_ADMIN_PASSWORD` as
repository secrets for that.

## Layout

```
src/BuildingBlocks    base types, request pipeline, persistence shared by all modules
src/Shared            contracts between modules, translated messages
src/Modules/<Name>    Api, Application, Domain, Infrastructure for each module
src/Hosts             the API: composition, middleware, the dashboard query
tests                 unit, architecture and integration tests
frontend/apps         public-website, admin-dashboard; the portals are placeholders
frontend/packages     api-client (generated), auth, localization, ui
docs/adr              why things are the way they are
docs/user-stories     what each platform must do, with open questions. Open index.html in a browser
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

A new endpoint, handler or validator also needs a unit test, and an endpoint needs an integration test and a Postman
request. Tests fail until they exist. For a new error, add its code and two messages ([ADR 9](docs/adr/0009-errors-and-messages.md)).

After changing an endpoint, save the new API description and regenerate the client:

```powershell
$env:UPDATE_API_DESCRIPTION = "true"
dotnet test tests/BusinessSquare.IntegrationTests --filter "FullyQualifiedName~Is_in_the_saved"
Remove-Item Env:UPDATE_API_DESCRIPTION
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
