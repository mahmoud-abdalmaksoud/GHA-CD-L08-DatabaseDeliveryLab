# GHA-CD-L08-DatabaseDeliveryLab (Starter Project)

Independent practical lab for **Lesson 08 – Automated Database Versioning, Incremental Migrations & Test Data Management in CD** from the Dual-VPS Continuous Delivery Master Learning Plan.

## Architecture
- **TicketFlow.Api**: `.NET 10` ASP.NET Core Web API + EF Core 10 + SQL Server + `/health/live` & `/health/ready` (DB check). Does **NOT** run `Database.Migrate()` at startup.
- **ticketflow-web**: Lightweight Angular SPA using Same-Origin `/api` proxy and runtime `/assets/config.json` (Build-Once pattern).
- **TicketFlow.UnitTests**: xUnit tests isolated from SQL Server via `IEventRepository` (CD Ch.12 Fig. 12.2).
- **TicketFlow.E2E**: Playwright E2E suite (intentionally starts with a fragile *Coherent Story* test pair to refactor in Milestone 3).
- **SQL Server 2022 Linux Container**: Persistent volumes (`mssql_data`, `mssql_backups`), bound strictly to `127.0.0.1:1433`.

## Quick Local Verification
```powershell
dotnet restore TicketFlow.sln
dotnet build TicketFlow.sln
dotnet test tests/TicketFlow.UnitTests/TicketFlow.UnitTests.csproj
```
See `PREREQUISITES.md` and `LAB-GUIDE.md` for full VPS and GitHub Environments setup.
