namespace DomainModel.Entities;

/// <summary>States that a course can be chosen only after another one was passed with a minimum grade.</summary>
public class CoursePrerequisite
{
    /// <summary>Gets or sets the identifier of the course that has the condition.</summary>
    public int CourseId { get; set; }

    /// <summary>Gets or sets the identifier of the course that must be passed first.</summary>
    public int RequiredCourseId { get; set; }

    /// <summary>Gets or sets the lowest grade accepted for the required course.</summary>
    public int MinimumGrade { get; set; } = ExamAttempt.PassingGrade;
}
