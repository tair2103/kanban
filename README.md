# Kanban Backend

The backend of a Kanban board system, written in C# with SQLite. Users can register, open boards, join boards of other users, and move tasks between columns. Built as a team project in the Software Engineering program at Ben-Gurion University.

There is no user interface: the system is used through its service layer, and every call returns a JSON response.

## Features

- **Users:** register, log in and log out, with email and password validation.
- **Boards:** create, delete, join and leave boards, and transfer ownership to another member.
- **Tasks:** add, edit, assign, advance and delete tasks, each with a title, description and due date.
- **Columns:** every board has Back Log, In Progress and Done, with an optional limit on the number of tasks in each.
- **Persistence:** users, sessions, boards, members and tasks are stored in SQLite.

## Architecture

The code is split into three layers. The public entry point is `GradingService` in the service layer.

| Layer | Folder | Responsibility |
|---|---|---|
| Service | `Backend/ServiceLayer` | Receives requests, catches errors and returns JSON responses |
| Business | `Backend/BuisnessLayer` | Rules and logic: users, boards, columns, tasks |
| Data access | `Backend/DataAccessLayer` | SQLite tables, one controller per table, and DTOs |

```mermaid
flowchart TD
    S["Service layer<br/>UserService, BoardService, TaskService"] --> B["Business layer<br/>UserFacade, BoardFacade, Authentication"]
    B --> D["Data access layer<br/>DAL controllers and DTOs"]
    D --> DB[("SQLite<br/>kanban.db")]
```

## Example rules

- Only a logged-in member of a board can add tasks to it.
- Only the user a task is assigned to can advance or delete it.
- Tasks move one step at a time, from Back Log to In Progress to Done.
- The owner of a board cannot leave it before transferring ownership.

## Tech stack

C#, .NET 6, SQLite, log4net, xUnit

## Getting started

Requires the .NET SDK.

```bash
dotnet build Kanban.sln
```

The database file `kanban.db` and its tables are created automatically on first use.

## Tests

`BackendTests` contains 19 xUnit tests for the service layer and the data access layer. They run against a local SQLite database that is cleaned before and after the run.

## Known limitations

- Passwords are stored as plain text. A real system should store a salted hash instead.
- Column limits are kept in memory only, so they reset when the program restarts.