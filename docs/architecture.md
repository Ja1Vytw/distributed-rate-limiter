# Architecture

## Problem

High-traffic APIs need a single enforcement point for client and route quotas, with consistent counters across gateway instances and observable health.

## Context

This repository is a monorepo. The Angular console and the .NET services live together. The Gateway is the only public entry point.

## Building blocks

- `RateLimiter.Gateway`: YARP reverse proxy, rate-limit middleware, Prometheus metrics.
- `RateLimiter.Admin.Api`: policy management and metrics summary. Reached only through the Gateway.
- `RateLimiter.DemoBackend`: sample API protected by the Gateway. It has no Redis dependency and no quota logic.
- `RateLimiter.Domain`: policies, decisions, client identity.
- `RateLimiter.Application`: use cases and ports (`IRateLimitAlgorithm`, `IRateLimitStore`, `IRateLimitPolicyStore`).
- `RateLimiter.Infrastructure`: Redis Lua Token Bucket, policy seed, metrics adapters.
- `web`: Angular 22 operations console.

## Request flow

1. The client calls the Gateway.
2. The Gateway identifies the caller with `X-Api-Key`, falling back to IP.
3. Application resolves the route policy and executes Token Bucket.
4. Infrastructure runs an atomic Lua script in Redis.
5. Allowed requests are proxied to DemoBackend with `X-RateLimit-*` headers.
6. Denied requests return HTTP 429 with `Retry-After`.
7. If Redis is unavailable, the Gateway fail-opens, forwards the request, and records degradation.

## Rate limiting

The first delivery implements Token Bucket. Sliding Window remains behind `IRateLimitAlgorithm` as a documented extension.

Default seed:

- client: `demo`
- route: `/demo/*`
- limit: 10 requests
- window: 10 seconds

Policies are stored in Redis. This project does not use PostgreSQL.

## Failure strategy

Fail-open is a product decision: a Redis outage must not take the business API down. The Gateway logs and increments a degradation metric so operators can react.

## Observability

- Structured logs with correlation id
- `/health` on Gateway, Admin.Api and DemoBackend
- `/metrics` Prometheus endpoint on the Gateway
- `GET /api/metrics/summary` served by the Gateway from the same decision counters
- Angular console for health, policies, traffic simulation and metrics

## AWS mapping

Local Redis maps to Amazon ElastiCache. Gateway metrics and alarms map to CloudWatch. The services can run on ECS/Fargate or App Runner. The mapping is detailed in `docs/aws.md`. Cloud deployment is out of the first delivery.

## Local runtime

`docker-compose.yml` defines Redis, Prometheus and Grafana. Application processes can run from the .NET SDK and Angular CLI during development.
