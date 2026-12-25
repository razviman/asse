namespace DomainModel.Entities;

/// <summary>A course that students can choose.</summary>
public class Course
{
    /// <summary>Gets or sets the identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the unique name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the number of credits earned by passing the course.</summary>
    public int Credits { get; set; }

    /// <summary>Gets or sets the cost, before any discount.</summary>
    public decimal Cost { get; set; }

    /// <summary>Gets or sets the lowest allowed cost of one credit (pragMin).</summary>
    public decimal MinCostPerCredit { get; set; }

    /// <summary>Gets or sets the highest allowed cost of one credit (pragMax).</summary>
    public decimal MaxCostPerCredit { get; set; }

    /// <summary>Gets or sets the courses that must be passed before this one can be chosen.</summary>
    public ICollection<CoursePrerequisite> Prerequisites { get; set; } = new List<CoursePrerequisite>();

    /// <summary>Gets the lowest cost allowed for the course.</summary>
    public decimal MinimumCost => MinCostPerCredit * Credits;

    /// <summary>Gets the highest cost allowed for the course.</summary>
    public decimal MaximumCost => MaxCostPerCredit * Credits;

    /// <summary>Checks whether a course is a direct prerequisite of this one.</summary>
    /// <param name="courseId">The identifier of the possible prerequisite.</param>
    /// <returns><c>true</c> if the course is a direct prerequisite.</returns>
    public bool Requires(int courseId) => Prerequisites.Any(p => p.RequiredCourseId == courseId);
}
