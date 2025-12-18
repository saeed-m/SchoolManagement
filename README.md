## SchoolManagement - Clean Architecture + DDD in .NET 10
# .NET 10
# License: MIT
# A sample school management system demonstrating Clean Architecture, Domain-Driven Design (DDD), CQRS with MediatR, and Entity Framework Core.

## Features:

- ✅ Student CRUD operations
- ✅ Course management (coming soon)
- ✅ Many-to-many relationship: Students can enroll in multiple Courses
- ✅ Rich domain model with business invariants
- ✅ RESTful API with proper HTTP semantics
- ✅ Sqlite For database


![SchoolManagement](SchoolManagement.API/ScreenShot.png)

##Usage
# In Package Manager Console (default project: Infrastructure)
```bash
Add-Migration InitialCreate
Update-Database
```
