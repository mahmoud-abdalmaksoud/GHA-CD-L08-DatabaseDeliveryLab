-- =============================================================================
-- Milestone 1: Least-Privilege SQL Server Accounts Setup (Idempotent)
-- Run ONCE per VPS (as `sa`) during initial database provisioning.
-- Passwords are supplied via sqlcmd variables: -v MIGRATOR_PWD="..." APP_PWD="..."
-- =============================================================================

IF DB_ID(N'TicketFlowDb') IS NULL
BEGIN
    CREATE DATABASE [TicketFlowDb];
END
GO

-- 1. Create server login `tf_migrator` (idempotent)
USE [master];
GO

IF SUSER_ID(N'tf_migrator') IS NULL
BEGIN
    CREATE LOGIN [tf_migrator] WITH PASSWORD = N'$(MIGRATOR_PWD)', CHECK_POLICY = ON, CHECK_EXPIRATION = OFF;
END
GO

-- 2. Create server login `tf_app_user` (idempotent)
IF SUSER_ID(N'tf_app_user') IS NULL
BEGIN
    CREATE LOGIN [tf_app_user] WITH PASSWORD = N'$(APP_PWD)', CHECK_POLICY = ON, CHECK_EXPIRATION = OFF;
END
GO

-- 3. Map DB users and grant least-privilege roles inside [TicketFlowDb] ONLY
USE [TicketFlowDb];
GO

-- `tf_migrator`: DDL + Read/Write scoped to TicketFlowDb ONLY (NOT sysadmin!)
IF USER_ID(N'tf_migrator') IS NULL
BEGIN
    CREATE USER [tf_migrator] FOR LOGIN [tf_migrator];
END
GO

ALTER ROLE [db_ddladmin] ADD MEMBER [tf_migrator];
ALTER ROLE [db_datareader] ADD MEMBER [tf_migrator];
ALTER ROLE [db_datawriter] ADD MEMBER [tf_migrator];
GO

-- `tf_app_user`: Read/Write ONLY (NO DDL permissions!)
IF USER_ID(N'tf_app_user') IS NULL
BEGIN
    CREATE USER [tf_app_user] FOR LOGIN [tf_app_user];
END
GO

ALTER ROLE [db_datareader] ADD MEMBER [tf_app_user];
ALTER ROLE [db_datawriter] ADD MEMBER [tf_app_user];
GO
