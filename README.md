# Student Code-First — Final Assignment

A basic C# console application that creates a Student database from C# classes and adds one sample student. This implementation uses **Entity Framework Core 8, .NET 8, and SQLite**. The course's linked tutorials describe EF6; this project applies the same Code-First approach using EF Core and a local database file.

## Code-First research

Code-First starts with classes that describe the data rather than an existing database schema. Entity Framework discovers those classes through a DbContext and maps their properties to database columns. Here, `Student` defines a student and `SchoolContext.Students` represents the table. `StudentId` is recognized as the primary key. `EnsureCreated()` creates a new database and schema from the model, and `Add()` followed by `SaveChanges()` persists the student.

This small assignment uses automatic schema creation only. Migration workflows and advanced initialization strategies are outside its scope. `EnsureCreated()` does not update an existing schema after model changes.

## Run

Install the .NET 8 SDK, open a terminal in this folder, and run:

```powershell
dotnet restore
dotnet run
```

Alternatively, open `StudentCodeFirst.csproj` in Visual Studio 2022 and run it. No separate database server or database setup is necessary. `School.db` is created in the current working directory. Generated databases and build files are excluded from GitHub.

Expected output on the first run:

```text
Added one student.
Student ID: 1; Name: Alex Morgan
Student count: 1
Database: <absolute path to School.db>
```

A second run displays the same saved student and does not add a duplicate. An optional path can be supplied with `dotnet run -- "C:\path\School.db"`.

## Files and assignment requirements

- `Student.cs`: Code-First student model with an ID and required name.
- `SchoolContext.cs`: EF database context and SQLite configuration.
- `Program.cs`: creates the database, inserts one student, then opens a separate context to verify persistence.
- `StudentCodeFirst.csproj`: console project and EF package reference.

## Sources

- [Microsoft Learn — Code First to a New Database (EF6)](https://learn.microsoft.com/en-us/ef/ef6/modeling/code-first/workflows/new-database): classes, DbContext, and saving records.
- [Entity Framework Tutorial — Install Entity Framework 6](https://www.entityframeworktutorial.net/code-first/setup-entity-framework-code-first-environment.aspx): the course's introductory setup reference.
- [Microsoft Learn — Getting Started with EF Core](https://learn.microsoft.com/en-us/ef/core/get-started/overview/first-app): EF Core console applications and SQLite.
