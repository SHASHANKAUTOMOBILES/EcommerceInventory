[![.NET Build and Test](https://github.com/SHASHANKAUTOMOBILES/EcommerceInventory/actions/workflows/dotnet.yml/badge.svg)](https://github.com/SHASHANKAUTOMOBILES/EcommerceInventory/actions/workflows/dotnet.yml)

# E-Commerce Inventory Management API

![.NET](https://img.shields.io/badge/.NET-11.0-512BD4)
![Language](https://img.shields.io/badge/Language-C%23-blue)
![Database](https://img.shields.io/badge/Database-SQLite-003B57)
![Tests](https://img.shields.io/badge/Tests-11%20Passed-brightgreen)
![API](https://img.shields.io/badge/API-REST-orange)

## Project Overview

A RESTful E-Commerce Inventory Management API built using ASP.NET Core, C#, Entity Framework Core, and SQLite.

The application manages product inventory, processes customer orders, automatically updates stock, calculates order totals, and prevents overselling using optimistic concurrency control.

## Key Features

- Product inventory retrieval
- Product lookup by ID
- Order placement and retrieval
- Automatic stock deduction
- Automatic order amount calculation
- Quantity and product validation
- Insufficient stock prevention
- Optimistic concurrency control
- Concurrent order handling
- Overselling prevention
- SQLite database persistence
- Interactive Scalar API documentation
- OpenAPI specification
- Automated controller and integration testing
- GitHub Actions CI workflow

## Technology Stack

| Technology | Version |
|---|---|
| .NET | 11.0 |
| ASP.NET Core | 11.0 |
| Language | C# |
| Entity Framework Core | 10.0.0 |
| Database | SQLite |
| Scalar.AspNetCore | 3.5.0 |
| API Documentation | OpenAPI and Scalar |
| Testing Framework | xUnit |
| CI | GitHub Actions |
| IDE | Visual Studio Code |

## Application Architecture

```mermaid
flowchart TD
    A[Client / Scalar API] --> B[ASP.NET Core REST API]
    B --> C[Products Controller]
    B --> D[Orders Controller]
    C --> E[Entity Framework Core]
    D --> E
    E --> F[(SQLite Database)]
```

## Project Structure

```text
EcommerceInventory/
├── ECommerceInventory.API/
│   ├── Controllers/
│   │   ├── ProductsController.cs
│   │   └── OrdersController.cs
│   ├── models/
│   ├── data/
│   ├── Migrations/
│   ├── Program.cs
│   ├── appsettings.json
│   └── ECommerceInventory.API.http
├── ECommerceInventory.Tests/
│   ├── OrdersControllerTests.cs
│   ├── OrdersIntegrationTests.cs
│   └── UnitTest1.cs
├── Ecommerceinventory.slnx
└── README.md
```

## Getting Started

### Prerequisites

- .NET 11 SDK
- Entity Framework Core CLI tools
- Git
- Visual Studio Code or Visual Studio

### Clone Repository

```bash
git clone https://github.com/SHASHANKAUTOMOBILES/EcommerceInventory.git
cd EcommerceInventory
```

### Restore Dependencies

```bash
dotnet restore
```

### Build Project

```bash
dotnet build
```

### Initialize Database

```bash
dotnet ef database update --project ECommerceInventory.API
```

### Run Application

```bash
ASPNETCORE_ENVIRONMENT=Development dotnet run --project ECommerceInventory.API --no-launch-profile --urls http://127.0.0.1:5051
```

## Interactive API Documentation

Open the following URLs after starting the application:

| Resource | URL |
|---|---|
| Scalar API Reference | http://127.0.0.1:5051/scalar/v1 |
| OpenAPI JSON | http://127.0.0.1:5051/openapi/v1.json |
| Products | http://127.0.0.1:5051/api/products |
| Orders | http://127.0.0.1:5051/api/orders |

Scalar provides interactive API documentation and allows developers to send HTTP requests and inspect responses directly from the browser.

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/products | Retrieve all products |
| GET | /api/products/{id} | Retrieve a product by ID |
| GET | /api/orders | Retrieve all orders |
| POST | /api/orders | Place a new order |

## Order Placement Example

### Request

POST /api/orders

```json
{
  "productId": 1,
  "quantity": 3
}
```

### Example Successful Response

Assuming an initial stock of five laptops:

```json
{
  "message": "Order placed successfully",
  "orderId": 1,
  "product": "Laptop",
  "quantity": 3,
  "totalAmount": 135000,
  "remainingStock": 2,
  "version": 1
}
```

## Initial Seed Data

| ID | Product | Price (INR) | Stock |
|---|---|---:|---:|
| 1 | Laptop | 45000 | 5 |
| 2 | Mobile | 15000 | 10 |
| 3 | Keyboard | 800 | 20 |

Actual stock changes as orders are placed.

## HTTP Status Codes

| Status Code | Description |
|---|---|
| 200 OK | Successful operation |
| 400 Bad Request | Invalid quantity |
| 404 Not Found | Product does not exist |
| 409 Conflict | Insufficient stock or concurrency conflict |

## Optimistic Concurrency Control

The application uses a Version property configured as an Entity Framework Core concurrency token.

Whenever an order is successfully processed:

1. Available stock is validated.
2. The total order amount is calculated.
3. Product stock is reduced.
4. The product version is incremented.
5. Changes are persisted to the database.

If a concurrent request attempts to update an outdated product version, Entity Framework Core raises a DbUpdateConcurrencyException.

The API handles the exception and returns HTTP 409 Conflict.

This mechanism helps prevent lost updates and overselling.

## Automated Testing

Run all automated tests:

```bash
dotnet test
```

### Verified Local Test Results

| Metric | Result |
|---|---|
| Total Tests | 11 |
| Passed | 11 |
| Failed | 0 |
| Skipped | 0 |
| Pass Rate | 100% |
| Build Status | Successful |

### Test Coverage Scenarios

- Successful order placement
- Invalid quantity validation
- Invalid product validation
- Insufficient stock validation
- Automatic stock reduction
- Product version increment
- Multiple order validation
- Stale version rejection
- Concurrent order integration testing
- Overselling prevention

## Manual API Verification

The following scenarios were verified using Scalar and browser requests:

- Retrieve all products
- Retrieve a specific product
- Retrieve existing orders
- Successfully place a new order
- Verify automatic stock reduction
- Verify product version increment
- Reject orders exceeding available stock
- Verify inventory remains unchanged after a rejected order

## Continuous Integration

The repository includes a GitHub Actions workflow for automated .NET build and testing.

The workflow badge at the top of this README displays the reported CI status.

## Engineering Concepts Demonstrated

- REST API design
- Dependency injection
- Object-oriented programming
- Relational database management
- Entity Framework Core
- Optimistic concurrency control
- Inventory consistency
- HTTP error handling
- Unit and integration testing
- Interactive API documentation
- Continuous integration

## Author

**Shashank Kumar Shekhar**

GitHub: https://github.com/SHASHANKAUTOMOBILES

## Conclusion

This project demonstrates backend development, database integration, inventory management, concurrency handling, automated testing, and REST API documentation using the .NET ecosystem.
