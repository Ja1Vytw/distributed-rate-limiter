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

O desenho de arquitetura está em `docs/architecture.md`.
