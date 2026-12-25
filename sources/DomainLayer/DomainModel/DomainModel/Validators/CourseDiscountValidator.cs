using DomainModel.Entities;
using FluentValidation;

namespace DomainModel.Validators;

/// <summary>Validates a discount for a combination of courses.</summary>
public class CourseDiscountValidator : AbstractValidator<CourseDiscount>
{
    /// <summary>The longest name.</summary>
    public const int MaxNameLength = 100;

    /// <summary>The smallest number of courses in a combination.</summary>
    public const int MinCourses = 2;

    /// <summary>Initializes a new instance of the <see cref="CourseDiscountValidator"/> class.</summary>
    public CourseDiscountValidator()
    {
        RuleFor(d => d.Name).NotEmpty().Length(2, MaxNameLength);
        RuleFor(d => d.Percentage).GreaterThan(0m).LessThanOrEqualTo(100m).PrecisionScale(5, 2, true);
        RuleFor(d => d.Courses)
            .NotNull()
            .Must(courses => courses is null || courses.Select(c => c.Id).Distinct().Count() == courses.Count)
            .WithMessage("The combination must contain each course only once.")
            .Must(courses => courses is null || courses.Count >= MinCourses)
            .WithMessage($"The combination must contain at least {MinCourses} courses.");
    }
}
