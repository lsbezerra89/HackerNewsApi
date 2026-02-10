# Hacker News Best Stories API

ASP.NET Core 8 API that returns the top **n** stories from [Hacker News](https://github.com/HackerNews/API), sorted by score. The caller passes `n` as a query parameter.

## How it works

The API fetches the best story IDs from HN, loads item details (with a limit on how many IDs it requests), filters out deleted/dead items or items without a title, sorts by score descending, and returns the top `n`. Responses are cached in memory (configurable TTL) to reduce load on the HN API. HTTP calls to HN use retries with exponential backoff and a circuit breaker. Concurrency to the HN API is limited via a semaphore.

**Endpoints**

- **GET** `/health` — Checks if the Hacker News API is reachable.
- **GET** `/api/stories/best?n={n}` — Returns the best `n` stories (1–200, default 10). Response is a JSON array with `title`, `uri`, `postedBy`, `time` (ISO-8601 UTC), `score`, and `commentCount`.

## How to run

**Requirements:** [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

**Local:**

```bash
dotnet restore
dotnet build
cd Santander.HackerNewsApi
dotnet run
```

By default the API runs at `https://localhost:5001`. Swagger is at `https://localhost:5001/swagger` in Development.

**Docker:**

```bash
docker build -t hackernews-api .
docker run -p 8080:8080 hackernews-api
```

Then use `http://localhost:8080/api/stories/best?n=10`.

**Tests:**

```bash
dotnet restore
dotnet test
```

## Possible future improvements

- **Distributed cache (e.g. Redis)** so multiple instances share cache and cut down HN API calls further.
- **Rate limiting** on our API (per IP or key) to avoid abuse.
- **Warm cache** — background job that periodically refreshes best stories and popular items.
- **OpenAPI/Swagger** in production with access control if needed.
- **Metrics** (e.g. Prometheus/OpenTelemetry) for latency, cache hit rate, and errors.
