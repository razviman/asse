using DomainModel.Entities;
using FluentValidation;

namespace DomainModel.Validators;

/// <summary>Validates a semester.</summary>
public class SemesterValidator : AbstractValidator<Semester>
{
    /// <summary>The largest semester number.</summary>
    public const int MaxNumber = 20;

    /// <summary>Initializes a new instance of the <see cref="SemesterValidator"/> class.</summary>
    public SemesterValidator()
    {
        RuleFor(s => s.Number).InclusiveBetween(1, MaxNumber);
        RuleFor(s => s.MinimumCredits).GreaterThanOrEqualTo(0);
        RuleFor(s => s.Courses).NotEmpty();
        RuleFor(s => s.Courses)
            .Must(courses => courses.Select(c => c.Id).Distinct().Count() == courses.Count)
            .When(s => s.Courses is not null)
            .WithMessage("A course can be offered only once in a semester.");
        RuleFor(s => s.OfferedCredits)
            .GreaterThanOrEqualTo(s => s.MinimumCredits)
            .When(s => s.Courses is not null)
            .WithMessage("The offered courses must add up to at least the minimum number of credits.");
    }
}
