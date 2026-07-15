# The Shortly Project

The **Shortly Project** is a sample .NET 10 application demonstrating best practices in architecture, design patterns, and coding conventions.

It serves as a reference implementation for building clean, maintainable, and scalable applications using ASP.NET Core Minimal APIs, Entity Framework Core, and other modern technologies.

## Laboratory 3 — REST API Implementation

**Author:** José Manuel Espinoza
**RUT:** 21.228.513-7
**Course:** Arquitectura de Sistemas, DISC, UCN, Chile

This delivery extends the base Shortly project with a REST API for the URL shortener, including
content negotiation (JSON/XML). See [`IA.md`](./IA.md) for the AI usage report.

### Implemented endpoints

| Method   | Route              | Description                          | Success | Errors        |
|----------|---------------------|---------------------------------------|---------|----------------|
| `POST`   | `/api/urls`         | Creates a shortened URL               | `201`   | `400`, `406`   |
| `GET`    | `/api/urls`         | Lists all shortened URLs              | `200`   | `406`          |
| `GET`    | `/api/urls/{id}`    | Gets details of a shortened URL       | `200`   | `404`, `406`   |
| `DELETE` | `/api/urls/{id}`    | Deletes a shortened URL               | `204`   | `404`, `406`   |
| `GET`    | `/api/stats`        | Returns usage statistics              | `200`   | `406`          |

---
&copy; 2026 Arquitectura de Sistemas, DISC, UCN, Chile. All rights reserved.