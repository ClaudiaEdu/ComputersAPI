# Computers API

REST API built with C#, ASP.NET Core and .NET 8 for managing computers and their hardware components.

## Technologies

- C#
- ASP.NET Core
- .NET 8
- Entity Framework Core
- SQL Server
- Swagger

## Features

- CRUD operations for PC resources
- Endpoint for retrieving PC components
- Relational database model with PCs, components, component types and manufacturers
- Entity Framework Core migrations and seed data
- DTOs for API request and response models
- Service layer separating controller logic from data access

## API Endpoints

- `GET /api/pcs`
- `GET /api/pcs/{id}/components`
- `POST /api/pcs`
- `PUT /api/pcs/{id}`
- `DELETE /api/pcs/{id}`

## Project Purpose

The project was created as an academic exercise focused on building a clean ASP.NET Core Web API with SQL Server, Entity Framework Core and REST API fundamentals.
