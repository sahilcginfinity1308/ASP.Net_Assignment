# Sahil Catalog API

An ASP.NET Core Web API project built for product catalog CRUD operations.

## Highlights

- Clean layered structure with `Controllers`, `Models`, `Repositories`, and `Options`
- In-memory repository for fast learning and local development
- Swagger UI enabled for quick API testing
- Health endpoint for basic API status checks

## Endpoints

- `GET /api/products`
- `GET /api/products/{id}`
- `POST /api/products`
- `PUT /api/products/{id}`
- `DELETE /api/products/{id}`
- `GET /api/products/health`

## Run Locally

```bash
dotnet restore
dotnet run
```

Then open Swagger at:

- `http://localhost:5101/swagger`
- `https://localhost:7119/swagger`

## Swagger Screenshots

### API Overview

![Swagger Overview](docs/screenshots/swagger-overview.png)

### GET /api/products

![GET Products](docs/screenshots/swagger-get-products.png)

### POST /api/products

![POST Products](docs/screenshots/swagger-post-products.png)

### GET /api/products/{id}

![GET Product By Id](docs/screenshots/swagger-get-product-by-id.png)

### PUT /api/products/{id}

![PUT Product](docs/screenshots/swagger-put-product.png)

### DELETE /api/products/{id}

![DELETE Product](docs/screenshots/swagger-delete-product.png)

### GET /api/products/health

![Health Endpoint](docs/screenshots/swagger-health.png)
