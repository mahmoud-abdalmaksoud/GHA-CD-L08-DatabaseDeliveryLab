# LAB-GUIDE — Lesson 08: Database Delivery & Test Data in CD

## Milestones Overview
1. **Milestone 1 — Persistent SQL Server & Least-Privilege DB Accounts (`deploy/scripts/init-db-users.sql`)**:
   - Provision `docker-compose.db.yml` on Staging VPS & Production VPS (port `127.0.0.1:1433` only!).
   - Complete `init-db-users.sql` to create `tf_migrator` and `tf_app_user`.
   - Prove `tf_app_user` receives Permission Denied on `CREATE TABLE`.
2. **Milestone 2 — Idempotent EF Core Migration Asset & Pre-Migration Backup Gate**:
   - Update `.github/workflows/ci-baseline.yml` to generate `migrate.sql` (`--idempotent`) and attach it to the GitHub Release.
   - Complete `deploy/scripts/backup-and-migrate.sh` (`BACKUP DATABASE ... WITH COMPRESSION, CHECKSUM`, `RESTORE VERIFYONLY`, `sqlcmd -b -C`, and `__EFMigrationsHistory` audit).
   - Wire `deploy-staging` and `deploy-production` in `.github/workflows/cd-db-and-app.yml`.
3. **Milestone 3 — Data Classification & Decoupling Playwright E2E**:
   - Ensure `SeedReferenceCategories` (Application Reference Data) runs on both Staging and Production.
   - Ensure `seed-staging-only.sql` (Test Reference Data) runs **ONLY** on Staging.
   - Refactor `tests/TicketFlow.E2E/specs/ticketflow.spec.ts` from a coupled *Coherent Story* into isolated, parallel-safe *Test-Specific Data* tests.
