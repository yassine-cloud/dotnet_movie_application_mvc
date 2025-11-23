# MovieApplication

## 📋 Overview

This ASP.NET Core application manages movies, customers, genres, and membership types with automatic audit logging and database seeding capabilities.

## 🎯 Key Features

### 1. Automatic Database Seeding

**What it does:** Automatically populates the database with initial movie data from `Movies.Json`.

**How it works:**
- Checks if the `Movie` table is empty
- Reads data from `Movies.Json`
- Inserts movies only if the table is empty (prevents duplicates)

**File: Movies.Json**
```json
[
  {
    "Id": 1,
    "Name": "Movie 1",
    "GenreId": "14468504-d7d1-4be9-a946-129142cdd4bd"
  },
  {
    "Id": 2,
    "Name": "Movie 2",
    "GenreId": "14468504-d7d1-4be9-a946-129142cdd4bd"
  }
]
```

### 2. Automatic Audit Logging

**What it does:** Automatically records all database changes (create, update, delete).

**What gets logged:**
- Table name (e.g., "Customer", "Movie")
- Action type (Added, Modified, Deleted)
- Entity ID
- Change details (for updates)
- Timestamp

### 3. Image Upload for Movies

Upload and store movie poster images in `wwwroot/images`.

## ⚙️ How It Works

### Seed Data Process

1. Application starts
2. `Program.cs` calls `SeedMoviesFromJsonIfEmpty()`
3. Method checks if `Movie` table is empty
4. If empty, reads `Movies.Json` file
5. Deserializes JSON to Movie objects
6. Adds movies to database
7. Saves changes

### Audit Logging Process

1. You perform any database operation (create/update/delete)
2. Before saving, `AuditLogInterceptor` intercepts the operation
3. Interceptor examines all tracked changes
4. Creates an `AuditLog` entry for each change
5. Adds audit log to database
6. Saves everything together

## 🎓 Technical Details

**AuditLog:**
- `Id` - Unique identifier
- `TableName` - Name of modified table
- `Action` - Type of operation (Added/Modified/Deleted)
- `EntityKey` - Primary key of modified entity
- `Changes` - Details of modifications (JSON format)
- `Date` - Timestamp (UTC)
