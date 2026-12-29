# AWS mapping

Esta entrega documenta o mapeamento de nuvem. Não há deploy AWS neste repositório.

## Redis

O Redis local corresponde ao Amazon ElastiCache for Redis. O Gateway e a Admin.Api devem receber a connection string por configuração, no mesmo formato usado em `Redis:ConnectionString`.

## Compute

Gateway, Admin.Api e DemoBackend podem rodar em Amazon ECS/Fargate ou AWS App Runner. O Gateway permanece como único serviço público. Admin.Api e DemoBackend ficam em rede privada ou com acesso restrito ao Gateway.

O console Angular pode ser publicado como arquivos estáticos em Amazon S3 com Amazon CloudFront, apontando a API para o Gateway.

## Observability

- `/metrics` do Gateway pode ser coletado por um Prometheus gerenciado ou convertido em métricas do Amazon CloudWatch.
- Logs estruturados dos três serviços devem ir para CloudWatch Logs.
- Alarmes sugeridos: aumento de `ratelimit_rejected_total`, qualquer incremento de `ratelimit_fail_open_total` e `ratelimit_redis_available = 0`.

## Failure strategy

Fail-open continua válido na nuvem: uma falha do ElastiCache não deve derrubar o DemoBackend. O alarme de degradação é o mecanismo de reação operacional.
