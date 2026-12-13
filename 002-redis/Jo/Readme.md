# Redis as a Caching Layer

Two examples of using Redis as a shared, in-memory layer between several instances of the same service.

**Why Redis?** When a service runs as more than one instance, each instance has its own memory. Redis is one place that all instances read and write, it is fast because it keeps data in memory, and its keys can expire automatically.

## Here are two use cases to use redis:

| | Use case 1 | Use case 2 |
|---|---|---|
| Folder | `SeperatedRateLimiterWithRedis` | `TwoServicesReplicaWithSharedRedis` |
| Redis stores | Rate limiter counters | Cached data (product prices) |
| Goal | One shared limit across all gateway instances | Avoid querying the database on every request |

