using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DataAccesLibrary;

/// <summary>Creates contexts for the application and for the <c>dotnet ef</c> tools.</summary>
public class EducationalSystemContextFactory : IDesignTimeDbContextFactory<EducationalSystemContext>
{
    /// <summary>The connection used by the <c>dotnet ef</c> tools when no other one is given.</summary>
    public const string DefaultConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=EducationalSystem;Trusted_Connection=True";

    /// <summary>Creates a context for a connection string.</summary>
    /// <param name="connectionString">The connection string.</param>
    /// <returns>The new context.</returns>
    public static EducationalSystemContext Create(string connectionString)
    {
        var options = new DbContextOptionsBuilder<EducationalSystemContext>()
            .UseSqlServer(connectionString)
            .Options;
        return new EducationalSystemContext(options);
    }

    /// <inheritdoc />
    public EducationalSystemContext CreateDbContext(string[] args) =>
        Create(args.Length > 0 ? args[0] : DefaultConnectionString);
}
