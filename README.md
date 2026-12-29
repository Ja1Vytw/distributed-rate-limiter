# Distributed Rate Limiter

Plataforma de observabilidade e rate limiter distribuído para proteger APIs de alto tráfego contra abuso e picos, com cotas por cliente/rota e métricas de saúde em tempo real.

## Objetivo

Interceptar cada requisição no gateway, aplicar Token Bucket (Sliding Window como extensão) com scripts Lua atômicos no Redis, responder HTTP 429 com headers de cota e expor métricas para operação.

## Stack prevista

- Backend: .NET 10 LTS
- Frontend: Angular 22
- Redis (contadores atômicos com Lua)
- Docker Compose, Prometheus e Grafana
- AWS: ElastiCache, CloudWatch, ECS/Fargate ou App Runner

## Status

não iniciado

## Ordem de implementação

1. `distributed-rate-limiter` (este projeto)
2. `notification-engine`
3. `payment-saga-ledger`
4. `reconciliation-system`

O desenho de arquitetura deste projeto está no plano da base e será documentado em `docs/architecture.md` na implementação.
