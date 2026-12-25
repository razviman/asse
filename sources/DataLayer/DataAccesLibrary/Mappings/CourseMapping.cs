using DomainModel.Entities;
using DomainModel.Validators;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccesLibrary.Mappings;

/// <summary>Maps courses.</summary>
internal class CourseMapping : IEntityTypeConfiguration<Course>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.ToTable("Courses");
        builder.Property(c => c.Name).HasMaxLength(CourseValidator.MaxNameLength);
        builder.HasIndex(c => c.Name).IsUnique();
        builder.Property(c => c.Description).HasMaxLength(CourseValidator.MaxDescriptionLength);
        builder.HasMany(c => c.Prerequisites).WithOne().HasForeignKey(p => p.CourseId);
    }
}
