using FluentValidation;

namespace DomainModel.Validators;

/// <summary>Validates the application-wide constants.</summary>
public class AcademicSettingsValidator : AbstractValidator<AcademicSettings>
{
    /// <summary>Initializes a new instance of the <see cref="AcademicSettingsValidator"/> class.</summary>
    public AcademicSettingsValidator()
    {
        RuleFor(s => s.MaxExamAttempts).InclusiveBetween(1, 10);
        RuleFor(s => s.RefundPercentage).InclusiveBetween(0m, 100m);
        RuleFor(s => s.Currency).NotEmpty().Matches(@"^[A-Z]{3}\z")
            .WithMessage("The currency must be a three-letter code, such as RON.");
    }
}
