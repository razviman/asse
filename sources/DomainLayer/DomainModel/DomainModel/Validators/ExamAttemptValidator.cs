using DomainModel.Entities;
using FluentValidation;

namespace DomainModel.Validators;

/// <summary>Validates an exam attempt.</summary>
public class ExamAttemptValidator : AbstractValidator<ExamAttempt>
{
    /// <summary>Initializes a new instance of the <see cref="ExamAttemptValidator"/> class.</summary>
    public ExamAttemptValidator()
    {
        RuleFor(e => e.Grade).InclusiveBetween(ExamAttempt.LowestGrade, ExamAttempt.HighestGrade);
        RuleFor(e => e.Date).NotEmpty();
    }
}
