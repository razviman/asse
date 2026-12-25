using DomainModel.Entities;
using FluentValidation;

namespace DomainModel.Validators;

/// <summary>Validates a student. The rule sets allow only a part of the student to be checked.</summary>
public class StudentValidator : AbstractValidator<Student>
{
    /// <summary>The rule set for the personal data.</summary>
    public const string Identity = "Identity";

    /// <summary>The rule set for phone numbers and email addresses.</summary>
    public const string Contact = "Contact";

    /// <summary>The longest first or last name.</summary>
    public const int MaxNameLength = 50;

    /// <summary>The longest postal address.</summary>
    public const int MaxAddressLength = 200;

    /// <summary>The longest registration number.</summary>
    public const int MaxRegistrationNumberLength = 20;

    /// <summary>The longest email address.</summary>
    public const int MaxEmailLength = 254;

    private const string NamePattern = @"^\p{L}+([ '\-]\p{L}+)*\z";
    private const string RegistrationNumberPattern = @"^[A-Za-z0-9]+([/\-][A-Za-z0-9]+)*\z";
    private const string PhonePattern = @"^0[0-9]{3} ?[0-9]{6}\z";
    private const string EmailPattern = @"^[^@\s]+@[^@\s.]+(\.[^@\s.]+)*\.[^@\s.]{2,}\z";

    /// <summary>Initializes a new instance of the <see cref="StudentValidator"/> class.</summary>
    public StudentValidator()
    {
        RuleSet(Identity, () =>
        {
            RuleFor(s => s.FirstName).NotEmpty().Length(2, MaxNameLength).Matches(NamePattern);
            RuleFor(s => s.LastName).NotEmpty().Length(2, MaxNameLength).Matches(NamePattern);
            RuleFor(s => s.Address).NotEmpty().Length(5, MaxAddressLength);
            RuleFor(s => s.Cnp).NotEmpty().Must(CnpRules.IsValid).WithMessage("The CNP is not valid.");
            RuleFor(s => s.RegistrationNumber)
                .NotEmpty()
                .Length(3, MaxRegistrationNumberLength)
                .Matches(RegistrationNumberPattern);
            RuleFor(s => s.CurrentSemester).GreaterThanOrEqualTo(1);
        });

        RuleSet(Contact, () =>
        {
            RuleFor(s => s.PhoneNumbers).NotNull();
            RuleFor(s => s.EmailAddresses).NotNull();

            When(s => s.PhoneNumbers is not null && s.EmailAddresses is not null, () =>
            {
                RuleFor(s => s)
                    .Must(s => s.PhoneNumbers.Count + s.EmailAddresses.Count > 0)
                    .WithName("Contact")
                    .WithMessage("At least one phone number or one email address is required.");

                RuleForEach(s => s.PhoneNumbers).ChildRules(phone =>
                    phone.RuleFor(p => p.Value)
                        .NotEmpty()
                        .Matches(PhonePattern)
                        .WithMessage("A phone number has a 4-digit prefix and 6 digits, such as 0268 123456."));
                RuleForEach(s => s.EmailAddresses).ChildRules(email =>
                    email.RuleFor(e => e.Value).NotEmpty().MaximumLength(MaxEmailLength).Matches(EmailPattern));

                RuleFor(s => s.PhoneNumbers)
                    .Must(list => list.Select(p => p.NormalizedValue).Distinct().Count() == list.Count)
                    .When(s => s.PhoneNumbers.All(p => p.Value is not null))
                    .WithMessage("A phone number can be specified only once.");
                RuleFor(s => s.EmailAddresses)
                    .Must(list => list.Select(e => e.Value)
                        .Distinct(StringComparer.OrdinalIgnoreCase).Count() == list.Count)
                    .WithMessage("An email address can be specified only once.");
            });
        });
    }
}
