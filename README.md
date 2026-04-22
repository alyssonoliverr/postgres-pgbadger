# PostgreSQL + pgBadger + PgBadger API

Ambiente local para gerar relatorios JSON do pgBadger e expor uma API REST generica para normalizar e comparar metricas de multiplas sources PostgreSQL.

A API nao e acoplada a um cenario especifico. O conceito principal e `source`: qualquer origem nomeada de relatorio, como `baseline`, `optimized`, `cliente-a`, `teste-carga-01` ou `source-a`.

## Estrutura

```text
postgres-pgbadger/
|-- docker-compose.yml
|-- postgresql.conf
|-- Dockerfile
|-- reports/
|   `-- report.json
|-- src/
|   |-- PgBadger.Domain/
|   |-- PgBadger.Application/
|   |-- PgBadger.Infrastructure/
|   `-- PgBadger.Api/
`-- tests/
    `-- PgBadger.Tests/
```

## Arquitetura

- `PgBadger.Domain`: conceitos essenciais de dominio, como source, status e excecoes de relatorio.
- `PgBadger.Application`: DTOs estaveis, interfaces, filtros, servicos de metricas e comparacao.
- `PgBadger.Infrastructure`: leitura de arquivos pgBadger, resolucao de sources e mapeamento do JSON bruto.
- `PgBadger.Api`: controllers, Swagger, DI, logs e middleware global de excecoes.
- `PgBadger.Tests`: testes unitarios e testes basicos de endpoints.

O JSON bruto do pgBadger nao e exposto diretamente. Os endpoints retornam modelos proprios, simples e estaveis para Grafana via REST/JSON.

## Configuracao de multiplas sources

Exemplo em `src/PgBadger.Api/appsettings.json`:

```json
{
  "PgBadger": {
    "DefaultSlowQueryThresholdMs": 500,
    "Sources": {
      "source-a": {
        "ReportJsonPath": "reports/source-a/report.json"
      },
      "source-b": {
        "ReportJsonPath": "reports/source-b/report.json"
      },
      "baseline": {
        "ReportJsonPath": "reports/baseline/report.json"
      }
    }
  }
}
```

Variavel de ambiente:

```powershell
$env:PgBadger__Sources__source-a__ReportJsonPath = "C:\app\reports\source-a\report.json"
$env:PgBadger__DefaultSlowQueryThresholdMs = "500"
```

Linux/macOS:

```bash
export PgBadger__Sources__source-a__ReportJsonPath=/app/reports/source-a/report.json
export PgBadger__DefaultSlowQueryThresholdMs=500
```

Se o caminho for relativo, a API tenta resolver a partir do diretorio atual e de seus ancestrais. Isso permite executar da raiz do repositorio usando `reports/report.json`.

## Endpoints

### Saude

```http
GET /health
```

Resposta:

```json
{
  "status": "ok",
  "service": "PgBadger.Api",
  "timestamp": "2026-04-21T23:40:00Z"
}
```

### Metricas por source

```http
GET /metrics/overview?source=source-a
GET /metrics/errors?source=source-a&limit=10
GET /metrics/slow-queries?source=source-a&limit=20&thresholdMs=500
```

Filtros aceitos:

- `source`: obrigatorio nos endpoints de metricas.
- `limit`: limita listas de erros e queries lentas.
- `from`: reservado para filtros temporais; aplicado parcialmente em slow queries quando existe data.
- `to`: reservado para filtros temporais; aplicado parcialmente em slow queries quando existe data.
- `thresholdMs`: sobrescreve o threshold padrao para slow queries.

Exemplo de overview:

```json
{
  "source": "source-a",
  "totalQueries": 120,
  "totalErrors": 2,
  "totalConnections": 14,
  "totalSessions": 8,
  "slowQueryCount": 3,
  "slowestQueryDurationMs": 1831.18,
  "averageQueryDurationMs": 120.4,
  "reportPeriod": {
    "firstLogAt": "2026-04-21T02:21:02",
    "lastLogAt": "2026-04-21T02:26:15"
  }
}
```

Exemplo de erro agregado:

```json
[
  {
    "message": "ERROR: relation does not exist",
    "count": 3,
    "examples": [
      "ERROR: relation tests does not exist"
    ]
  }
]
```

Exemplo de query lenta:

```json
[
  {
    "rank": 1,
    "durationMs": 1831.18,
    "executedAt": "2026-04-21T02:21:04",
    "database": "app",
    "user": "postgres",
    "application": "psql",
    "client": "[local]",
    "query": "select pg_sleep(1);"
  }
]
```

### Comparacao entre sources

```http
GET /compare/overview?left=source-a&right=source-b
GET /compare/errors?left=source-a&right=source-b&limit=10
GET /compare/slow-queries?left=source-a&right=source-b&limit=20&thresholdMs=500
```

Exemplo de comparacao:

```json
{
  "leftSource": "source-a",
  "rightSource": "source-b",
  "left": {
    "totalQueries": 100,
    "totalErrors": 2,
    "averageQueryDurationMs": 120.4
  },
  "right": {
    "totalQueries": 120,
    "totalErrors": 4,
    "averageQueryDurationMs": 136.8
  },
  "diff": {
    "totalQueriesAbsolute": 20,
    "totalQueriesPercent": 20,
    "totalErrorsAbsolute": 2,
    "totalErrorsPercent": 100,
    "averageQueryDurationMsAbsolute": 16.4,
    "averageQueryDurationMsPercent": 13.62
  }
}
```

## Tratamento de erros

Source inexistente:

```json
{
  "error": "Source not found",
  "source": "source-x"
}
```

Arquivo inexistente:

```json
{
  "error": "Report file not found",
  "source": "source-a",
  "path": "reports/source-a/report.json"
}
```

JSON invalido:

```json
{
  "error": "Invalid report file",
  "source": "source-a",
  "details": "Unexpected token..."
}
```

## Swagger

```text
http://localhost:5200/swagger
```

## Rodando o ambiente PostgreSQL

```bash
docker compose up -d
```

Gerar dados:

```bash
docker exec -it postgres-pgbadger psql -U postgres -d app
```

```sql
create table if not exists testes_log (
    id serial primary key,
    nome text
);

insert into testes_log (nome) values ('abc');
select * from testes_log;
select pg_sleep(1);
```

## Gerando relatorio pgBadger

```bash
docker build -t pgbadger-local .
cat postgres-logs/*.log | docker run -i --rm pgbadger-local -f stderr - -o - -x json > reports/report.json
```

PowerShell:

```powershell
docker build -t pgbadger-local .
Get-Content postgres-logs\*.log | docker run -i --rm pgbadger-local -f stderr - -o - -x json | Set-Content reports\report.json
```

## Rodando a API

```powershell
dotnet run --project src\PgBadger.Api\PgBadger.Api.csproj --urls http://localhost:5200
```

## Rodando os testes

```powershell
dotnet test tests\PgBadger.Tests\PgBadger.Tests.csproj -m:1
```

O parametro `-m:1` evita falhas intermitentes observadas com o SDK .NET preview durante build paralelo neste ambiente.

## Uso no Grafana

Use um datasource REST/JSON e aponte para endpoints como:

```text
http://localhost:5200/metrics/overview?source=baseline
http://localhost:5200/metrics/slow-queries?source=optimized&limit=20&thresholdMs=500
http://localhost:5200/compare/overview?left=baseline&right=optimized
```

Os contratos sao planos e previsiveis para facilitar tabelas, stat panels e comparacoes.

## Fluxo

```text
PostgreSQL -> logs -> pgBadger -> reports/<source>/report.json -> PgBadger.Api -> Grafana/REST clients
```
