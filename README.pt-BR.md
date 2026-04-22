<div align="center">

# PostgreSQL + pgBadger + PgBadger API

API REST para relatórios de performance PostgreSQL, comparações e dashboards no Grafana.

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

## Visão Geral

A PgBadger API lê relatórios JSON gerados pelo pgBadger e transforma esses dados em endpoints REST estáveis para dashboards, monitoramento e comparações entre sources.

Este projeto não é acoplado a um cenário específico.

O conceito principal é **source**: qualquer origem nomeada de relatório, como:

- baseline
- optimized
- cliente-a
- teste-carga-01
- source-a

---

## Funcionalidades

- Clean Architecture
- Suporte a múltiplas sources
- Comparação de performance entre sources
- Análise de queries lentas
- Consolidação de erros
- Endpoints prontos para Grafana
- Swagger
- Ambiente local com Docker
- Testes unitários

---

## Estrutura do Projeto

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

## Arquitetura

### PgBadger.Domain

Regras de negócio, entidades e exceções centrais.

### PgBadger.Application

DTOs, contratos, serviços e casos de uso.

### PgBadger.Infrastructure

Leitura de arquivos pgBadger, resolução de caminhos e mapeamento de dados.

### PgBadger.Api

Controllers, middleware, Swagger e injeção de dependência.

### PgBadger.Tests

Testes unitários e de integração.

---

## Configuração

Exemplo `appsettings.json`

```json id="0tqwdv"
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

## Início Rápido

### Subir PostgreSQL + Ambiente

```bash id="7s5r9j"
docker compose up -d
```

### Rodar API

```bash id="7g4lzm"
dotnet run --project src/PgBadger.Api
```

### Swagger

```text id="pb2mfg"
http://localhost:5200/swagger
```

---

## Gerar Relatório pgBadger

```bash id="eh7q7r"
docker build -t pgbadger-local .
cat postgres-logs/*.log | docker run -i --rm pgbadger-local -f stderr - -o - -x json > reports/report.json
```

---

## Exemplos de Endpoints

### Saúde

```http id="ltww13"
GET /health
```

### Métricas

```http id="9s77so"
GET /metrics/overview?source=baseline
GET /metrics/errors?source=baseline&limit=10
GET /metrics/slow-queries?source=baseline&limit=20&thresholdMs=500
```

### Comparação

```http id="vcrjlwm"
GET /compare/overview?left=baseline&right=optimized
GET /compare/errors?left=baseline&right=optimized
GET /compare/slow-queries?left=baseline&right=optimized
```

---

## Grafana

Use qualquer datasource REST / JSON.

Exemplo:

```text id="q8l6m5"
http://localhost:5200/compare/overview?left=baseline&right=optimized
```

Ideal para:

* Painéis estatísticos
* Tabelas
* Comparações entre ambientes
* Ranking de queries

---

## Rodar Testes

```bash id="84v9tw"
dotnet test tests/PgBadger.Tests/PgBadger.Tests.csproj -m:1
```

---

## Fluxo de Dados

```text id="u7mjg0"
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
Grafana / Clientes REST
```

