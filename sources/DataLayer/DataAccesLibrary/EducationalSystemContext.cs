using DomainModel.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccesLibrary;

/// <summary>Maps the domain model to the relational database.</summary>
public class EducationalSystemContext : DbContext
{
    /// <summary>Initializes a new instance of the <see cref="EducationalSystemContext"/> class.</summary>
    /// <param name="options">The connection options.</param>
    public EducationalSystemContext(DbContextOptions<EducationalSystemContext> options)
        : base(options)
    {
    }

    /// <summary>Gets the courses.</summary>
    public DbSet<Course> Courses => Set<Course>();

    /// <summary>Gets the semesters.</summary>
    public DbSet<Semester> Semesters => Set<Semester>();

    /// <summary>Gets the students.</summary>
    public DbSet<Student> Students => Set<Student>();

    /// <summary>Gets the chosen courses.</summary>
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    /// <summary>Gets the discounts.</summary>
    public DbSet<CourseDiscount> Discounts => Set<CourseDiscount>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(EducationalSystemContext).Assembly);

    /// <inheritdoc />
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder) =>
        configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
}
