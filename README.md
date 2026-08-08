# MoneyKeeper

Personal finance management system inspired by MISA Money Keeper.

## Stack

- Backend: .NET 8 Web API, Clean Architecture, CQRS with MediatR, FluentValidation, EF Core 8, PostgreSQL 16, JWT + refresh token rotation
- Frontend: Angular 20 standalone components, TypeScript strict mode, NgRx provider, TailwindCSS
- DevOps: Docker, Docker Compose, GitHub Actions

## Structure

```text
src/
  Backend/
    MoneyKeeper.Domain/
    MoneyKeeper.Application/
    MoneyKeeper.Infrastructure/
    MoneyKeeper.Api/
  Frontend/
tests/
  MoneyKeeper.Tests/
```

## Run Locally

Start PostgreSQL:

```bash
docker compose up postgres -d
```

Apply EF Core migrations:

```bash
dotnet restore MoneyKeeper.slnx --configfile NuGet.Config
dotnet ef database update --no-build --project src/Backend/MoneyKeeper.Infrastructure/MoneyKeeper.Infrastructure.csproj --startup-project src/Backend/MoneyKeeper.Api/MoneyKeeper.Api.csproj
```

Run the API:

```bash
dotnet run --project src/Backend/MoneyKeeper.Api/MoneyKeeper.Api.csproj
```

Run the frontend:

```bash
cd src/Frontend
npm install
npm start
```

## Implemented API Surface

- `POST /api/auth/register`
- `POST /api/auth/login`
- `POST /api/auth/refresh`
- `GET /api/users/profile`
- `GET /api/accounts`
- `POST /api/accounts`
- `GET /api/categories`
- `POST /api/categories`
- `GET /api/transactions`
- `POST /api/transactions`
- `GET /health`

## Verification

```bash
dotnet build MoneyKeeper.slnx --no-restore
dotnet test MoneyKeeper.slnx --no-restore
cd src/Frontend && npm run build
```

## Notes

- Replace `Jwt:Secret` before production.
- OAuth2, 2FA, account sharing, budgets, debts, savings, exports, notifications, audit logs, and full reporting are scaffolded at the domain/schema level or listed for later phases, but not fully implemented yet.
- `npm audit` currently reports transitive vulnerabilities from the Angular toolchain; review before production hardening.
