# NamedQueryFilters

A minimal ASP.NET Core Web API that demonstrates **EF Core named query filters** — a feature that allows global query filters to be defined with a name and then selectively bypassed at query time.

The `TestContext` defines a named query filter `"NonDeleteUsers"` on the `Employee` entity that excludes soft-deleted records (`IsDeleted == false`). By default, all queries automatically apply this filter. However, the API includes three endpoints that show different filter strategies:

- `GET /employees` — Returns only non-deleted employees (filter applied, default behavior).
- `GET /employees/all` — Returns all employees including deleted ones using `IgnoreQueryFilters(["NonDeleteUsers"])`.
- `GET /employees/deleted` — Returns only deleted employees by ignoring the named filter and explicitly filtering `IsDeleted == true`.

## Technologies / Libraries

- .NET 10
- ASP.NET Core Minimal APIs
- Entity Framework Core 10 + SQL Server
- Swashbuckle / Swagger
- EF Core Named Query Filters (`.HasQueryFilter("name", ...)` / `.IgnoreQueryFilters([...])`)

## Key Features / Components

- **Named Global Query Filters** — Uses the newer named-filter API (`HasQueryFilter("NonDeleteUsers", p => !p.IsDeleted)`) introduced in EF Core.
- **Selective Bypass** — `IgnoreQueryFilters(["NonDeleteUsers"])` allows queries to opt out of specific named filters.
- **Soft Delete Pattern** — The `Employee.IsDeleted` boolean field marks records as deleted without physically removing them.
- **Three Filtering Endpoints** — Active-only, all (including deleted), and deleted-only retrieval.

## How to Run

1. Configure the `DefaultConnection` connection string in `appsettings.json` pointing to a SQL Server database.
2. Ensure the `Employees` table exists (or let EF Core create it if using migrations).
3. Run the project. Swagger UI will be available at `/swagger`.
