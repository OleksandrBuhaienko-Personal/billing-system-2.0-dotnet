# BillingSystem2_0

A billing/accounting Web API that helps accountants keep documentation and run
the numbers for a company's workforce. It models employees, departments,
projects, and workdays, and covers the salary, vacation, and sick-leave domain.
Invoices are rendered to PDF with QuestPDF, with AWS S3, SQS, and Lambda wired in
as integration points for storing and generating documents asynchronously.

It is a clean-architecture + DDD pet project. For now it is built to run locally;
production readiness is still weeks of work away (see the roadmap at the end).

## Architecture

The solution follows clean architecture with a DDD core. Dependencies point
inward toward the framework-agnostic domain.

- **Domain** (`netstandard2.1`) — the framework-agnostic core: entities, DTOs,
  enums, and interfaces. No dependencies on other layers.
- **Application** — use cases and EF Core query logic (LinqKit). Depends only on
  Domain.
- **Infrastructure** — external services and integrations that implement Domain
  interfaces: `Persistance` (EF Core + Npgsql), `Auth` (JWT), `InvoiceGeneration`
  (QuestPDF), and the AWS adapters `Aws.Storage` (S3), `Aws.Messaging` (SQS), and
  `Aws.InvoiceGenerator` (Lambda).
- **WebAPI** — the composition root and HTTP entrypoint (FastEndpoints).
- **WebApi.Models** — request/response contracts for the API.

### Target layout

```
BillingSystem2_0.sln
Directory.Packages.props            # central package management
Directory.Build.props               # shared build settings
docker-compose.yml                  # local Postgres
.env.example                        # local Postgres settings template
README.md
BillingSystem2_0.Domain/
BillingSystem2_0.Application/
BillingSystem2_0.WebAPI/
BillingSystem2_0.WebApi.Models/
Infrastructure/
    BillingSystem2_0.Auth/
    BillingSystem2_0.Infrastructure.Persistance/
    BillingSystem2_0.Infrastructure.InvoiceGeneration/
    BillingSystem2_0.Infrastructure.Aws.InvoiceGenerator/
    BillingSystem2_0.Infrastructure.Aws.Messaging/
    BillingSystem2_0.Infrastructure.Aws.Storage/
```

### Resource / architecture diagram

```mermaid
flowchart TB
  subgraph Core
    Domain[Domain<br/>netstandard2.1]
    Application[Application]
  end
  subgraph Presentation
    WebAPI[WebAPI<br/>FastEndpoints]
    Models[WebApi.Models<br/>contracts]
  end
  subgraph Infrastructure
    Persistance[Infrastructure.Persistance<br/>EF Core + Npgsql]
    Auth[Auth<br/>JWT]
    Invoice[Infrastructure.InvoiceGeneration<br/>QuestPDF]
    AwsStorage[Aws.Storage]
    AwsMessaging[Aws.Messaging]
    AwsLambda[Aws.InvoiceGenerator]
  end
  Application --> Domain
  Persistance --> Domain
  Auth --> Domain
  Invoice --> Domain
  AwsStorage --> Domain
  AwsMessaging --> Domain
  AwsLambda --> Application
  WebAPI --> Application
  WebAPI --> Auth
  WebAPI --> Persistance
  WebAPI --> Models
  WebAPI --> Invoice
  Models --> Domain
  Persistance -->|Npgsql| Postgres[(PostgreSQL<br/>docker-compose)]
  AwsStorage -->|S3 SDK| S3[(AWS S3)]
  AwsMessaging -->|SQS SDK| SQS[(AWS SQS)]
  AwsLambda -->|Lambda| Lambda[(AWS Lambda)]
```

## Prerequisites

- .NET 10 SDK
- Docker (for the local Postgres container)
- EF Core tools: pinned as a local tool in `BillingSystem2_0.WebAPI/.config/dotnet-tools.json`.
  Run `dotnet tool restore` once from the `BillingSystem2_0.WebAPI` folder (no global install needed).

## Run locally

1. **Create your local env file** (defaults work out of the box):

   ```bash
   cp .env.example .env
   ```

2. **Start Postgres** in a container (no local Postgres install needed):

   ```bash
   docker compose up -d
   ```

   This runs `postgres:16` as `billingsystem2-postgres` on port 5432 with user
   `postgres` and database `billingsystem2-0`, matching the Development
   connection string.

3. **Apply the database schema** with the EF Core migrations that ship in
   `Infrastructure/BillingSystem2_0.Infrastructure.Persistance/Migrations`. Run
   this from the `BillingSystem2_0.WebAPI` folder, where the local `dotnet-ef`
   tool is registered:

   ```bash
   cd BillingSystem2_0.WebAPI
   dotnet tool restore
   dotnet tool run dotnet-ef database update \
     --project ../Infrastructure/BillingSystem2_0.Infrastructure.Persistance \
     --startup-project .
   ```

   This creates the `billing` schema and its tables. Repeat the `database update`
   command whenever a new migration is added.

