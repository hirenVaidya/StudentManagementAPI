# Student Management API

A .NET 8 Web API for managing students with JWT-based authentication.

---

## Tech Stack

- **ASP.NET Core 8** — Web API framework
- **Entity Framework Core 8** — ORM + migrations
- **SQL Server** — Database
- **BCrypt.Net** — Password hashing
- **JWT Bearer** — Authentication
- **Swagger / OpenAPI** — API docs & testing UI

---

## Project Structure

```
StudentManagementAPI/
├── Controllers/
│   ├── AuthController.cs       # POST /api/auth/login
│   └── StudentsController.cs   # CRUD /api/students
├── Data/
│   └── AppDbContext.cs         # EF Core context + model config
├── DTOs/
│   └── Dtos.cs                 # Request / Response records
├── Migrations/
│   ├── 20240101000000_InitialCreate.cs   # Creates users + students tables
│   ├── 20240101000001_SeedUsers.cs       # Seeds 3 dummy users
│   └── AppDbContextModelSnapshot.cs
├── Models/
│   ├── User.cs
│   └── Student.cs
├── Services/
│   └── JwtService.cs           # Token generation + parsing
├── appsettings.json
└── Program.cs
```

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- SQL Server (local or Docker)

---

## Setup & Run

### 1. Configure the connection string

Edit `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=StudentManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

For Docker SQL Server:
```json
"DefaultConnection": "Server=localhost,1433;Database=StudentManagementDb;User Id=sa;Password=YourPassword123!;TrustServerCertificate=True;"
```

### 2. Change the JWT secret

In `appsettings.json`, replace:
```json
"Key": "YourSuperSecretKey_ChangeThisInProduction_MustBe32CharsMin!!"
```
with a strong random string (32+ characters).

### 3. Restore packages and run

```bash
cd StudentManagementAPI
dotnet restore
dotnet run
```

Migrations and seeding run **automatically** on startup via `db.Database.Migrate()`.

### 4. Open Swagger UI

```
https://localhost:5001/swagger
```

---

## Seeded Users (all share the same password)

| Name       | Email               | Password      |
|------------|---------------------|---------------|
| Admin User | admin@example.com   | Password@123  |
| Jane Smith | jane@example.com    | Password@123  |
| John Doe   | john@example.com    | Password@123  |

---

## API Reference

### Auth

| Method | Endpoint          | Auth | Description          |
|--------|-------------------|------|----------------------|
| POST   | /api/auth/login   | ❌   | Login, receive JWT   |

**Login request body:**
```json
{
  "email": "admin@example.com",
  "password": "Password@123"
}
```

**Login response:**
```json
{
  "token": "eyJhbGci...",
  "name": "Admin User",
  "email": "admin@example.com"
}
```

---

### Students (all require `Authorization: Bearer <token>`)

| Method | Endpoint             | Description              |
|--------|----------------------|--------------------------|
| GET    | /api/students        | List all students        |
| GET    | /api/students/{id}   | Get student by ID        |
| POST   | /api/students        | Create a student         |
| PUT    | /api/students/{id}   | Update a student         |
| DELETE | /api/students/{id}   | Delete a student         |

**Create / Update request body:**
```json
{
  "name": "Alice Kumar",
  "email": "alice@example.com",
  "phone": "+91-9876543210"
}
```

**Student response (list & detail both include creator name):**
```json
{
  "id": 1,
  "name": "Alice Kumar",
  "email": "alice@example.com",
  "phone": "+91-9876543210",
  "createdBy": 1,
  "createdByName": "Admin User",
  "createdAt": "2024-06-01T10:00:00Z",
  "updatedAt": "2024-06-01T10:00:00Z"
}
```

---

## Using JWT in Swagger

1. Call `POST /api/auth/login` → copy the `token` value.
2. Click **Authorize** (🔒) at the top right.
3. Enter: `Bearer <your_token_here>`
4. Click **Authorize** → all protected endpoints are now unlocked.

---

## Running Migrations Manually

If you prefer to run migrations yourself instead of auto-migrate:

```bash
dotnet ef database update
```

To add a new migration:
```bash
dotnet ef migrations add <MigrationName>
```
