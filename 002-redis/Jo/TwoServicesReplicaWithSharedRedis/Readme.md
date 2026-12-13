# Products Service on Docker Swarm

`simple-service` runs as several replicas on Docker Swarm. Every replica reads prices from a shared Redis cache, and on a cache miss from a SQL Server database.

```
Client ──► localhost:5000 ──► simple-service replicas ──► Redis (shared cache)
                                                     └──► SQL Server (on cache miss)
```

## Services

| Service | Description |
|---|---|
| `simple-service` | API with `GET /Product/Get/{id}`. Runs as multiple replicas |
| `redis` | Shared cache (values expire after 15 seconds) |
| `db` | SQL Server with the `ShopDb` database and `Products` table created from `createScripts.sql` |

## Run with Docker Swarm

From the parent folder (where `docker-compose.yml` is):

```bash
docker compose build
docker swarm init
docker stack deploy -c docker-compose.yml products
```

- `docker compose build` builds the images. `docker stack deploy` can't build them, so this step is required.
- `docker swarm init` is needed once per machine. If it complains about several IP addresses, use `docker swarm init --advertise-addr 127.0.0.1`.
- `products` is the stack name. Its services are named `products_simple-service`, `products_redis` and `products_db`.


```bash
docker stack services products
```

`simple-service` should show all its replicas, for example `2/2`.

## Test

```bash
curl -i http://localhost:5000/Product/Get/1
```

- **First call:** slower (about 2 seconds), because the value is fetched from the database.
- **Second call:** faster, because the value is returned from the cache.
- **Machine name:** each response includes an ID. It is the machine name (container ID) of the replica that handled the request, which shows that requests are executed by different replicas.


> Cached values expire after 15 seconds, so wait longer than that to see a database call again. The cache is shared, so a replica can return a value that another replica cached.

