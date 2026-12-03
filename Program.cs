using Microsoft.EntityFrameworkCore;
using StudentCodeFirst;

// An optional database path makes it easy to test without touching another database.
string databasePath = Path.GetFullPath(args.Length > 0 ? args[0] : "School.db");
Directory.CreateDirectory(Path.GetDirectoryName(databasePath)!);

using (var db = new SchoolContext(databasePath))
{
    // Build the database and Students table from the C# model if they do not exist.
    db.Database.EnsureCreated();

    // Add one sample student to a fresh database. Re-running avoids duplicates.
    if (!db.Students.Any())
    {
        var student = new Student { StudentName = "Alex Morgan" };
        db.Students.Add(student);
        db.SaveChanges();
        Console.WriteLine("Added one student.");
    }
    else
    {
        Console.WriteLine("The database already contains a student; no duplicate added.");
    }
}

// Read through a new context to confirm the record was persisted, not just tracked.
using (var verification = new SchoolContext(databasePath))
{
    foreach (var student in verification.Students.AsNoTracking().OrderBy(s => s.StudentId))
        Console.WriteLine($"Student ID: {student.StudentId}; Name: {student.StudentName}");

    Console.WriteLine($"Student count: {verification.Students.Count()}");
}
Console.WriteLine($"Database: {databasePath}");
