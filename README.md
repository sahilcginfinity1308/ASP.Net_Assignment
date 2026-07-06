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
