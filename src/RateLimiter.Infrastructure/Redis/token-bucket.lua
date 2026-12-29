local key = KEYS[1]
local limit = tonumber(ARGV[1])
local refill_rate = tonumber(ARGV[2])
local now_ms = tonumber(ARGV[3])

local data = redis.call('HMGET', key, 'tokens', 'ts')
local tokens = tonumber(data[1])
local last_refill = tonumber(data[2])

if tokens == nil or last_refill == nil then
  tokens = limit
  last_refill = now_ms
end

local elapsed_seconds = math.max(0, (now_ms - last_refill) / 1000)
tokens = math.min(limit, tokens + (elapsed_seconds * refill_rate))

local allowed = 0
local remaining = 0
local retry_after = 0

if tokens >= 1 then
  tokens = tokens - 1
  allowed = 1
  remaining = math.floor(tokens)
else
  remaining = 0
  retry_after = math.max(1, math.ceil((1 - tokens) / refill_rate))
end

local missing_tokens = math.max(0, limit - tokens)
local reset_unix = math.floor((now_ms / 1000) + (missing_tokens / refill_rate))
local ttl_seconds = math.max(1, math.ceil(limit / refill_rate) * 2)

redis.call('HSET', key, 'tokens', tokens, 'ts', now_ms)
redis.call('EXPIRE', key, ttl_seconds)

return { allowed, remaining, retry_after, reset_unix, limit }
