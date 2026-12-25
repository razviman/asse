namespace DomainModel.Entities;

/// <summary>A semester together with the courses that can be chosen in it.</summary>
public class Semester
{
    /// <summary>Gets or sets the identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the position of the semester: 1, 2, 3 and so on.</summary>
    public int Number { get; set; }

    /// <summary>Gets or sets the minimum number of credits a student must take in the semester.</summary>
    public int MinimumCredits { get; set; }

    /// <summary>Gets or sets the courses offered in the semester.</summary>
    public ICollection<Course> Courses { get; set; } = new List<Course>();

    /// <summary>Gets the sum of the credits of all offered courses.</summary>
    public int OfferedCredits => Courses.Sum(c => c.Credits);

    /// <summary>Checks whether a course can be chosen in the semester.</summary>
    /// <param name="courseId">The identifier of the course.</param>
    /// <returns><c>true</c> if the course is offered.</returns>
    public bool Offers(int courseId) => Courses.Any(c => c.Id == courseId);
}
