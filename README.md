# NITO-kurs — Smart Task Manager

A multi-level Blazor project for the NITO C# and .NET course, designed to scale from first-year to third-year IT students.

## Project overview

The **Smart Task Manager** is a Blazor Server web app where students progressively add features across four learning levels. Each level builds on the previous one, introducing new concepts without throwing everything at once.

---

## Learning levels

| Level | Topic | Key concepts |
|-------|-------|--------------|
| 🟢 **Level 1** | Add / Remove tasks | Components, `@bind`, `EventCallback`, lists |
| 🟡 **Level 2** | Categories & Status | Enums, `InputSelect`, component parameters |
| 🔵 **Level 3** | Filters & Persistence | LINQ, interface abstraction (`ITaskRepository`), local storage |
| 🔴 **Level 4** | API & Authentication | `HttpClient`, REST, ASP.NET Core Identity |

---

## Getting started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Run the app

```bash
cd TaskManager
dotnet run
```

Open your browser at `https://localhost:5001` (or whichever port is shown).

### Run the tests

```bash
dotnet test
```

---

## Project structure

```
NITO-kurs/
├── SmartTaskManager.sln
├── TaskManager/                   # Blazor Server app
│   ├── Models/
│   │   ├── TaskItem.cs            # Core task model
│   │   ├── TaskCategory.cs        # Enum: Work / Personal / Learning / Other
│   │   └── TaskStatus.cs          # Enum: Todo / Doing / Done
│   ├── Services/
│   │   ├── ITaskRepository.cs     # Data access abstraction
│   │   ├── InMemoryTaskRepository.cs  # Level 1-2: in-memory storage
│   │   └── TaskService.cs         # Business logic (add, delete, filter, update)
│   └── Components/
│       ├── Pages/
│       │   ├── Home.razor          # Landing page with level overview
│       │   └── Tasks.razor         # Main task manager page
│       ├── Tasks/
│       │   ├── TaskCard.razor      # Displays one task with status controls
│       │   ├── TaskForm.razor      # Add / edit task form
│       │   ├── TaskFilter.razor    # Level 3: search, category and status filters
│       │   └── StatusBadge.razor   # Coloured status badge
│       └── Layout/
│           ├── MainLayout.razor
│           └── NavMenu.razor
└── TaskManager.Tests/             # xUnit test project
    └── TaskServiceTests.cs        # 19 unit tests for TaskService
```

---

## Extending the project (Level 4 ideas)

**Persistence with local storage**

Install [Blazored.LocalStorage](https://github.com/Blazored/LocalStorage) and create a `LocalStorageTaskRepository` that implements `ITaskRepository`. Register it in `Program.cs` instead of `InMemoryTaskRepository` — no other code changes needed.

**REST API backend**

Create an ASP.NET Core Web API project and implement `ApiTaskRepository` using `HttpClient`. All UI code stays unchanged because it depends on `ITaskRepository`.

**Authentication**

Add [ASP.NET Core Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity) to scope tasks per logged-in user.
