# Two Rate Limiter Gateways with a Shared Redis

Two gateway instances apply the rate limits and store their counters in the **same Redis**. Allowed requests are forwarded to `HelloService`.

```
              ┌─► ApiGateway 1 (:5000) ─┐
Client ───────┤                         ├──► Redis (shared counters)
              └─► ApiGateway 2 (:5001) ─┘
                          │
                          ▼ (allowed requests only)
                    HelloService (:8080, internal)
```

## Why a shared Redis?

With in-memory limiters, each gateway counts on its own, so 2 gateways allow **twice** the limit. With a shared Redis, both gateways read and update the same counter, so the limit applies to the client **no matter which gateway** receives the request.

## Services

| Service | Role | Exposed to host |
|---|---|---|
| `apigateway1` | Rate limiter + reverse proxy (YARP) | `5000` |
| `apigateway2` | Same image, second instance | `5001` |
| `hello` | The service being protected | none (internal only) |
| `redis` | Shared rate limit counters | none (internal only) |

`hello` and `redis` have no `ports`, so clients can only reach them through a gateway and can't skip the limits.

## Run

```bash
docker compose up -d --build
```

## Test that the limit is shared

```bash
curl -i http://localhost:5000/Hello/HelloSlidingWindow
curl -i http://localhost:5001/Hello/HelloSlidingWindow
```
Send requests **alternating between the two gateways**: it must conseder both of them in the counter of the rateLimiter.


