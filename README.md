# Task Manager App

A full-stack task management application built with **ASP.NET Core 8** and **React 19 + TypeScript**.

## Project Structure

```
├── api/                          # Backend (.NET 8 Web API)
│   └── TaskApi/
│       ├── Controllers/          # Lean API controllers
│       ├── Services/             # Business logic (scoped)
│       ├── Repositories/         # Data access layer (singleton)
│       ├── Models/               # Domain entities
│       ├── DTOs/                 # Record-based DTOs
│       ├── Mappings/             # AutoMapper profiles
│       └── Program.cs            # DI configuration
│
├── ui/                           # Frontend (React + Vite)
│   └── src/
│       ├── components/           # React components
│       ├── hooks/                # Custom hooks
│       ├── api.ts                # API client
│       └── types.ts              # TypeScript interfaces
│
└── README.md
```

## Tech Stack

### Backend (API)
| Technology | Version | Purpose |
|------------|---------|---------|
| .NET | 8.0 | Runtime |
| ASP.NET Core | 8.0 | Web framework |
| AutoMapper | 13.0.1 | DTO mapping |
| Swashbuckle | 6.4.0 | Swagger/OpenAPI |

### Frontend (UI)
| Technology | Version | Purpose |
|------------|---------|---------|
| React | 19.2.0 | UI framework |
| TypeScript | 5.9.3 | Type safety |
| Vite | 7.2.4 | Build tool |
| ESLint | 9.39.1 | Code quality |

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 18+](https://nodejs.org/) and npm

## Quick Start

### 1. Start the Backend

```bash
cd api/TaskApi
dotnet run
```

- API: `http://localhost:5000`
- Swagger: `http://localhost:5000/swagger`

### 2. Start the Frontend

```bash
cd ui
npm install    # First time only
npm run dev
```

- UI: `http://localhost:5173`

## Features

### Task Management
- Create tasks with title and optional description
- Edit existing tasks
- Delete tasks with confirmation
- Status workflow: **Pending** → **In Progress** → **Completed**
- Click status badge to cycle through states

### Dashboard
- Status counters showing task distribution
- Color-coded indicators (orange/blue/green)
- Profile image upload
- Error handling with dismissible alerts

## API Reference

### Tasks

| Method | Endpoint | Description | Request Body |
|--------|----------|-------------|--------------|
| `GET` | `/api/tasks` | List all tasks | - |
| `GET` | `/api/tasks/{id}` | Get single task | - |
| `POST` | `/api/tasks` | Create task | `CreateTaskRequestDto` |
| `PUT` | `/api/tasks/{id}` | Update task | `UpdateTaskRequestDto` |
| `DELETE` | `/api/tasks/{id}` | Delete task | - |
| `POST` | `/api/tasks/{id}/status` | Update status | `UpdateStatusRequestDto` |

### Profile

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/profile/image` | Get profile image URL |
| `POST` | `/api/profile/image` | Upload image (multipart/form-data) |

### DTOs (Record Types)

```csharp
// Requests
record CreateTaskRequestDto(string Title, string? Description);
record UpdateTaskRequestDto(string Title, string? Description, TaskStatus Status);
record UpdateStatusRequestDto(TaskStatus Status);

// Response
record TaskResponseDto(Guid Id, string Title, string? Description, TaskStatus Status, DateTime CreatedAt);
```

### Task Status Enum

```csharp
enum TaskStatus { Pending, InProgress, Completed }
```

## Architecture

### Backend - SOLID Principles

```
┌─────────────────┐     ┌─────────────────┐     ┌─────────────────┐
│   Controller    │────▶│    Service      │────▶│   Repository    │
│   (HTTP only)   │     │ (Business Logic)│     │  (Data Access)  │
└─────────────────┘     └─────────────────┘     └─────────────────┘
        │                       │                       │
   Lean routing          AutoMapper +            In-memory store
   + validation          orchestration           (thread-safe)
```

| Layer | Responsibility | DI Lifetime |
|-------|----------------|-------------|
| Controllers | HTTP handling, routing, validation | - |
| Services | Business logic, DTO mapping | **Scoped** |
| Repositories | Data persistence | **Singleton** |

### Frontend - Component Architecture

```
App
├── Header
│   ├── ProfileImage (upload/display)
│   └── StatusCounters (Pending/InProgress/Completed)
└── TaskBody
    ├── TaskForm (create/edit)
    └── TaskList (display/actions)
```

| Pattern | Implementation |
|---------|----------------|
| State Management | Custom hooks (`useApp`, `useTaskForm`) |
| API Layer | Centralized client (`api.ts`) |
| Styling | CSS with BEM-like conventions |

## Configuration

### API - Environment Variables

Configure in `appsettings.json` or environment:

```json
{
  "AllowedHosts": "*",
  "Cors": {
    "Origins": ["http://localhost:5173"]
  }
}
```

### UI - Environment Variables

Create `.env.development` or `.env.production`:

```bash
VITE_API_BASE_URL=http://localhost:5000
```

## Development

### API Commands

```bash
dotnet restore      # Restore packages
dotnet build        # Build project
dotnet run          # Run with hot reload
dotnet test         # Run tests
```

### UI Commands

```bash
npm install         # Install dependencies
npm run dev         # Development server (HMR)
npm run build       # Production build
npm run lint        # Run ESLint
npm run preview     # Preview production build
```

## Extending the Application

### Adding a Database

Replace `InMemoryTaskRepository` with Entity Framework Core:

```csharp
// 1. Add package
dotnet add package Microsoft.EntityFrameworkCore.SqlServer

// 2. Create DbContext
public class TaskDbContext : DbContext
{
    public DbSet<TaskItem> Tasks { get; set; }
}

// 3. Implement ITaskRepository with EF Core
public class EfTaskRepository : ITaskRepository { ... }

// 4. Register in Program.cs
builder.Services.AddScoped<ITaskRepository, EfTaskRepository>();
```

### Adding Authentication

```csharp
// 1. Add JWT package
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer

// 2. Configure in Program.cs
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => { ... });

// 3. Add [Authorize] to controllers
```

## File Upload Constraints

| Constraint | Value |
|------------|-------|
| Allowed types | JPEG, PNG, GIF, WebP |
| Max size | 5 MB |
| Storage | `wwwroot/uploads/` |

## Known Limitations

- **In-memory storage**: Data is lost when API restarts
- **Single user**: No authentication/authorization
- **Local file storage**: Profile images stored on disk

## License

MIT
