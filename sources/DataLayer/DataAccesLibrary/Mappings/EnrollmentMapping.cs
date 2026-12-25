using DomainModel.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccesLibrary.Mappings;

/// <summary>Maps chosen courses, with their exams and payments.</summary>
internal class EnrollmentMapping :
    IEntityTypeConfiguration<Enrollment>,
    IEntityTypeConfiguration<ExamAttempt>,
    IEntityTypeConfiguration<PaymentEntry>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Enrollment> builder)
    {
        builder.ToTable("Enrollments");
        builder.HasIndex("StudentId", nameof(Enrollment.CourseId)).IsUnique();
        builder.HasOne(e => e.Course).WithMany().HasForeignKey(e => e.CourseId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.Semester).WithMany().HasForeignKey(e => e.SemesterId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(e => e.Exams).WithOne().HasForeignKey("EnrollmentId").IsRequired();
        builder.HasMany(e => e.Payments).WithOne().HasForeignKey("EnrollmentId").IsRequired();
    }

    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<ExamAttempt> builder)
    {
        builder.ToTable("ExamAttempts");
        builder.HasIndex("EnrollmentId", nameof(ExamAttempt.Date)).IsUnique();
    }

    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<PaymentEntry> builder)
    {
        builder.ToTable("Payments");
        builder.Property(p => p.Kind).HasConversion<string>().HasMaxLength(20);
    }
}
