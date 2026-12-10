[![.NET Build and Test](https://github.com/SHASHANKAUTOMOBILES/EcommerceInventory/actions/workflows/dotnet.yml/badge.svg)](https://github.com/SHASHANKAUTOMOBILES/EcommerceInventory/actions/workflows/dotnet.yml)


# E-Commerce Inventory Management API

## Project Overview

A RESTful E-Commerce Inventory Management API built using ASP.NET Core, Entity Framework Core, and SQLite.

The application manages products, processes customer orders, updates inventory, and prevents overselling through optimistic concurrency control.

## Key Features

- Product inventory management
- Order placement and retrieval
- Automatic stock deduction
- Order amount calculation
- Quantity validation
- Insufficient stock validation
- Optimistic concurrency control
- Concurrent order handling
- Overselling prevention
- SQLite database persistence
- Automated controller and integration testing

## Technology Stack

| Technology | Version |
|---|---|
| .NET | 11.0 |
| ASP.NET Core | 11.0 |
| C# | .NET 11 compatible |
| Entity Framework Core | 10.0.0 |
| Database | SQLite |
| Testing Framework | xUnit |
| API Documentation | OpenAPI |
| IDE | Visual Studio Code |

## Project Structure

```text
Ecommerceinventory/
├── ECommerceInventory.API/
│   ├── Controllers/
│   │   ├── ProductsController.cs
│   │   └── OrdersController.cs
│   ├── models/
│   ├── data/
│   ├── Migrations/
│   ├── Program.cs
│   └── appsettings.json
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

### Restore Dependencies

```bash
dotnet restore
```

### Build the Project

```bash
dotnet build
```

### Initialize the Database

```bash
dotnet ef database update --project ECommerceInventory.API
```

### Run the API

```bash
cd ECommerceInventory.API
ASPNETCORE_ENVIRONMENT=Development dotnet run --no-launch-profile --urls http://127.0.0.1:5050
```

Base URL:

```text
http://127.0.0.1:5050
```

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/products | Retrieve products |
| GET | /api/orders | Retrieve orders |
| POST | /api/orders | Place a new order |

## Place an Order

### Request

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

## HTTP Status Codes

| Status Code | Description |
|---|---|
| 200 OK | Successful operation |
| 400 Bad Request | Invalid quantity |
| 404 Not Found | Product does not exist |
| 409 Conflict | Insufficient stock or concurrency conflict |

## Initial Seed Data

| ID | Product | Price (INR) | Stock |
|---|---|---|---|
| 1 | Laptop | 45000 | 5 |
| 2 | Mobile | 15000 | 10 |
| 3 | Keyboard | 800 | 20 |

## Concurrency Control

The application implements optimistic concurrency control using a Version property configured as a concurrency token.

Whenever an order is successfully processed, the product stock is reduced and its version is incremented.

If another request attempts to update an outdated product version, Entity Framework Core raises a DbUpdateConcurrencyException.

The API handles this exception and returns HTTP 409 Conflict.

This mechanism helps prevent lost updates and overselling during concurrent order placement.

## Automated Testing

Run all tests from the solution directory:

```bash
dotnet test
```

### Verified Test Results

| Metric | Result |
|---|---|
| Total Tests | 11 |
| Passed | 11 |
| Failed | 0 |
| Skipped | 0 |
| Pass Rate | 100% |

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

## Conclusion

The E-Commerce Inventory Management API demonstrates REST API development, relational database management, inventory consistency, optimistic concurrency control, and automated software testing.

## Author

**Shashank Kumar Shekhar**

Developed using ASP.NET Core, C#, Entity Framework Core, SQLite, and xUnit.
