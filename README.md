# EduEnroll - Course Registration API 🚀

EduEnroll is a professional backend API for a course registration system, built with **.NET 8** following **Clean Architecture** and **CQRS** principles. It balances high performance (using Dapper) and data integrity (using EF Core with Transactions).

## 🏗 Architecture
The solution is strictly separated into four layers:
- **Domain:** Core Entities (Student, Course, Enrollment).
- **Application:** Business Logic, MediatR Handlers, DTOs, and the **Result Pattern**.
- **Infrastructure:** Data Persistence (EF Core for Writes, Dapper for Read-heavy queries).
- **API:** RESTful Controllers, JWT Security, and Global Middleware.

## 🛠 Technologies
- **Framework:** .NET 8
- **Database:** SQL Server
- **Patterns:** CQRS (MediatR), Repository Pattern, Result Pattern.
- **Security:** JWT Authentication.
- **Logging:** Serilog (Console & Daily Rolling Files).

## 📦 Database Schema
- **Students:** Id, Name, Email, PasswordHash.
- **Courses:** Id, Title, MaxCapacity, StartDate, EndDate.
- **Enrollments:** Id, StudentId, CourseId, DateEnrolled.

## 🧠 Business Rules & Advanced Features (Bonus)
1. **No Double Enrollment:** Prevents students from enrolling in the same course twice.
2. **Capacity Validation:** Blocks enrollment if `MaxCapacity` is reached.
3. **Concurrency Control:** Implements `IsolationLevel.Serializable` transactions to solve "Race Conditions" during peak registration.
4. **Global Exception Handling:** Custom middleware to return standardized JSON responses for all errors.
5. **Database Resiliency:** Configured `EnableRetryOnFailure` for handling transient DB failures.

## 🔐 Main Endpoints
| Method | Endpoint | Description |
| :--- | :--- | :--- |
| `POST` | `/api/auth/login` | Authentication & JWT Issuance |
| `GET` | `/api/courses` | List all courses (Optimized with **Dapper**) |
| `POST` | `/api/enrollments` | Register student in a course (Transaction Protected) |

## 🚀 How to Run
1. Update `DefaultConnection` in `appsettings.json`.
2. Run the project from Visual Studio or via `dotnet run`.
3. Database and Seed Data (3 Courses, 1 Student) are created automatically on startup:
   ```csharp
   context.Database.Migrate();