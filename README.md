# ORBIT Enterprise API (`ORBIT.API`)

Production enterprise service for **ORBIT Enterprise**, built on **.NET 11 (`net11.0`)** with a layered architecture and **PostgreSQL** persistence via **Entity Framework Core**.

---

## Architecture & Solution Layout

The solution (`ORBIT.slnx`) is organized into four core projects:

* **`ORBIT.Domain`** — Enterprise domain entities, business rules, and invariants.
* **`ORBIT.Application`** — Application use cases, workflows, contracts, and orchestration.
* **`ORBIT.Infrastructure`** — Persistence layer, PostgreSQL/EF Core `DbContext`, entity configurations, and migrations (`Persistence/Migrations`).
* **`ORBIT.API`** — Production host and HTTP/HTTPS boundary (`Program.cs`, middleware pipeline, configuration binding).

---

## Production Configuration & Secrets

**Do not** store production credentials in source control (`appsettings.json` or committed files) or rely on local development shortcuts (`dotnet user-secrets` or `dotnet dev-certs` are for local development only).

### Required Configuration Keys

Inject configuration securely at runtime via **Environment Variables**, **Azure Key Vault / AWS Secrets Manager / HashiCorp Vault**, or **Kubernetes Secrets / CSI drivers**:

| Key | Description | Example / Notes |
| :--- | :--- | :--- |
| `ASPNETCORE_ENVIRONMENT` | Runtime environment name | `Production` |
| `ASPNETCORE_URLS` | Bound listening URLs (when not set via host config) | e.g., `https://+:8443` (TLS terminated at ingress/reverse proxy or configured in Kestrel) |
| `ConnectionStrings__DefaultConnection` | PostgreSQL connection string (`__` maps to `ConnectionStrings:DefaultConnection`) | `Host=<db-host>;Port=5432;Database=<db-name>;Username=<app-user>;Password=<strong-secret>;SslMode=Require` |

### Production Security & Runtime Rules

* **Strong Credentials & TLS:** Use high-entropy secrets rotated via your secret manager, and enforce TLS (`SslMode=Require` or `VerifyFull` depending on certificate setup) for PostgreSQL traffic.
* **Least-Privilege Database Role:** Run the application under a dedicated PostgreSQL role (e.g., `orbit_app`) with only the required permissions on the target database/schema—never as a superuser (`postgres`).
* **HTTPS & Reverse Proxy / Ingress:** Ensure HTTPS redirection and `ForwardedHeaders` are properly configured if running behind a load balancer, reverse proxy, or ingress controller.
* **No Development-Only Features in Production:** Keep Swagger/OpenAPI UI, developer exception pages, and local dev-cert workflows disabled or gated strictly outside `Production`.

---

## Building & Deploying in Production

### 1. Restore and Build in `Release` Configuration

```bash
dotnet restore ORBIT.slnx
dotnet build ORBIT.slnx -c Release --no-restore
```

2. Apply Database Migrations
Apply EF Core migrations against the production database during a controlled deployment step (or automated release pipeline) before shifting traffic to new application binaries:

dotnet ef database update \
  --project ORBIT.Infrastructure \
  --startup-project ORBIT.API \
  --configuration Release

For strict enterprise change control, generate and review an idempotent SQL script in CI/CD instead of running live schema mutations ad-hoc:

dotnet ef migrations script \
  --project ORBIT.Infrastructure \
  --startup-project ORBIT.API \
  --configuration Release \
  --idempotent \
  --output artifacts/orbit_migration.sql

3. Publish and Run the Host

dotnet publish ORBIT.API/ORBIT.API.csproj -c Release -o /app/publish --no-restore

Run the published output with ASPNETCORE_ENVIRONMENT=Production:

ASPNETCORE_ENVIRONMENT=Production dotnet /app/publish/ORBIT.API.dll

Operations, Health & Observability
Process & File Locks: Stop running ORBIT.API instances cleanly (SIGTERM / graceful shutdown) before replacing binaries or running in-place builds/deployments to avoid locked assemblies.

Health Checks: Expose and monitor liveness/readiness health endpoints (including database connectivity) via your orchestrator, load balancer, and uptime monitoring.

Logging & Diagnostics: Capture structured logs (stdout/stderr in containers or centralized log sinks) and monitor database connection pool health, migration history (__EFMigrationsHistory), and HTTP error rates (4xx/5xx).

