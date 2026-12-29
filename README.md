# Distributed Rate Limiter

Plataforma de observabilidade e rate limiter distribuído para proteger APIs de alto tráfego contra abuso e picos, com cotas por cliente/rota e métricas de saúde em tempo real.

## Objetivo

Interceptar cada requisição no Gateway, aplicar Token Bucket com script Lua atômico no Redis, responder HTTP 429 com headers de cota e expor métricas para operação. Sliding Window permanece como extensão atrás de `IRateLimitAlgorithm`.

## Stack

- Backend: .NET 10 LTS
- Frontend: Angular 22
- Redis (contadores atômicos com Lua)
- Docker Compose, Prometheus e Grafana
- AWS: ElastiCache, CloudWatch, ECS/Fargate ou App Runner

## Arquitetura

O Gateway é o único ponto de entrada público.

- `RateLimiter.Gateway`: YARP, middleware de cota, CORS para o console e `/metrics`
- `RateLimiter.Admin.Api`: políticas e resumo de métricas, acessível só pelo Gateway
- `RateLimiter.DemoBackend`: API de exemplo sem Redis e sem regra de cota
- `web`: console Angular com visão geral, políticas, simulador e métricas

Detalhes em [`docs/architecture.md`](docs/architecture.md). O mapeamento AWS está em [`docs/aws.md`](docs/aws.md).

## Contratos principais

- `GET /health` no Gateway, Admin.Api e DemoBackend
- `GET /demo/ping` e `GET /demo/orders` protegidos pelo limiter
- `429` com `Retry-After` e headers `X-RateLimit-*`
- `GET /api/policies` e `PUT /api/policies/{id}`
- `GET /api/metrics/summary`
- `GET /metrics` no Gateway

Seed inicial: cliente `demo`, rota `/demo/*`, 10 requests / 10s.

Cliente identificado por `X-Api-Key`, com fallback para IP.

Se o Redis estiver indisponível, o Gateway faz fail-open, encaminha a request e marca `X-RateLimit-Fail-Open: true`.

## Como executar

Pré-requisitos: .NET 10 SDK, Node.js 24 e, para Redis/Prometheus/Grafana, Docker.

```bash
docker compose up -d
dotnet run --project src/RateLimiter.DemoBackend
dotnet run --project src/RateLimiter.Admin.Api
dotnet run --project src/RateLimiter.Gateway
cd web
npm start
```

Portas locais:

- Gateway: `http://localhost:5080`
- Admin.Api: `http://localhost:5081`
- DemoBackend: `http://localhost:5082`
- Console: `http://localhost:4200`
- Redis: `localhost:6379`
- Prometheus: `http://localhost:9090`
- Grafana: `http://localhost:3000`

O console fala somente com o Gateway.

## Testes

```bash
dotnet test
cd web
npm test -- --watch=false
npm run build
```

Os testes de integração sobem Gateway, Admin.Api e DemoBackend. O cenário de HTTP 429 compartilhado no Redis é ignorado quando `localhost:6379` não está disponível.

## Status

Implementação local do Token Bucket, console de operação, fail-open e observabilidade. Deploy em nuvem não faz parte desta entrega.
