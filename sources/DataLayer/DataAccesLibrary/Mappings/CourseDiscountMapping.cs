using DomainModel.Entities;
using DomainModel.Validators;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccesLibrary.Mappings;

/// <summary>Maps discounts and their combinations of courses.</summary>
internal class CourseDiscountMapping : IEntityTypeConfiguration<CourseDiscount>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<CourseDiscount> builder)
    {
        builder.ToTable("Discounts");
        builder.Property(d => d.Name).HasMaxLength(CourseDiscountValidator.MaxNameLength);
        builder.HasIndex(d => d.Name).IsUnique();
        builder.HasMany(d => d.Courses).WithMany().UsingEntity(join => join.ToTable("DiscountCourses"));
    }
}
