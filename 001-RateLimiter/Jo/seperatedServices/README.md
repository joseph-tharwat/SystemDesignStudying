# Separated Rate Limiter

Rate limiting as a standalone gateway, using [YARP](https://microsoft.github.io/reverse-proxy/) as a reverse proxy.

```
Client  ──►  ApiGetway (rate limiting + reverse proxy)  ──►  HelloService
```

## Projects

| Project | Description |
|---|---|
| `HelloService` | A simple API representing the service whose endpoints need rate limiting. |
| `ApiGetway` | Applies the rate limits and forwards the allowed requests to `HelloService`. |

## Configuration

Set the URL of `HelloService` in:

```
\seperatedServices\SeperatedRateLimiter\ApiGetway\appsettings.json
```

Change the destination `Address` under `ReverseProxy`:

```json
"Destinations": {
  "api1": { "Address": "http://dev-josepht:7079/" }
}
```

## Publish

Publish **both** services, each to its own folder. Run from the `SeperatedRateLimiter` folder:

```CMD
dotnet publish HelloService/HelloService.csproj -c Release -o D:\publish\HelloService
dotnet publish ApiGetway/ApiGetway.csproj -c Release -o D:\publish\ApiGetway
```

## Test

Send requests to the **gateway**, not directly to `HelloService`:

```
http://dev-josepht:7074/Hello/HelloSlidingWindow
```

Once the limit is exceeded, the gateway returns `429 Too Many Requests`.

> In production it must block direct external access to `HelloService`, otherwise clients can bypass the rate limits.


## Run with Docker

From the `SeperatedRateLimiter` folder (where `docker-compose.yml` is), build and start the containers:

```bash
docker compose up -d --build
```

Then test using curl:

```bash
curl -i http://localhost:5000/Hello/HelloSlidingWindow
```

Run it several times quickly. Once the limit is exceeded, the response is `429 Too Many Requests`.
