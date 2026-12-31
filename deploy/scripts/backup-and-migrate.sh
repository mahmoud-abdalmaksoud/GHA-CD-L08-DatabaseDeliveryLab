#!/usr/bin/env bash
set -euo pipefail

# =============================================================================
# Milestone 2 TODO: Automated Pre-Migration Backup & Idempotent Migration Gate
# Required env vars:
#   RELEASE_TAG        (e.g., v1.0.0)
#   MIGRATE_SQL_PATH   (e.g., /opt/ticketflow/releases/v1.0.0/migrate.sql)
#   MSSQL_SA_PASSWORD  (used ONLY for BACKUP/VERIFYONLY if migrator lacks BACKUP DATABASE)
#   TF_MIGRATOR_PASSWORD
# =============================================================================

RELEASE_TAG="${RELEASE_TAG:?RELEASE_TAG is required}"
MIGRATE_SQL_PATH="${MIGRATE_SQL_PATH:?MIGRATE_SQL_PATH is required}"
TIMESTAMP="$(date -u +%Y%m%dT%H%M%SZ)"
BACKUP_FILE="/var/opt/mssql/backups/TicketFlowDb_${RELEASE_TAG}_${TIMESTAMP}.bak"

echo "==> [1/4] Pre-Migration Backup: ${BACKUP_FILE}"
# TODO 1: Execute BACKUP DATABASE [TicketFlowDb] TO DISK = '${BACKUP_FILE}' WITH COMPRESSION, CHECKSUM
#         inside container `ticketflow-sqlserver` using /opt/mssql-tools18/bin/sqlcmd -b -C ...

echo "==> [2/4] Verifying Backup Integrity (RESTORE VERIFYONLY)..."
# TODO 2: Execute RESTORE VERIFYONLY FROM DISK = '${BACKUP_FILE}' WITH CHECKSUM (with -b!)

echo "==> [3/4] Applying Idempotent Migration Script (${MIGRATE_SQL_PATH}) as tf_migrator..."
# TODO 3: Copy ${MIGRATE_SQL_PATH} into the container (or pipe via stdin) and run with `sqlcmd -b -C`
#         using `-U tf_migrator -P "${TF_MIGRATOR_PASSWORD}" -d TicketFlowDb`.
#         CRITICAL: Remember why `-b` is mandatory (FAIL-L08-01)!

echo "==> [4/4] Recording Applied Migrations from __EFMigrationsHistory..."
# TODO 4: Query SELECT MigrationId FROM dbo.__EFMigrationsHistory ORDER BY MigrationId;

echo "TODO: Complete deploy/scripts/backup-and-migrate.sh in Milestone 2!"
exit 1
