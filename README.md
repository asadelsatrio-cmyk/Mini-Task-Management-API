# Mini Task Management API

A clean architecture Task Management Web API built with .NET 8, Entity Framework Core, and SQLite.

## Features
- **Clean Architecture**: Divided into Core, Application, Infrastructure, and API layers.
- **RESTful Endpoints**: Full CRUD capabilities.
- **Pagination & Filtering**: Efficient searching.
- **Swagger Integration**: Easy to test endpoints.

## Architecture Layers
- **Core**: Contains entities (`TaskItem`), enums, and interfaces (`ITaskRepository`).
- **Application**: Contains Services and DTOs.
- **Infrastructure**: Handles database interactions using `AppDbContext` and `TaskRepository`.
- **API**: ASP.NET Core project with controllers binding HTTP requests to services.

## Setup & Run
1. Navigate to the `src/MiniTask.API` directory:
   ```bash
   cd src/MiniTask.API
   ```
2. Build and run:
   ```bash
   dotnet run
   ```
3. Open `http://localhost:<PORT>/swagger/index.html` to access the Swagger UI.
