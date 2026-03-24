# MovieApplication

MovieApplication is an ASP.NET Core MVC web app for managing a movie catalog and customers. It includes CRUD operations, reporting pages, image uploads, pagination, automatic EF Core migrations on startup, JSON data seeding, and an audit log mechanism.

## Tech Stack

- .NET 8 (ASP.NET Core MVC)
- Entity Framework Core 9
- MySQL (via Pomelo EntityFrameworkCore provider)
- X.PagedList.Mvc.Core (pagination)

## Project Structure

- `MovieApplication.sln`: Solution file
- `MovieApplication/`: Main ASP.NET Core MVC project
- `MovieApplication/Controllers/`: MVC controllers (movies, customers, reports, etc.)
- `MovieApplication/Models/`: Domain models and view models
- `MovieApplication/Data/`: `DbContext`, interceptors, and data seeding logic
- `MovieApplication/Repositories/`: Repository + Unit of Work implementation
- `MovieApplication/Services/`: Business logic services
- `MovieApplication/Migrations/`: EF Core migrations
- `MovieApplication/Movies.Json`: Seed file used when the movie table is empty

## Features

- Movie management (create, edit, delete, details)
- Customer management with membership types
- Genre and membership type management
- Movie image upload to `wwwroot/images`
- Paginated movie listing
- Reports module with LINQ-based queries
- Repository Pattern + Unit of Work example flow (`MoviesRepositoryController`)
- Automatic migration execution at startup
- Audit log creation via EF Core `SaveChangesInterceptor`
- Automatic movie seeding from `Movies.Json` when no movies exist

## Prerequisites

Before running the app, make sure you have:

- .NET SDK 8.0+
- MySQL Server (local or remote)
- A MySQL database user with access to create/read/write schema data

## Configuration

Connection string is in:

- `MovieApplication/appsettings.json`

Default value in this repository:

```json
"ConnectionStrings": {
	"MovieApplicationDatabase": "server=localhost;port=3306;database=dotnet_movie_app;user=root;password=;"
}
```

Update this value to match your local MySQL credentials.

## Getting Started

From the repository root:

```bash
dotnet restore
dotnet build
dotnet run --project MovieApplication/MovieApplication.csproj
```

Then open the URL shown in the terminal (typically `https://localhost:<port>`).

## Database & Migrations

This app calls `db.Database.Migrate()` on startup. That means:

- Pending migrations in `MovieApplication/Migrations` are applied automatically.
- If tables are empty, movie records may be seeded from `Movies.Json`.

If you need to add a new migration manually:

```bash
dotnet ef migrations add <MigrationName> --project MovieApplication/MovieApplication.csproj
dotnet ef database update --project MovieApplication/MovieApplication.csproj
```

## Main Routes

- `/Movies`: Movies CRUD (EF-based controller)
- `/MoviesRepository`: Movies flow using repository/service/unit of work
- `/Customers`: Customers CRUD
- `/Genres`: Genres CRUD
- `/MembershipTypes`: Membership types CRUD
- `/Reports`: Reporting pages

## Notes

- Uploaded movie images are stored under `MovieApplication/wwwroot/images`.
- Audit logs are stored in the `AuditLog` table.
- The app is configured with MVC default route:

```text
{controller=Home}/{action=Index}/{id?}
```

## License

See [LICENSE.txt](LICENSE.txt).