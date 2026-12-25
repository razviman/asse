using DomainModel.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccesLibrary.Mappings;

/// <summary>Maps semesters and the courses offered in them.</summary>
internal class SemesterMapping : IEntityTypeConfiguration<Semester>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Semester> builder)
    {
        builder.ToTable("Semesters");
        builder.HasIndex(s => s.Number).IsUnique();
        builder.HasMany(s => s.Courses).WithMany().UsingEntity(join => join.ToTable("SemesterCourses"));
    }
}
