# Features Map

## 2026-12-29 — README, notas AWS e fechamento da entrega

- **Branch / PR:** `main`
- **Resumo técnico:** README operacional, `docs/aws.md` com mapeamento ElastiCache/CloudWatch/ECS e este mapa de entregas.
- **Validação:** `dotnet test` (14 unitários, 6 integração, 1 ignorado sem Redis), `npm test -- --watch=false` (18 testes), `npm run build`. Console exercitado em `http://localhost:4200`: overview degradado, políticas 503, simulador fail-open e métricas com contador fail-open do Gateway. Lua/429 compartilhado no Redis não foi comprovado: Docker/Redis ausentes.

## 2026-12-29 — Resumo de métricas no Gateway

- **Branch / PR:** `main`
- **Resumo técnico:** `GET /api/metrics/summary` passa a ser servido pelo Gateway com os contadores Prometheus da decisão. YARP encaminha só `/api/policies`. Fallback local de métricas quando o Redis está desconectado.
- **Validação:** integração `MetricsSummary_ReportsGatewayDecisions`; no console, fail-open subiu após o simulador.

## 2026-12-29 — Binding dos formulários do console

- **Branch / PR:** `main`
- **Resumo técnico:** `simulator-form` e `policy-edit-form` passam a declarar `[formGroup]`. Sem isso o submit nativo esvaziava os campos e o Angular não disparava o tráfego.
- **Validação:** testes de binding/submit dos dois formulários; simulador no browser com 3 respostas 200 em fail-open.

## 2026-12-29 — Testes de integração do Gateway

- **Branch / PR:** `main`
- **Resumo técnico:** Fixture sobe DemoBackend, Admin.Api e Gateway em portas livres. Cobre health, Prometheus, proxy `/demo` e `/api`, CORS e fail-open. HTTP 429 com Redis real fica em `RedisFact` e é ignorado sem Redis.
- **Validação:** `dotnet test` — 14 unitários aprovados; 5 integração aprovados; 1 ignorado sem Redis.

## 2026-12-29 — Página de métricas

- **Branch / PR:** `main`
- **Resumo técnico:** `GET /api/metrics/summary` no console, cards de allowed/rejected/fail-open/Redis.
- **Validação:** `npm test -- --watch=false` e `npm run build`.

## 2026-12-29 — Simulador de tráfego

- **Branch / PR:** `main`
- **Resumo técnico:** Disparo sequencial para `/demo/ping` e `/demo/orders` com `X-Api-Key`, leitura de `X-RateLimit-*`, `Retry-After` e fail-open.
- **Validação:** `npm test -- --watch=false` e `npm run build`.

## 2026-12-29 — Políticas com Dialog-wrapper

- **Branch / PR:** `main`
- **Resumo técnico:** Listagem e edição de políticas via Gateway. Modal genérico `app-dialog-wrapper` com foco, Escape e WCAG.
- **Validação:** `npm test -- --watch=false` e `npm run build`. Sem Redis, a API devolve 503 e a tela mostra a degradação.

## 2026-12-29 — Console overview e health

- **Branch / PR:** `main`
- **Resumo técnico:** Shell Angular, overview de saúde de Gateway/Admin/Demo via Gateway. CORS no Gateway para `http://localhost:4200`.
- **Validação:** `npm test -- --watch=false` e `npm run build`.

## 2026-12-29 — Scaffold Angular 22

- **Branch / PR:** `main`
- **Resumo técnico:** App standalone em `web/` com CLI 22.3.2, SCSS e Vitest.
- **Validação:** `npm test -- --watch=false` e `npm run build`.

## 2026-12-29 — Compose Redis, Prometheus e Grafana

- **Branch / PR:** `main`
- **Resumo técnico:** `docker-compose.yml` e scrape do Gateway em `host.docker.internal:5080`.
- **Validação:** JSON do dashboard validado. Docker ausente neste ambiente; compose versionado sem subir os containers.

## 2026-12-29 — Prometheus, Admin API, fail-open, YARP e Redis Lua

- **Branch / PR:** `main`
- **Resumo técnico:** Token Bucket Lua, middleware de cota, 429, fail-open, Admin de políticas/métricas e `/metrics`.
- **Validação:** `dotnet test` unitário. Fail-open verificado com Redis indisponível. Lua/429 compartilhado dependem de Redis.

## 2026-12-29 — Base .NET e DemoBackend

- **Branch / PR:** `main`
- **Resumo técnico:** Solution Clean Architecture, health e endpoints `/demo/ping` e `/demo/orders`.
- **Validação:** build e chamadas HTTP locais.