4. **Run the API** (the `https` run profile sets `ASPNETCORE_ENVIRONMENT=Development`):

   ```bash
   dotnet run --project BillingSystem2_0.WebAPI
   ```

   On the first start in Development the API fills the empty database with sample
   data (see [Sample data and Development auth](#sample-data-and-development-auth)).

5. **Open Swagger** in your browser to explore and call the endpoints
   (served at `/swagger`, e.g. `https://localhost:7236/swagger` or
   `http://localhost:5030/swagger`). In Development you can call every endpoint
   from Swagger without a token.

### Sample data and Development auth

Both features run **only in the Development environment** and are controlled by
`appsettings.Development.json`.

**Sample data** (`Seed` section). When the database tables are empty, the API
seeds them at startup. Each table is filled only while it is empty, so restarting
never creates duplicates.

| Data | Contents |
|---|---|
| Departments | Engineering, Finance |
| Projects | Billing Platform, Company Website |
| Employees | Anna Kovalenko, Ben Miller, Clara Novak |
| Workdays | The last 5 working days for each employee, with some overtime |
| Invoices | 2 invoices: one with a document URL, one still pending |
| Roles | `Admin`, `Acountant` (the spelling matches the code) |
| Users | `admin@billing.local` (Admin), `accountant@billing.local` (Acountant) |

Both users have the password from `Seed:Password` (default `Passw0rd!`). To reseed
from scratch run `docker compose down -v`, apply the migrations again and start the
API. Set `"Seed": { "Enabled": false }` to turn seeding off.

**Auth bypass** (`Auth:DevBypass`, `true` in Development). A request without an
`Authorization` header runs as a built-in user that has both the `Admin` and
`Acountant` roles, so you can try endpoints in Swagger without logging in. A
request that does send an `Authorization` header is validated as a normal JWT, so
you can still test real tokens and roles with the seeded users. The API logs a
warning at startup while the bypass is on. It is never registered outside
Development. Set `"Auth": { "DevBypass": false }` to test the real auth flow only.

`Jwt:SecretKey` has a fake development value in `appsettings.Development.json`.
There is no key in `appsettings.json`, so Production must provide its own (see the
roadmap).

## Environments

There are exactly two environments:

- **Development** (local) — overlays `appsettings.Development.json`, which points
  at the local Postgres container and uses your AWS SSO profile. In Development,
  `LocalEnvironmentExtensions` reads config and sets the matching process
  environment variables (including the AWS profile/region) before services start.
- **Production** (deployed) — uses the RDS connection string in
  `appsettings.json`.

### AWS SSO

Fill in the `Aws` section with your own SSO profile. Both `appsettings.json` and
`appsettings.Development.json` ship it as a placeholder:

```json
"Aws": {
  "Region": "eu-north-1",
  "Profile": "<your-sso-profile>"
}
```

When running locally in Development, the app targets the real AWS environment
through that SSO profile. Replace `<your-sso-profile>` with the profile name from
your `~/.aws/config`; leave `Region` as needed.

## Data persistence

Postgres data lives in the named Docker volume `billingsystem2-pgdata`, so it
**survives** `docker compose restart` and `docker compose down`. Bringing the
stack back up with `docker compose up -d` reuses the existing data.

Data is wiped **only** if you remove the volume explicitly:

```bash
docker compose down -v        # stops containers AND deletes the volume
```

## Register / login

> **Heads up:** authentication is **not fully implemented yet**. The flow below is
> the *intended* behavior and is documented optimistically. Treat it as a guide to
> where auth is heading, not as a guarantee of current behavior.

Both endpoints are anonymous and return a JWT:

- **Register** — `POST api/register` with a JSON body:

  ```json
  { "email": "user@example.com", "password": "your-password" }
  ```

  Returns `{ "token": "<jwt>" }`.

- **Login** — `POST api/login` with the same `{ email, password }` body. Returns
  `{ "token": "<jwt>" }`.

Send the token on protected requests via the `Authorization: Bearer <token>`
header. To try it locally, log in with a seeded user (for example
`admin@billing.local` / `Passw0rd!`) and send the returned token from a REST client.

## Database migrations

Migrations live in `Infrastructure/BillingSystem2_0.Infrastructure.Persistance/Migrations`
and are managed with the local `dotnet-ef` tool (run the commands from the
`BillingSystem2_0.WebAPI` folder, as in step 3 above). To add one:

```bash
dotnet tool run dotnet-ef migrations add <Name> \
  --project ../Infrastructure/BillingSystem2_0.Infrastructure.Persistance \
  --startup-project .
```

Nullable reference types are on in every project, including Domain, and the
annotations on entity properties decide column nullability. A non-nullable `string`
becomes a `NOT NULL` column; a `string?` (for example `Invoice.DocumentUrl`, which
is empty until the PDF exists) stays nullable. CS8618 ("non-nullable property
not set in the constructor") is turned off in the Domain project, because EF and
the mappers fill those properties. After changing an entity, check for drift with
`dotnet tool run dotnet-ef migrations has-pending-model-changes` and add a
migration if it reports changes. When a migration turns a column into `NOT NULL`,
remove the scaffolded `defaultValue: ""` so existing NULLs fail the migration
instead of silently becoming empty strings (see `MakeRequiredColumnsNotNull`).

## Tests

```bash
dotnet test BillingSystem2_0.Tests
```

Tests use xUnit, Moq and Shouldly. `UnitTestsBase<T>` builds the class under test
from its constructor and creates a `Mock<T>` for each dependency on demand
(`Dependency<T>()`). See `SqsMessageHandlerTests` for an example.

## Roadmap to production

This repo currently targets local runs only. Making it production-ready is still
weeks of work and includes, at minimum:

- Completing the authentication implementation.
- Secrets management (the RDS connection string and any keys must move out of
  committed config).
- Security hardening, including tightening the current `AllowAnyOrigin` CORS
  policy and adding HTTPS/HSTS where appropriate.
- A proper migrations and CI pipeline.
- Validating the Lambda runtime against the .NET 10 target.
