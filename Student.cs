using System.ComponentModel.DataAnnotations;

namespace StudentCodeFirst;

// This C# class defines the database model before any database is created.
public class Student
{
    // EF recognizes StudentId as the primary key and generates its value.
    public int StudentId { get; set; }

    [Required, MaxLength(100)]
    public string StudentName { get; set; } = string.Empty;
}
