namespace DomainModel;

/// <summary>Application-wide constants that apply to every course and student.</summary>
public class AcademicSettings
{
    /// <summary>Gets or sets the maximum number of times a student may sit the exam of a course (k).</summary>
    public int MaxExamAttempts { get; set; } = 3;

    /// <summary>Gets or sets the percentage of the paid cost returned when a course is definitively failed.</summary>
    public decimal RefundPercentage { get; set; } = 50m;

    /// <summary>Gets or sets the ISO 4217 code of the currency shared by all courses.</summary>
    public string Currency { get; set; } = "RON";
}
