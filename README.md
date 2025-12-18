## SchoolManagement - Clean Architecture + DDD in .NET 10
.NET 10
License: MIT
A sample school management system demonstrating Clean Architecture, Domain-Driven Design (DDD), CQRS with MediatR, and Entity Framework Core.
Features:

Student CRUD operations
Course management (coming soon)
Many-to-many relationship: Students can enroll in multiple Courses
Rich domain model with business invariants
RESTful API with proper HTTP semantics
Sqlite As database


SchoolManagement (Solution)
├── SchoolManagement.Domain                  # Core domain logic (entities, repositories interfaces)
│   ├── Entities
│   │   ├── Student.cs
│   │   ├── Course.cs
│   │   └── Enrollment.cs
│   └── Repositories
│       ├── IStudentRepository.cs
│       └── ICourseRepository.cs
├── SchoolManagement.Application             # Use cases (Commands, Queries, Handlers, DTOs)
│   ├── Commands
│   ├── Queries
│   ├── Handlers
│   └── DTOs
├── SchoolManagement.Infrastructure         # EF Core, concrete repositories
│   ├── Persistence
│   │   └── AppDbContext.cs
│   └── Repositories
│       ├── StudentRepository.cs
│       └── CourseRepository.cs
└── SchoolManagement.API                     # ASP.NET Core Web API (Controllers, Program.cs)
    └── Controllers
        └── StudentsController.cs

##Usage
# In Package Manager Console (default project: Infrastructure)
,,,csharp
Add-Migration InitialCreate
Update-Database
,,,