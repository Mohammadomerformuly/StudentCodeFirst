using Microsoft.EntityFrameworkCore;

namespace StudentCodeFirst;

// A DbContext manages the database connection and tracks model changes.
public class SchoolContext(string databasePath) : DbContext
{
    // EF maps this collection to the Students table.
    public DbSet<Student> Students => Set<Student>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Use a local SQLite file; a separate SQL Server installation is unnecessary.
        var connection = new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder
        {
            DataSource = databasePath
        };
        optionsBuilder.UseSqlite(connection.ToString());
    }
}
