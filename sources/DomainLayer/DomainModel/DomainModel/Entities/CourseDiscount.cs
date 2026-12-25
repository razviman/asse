namespace DomainModel.Entities;

/// <summary>A discount granted for each course of a combination taken in the same semester.</summary>
public class CourseDiscount
{
    /// <summary>Gets or sets the identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the unique name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the percentage taken off the cost of every course in the combination.</summary>
    public decimal Percentage { get; set; }

    /// <summary>Gets or sets the courses that form the combination.</summary>
    public ICollection<Course> Courses { get; set; } = new List<Course>();

    /// <summary>Checks whether the chosen courses contain the whole combination.</summary>
    /// <param name="chosenCourseIds">The identifiers of the chosen courses.</param>
    /// <returns><c>true</c> if the discount must be granted.</returns>
    public bool AppliesTo(IReadOnlyCollection<int> chosenCourseIds) =>
        Courses.Count > 0 && Courses.All(c => chosenCourseIds.Contains(c.Id));
}
