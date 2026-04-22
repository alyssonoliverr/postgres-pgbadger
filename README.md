<div align="center">

# PostgreSQL + pgBadger + PgBadger API

REST API for PostgreSQL performance reports, comparisons and Grafana dashboards.

![.NET](https://img.shields.io/badge/.NET-10-blueviolet)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-blue)
![Docker](https://img.shields.io/badge/Docker-Ready-2496ED)
![Grafana](https://img.shields.io/badge/Grafana-Ready-F46800)

<br>

<a href="README.pt-BR.md">🇧🇷 Português</a>
&nbsp;&nbsp;•&nbsp;&nbsp;
<a href="README.md">🇺🇸 English</a>

</div>

---

## Overview

PgBadger API reads pgBadger JSON reports and transforms them into stable REST endpoints for dashboards, monitoring and source-to-source comparisons.

This project is scenario-agnostic.

The main concept is **source**: any named report origin such as:

- baseline
- optimized
- client-a
- load-test-01
- source-a

---

## Features

- Clean Architecture
- Multi-source support
- Performance comparison between sources
- Slow query analysis
- Error aggregation
- Grafana-ready endpoints
- Swagger documentation
- Docker local environment
- Unit tests

---

## Project Structure

```text
postgres-pgbadger/
├── docker-compose.yml
├── Dockerfile
├── dotnet-tools.json
├── PgBadger.slnx
├── README.md
├── README.pt-BR.md
├── src/
│   ├── PgBadger.Domain/
│   ├── PgBadger.Application/
│   ├── PgBadger.Infrastructure/
│   └── PgBadger.Api/
└── tests/
    └── PgBadger.Tests/
````

---

## Architecture

### PgBadger.Domain

Core business rules, entities and exceptions.

### PgBadger.Application

DTOs, contracts, services and use cases.

### PgBadger.Infrastructure

pgBadger JSON readers, file resolution and data mapping.

### PgBadger.Api

Controllers, middleware, Swagger and dependency injection.

### PgBadger.Tests

Unit and integration tests.

---

## Configuration

Example `appsettings.json`

```json
{
  "PgBadger": {
    "DefaultSlowQueryThresholdMs": 500,
    "Sources": {
      "baseline": {
        "ReportJsonPath": "reports/baseline/report.json"
      },
      "optimized": {
        "ReportJsonPath": "reports/optimized/report.json"
      }
    }
  }
}
```

---

## Quick Start

### Start PostgreSQL + Environment

```bash
docker compose up -d
```

### Run API

```bash
dotnet run --project src/PgBadger.Api
```

### Swagger

```text
http://localhost:5200/swagger
```

---

## Generate pgBadger Report

```bash
docker build -t pgbadger-local .
cat postgres-logs/*.log | docker run -i --rm pgbadger-local -f stderr - -o - -x json > reports/report.json
```

---

## Example Endpoints

### Health

```http
GET /health
```

### Metrics

```http
GET /metrics/overview?source=baseline
GET /metrics/errors?source=baseline&limit=10
GET /metrics/slow-queries?source=baseline&limit=20&thresholdMs=500
```

### Comparison

```http
GET /compare/overview?left=baseline&right=optimized
GET /compare/errors?left=baseline&right=optimized
GET /compare/slow-queries?left=baseline&right=optimized
```

---

## Grafana

Use any REST / JSON datasource.

Example:

```text
http://localhost:5200/compare/overview?left=baseline&right=optimized
```

Perfect for:

* Stat panels
* Tables
* Time comparisons
* Query ranking dashboards

---

## Run Tests

```bash
dotnet test tests/PgBadger.Tests/PgBadger.Tests.csproj -m:1
```

---

## Data Flow

```text
PostgreSQL
   ↓
Logs
   ↓
pgBadger
   ↓
report.json
   ↓
PgBadger API
   ↓
Grafana / REST Clients
```
