using DomainModel.Entities;
using FluentValidation;

namespace DomainModel.Validators;

/// <summary>Validates a prerequisite.</summary>
public class CoursePrerequisiteValidator : AbstractValidator<CoursePrerequisite>
{
    /// <summary>Initializes a new instance of the <see cref="CoursePrerequisiteValidator"/> class.</summary>
    public CoursePrerequisiteValidator()
    {
        RuleFor(p => p.RequiredCourseId)
            .GreaterThan(0)
            .NotEqual(p => p.CourseId)
            .WithMessage("The prerequisite must be another existing course.");
        RuleFor(p => p.MinimumGrade).InclusiveBetween(ExamAttempt.PassingGrade, ExamAttempt.HighestGrade);
    }
}
