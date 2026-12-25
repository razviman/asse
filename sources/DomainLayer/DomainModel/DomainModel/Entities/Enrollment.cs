using DomainModel.Exceptions;

namespace DomainModel.Entities;

/// <summary>The choice of a course by a student in a semester, with its exams and payments.</summary>
public class Enrollment
{
    private readonly List<ExamAttempt> _exams = new();
    private readonly List<PaymentEntry> _payments = new();

    /// <summary>Initializes a new instance of the <see cref="Enrollment"/> class and charges the course cost.</summary>
    /// <param name="course">The chosen course.</param>
    /// <param name="semester">The semester in which the course is chosen.</param>
    /// <param name="date">The day of the choice.</param>
    public Enrollment(Course course, Semester semester, DateOnly date)
    {
        ArgumentNullException.ThrowIfNull(course);
        ArgumentNullException.ThrowIfNull(semester);

        Course = course;
        CourseId = course.Id;
        Semester = semester;
        SemesterId = semester.Id;
        Date = date;
        BaseCost = course.Cost;
        _payments.Add(new PaymentEntry { Kind = PaymentKind.Charge, Amount = BaseCost, Date = date });
    }

    /// <summary>Initializes a new instance of the <see cref="Enrollment"/> class. Used only by the data mapper.</summary>
    private Enrollment()
    {
        Course = null!;
        Semester = null!;
    }

    /// <summary>Gets the identifier.</summary>
    public int Id { get; private set; }

    /// <summary>Gets the identifier of the chosen course.</summary>
    public int CourseId { get; private set; }

    /// <summary>Gets the chosen course.</summary>
    public Course Course { get; private set; }

    /// <summary>Gets the identifier of the semester.</summary>
    public int SemesterId { get; private set; }

    /// <summary>Gets the semester in which the course was chosen.</summary>
    public Semester Semester { get; private set; }

    /// <summary>Gets the day of the choice.</summary>
    public DateOnly Date { get; private set; }

    /// <summary>Gets the course cost at the moment of the choice, before discounts.</summary>
    public decimal BaseCost { get; private set; }

    /// <summary>Gets the granted discount percentage.</summary>
    public decimal DiscountPercentage { get; private set; }

    /// <summary>Gets the exams taken so far.</summary>
    public IReadOnlyCollection<ExamAttempt> Exams => _exams;

    /// <summary>Gets the history of payments.</summary>
    public IReadOnlyCollection<PaymentEntry> Payments => _payments;

    /// <summary>Gets the cost after the discount, without any refund.</summary>
    public decimal DiscountedCost => CalculateDiscountedCost(BaseCost, DiscountPercentage);

    /// <summary>Gets the grade that passed the course, or <c>null</c> if it is not passed.</summary>
    public int? FinalGrade => _exams.FirstOrDefault(e => e.IsPassing)?.Grade;

    /// <summary>Gets a value indicating whether the course is passed.</summary>
    public bool IsPassed => FinalGrade.HasValue;

    /// <summary>Gets a value indicating whether a part of the cost was returned.</summary>
    public bool IsRefunded => _payments.Any(p => p.Kind == PaymentKind.Refund);

    /// <summary>Applies a percentage discount to a cost, rounded to two decimals.</summary>
    /// <param name="cost">The full cost.</param>
    /// <param name="percentage">The discount percentage.</param>
    /// <returns>The cost left to pay.</returns>
    public static decimal CalculateDiscountedCost(decimal cost, decimal percentage) =>
        Math.Round(cost * (100m - percentage) / 100m, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Grants a discount if it is better than the current one. A refunded course is settled, so it stays unchanged.
    /// </summary>
    /// <param name="percentage">The discount percentage.</param>
    /// <param name="date">The day on which the discount is granted.</param>
    public void ApplyDiscount(decimal percentage, DateOnly date)
    {
        if (percentage is < 0m or > 100m)
        {
            throw new ArgumentOutOfRangeException(nameof(percentage), "The discount must be between 0 and 100.");
        }

        if (IsRefunded || percentage <= DiscountPercentage)
        {
            return;
        }

        var previousCost = DiscountedCost;
        DiscountPercentage = percentage;
        _payments.Add(new PaymentEntry
        {
            Kind = PaymentKind.Discount,
            Amount = DiscountedCost - previousCost,
            Date = date,
        });
    }

    /// <summary>Records an exam and refunds a part of the cost if the last allowed attempt was failed.</summary>
    /// <param name="exam">The exam to record.</param>
    /// <param name="settings">The limits that apply to exams and refunds.</param>
    public void RecordExam(ExamAttempt exam, AcademicSettings settings)
    {
        ArgumentNullException.ThrowIfNull(exam);
        ArgumentNullException.ThrowIfNull(settings);

        if (IsPassed)
        {
            throw new BusinessRuleException($"The course '{Course.Name}' is already passed.");
        }

        if (_exams.Count >= settings.MaxExamAttempts)
        {
            throw new BusinessRuleException(
                $"All {settings.MaxExamAttempts} attempts for the course '{Course.Name}' were used.");
        }

        if (exam.Date < Date)
        {
            throw new BusinessRuleException("An exam cannot take place before the course was chosen.");
        }

        if (_exams.Any(e => e.Date >= exam.Date))
        {
            throw new BusinessRuleException("An exam must take place after the previous attempts.");
        }

        _exams.Add(exam);

        if (!exam.IsPassing && _exams.Count == settings.MaxExamAttempts)
        {
            var refund = Math.Round(
                DiscountedCost * settings.RefundPercentage / 100m, 2, MidpointRounding.AwayFromZero);
            _payments.Add(new PaymentEntry { Kind = PaymentKind.Refund, Amount = -refund, Date = exam.Date });
        }
    }

    /// <summary>Computes what the student paid for the course, after discounts and refunds.</summary>
    /// <param name="asOf">The last day taken into account.</param>
    /// <returns>The net amount.</returns>
    public decimal NetCost(DateOnly asOf) => _payments.Where(p => p.Date <= asOf).Sum(p => p.Amount);
}
