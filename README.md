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
- EF Core tools: `dotnet tool install --global dotnet-ef`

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

3. **Apply the database schema** with EF Core migrations, targeting the
   Persistance project. No migrations ship with the repo yet, so create the
   initial one first:

   ```bash
   dotnet ef migrations add Initial \
     --project Infrastructure/BillingSystem2_0.Infrastructure.Persistance \
     --startup-project BillingSystem2_0.WebAPI

   dotnet ef database update \
     --project Infrastructure/BillingSystem2_0.Infrastructure.Persistance \
     --startup-project BillingSystem2_0.WebAPI
   ```

   Once a migration exists, future runs only need `dotnet ef database update`.

4. **Run the API** (the local run profile sets `ASPNETCORE_ENVIRONMENT=Development`):

   ```bash
   dotnet run --project BillingSystem2_0.WebAPI
   ```

5. **Open Swagger** in your browser to explore and call the endpoints
   (the Swagger UI is served at the app's root, e.g. `https://localhost:<port>/swagger`).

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
header.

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
