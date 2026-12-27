<div align="center">

# 🛒 E-Commerce API

### A Scalable Backend API Built with ASP.NET Core 10

A backend e-commerce solution covering product catalog management, authentication, Redis-powered baskets, order processing, and Stripe payment integration — structured with a layered architecture.

<p>
  <a href="https://dotnet.microsoft.com/"><img src="https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&amp;logo=dotnet&amp;logoColor=white" alt=".NET 10" /></a>
  <a href="https://learn.microsoft.com/aspnet/core"><img src="https://img.shields.io/badge/ASP.NET_Core-Web_API-512BD4?style=for-the-badge&amp;logo=dotnet&amp;logoColor=white" alt="ASP.NET Core Web API" /></a>
  <a href="https://learn.microsoft.com/ef/core/"><img src="https://img.shields.io/badge/Entity_Framework_Core-10-6B46C1?style=for-the-badge&amp;logo=nuget&amp;logoColor=white" alt="Entity Framework Core" /></a>
  <a href="https://www.microsoft.com/sql-server"><img src="https://img.shields.io/badge/SQL_Server-Database-CC2927?style=for-the-badge&amp;logo=data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAABwAAAAcCAQAAADYBBcfAAACjUlEQVR42o2UWUiUYRSGn%2B9nnNQpI7FCJkttRLCVosYW2iESwaQugiwtmxaCoC4qIosW2iSDqIy8sMiKIkuKIIgowezGiFBntD0CyQjLRrFcervIQsx%2FnHP1wTkP53znvLyGfiGLWQxhhCkn%2FJBTG5SvONACJYauNX2wCezHzxcsLLpJMLtCgVafdzIfqWAsVygDhmlUmB1By5lKEh2kc5ePTGKH6QoLBGWTwmVa2ISbJlKJRjznMbVGIUHQRtw4OMYy7tHBCqJJAaYToMQEQoGRvKeC27hwMY1zuBhqqkCTKaSdnea1DQjazR0yKeAb2aZGxznAYtL4TpAo5vPAXLK75kZF6JBuaYkqdV9%2BndRsUJROy4A2a5Md6FOB3DqoRJ3VB73QXACdUnJvPkOzwTEAmU41C0lhHT9YRSPn1cYUbjJUuYykhc%2F0DADKSYDV9LABD2PMU1kUUYzFM2qoMi%2F%2F1v3fcSVOfvIKwziaVIyXq%2FhM3WAyj9c57VOctuiRXsinWJUPrlUUQS7vCFJEJPfIo5WEgQ7WD5TFBfKZyRTemFN089bcwJA6CCgHF%2FGQST3H8WspcXRrNbHY%2FK53OXKxhir8BEk2AQI6QBbNlJo2u3NbABrNDHOeajwcpUQ%2BleLlOl0kAb%2FsNxmtrQBK1Hs1qFDzZKlMEaBxylOZ%2Fai7eKkcYrCoxclR06K51IIycdJKvX3HJ%2FIAaK9ilKa78qpSR7Rd8aDd8tqDZ3QYlKHxILf26Ksatbg3d02W%2FagFPFQ7dUzUIjqpIJX1zNFamnHw2vwKJbRhKlH1HyfVIcWDkpSjLJ2wd9d%2FglIa%2BUTxDgd%2BYvhEpenUNnM6PHs0TGYmw%2BkkSBBDg6m1A38Ds2kgNOsIRoEAAAAASUVORK5CYII%3D&amp;logoColor=white" alt="SQL Server" /></a>
</p>
<p>
  <a href="https://redis.io/"><img src="https://img.shields.io/badge/Redis-Caching-DC382D?style=for-the-badge&amp;logo=redis&amp;logoColor=white" alt="Redis" /></a>
  <a href="https://stripe.com/"><img src="https://img.shields.io/badge/Stripe-Payments-635BFF?style=for-the-badge&amp;logo=stripe&amp;logoColor=white" alt="Stripe" /></a>
  <a href="https://jwt.io/"><img src="https://img.shields.io/badge/JWT-Authentication-000000?style=for-the-badge&amp;logo=jsonwebtokens&amp;logoColor=white" alt="JWT" /></a>
  <a href="https://swagger.io/"><img src="https://img.shields.io/badge/Swagger-API_Docs-85EA2D?style=for-the-badge&amp;logo=swagger&amp;logoColor=black" alt="Swagger" /></a>
</p>

