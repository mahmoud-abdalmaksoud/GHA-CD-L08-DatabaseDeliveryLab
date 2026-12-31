#!/usr/bin/env bash
set -euo pipefail

# =============================================================================
# Milestone 2: Automated Pre-Migration Backup & Idempotent Migration Gate
# Required env vars:
#   RELEASE_TAG           (e.g., v1.0.0)
#   MIGRATE_SQL_PATH      (e.g., /opt/ticketflow/l08/releases/v1.0.0/migrate.sql)
#   MSSQL_SA_PASSWORD     (used ONLY for BACKUP/VERIFYONLY)
#   TF_MIGRATOR_PASSWORD  (least-privilege DDL+DML login scoped to TicketFlowDb)
# =============================================================================

RELEASE_TAG="${RELEASE_TAG:?RELEASE_TAG is required}"
MIGRATE_SQL_PATH="${MIGRATE_SQL_PATH:?MIGRATE_SQL_PATH is required}"
MSSQL_SA_PASSWORD="${MSSQL_SA_PASSWORD:?MSSQL_SA_PASSWORD is required}"
TF_MIGRATOR_PASSWORD="${TF_MIGRATOR_PASSWORD:?TF_MIGRATOR_PASSWORD is required}"

TIMESTAMP="$(date -u +%Y%m%dT%H%M%SZ)"
BACKUP_FILE="/var/opt/mssql/backups/TicketFlowDb_${RELEASE_TAG}_${TIMESTAMP}.bak"
SQLCMD="/opt/mssql-tools18/bin/sqlcmd"

if [ ! -f "${MIGRATE_SQL_PATH}" ]; then
  echo "ERROR: Migration file not found: ${MIGRATE_SQL_PATH}"
  exit 1
fi

echo "==> [1/4] Pre-Migration Backup: ${BACKUP_FILE}"
docker exec ticketflow-sqlserver mkdir -p /var/opt/mssql/backups
docker exec ticketflow-sqlserver "${SQLCMD}" \
  -S localhost -U sa -P "${MSSQL_SA_PASSWORD}" -b -C \
  -Q "BACKUP DATABASE [TicketFlowDb] TO DISK = N'${BACKUP_FILE}' WITH CHECKSUM, INIT, STATS = 50;"

echo "==> [2/4] Verifying Backup Integrity (RESTORE VERIFYONLY)..."
docker exec ticketflow-sqlserver "${SQLCMD}" \
  -S localhost -U sa -P "${MSSQL_SA_PASSWORD}" -b -C \
  -Q "RESTORE VERIFYONLY FROM DISK = N'${BACKUP_FILE}' WITH CHECKSUM;"

echo "==> [3/4] Applying Idempotent Migration Script (${MIGRATE_SQL_PATH}) as tf_migrator..."
# CRITICAL: `-b` makes sqlcmd exit non-zero on SQL errors (prevents FAIL-L08-01 silent failure!)
# Strip leading UTF-8 BOM emitted by `dotnet ef migrations script` (Linux sqlcmd fails with Msg 102 otherwise)
sed '1s/^\xEF\xBB\xBF//' "${MIGRATE_SQL_PATH}" | docker exec -i ticketflow-sqlserver "${SQLCMD}" \
  -S localhost -U tf_migrator -P "${TF_MIGRATOR_PASSWORD}" -b -C -d TicketFlowDb

echo "==> [4/4] Recording Applied Migrations from __EFMigrationsHistory..."
docker exec ticketflow-sqlserver "${SQLCMD}" \
  -S localhost -U tf_migrator -P "${TF_MIGRATOR_PASSWORD}" -b -C -d TicketFlowDb \
  -Q "SELECT MigrationId FROM dbo.__EFMigrationsHistory ORDER BY MigrationId;"

echo "==> Backup & Migration Gate SUCCEEDED for ${RELEASE_TAG} (Backup: ${BACKUP_FILE})"
