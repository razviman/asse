using DomainModel.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccesLibrary.Mappings;

/// <summary>Maps prerequisites.</summary>
internal class CoursePrerequisiteMapping : IEntityTypeConfiguration<CoursePrerequisite>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<CoursePrerequisite> builder)
    {
        builder.ToTable("CoursePrerequisites");
        builder.HasKey(p => new { p.CourseId, p.RequiredCourseId });
        builder.HasOne<Course>().WithMany().HasForeignKey(p => p.RequiredCourseId).OnDelete(DeleteBehavior.Restrict);
    }
}
