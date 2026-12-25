# TaskTracker

A task and project tracking application built with **.NET 8** using a 4-project layout (`Domain`, `Infrastructure`, `Api`, `Web`), **EF Core (SQL Server)**, **JWT Bearer authentication**, a **Blazor Interactive Server** UI, and a notification abstraction (`INotificationPublisher`).

Repository: `https://github.com/linakutak/TaskTracker`

## Solution Structure

* **TaskTracker.Domain** — Core entities (`Project`, `TaskItem`), `TaskState` enum (`Todo`, `InProgress`, `Done`), and `INotificationPublisher`.
* **TaskTracker.Infrastructure** — `TrackerContext` (EF Core 8 with seed data for 2 projects and 3 tasks), migrations, and `LogNotificationPublisher` (local logging stub).
* **TaskTracker.Api** — REST API (`AuthController`, `ProjectsController`, `TasksController`) with JWT authentication and `[Authorize]` on mutating endpoints.
* **TaskTracker.Web** — Blazor Interactive Server UI for login, switching projects, viewing progress/summary counts, and creating, updating, or deleting tasks.

## Prerequisites

* .NET 8 SDK
* SQL Server / LocalDB (`DefaultConnection` in `TaskTracker.Api/appsettings.Development.json`)

## Configuration (Local Dev Only)

Do not commit real secrets to Git. For local development in `TaskTracker.Api/appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=TaskTrackerDb;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "TestUser": {
    "Username": "admin",
    "Password": "Password123!"
  },
  "Jwt": {
    "Key": "CHANGE_THIS_TO_A_32_CHAR_MIN_SECRET_KEY_123456"
  }
}
