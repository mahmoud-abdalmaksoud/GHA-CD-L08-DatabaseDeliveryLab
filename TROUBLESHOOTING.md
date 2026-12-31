# TROUBLESHOOTING — Lesson 08

## Quick Diagnostic Commands on VPS
- Check SQL Server container status & startup logs:
  ```bash
  docker ps -a --filter name=ticketflow-sqlserver
  docker logs --tail 50 ticketflow-sqlserver
  ```
- Verify port 1433 is NOT exposed on `0.0.0.0`:
  ```bash
  ss -tlnp | grep 1433
  ```
- Check container memory pressure:
  ```bash
  docker stats --no-stream
  ```
- Inspect applied EF Core migrations:
  ```bash
  docker exec ticketflow-sqlserver /opt/mssql-tools18/bin/sqlcmd \
    -S localhost -U tf_migrator -P "$TF_MIGRATOR_PASSWORD" -C -d TicketFlowDb \
    -Q "SELECT MigrationId FROM dbo.__EFMigrationsHistory ORDER BY MigrationId;"
  ```
- Check backup files on volume:
  ```bash
  docker exec ticketflow-sqlserver ls -lh /var/opt/mssql/backups/
  ```
