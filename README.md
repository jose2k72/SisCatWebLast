# SisCatV5Api

## Overview
SisCatV5Api is a comprehensive cadastral management system API built with ASP.NET Core 8.0. The system provides functionality for managing property information, property taxes (IBI - Impuesto sobre Bienes Inmuebles), generating statistical reports, and processing cadastral data.

## Project Structure

The solution is organized into multiple projects:

- **SisCatV5Api** - Main API project that hosts controllers and serves as entry point
- **Contracts** - Contains interfaces defining services and repositories
- **Entities** - Data models, DTOs and parameter objects
- **DapperQueries** - Data access implementation using Dapper ORM
- **Nomenclators** - Global filters and nomenclature management
- **Cache** - Caching mechanisms for improved performance
- **ReportService** - Service for generating reports
- **SCN5.Reports** - Report library implementation
- **Utils** - Utility functions and helpers
- **sis-cat-v5-web-app** - Frontend application (vite/React)

## API Controllers

The API is organized into the following controllers:

### PropertyController
Handles property-related operations:
- Property searches (exact, by owner, by contributor)
- Advanced property search with multiple criteria
- Getting property details
- Map visualization of properties

### StaticsController
Provides statistical operations for properties and taxes:
- IBI statistics
- Debt statistics
- CBU (Cadastral Base Value) helper data for land and buildings
- Property history and physical changes

### BarrioStaticsController
Neighborhood/sector specific statistics:
- Neighborhood summaries
- IBI information by neighborhood
- Land information by neighborhood
- Building information by neighborhood
- Debt statistics by neighborhood

### IdsGroupStaticsController
Group operations for multiple properties:
- General information for property groups
- IBI information for property groups
- Land information for property groups
- Building information for property groups
- Debt information for property groups

### NomenclatorsController
Handles reference data:
- Neighborhoods/districts
- Blocks
- Property states

### ReportController
Manages report generation:
- PDF report creation
- Report downloading

## Technical Features

### Documentation
- Swagger/OpenAPI integration for API documentation
- XML documentation included in Swagger UI

### Security and Performance
- CORS policy configuration
- IIS integration
- Error handling middleware
- Health checks endpoint (/health)

### Logging
- Serilog integration
- Console and file logging
- Error-level logging to files

### Frontend Integration
- SPA proxy for development
- Static file hosting
- NextJS integration

## Configuration

The project uses standard ASP.NET Core configuration with some specific settings:
- XML documentation is enabled (with warning 1591 suppressed)
- Supports both AnyCPU and x64 platforms
- Custom middleware for exception handling

## Dependencies

- **Microsoft.AspNetCore.SpaProxy** - For SPA development integration
- **Serilog** - Advanced logging capabilities
- **Swashbuckle.AspNetCore** - Swagger/OpenAPI integration
- **NextjsStaticHosting.AspNetCore** - For hosting the NextJS frontend
- **Slapper.AutoMapper** - Object mapping

## Getting Started

1. Clone the repository
2. Ensure .NET 8.0 SDK is installed
3. Open the solution in Visual Studio
4. Restore NuGet packages
5. Configure the connection string in appsettings.json
6. Run the application

## Development Notes

- Error logs are stored in the Logs directory
- API is configured to return appropriate HTTP status codes
- Swagger UI is available in both development and production modes
- The system uses Dapper for data access instead of Entity Framework for optimized performance

## Frontend Development

The frontend is built as a separate SPA project using NextJS:
- Located in the sis-cat-v5-web-app directory
- Uses Bun as package manager
- Development server runs on https://localhost:5173