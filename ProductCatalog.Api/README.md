# Product Catalog API

A minimal ASP.NET Core microservice for managing products. Product data is held in memory and is cleared when the service restarts.

## Requirements

- .NET 10 SDK

## Run locally

From this directory:

```powershell
dotnet restore
dotnet run
```

The HTTP service listens on `http://localhost:5080`.

## Test with Swagger or Postman

When running with the included `http` launch profile, Swagger UI is available in Development at:

```text
http://localhost:5080/swagger
```

In Swagger UI, expand an endpoint, choose **Try it out**, enter any required values, and choose **Execute**. Swagger is disabled outside the Development environment.

For Postman, create requests using `http://localhost:5080` as the base URL:

| Method | Path | Body |
| --- | --- | --- |
| GET | `/health` | — |
| GET | `/api/products` | — |
| POST | `/api/products` | `{"name":"Widget","price":9.99}` |
| GET | `/api/products/{id}` | — |
| PUT | `/api/products/{id}` | `{"name":"Widget Plus","price":12.50}` |
| DELETE | `/api/products/{id}` | — |

For POST and PUT, select **Body → raw → JSON**. Use the `id` returned by POST for the product-specific requests. Product data is in memory and is cleared when the service restarts.

## Run tests

From the workspace root:

```powershell
dotnet test .\ProductCatalog.Api.Tests\ProductCatalog.Api.Tests.csproj
```

## Endpoints

- `GET /health` — service health
- `GET /api/products` — list products
- `GET /api/products/{id}` — get a product
- `POST /api/products` — create a product (`{"name":"Widget","price":9.99}`)
- `PUT /api/products/{id}` — replace a product (`{"name":"Widget","price":10.99}`)
- `DELETE /api/products/{id}` — delete a product

## Run with Docker

From this directory:

```powershell
docker build -t product-catalog-api .
docker run --rm -p 5080:8080 product-catalog-api
```
