-- =============================================================================
-- Milestone 1 TODO: Least-Privilege SQL Server Accounts Setup
-- Run ONCE per VPS (as `sa`) during initial database provisioning.
-- Passwords are supplied via sqlcmd variables: -v MIGRATOR_PWD="..." APP_PWD="..."
-- =============================================================================

IF DB_ID(N'TicketFlowDb') IS NULL
BEGIN
    CREATE DATABASE [TicketFlowDb];
END
GO

-- TODO 1: Create server login & DB user `tf_migrator` in [TicketFlowDb]
--         Grant ONLY the roles needed for schema migrations & reference seeding
--         (e.g., db_ddladmin, db_datareader, db_datawriter — or db_owner scoped to TicketFlowDb ONLY, NOT sysadmin!).

-- TODO 2: Create server login & DB user `tf_app_user` in [TicketFlowDb]
--         Grant ONLY `db_datareader` and `db_datawriter` (NO DDL permissions!).
--         Verify that `CREATE TABLE` fails with Permission Denied under `tf_app_user`.
