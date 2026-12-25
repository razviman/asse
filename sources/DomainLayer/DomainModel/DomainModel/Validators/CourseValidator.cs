using DomainModel.Entities;
using FluentValidation;

namespace DomainModel.Validators;

/// <summary>Validates a course. The rule sets allow only a part of the course to be checked.</summary>
public class CourseValidator : AbstractValidator<Course>
{
    /// <summary>The rule set for the name and description.</summary>
    public const string Details = "Details";

    /// <summary>The rule set for credits and cost.</summary>
    public const string Financial = "Financial";

    /// <summary>The rule set for prerequisites.</summary>
    public const string Prerequisites = "Prerequisites";

    /// <summary>The shortest name.</summary>
    public const int MinNameLength = 2;

    /// <summary>The longest name.</summary>
    public const int MaxNameLength = 100;

    /// <summary>The shortest description.</summary>
    public const int MinDescriptionLength = 5;

    /// <summary>The longest description.</summary>
    public const int MaxDescriptionLength = 1000;

    /// <summary>The largest number of credits.</summary>
    public const int MaxCredits = 30;

    /// <summary>The largest cost of one credit.</summary>
    public const decimal MaxCostPerCredit = 100000m;

    /// <summary>Initializes a new instance of the <see cref="CourseValidator"/> class.</summary>
    public CourseValidator()
    {
        RuleSet(Details, () =>
        {
            RuleFor(c => c.Name).NotEmpty().Length(MinNameLength, MaxNameLength);
            RuleFor(c => c.Description).NotEmpty().Length(MinDescriptionLength, MaxDescriptionLength);
        });

        RuleSet(Financial, () =>
        {
            RuleFor(c => c.Credits).InclusiveBetween(1, MaxCredits);
            RuleFor(c => c.MinCostPerCredit).GreaterThanOrEqualTo(0m).PrecisionScale(18, 2, true);
            RuleFor(c => c.MaxCostPerCredit)
                .GreaterThan(0m)
                .LessThanOrEqualTo(MaxCostPerCredit)
                .GreaterThanOrEqualTo(c => c.MinCostPerCredit)
                .PrecisionScale(18, 2, true);
            RuleFor(c => c.Cost).PrecisionScale(18, 2, true);
            RuleFor(c => c.Cost)
                .Must((course, cost) => cost >= course.MinimumCost && cost <= course.MaximumCost)
                .WithMessage(c => $"The cost must be between {c.MinimumCost} and {c.MaximumCost}.");
        });

        RuleSet(Prerequisites, () =>
        {
            RuleFor(c => c.Prerequisites).NotNull();
            RuleForEach(c => c.Prerequisites).SetValidator(new CoursePrerequisiteValidator());
            RuleFor(c => c.Prerequisites)
                .Must(list => list.Select(p => p.RequiredCourseId).Distinct().Count() == list.Count)
                .When(c => c.Prerequisites is not null)
                .WithMessage("A prerequisite can be specified only once.");
        });
    }
}
