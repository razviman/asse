namespace DomainModel.Entities;

/// <summary>One presentation of a student at the exam of a course.</summary>
public class ExamAttempt
{
    /// <summary>The lowest grade that can be given.</summary>
    public const int LowestGrade = 1;

    /// <summary>The highest grade that can be given.</summary>
    public const int HighestGrade = 10;

    /// <summary>The lowest grade that passes an exam.</summary>
    public const int PassingGrade = 5;

    /// <summary>Gets or sets the identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the grade.</summary>
    public int Grade { get; set; }

    /// <summary>Gets or sets the day of the exam.</summary>
    public DateOnly Date { get; set; }

    /// <summary>Gets a value indicating whether the grade passes the exam.</summary>
    public bool IsPassing => Grade >= PassingGrade;
}
