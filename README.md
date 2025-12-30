**Personal Task Manager**

- **Type**: .NET Web API (minimal/API controllers)
- **Architecture**: Clean Architecture using Use Cases (application layer), Domain entities/value objects, Infrastructure for persistence, and Presentation (API).

**Overview**:
- **Purpose**: Simple personal task manager demonstrating Clean Architecture. The application models tasks as domain entities and exposes use-case-based operations (create, update status, list by status, delete).
- **Key concepts**: Domain separation, use case interactor classes in `UseCases`, repository abstraction `ITaskRepository`, and a file-based persistence implementation.

**Project layout**:
- **`src/Domain`**: Domain entities and value objects (e.g., `Task`, `TaskId`, `TaskStatus`). See [src/Domain/Entities/Task.cs](src/Domain/Entities/Task.cs).
- **`src/Application`**: Use cases and DTOs. Look at [src/Application/UseCases/CreateTask.cs](src/Application/UseCases/CreateTask.cs) and [src/Application/Dtos/CreateTaskRequest.cs](src/Application/Dtos/CreateTaskRequest.cs).
- **`src/Infrastructure`**: Persistence and repository implementations (file-based). See [src/Infrastructure/Persistence/FileTaskRecord.cs](src/Infrastructure/Persistence/FileTaskRecord.cs) and [src/Infrastructure/Repositories/TaskRepository.cs](src/Infrastructure/Repositories/TaskRepository.cs).
- **`src/Presentation`**: API layer, controllers and program entry. See [src/Presentation/Controllers/TaskController.cs](src/Presentation/Controllers/TaskController.cs) and [src/Presentation/Program.cs](src/Presentation/Program.cs).

**Main Use Cases (implemented)**:
- Create task — handled by `CreateTask` use case.
- Update task status — handled by `UpdateTaskStatus` use case.
- Get tasks by status — handled by `GetTasksByStatus` use case.
- Delete task — handled by `DeleteTask` use case.

**Persistence**:
- Default implementation persists tasks to a local file. See the repository implementation at [src/Infrastructure/Repositories/TaskRepository.cs](src/Infrastructure/Repositories/TaskRepository.cs).
- Default data file: [src/Presentation/tasks.json](src/Presentation/tasks.json)

**Running locally (Windows / PowerShell)**
```
dotnet restore
dotnet build
dotnet run --project src/Presentation/Presentation.csproj
```

After running, the API listens on the address shown in console output (see `appsettings.json` and [src/Presentation/Properties/launchSettings.json](src/Presentation/Properties/launchSettings.json) for configuration).

**Example HTTP endpoints (via `TaskController`)**
- POST `/tasks` — create a new task (JSON body matching `CreateTaskRequest`).
- GET `/tasks?status={status}` — list tasks filtered by status.
- PATCH `/tasks/{id}/status` — update task status.
- DELETE `/tasks/{id}` — delete a task.

See [src/Presentation/Presentation.http](src/Presentation/Presentation.http) or [src/Presentation/tasks.json](src/Presentation/tasks.json) for example requests and sample data.

**Development notes & next steps**
- The code demonstrates separation between Use Cases and delivery mechanisms. To extend: add unit/integration tests, swap file persistence for a DB provider, or containerize the app.
- Helpful files to inspect: [src/Application/UseCases](src/Application/UseCases), [src/Domain](src/Domain), [src/Infrastructure](src/Infrastructure), [src/Presentation](src/Presentation).

**License & contributions**
- This repository is intended as an educational/demo project. Feel free to open issues or add improvements (tests, CI, Dockerfile).
