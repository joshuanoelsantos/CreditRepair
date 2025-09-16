# Credit Repair Task Management API



## Database Setup

**Connection String:**
You can change the database connection string by editing the `connectionStrings` section in `src/CreditRepair.Web/Web.config`:

```
<connectionStrings>
	<add name="DefaultConnection" connectionString="Server=(localdb)\\mssqllocaldb;Database=CreditRepairDb;Trusted_Connection=true;" providerName="System.Data.SqlClient" />
</connectionStrings>
```

Update the `connectionString` value as needed for your environment (e.g., SQL Server instance, credentials, etc).

**Create the Tasks Table:**
Before running the application with a database, create the `Tasks` table using the following SQL query:

```
CREATE TABLE Tasks (
		Id UNIQUEIDENTIFIER PRIMARY KEY,
		Title NVARCHAR(255) NOT NULL,
		Description NVARCHAR(MAX),
		Status INT NOT NULL,
		CreatedAt DATETIME2 NOT NULL
);
```

You can execute this query in SQL Server Management Studio or your preferred SQL tool, targeting the database specified in your connection string.

## In-Memory Repository Option

For development or testing without a database, you can use the provided `InMemoryTaskRepository` implementation. To enable it, update the Autofac registration in `AutofacConfig.cs`:

```
//builder.RegisterType<InMemoryTaskRepository>().As<ITaskRepository>().SingleInstance();
```

Uncomment the line above and comment out the database-backed repository registration. This allows you to run the application with all data stored in memory, making it easy to try out the API without any database setup.

## How to Build and Run

1. **Requirements:**
	 - Visual Studio 2022 or later
	 - .NET Framework 4.8
	 - LocalDB or SQL Server (for database)

2. **Build:**
	 - Open `CreditRepair.sln` in Visual Studio.
	 - Restore NuGet packages if prompted.
	 - Build the solution (Ctrl+Shift+B).

3. **Run:**
	 - Set `CreditRepair.Web` as the startup project.
	 - Press F5 or click the Run button to start the web application.
	 - The API will be available at `http://localhost:<port>/api/tasks`.

## Sample API Request/Response

### Create Task
**Request:**
```
POST /api/tasks
Content-Type: application/json
{
	"title": "Sample Task",
	"description": "This is a sample task."
}
```
**Response:**
```
{
	"id": "b1e7c2d2-1234-4a56-9abc-1234567890ab",
	"title": "Sample Task",
	"description": "This is a sample task.",
	"status": 0,
	"createdAt": "2025-09-16T02:00:00Z",
	"statusName": "Pending"
}
```

### Get All Tasks
**Request:**
```
GET /api/tasks
```
**Response:**
```
[
	{
		"id": "b1e7c2d2-1234-4a56-9abc-1234567890ab",
		"title": "Sample Task",
		"description": "This is a sample task.",
		"status": 0,
		"createdAt": "2025-09-16T02:00:00Z",
		"statusName": "Pending"
	}
]
```

---

## Project Structure & Clean Architecture

This project follows the principles of Clean Architecture, with a clear separation of concerns across three main layers:

- **Core**: Contains all business logic, domain models, and service interfaces. The Core project was developed first, independently of UI and database concerns, enabling a strong focus on business rules and testability. Test-driven development (TDD) was used to ensure robust and isolated business logic, with unit tests validating the core functionality.

- **Web**: Handles all web endpoints and API concerns. The Web project is responsible for exposing the application's functionality to clients. It includes its own set of Data Transfer Objects (DTOs) to provide flexibility in shaping endpoint responses as needed by consumers.

- **Infrastructure**: Manages database access and external dependencies. The Infrastructure project implements the interfaces defined in Core, ensuring that data access and integration concerns are kept separate from business logic.

## DTOs and Domain Models

- **DTOs in Web**: Designed for flexibility, these DTOs allow the API endpoints to return data tailored to client needs without exposing internal domain models.
- **DTOs in Core**: Used to ensure that only the necessary data is passed to services, further protecting domain models from unnecessary exposure.
- **Domain Models**: Represent the main entities of the application and encapsulate business logic. Domain models are only manipulated within the Core layer, adhering to Clean Architecture principles.

## Development Approach

- Started with the Core/business logic, independent of UI and database concerns
- Used TDD to create and validate business logic with unit tests
- Isolated business logic for easier testing and maintenance
- Web and Infrastructure layers were developed to interact with Core via interfaces and DTOs

This structure ensures a maintainable, testable, and flexible codebase that can evolve as requirements change.