[Explore the API](#-api-endpoints) · [Architecture](#-architecture) · [Getting Started](#-getting-started)

</div>

---

## ✨ Overview

**E-Commerce API** is a backend project developed with **ASP.NET Core Web API and .NET 10**. It provides the core services required by an online store, from managing products and customer accounts to maintaining shopping baskets, creating orders, and processing payments.

The solution is organized into four projects to separate domain models, application use cases, infrastructure concerns, and HTTP presentation.

> **Project focus:** Backend development, RESTful API design, clean separation of concerns, persistence, caching, authentication, and payment integration.

## 🚀 Core Features

<table>
  <tr>
    <td width="50%">
      <h3>📦 Product Catalog</h3>
      <ul>
        <li>Create, retrieve, update, and delete products.</li>
        <li>Browse product brands and types.</li>
        <li>Upload product images with file validation.</li>
        <li>Return product details with related brand and type data.</li>
      </ul>
    </td>
    <td width="50%">
      <h3>🔎 Filtering & Pagination</h3>
      <ul>
        <li>Filter by brand and product type.</li>
        <li>Filter by minimum and maximum price.</li>
        <li>Search products by name.</li>
        <li>Sort by name or price, ascending or descending.</li>
        <li>Paginate product results.</li>
      </ul>
    </td>
  </tr>
  <tr>
    <td width="50%">
      <h3>🔐 Authentication & Users</h3>
      <ul>
        <li>Register and login with ASP.NET Core Identity.</li>
        <li>Generate and validate JWT access tokens.</li>
        <li>Include user identity and role claims in tokens.</li>
        <li>Retrieve the current user and manage addresses.</li>
      </ul>
    </td>
    <td width="50%">
      <h3>🧺 Shopping Basket</h3>
      <ul>
        <li>Create and update customer baskets.</li>
        <li>Persist basket data in Redis.</li>
        <li>Serialize basket data for storage.</li>
        <li>Apply a 30-day basket expiration (TTL).</li>
        <li>Retrieve and delete baskets.</li>
      </ul>
    </td>
  </tr>
  <tr>
    <td width="50%">
      <h3>🧾 Order Management</h3>
      <ul>
        <li>Create orders from customer baskets.</li>
        <li>Retrieve orders belonging to the authenticated user.</li>
        <li>Retrieve order details by ID.</li>
        <li>Support delivery methods and shipping addresses.</li>
        <li>Track order and payment status.</li>
      </ul>
    </td>
    <td width="50%">
      <h3>💳 Stripe Payments</h3>
      <ul>
        <li>Create or update Stripe PaymentIntents.</li>
        <li>Calculate payment amounts including delivery fees.</li>
        <li>Process Stripe webhook events.</li>
        <li>Handle successful and failed payment events.</li>
        <li>Clear the basket after webhook processing.</li>
      </ul>
    </td>
  </tr>
</table>

## 🏛️ Architecture

The solution follows a **layered architecture inspired by Clean Architecture principles**, keeping business rules separate from infrastructure and HTTP concerns.

```mermaid
flowchart TB
    Client["Client / API Consumer"]
    API["E_Commerce.API<br/>ASP.NET Core Web API"]
    APP["E_Commerce.Application<br/>Services · DTOs · Interfaces · Specifications"]
    DOMAIN["E_Commerce.Domain<br/>Entities · Business Rules"]
    INFRA["E_Commerce.Infrastructure<br/>EF Core · Repositories · Redis · Stripe"]
    SQL[("SQL Server")]
    REDIS[("Redis")]
    STRIPE["Stripe API"]

    Client --> API
    API --> APP
    APP --> DOMAIN
    INFRA --> APP
    INFRA --> DOMAIN
    INFRA --> SQL
    INFRA --> REDIS
    INFRA --> STRIPE
```

### Solution Projects

| Project | Responsibility |
| --- | --- |
| **E_Commerce.API** | HTTP endpoints, controllers, request handling, JWT authentication setup, Swagger and OpenAPI configuration. |
| **E_Commerce.Application** | Application services, interfaces, DTOs, specifications, mapping profiles, and application result handling. |
| **E_Commerce.Domain** | Core entities, order models, basket models, enums, and domain behavior. |
| **E_Commerce.Infrastructure** | SQL Server persistence, EF Core configurations and migrations, repositories, Unit of Work, Redis, Identity, Stripe, image storage, and data seeding. |

### Design Patterns & Engineering Practices

| Practice | How it is used |
| --- | --- |
| **Repository Pattern** | Encapsulates data access behind repository interfaces. |
| **Generic Repository** | Reuses common data access operations across entities. |
| **Unit of Work** | Coordinates repository operations and commits changes through one DbContext. |
| **Specification Pattern** | Encapsulates product filtering, related-data includes, sorting, and pagination. |
| **Dependency Injection** | Registers application and infrastructure services through dedicated extension methods. |
| **DTOs & AutoMapper** | Separates API contracts from domain entities and maps between models. |
| **Result Pattern** | Represents operation success and errors, with API responses mapped to suitable HTTP status codes. |
| **Async Programming** | Uses asynchronous database, Redis, image, and payment operations. |

## 🧰 Technology Stack

| Category | Technologies |
| --- | --- |
| Framework | .NET 10, ASP.NET Core Web API |
| Language | C# |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core 10 |
| Authentication | ASP.NET Core Identity, JWT Bearer |
| Caching / Basket Storage | Redis, StackExchange.Redis |
| Payments | Stripe.net, Stripe PaymentIntents, Webhooks |
| Object Mapping | AutoMapper |
| API Documentation | Swagger, OpenAPI |
| API Responses | Custom Result Pattern |
| File Handling | Local product image storage |
| Development | Visual Studio, Git, GitHub |

## 🔌 API Endpoints

Base route: `/api`

### Authentication — `/api/Authentication`

| Method | Endpoint | Description |
| --- | --- | --- |
| `POST` | `/Register` | Register a new customer and return a JWT. |
| `POST` | `/Login` | Authenticate a customer and return a JWT. |
| `GET` | `/EmailExists?email={email}` | Check whether an email is registered. |
| `GET` | `/CurrentUser` | Get the authenticated user's information. |
| `GET` | `/Address` | Retrieve the authenticated user's address. |
| `PUT` | `/Address` | Create or update the user's address. |

### Products — `/api/Products`

| Method | Endpoint | Description |
| --- | --- | --- |
| `GET` | `/` | Get products with filtering, sorting, and pagination. |
| `GET` | `/{id}` | Get a product by its GUID. |
| `POST` | `/` | Create a product using multipart form data and an image. |
| `PUT` | `/?id={guid}` | Update product information. |
| `DELETE` | `/?id={guid}` | Soft-delete a product. |

**Supported product query parameters**

| Parameter | Description |
| --- | --- |
| `BrandId` | Filter by brand GUID. |
| `TypeId` | Filter by type GUID. |
| `MinPrice` / `MaxPrice` | Filter by a price range. |
| `Search` | Search product names. |
| `Sort` | `priceAsc`, `priceDesc`, `nameAsc`, `nameDesc`. |
| `PageIndex` | Page number (default: `1`). |
| `PageSize` | Items per page (default: `10`). |

Example:

```http
GET /api/Products?Search=coffee&MinPrice=10&MaxPrice=100&Sort=priceAsc&PageIndex=1&PageSize=10
```

### Brands & Types

| Method | Endpoint | Description |
| --- | --- | --- |
| `GET` | `/api/Brands` | Retrieve available product brands. |
| `GET` | `/api/Types` | Retrieve available product types. |

### Basket — `/api/Baskets`

| Method | Endpoint | Description |
| --- | --- | --- |
| `GET` | `/?id={basketId}` | Retrieve a basket from Redis. |
| `POST` | `/` | Create or update a basket. |
| `DELETE` | `/{id}` | Delete a basket. |

### Orders — `/api/Orders`

| Method | Endpoint | Description |
| --- | --- | --- |
| `POST` | `/` | Create an order from a basket. |
| `GET` | `/` | Get the authenticated user's orders. |
| `GET` | `/{id}` | Get an order by ID for the authenticated user. |
| `GET` | `/deliveryMethods` | Get available delivery methods. |

### Payments — `/api/Payment`

| Method | Endpoint | Description |
| --- | --- | --- |
| `POST` | `/` | Create or update a Stripe PaymentIntent. |
| `POST` | `/webhook` | Receive and process Stripe webhook events. |

> **Note:** Protected authentication and order operations require a valid JWT Bearer token. The payment-intent operation reads the current user's email claim. The Stripe webhook must be configured with the webhook signing secret.

## 🗂️ Project Structure

```text
E-Commerce_API/
│
├── E_Commerce.API/
│   ├── Controllers/
│   ├── Models/
│   ├── wwwroot/images/products/
│   ├── Program.cs
│   └── DependancyInjection.cs
│
├── E_Commerce.Application/
│   ├── Authentication/
│   ├── Common/
│   ├── DTOs/
│   ├── Interfaces/
│   ├── Mapping/
│   ├── Services/
│   └── Specifications/
│
├── E_Commerce.Domain/
│   └── Entities/
│       ├── Enums/
│       ├── Orders/
│       └── Users/
│
├── E_Commerce.Infrastructure/
│   ├── Data/
│   │   ├── Configurations/
│   │   ├── DbContext/
│   │   ├── Migrations/
│   │   └── Seeding/
│   ├── FileStorage/
│   ├── Identity/
│   ├── Repositories/
│   ├── Services/
│   └── UnitOfWorks/
│
└── E_Commerce.slnx
```

## ⚙️ Getting Started

### Prerequisites

Make sure you have the following installed and configured:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [SQL Server](https://www.microsoft.com/sql-server)
- [Redis](https://redis.io/)
- [Stripe account](https://stripe.com/) and API keys for payment testing
- Visual Studio or another .NET-compatible IDE

### 1. Clone the repository

```bash
git clone https://github.com/HabibaElbehairy1/E-Commerce_API.git
cd E-Commerce_API
```

### 2. Start Redis

For local development with Docker:

```bash
docker run --name ecommerce-redis -p 6379:6379 -d redis:7-alpine
```

Verify that Redis is responding:

```bash
docker exec -it ecommerce-redis redis-cli ping
```

Expected response:

```text
PONG
```

### 3. Configure application secrets

The API requires configuration for SQL Server, Redis, JWT, and Stripe. The repository intentionally does not include these values.

Initialize User Secrets for the API project:

```bash
dotnet user-secrets init --project E_Commerce.API
```

Set the SQL Server and Redis connection strings:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.;Database=ECommerceDb;Trusted_Connection=True;TrustServerCertificate=True;" --project E_Commerce.API

dotnet user-secrets set "ConnectionStrings:Redis" "localhost:6379" --project E_Commerce.API
```

Configure JWT settings:

```bash
dotnet user-secrets set "JwtOptions:Key" "YOUR_LONG_RANDOM_SECRET_KEY_AT_LEAST_32_BYTES" --project E_Commerce.API

dotnet user-secrets set "JwtOptions:Issuer" "ECommerceAPI" --project E_Commerce.API

dotnet user-secrets set "JwtOptions:Audience" "ECommerceClient" --project E_Commerce.API

dotnet user-secrets set "JwtOptions:DurationInMinutes" "60" --project E_Commerce.API
```

Configure Stripe settings using your own Stripe test credentials:

```bash
dotnet user-secrets set "Stripe:SecretKey" "YOUR_STRIPE_SECRET_KEY" --project E_Commerce.API

dotnet user-secrets set "Stripe:PublishableKey" "YOUR_STRIPE_PUBLISHABLE_KEY" --project E_Commerce.API

dotnet user-secrets set "Stripe:WebhookSecret" "YOUR_STRIPE_WEBHOOK_SECRET" --project E_Commerce.API
```

Replace every placeholder with your own values. Never commit real secrets, API keys, or production connection strings.

### 4. Apply Entity Framework Core migrations

From the solution root:

```bash
dotnet ef database update --project E_Commerce.Infrastructure --startup-project E_Commerce.API
```

### 5. Build and run the API

```bash
dotnet restore E_Commerce.slnx
dotnet build E_Commerce.slnx
dotnet run --project E_Commerce.API
```

### 6. Explore the API documentation

When the application runs in the **Development** environment, Swagger UI is enabled. Open:

```text
https://localhost:<port>/swagger
```

The actual port is shown in the application output.

## 🔒 Configuration & Security

- Keep connection strings, JWT signing keys, and Stripe credentials outside source control.
- Use a strong, randomly generated JWT signing key.
- Use Stripe test keys for local development.
- Configure the Stripe webhook endpoint with the matching webhook signing secret.
- Do not enable EF Core sensitive-data logging in production.
- Review authorization requirements for each endpoint before deployment.

## 👩‍💻 Author

<div align="center">

### Habiba Elbehairy

**Junior Backend .NET Developer**

<a href="https://github.com/HabibaElbehairy1">
  <img src="https://img.shields.io/badge/GitHub-HabibaElbehairy1-181717?style=for-the-badge&amp;logo=github&amp;logoColor=white" alt="GitHub Profile" />
</a>

</div>

---

<div align="center">

**Built with C# and ASP.NET Core**

⭐ Feel free to explore the repository and its implementation.

</div>

</div>
