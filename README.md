# WebBlazorCRUD

A small client management app: create, list, edit and delete clients. The front end is Blazor
WebAssembly, the back end is an ASP.NET Core Web API with Entity Framework Core and SQL Server.
The whole stack runs with one Docker Compose command.

![The client list in the Blazor WebAssembly app, with demo data](docs/clients.png)

## Tech stack

| Part | Technology |
| --- | --- |
| Front end | Blazor WebAssembly (.NET 10), served by nginx in Docker |
| API | ASP.NET Core Web API (.NET 10) |
| Data | Entity Framework Core 10, SQL Server 2022 |
| Deployment | Dockerfiles for both apps, Docker Compose |
| CI | GitHub Actions: builds the solution, runs the tests and builds both Docker images on every push and pull request |

## Features

- Client list, create, edit and delete pages.
- A client has first name, last name, email, phone, address, status and created date.
- Email addresses are unique: enforced by a database index and checked by the API, which returns a validation error the form can show.
- The API applies EF Core migrations at startup and retries while the database is still starting.

## Run with Docker

    docker compose up --build

| Service | URL |
| --- | --- |
| Blazor app | http://localhost:8081 |
| API | http://localhost:8082/api/clients |
| SQL Server | localhost:1433 |

The SQL Server password in `docker-compose.yml` is a sample value for local use. Change it before
running this anywhere that is not your own machine.

## Run without Docker

Prerequisites: .NET 10 SDK and SQL Server LocalDB (or change the connection string in
`Api/appsettings.json`).

    dotnet run --project Api --launch-profile https
    dotnet run --project BlazorApp --launch-profile https

- API: https://localhost:7224
- Blazor app: https://localhost:7001

The Blazor app reads the API address from `BlazorApp/wwwroot/appsettings.json` (`ApiBaseUrl`).

## API

| Method | Route | Purpose |
| --- | --- | --- |
| GET | `/api/clients` | All clients, newest first |
| GET | `/api/clients/{id}` | One client |
| POST | `/api/clients` | Create a client |
| PUT | `/api/clients/{id}` | Update a client |
| DELETE | `/api/clients/{id}` | Delete a client |

## Tests

    dotnet test Api.Tests

14 xUnit tests send real HTTP requests to the API, hosted in memory on a private SQLite database, so
no SQL Server is needed. They cover all five endpoints: ordering, validation errors, unique emails on
create and update, unknown ids, and the unique index in the database itself.

## Project structure

| Path | Contents |
| --- | --- |
| `Api/` | Web API: `ClientsController`, models, `ApplicationDbContext`, migrations |
| `Api.Tests/` | xUnit tests for the API |
| `BlazorApp/` | Blazor WebAssembly app: pages under `Pages/Clients`, nginx config |
| `docker-compose.yml` | SQL Server, API and Blazor app together |
| `.github/workflows/build.yml` | Build check pipeline |

## Licence

[MIT](LICENSE)
