# PREREQUISITES — Lesson 08

## Hardware & VPS Requirements
- **Staging VPS** & **Production VPS**: Ubuntu 22.04/24.04 LTS, **RAM >= 2 GB** (mandatory for SQL Server Linux Container), Docker Engine + Docker Compose v2, Nginx, non-root `deployer` user with Ed25519 SSH key.
- **Firewall (`ufw`)**: Allow ONLY `22`, `80`, `443`. Port `1433` must remain bound to `127.0.0.1` only!

## GitHub Repository & Environments (Public Disposable Repo)
Create two GitHub Environments (`staging` and `production` with Required Reviewers & `v*.*.*` Tag Policy) with **separate** values per environment:
- **Environment Variables:** `VPS_HOST`, `VPS_USER`, `APP_PUBLIC_URL`, `APP_ENVIRONMENT` (`Staging` / `Production`)
- **Environment Secrets:** `VPS_SSH_KEY`, `VPS_KNOWN_HOSTS`, `MSSQL_SA_PASSWORD`, `TF_MIGRATOR_PASSWORD`, `TF_APP_USER_PASSWORD`, `APP_DB_CONNECTION_STRING`

> Note on SQL Server password policy: Minimum 8 chars containing at least 3 of: uppercase, lowercase, digits, symbols.
