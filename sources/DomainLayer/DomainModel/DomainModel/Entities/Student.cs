namespace DomainModel.Entities;

/// <summary>A student, with contact data and chosen courses.</summary>
public class Student
{
    /// <summary>Gets or sets the identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the first name.</summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>Gets or sets the last name.</summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>Gets or sets the postal address.</summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>Gets or sets the Romanian personal numeric code (CNP).</summary>
    public string Cnp { get; set; } = string.Empty;

    /// <summary>Gets or sets the unique registration number (matricola).</summary>
    public string RegistrationNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the number of the semester the student is in.</summary>
    public int CurrentSemester { get; set; } = 1;

    /// <summary>Gets or sets the phone numbers.</summary>
    public ICollection<PhoneNumber> PhoneNumbers { get; set; } = new List<PhoneNumber>();

    /// <summary>Gets or sets the email addresses.</summary>
    public ICollection<EmailAddress> EmailAddresses { get; set; } = new List<EmailAddress>();

    /// <summary>Gets or sets the chosen courses.</summary>
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    /// <summary>Gets the last name followed by the first name.</summary>
    public string FullName => $"{LastName} {FirstName}";

    /// <summary>Gets a value indicating whether the student passed every chosen course, whatever the attempts.</summary>
    public bool IsIntegralist => Enrollments.Count > 0 && Enrollments.All(e => e.IsPassed);

    /// <summary>Finds the enrollment in a course.</summary>
    /// <param name="courseId">The identifier of the course.</param>
    /// <returns>The enrollment, or <c>null</c> if the course was never chosen.</returns>
    public Enrollment? FindEnrollment(int courseId) => Enrollments.FirstOrDefault(e => e.CourseId == courseId);

    /// <summary>Gets the courses chosen in a semester.</summary>
    /// <param name="semesterNumber">The number of the semester.</param>
    /// <returns>The matching enrollments.</returns>
    public IReadOnlyList<Enrollment> EnrollmentsIn(int semesterNumber) =>
        Enrollments.Where(e => e.Semester.Number == semesterNumber).ToList();

    /// <summary>Computes the credits earned by passing courses chosen in a semester.</summary>
    /// <param name="semesterNumber">The number of the semester.</param>
    /// <returns>The number of earned credits.</returns>
    public int EarnedCredits(int semesterNumber) =>
        EnrollmentsIn(semesterNumber).Where(e => e.IsPassed).Sum(e => e.Course.Credits);

    /// <summary>Checks whether a prerequisite was satisfied before a semester and by a given day.</summary>
    /// <param name="prerequisite">The prerequisite to check.</param>
    /// <param name="semesterNumber">The semester of the dependent course. The required one must be earlier.</param>
    /// <param name="asOf">The last day on which the exam could have been passed.</param>
    /// <returns><c>true</c> if the required course was passed with a sufficient grade.</returns>
    public bool Satisfies(CoursePrerequisite prerequisite, int semesterNumber, DateOnly asOf)
    {
        ArgumentNullException.ThrowIfNull(prerequisite);
        var enrollment = FindEnrollment(prerequisite.RequiredCourseId);
        return enrollment is not null
            && enrollment.Semester.Number < semesterNumber
            && enrollment.Exams.Any(e => e.IsPassing && e.Grade >= prerequisite.MinimumGrade && e.Date <= asOf);
    }

    /// <summary>Checks whether the student already has an exam on a day.</summary>
    /// <param name="date">The day to check.</param>
    /// <returns><c>true</c> if an exam at any course took place that day.</returns>
    public bool HasExamOn(DateOnly date) => Enrollments.Any(e => e.Exams.Any(x => x.Date == date));

    /// <summary>Computes the total paid by the student, after discounts and refunds.</summary>
    /// <param name="asOf">The last day taken into account.</param>
    /// <returns>The net amount.</returns>
    public decimal NetCost(DateOnly asOf) => Enrollments.Sum(e => e.NetCost(asOf));
}
