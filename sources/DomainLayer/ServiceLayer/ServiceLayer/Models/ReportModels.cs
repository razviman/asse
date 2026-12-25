namespace ServiceLayer.Models;

/// <summary>The credits earned by a student in a semester.</summary>
/// <param name="SemesterNumber">The number of the semester.</param>
/// <param name="EarnedCredits">The credits of the passed courses.</param>
/// <param name="IsCurrent">Whether the student is still in this semester.</param>
public record SemesterCredits(int SemesterNumber, int EarnedCredits, bool IsCurrent);

/// <summary>The amount paid by a student, after discounts and refunds.</summary>
/// <param name="StudentId">The identifier of the student.</param>
/// <param name="StudentName">The full name of the student.</param>
/// <param name="Amount">The net amount.</param>
/// <param name="Currency">The currency of the amount.</param>
public record StudentCost(int StudentId, string StudentName, decimal Amount, string Currency);

/// <summary>A grade received by a student.</summary>
/// <param name="CourseId">The identifier of the course.</param>
/// <param name="CourseName">The name of the course.</param>
/// <param name="Grade">The grade.</param>
/// <param name="Date">The day of the exam.</param>
public record GradeRecord(int CourseId, string CourseName, int Grade, DateOnly Date);
