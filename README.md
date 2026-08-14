# Developer Evaluation Project

`READ CAREFULLY`

## Use Case
**You are a developer on the DeveloperStore team. Now we need to implement the API prototypes.**

As we work with `DDD`, to reference entities from other domains, we use the `External Identities` pattern with denormalization of entity descriptions.

Therefore, you will write an API (complete CRUD) that handles sales records. The API needs to be able to inform:

* Sale number
* Date when the sale was made
* Customer
* Total sale amount
* Branch where the sale was made
* Products
* Quantities
* Unit prices
* Discounts
* Total amount for each item
* Cancelled/Not Cancelled

It's not mandatory, but it would be a differential to build code for publishing events of:
* SaleCreated
* SaleModified
* SaleCancelled
* ItemCancelled

If you write the code, **it's not required** to actually publish to any Message Broker. You can log a message in the application log or however you find most convenient.

### Business Rules

* Purchases above 4 identical items have a 10% discount
* Purchases between 10 and 20 identical items have a 20% discount
* It's not possible to sell above 20 identical items
* Purchases below 4 items cannot have a discount

These business rules define quantity-based discounting tiers and limitations:

1. Discount Tiers:
   - 4+ items: 10% discount
   - 10-20 items: 20% discount

2. Restrictions:
   - Maximum limit: 20 items per product
   - No discounts allowed for quantities below 4 items

## Getting started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- Optional: [EF Core tools](https://learn.microsoft.com/ef/core/cli/dotnet) (`dotnet tool install --global dotnet-ef`)

### 1. Start PostgreSQL

From `template/backend`:

```bash
docker compose up -d ambev.developerevaluation.database
```

Credentials (also used by the API):

- Host: `localhost`
- Port: `5432`
- Database: `developer_evaluation`
- Username: `developer`
- Password: `ev@luAt10n`

### 2. Run the API with `dotnet run`

With PostgreSQL already running (step 1):

```bash
cd template/backend/src/Ambev.DeveloperEvaluation.WebApi
dotnet run
```

Migrations are applied automatically on startup.

- Swagger: http://localhost:5119/swagger
- Health: http://localhost:5119/health

Use **either** this mode **or** full Docker Compose below — not both at the same time for the API.

### 3. Run with Docker Compose (API + database)

```bash
cd template/backend
docker compose up --build
```

API: http://localhost:8080/swagger

The compose file also starts MongoDB (`nosql`) and Redis (`cache`). They come from the Ambev template and are **not used** by this Sales solution. PostgreSQL is the only database required.

### 4. Run tests

```bash
cd template/backend
dotnet test Ambev.DeveloperEvaluation.sln
```

Unit tests cover discount policy, sale aggregate behavior (create, totals, cancel sale/item) and application handlers (create, get, update, cancel).

## Users and Auth (template features)

Users and Auth already existed in the template. Sales does **not** require a JWT to call the endpoints (same pattern as the template Users API). You can still create a user and log in.

### Create user — `POST /api/users`

```json
{
  "username": "romano",
  "password": "Test@12345",
  "phone": "+5511999999999",
  "email": "romano@example.com",
  "status": "Active",
  "role": "Admin"
}
```

Rules from the template validators:

| Field | Valid values |
|---|---|
| `status` | `Active`, `Inactive`, `Suspended` (`Unknown` is invalid). Use `Active` to be able to log in. |
| `role` | `Customer`, `Manager`, `Admin` (`None` is invalid). |
| `phone` | International format, e.g. `+5511999999999` |
| `password` | Min 8 chars, at least one uppercase, one lowercase, one number, one special (`! ? * . @ # $ % ^ & + =`) |

There is no `GET /api/users` list in the template (only Create, Get by id, Delete).

### Login — `POST /api/Auth`

Use the **same email and password** from the user you created:

```json
{
  "email": "romano@example.com",
  "password": "Test@12345"
}
```

Successful response includes a JWT `token`. User must exist and have `status: Active`.

## Sales API

Base path: `/api/sales`

| Method | Route | Description |
|---|---|---|
| `POST` | `/api/sales` | Create a sale |
| `GET` | `/api/sales/{id}` | Get a sale by id |
| `GET` | `/api/sales` | List sales (`_page`, `_size`, `_order`, filters) |
| `PUT` | `/api/sales/{id}` | Update a sale |
| `DELETE` | `/api/sales/{id}` | Cancel a sale (soft cancel, not physical delete) |
| `DELETE` | `/api/sales/{id}/items/{itemId}` | Cancel a sale item |

Discounts and totals are **never** accepted from the client. The domain calculates them.

### Create example

```json
POST /api/sales
{
  "saleNumber": "SALE-20260813-001",
  "saleDate": "2026-08-13T14:00:00Z",
  "customerId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "customerName": "Joao Silva",
  "branchId": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
  "branchName": "Filial Centro",
  "items": [
    {
      "productId": "0f14d0ab-9605-4a62-a9e4-5ed26688389b",
      "productName": "Cerveja",
      "quantity": 10,
      "unitPrice": 5.50
    }
  ]
}
```

Expected item total for the example: `10 * 5.50 * 0.80 = 44.00` (20% discount).

### List filters (from general API docs)

```
GET /api/sales?_page=1&_size=10&_order=saleDate desc,totalAmount asc
GET /api/sales?customerName=Joao*&_minDate=2026-01-01&_maxTotalAmount=1000
GET /api/sales?cancelled=false&branchName=*Centro
```

Supported `_order` fields: `saleNumber`, `saleDate`, `customerName`, `branchName`, `totalAmount`, `cancelled`.

String filters accept `*` as wildcard (`value*`, `*value`, `*value*`). Numeric/date ranges use `_min` / `_max` prefixes.

## Architecture

The solution follows the template Clean Architecture + CQRS:

```
WebApi → Application (MediatR) → Domain
                              ↓
                            ORM (EF Core / PostgreSQL)
```

- **Domain**: `Sale` aggregate, `SaleItem`, `ExternalIdentity` value object, `QuantityDiscountPolicy`, domain events, specifications
- **Application**: one folder per use case (`CreateSale`, `GetSale`, `ListSales`, `UpdateSale`, `CancelSale`, `CancelSaleItem`)
- **ORM**: EF configurations, `SaleRepository` (pagination, filtering, ordering), PostgreSQL
- **WebApi**: thin controllers, FluentValidation on requests, Swagger, exception middleware

Customer, product and branch are **external identities**: only `Id` + denormalized `Name` are stored. They are not aggregates in this bounded context.

Domain events (`SaleCreated`, `SaleModified`, `SaleCancelled`, `ItemCancelled`) are published through `ISaleEventPublisher`. The current implementation logs structured messages with Serilog, ready to be replaced by Azure Service Bus / Rebus without changing handlers.

## Overview
This section provides a high-level overview of the project and the various skills and competencies it aims to assess for developer candidates.

See [Overview](/.doc/overview.md)

## Tech Stack
This section lists the key technologies used in the project, including the backend, testing, frontend, and database components.

See [Tech Stack](/.doc/tech-stack.md)

## Frameworks
This section outlines the frameworks and libraries that are leveraged in the project to enhance development productivity and maintainability.

See [Frameworks](/.doc/frameworks.md)

## Project Structure
This section describes the overall structure and organization of the project files and directories.

See [Project Structure](/.doc/project-structure.md)
