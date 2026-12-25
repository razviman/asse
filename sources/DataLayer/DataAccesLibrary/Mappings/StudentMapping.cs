using DomainModel.Entities;
using DomainModel.Validators;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccesLibrary.Mappings;

/// <summary>Maps students and their contact data.</summary>
internal class StudentMapping :
    IEntityTypeConfiguration<Student>,
    IEntityTypeConfiguration<PhoneNumber>,
    IEntityTypeConfiguration<EmailAddress>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("Students");
        builder.Property(s => s.FirstName).HasMaxLength(StudentValidator.MaxNameLength);
        builder.Property(s => s.LastName).HasMaxLength(StudentValidator.MaxNameLength);
        builder.Property(s => s.Address).HasMaxLength(StudentValidator.MaxAddressLength);
        builder.Property(s => s.Cnp).HasMaxLength(13).IsFixedLength().IsUnicode(false);
        builder.HasIndex(s => s.Cnp).IsUnique();
        builder.Property(s => s.RegistrationNumber).HasMaxLength(StudentValidator.MaxRegistrationNumberLength);
        builder.HasIndex(s => s.RegistrationNumber).IsUnique();
        builder.HasMany(s => s.PhoneNumbers).WithOne().HasForeignKey("StudentId").IsRequired();
        builder.HasMany(s => s.EmailAddresses).WithOne().HasForeignKey("StudentId").IsRequired();
        builder.HasMany(s => s.Enrollments).WithOne().HasForeignKey("StudentId").IsRequired();
    }

    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<PhoneNumber> builder)
    {
        builder.ToTable("PhoneNumbers");
        builder.Property(p => p.Value).HasMaxLength(11).IsUnicode(false);
    }

    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<EmailAddress> builder)
    {
        builder.ToTable("EmailAddresses");
        builder.Property(e => e.Value).HasMaxLength(StudentValidator.MaxEmailLength);
    }
}
