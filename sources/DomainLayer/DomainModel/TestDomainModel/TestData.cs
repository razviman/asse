using DomainModel;
using DomainModel.Entities;

namespace TestDomainModel;

/// <summary>Creates valid objects, which each test then changes.</summary>
internal static class TestData
{
    public static readonly DateOnly Day = new(2026, 10, 1);

    public static readonly AcademicSettings Settings = new();

    public static Course Course(int id = 1, int credits = 5, decimal cost = 500m) => new()
    {
        Id = id,
        Name = $"Course {id}",
        Description = "A valid description",
        Credits = credits,
        Cost = cost,
        MinCostPerCredit = 50m,
        MaxCostPerCredit = 150m,
    };

    public static Semester Semester(int number = 1, int minimumCredits = 5, params Course[] courses) => new()
    {
        Id = number,
        Number = number,
        MinimumCredits = minimumCredits,
        Courses = courses.Length > 0 ? courses.ToList() : new List<Course> { Course() },
    };

    public static Student Student() => new()
    {
        Id = 1,
        FirstName = "Ana-Maria",
        LastName = "Popescu",
        Address = "Str. Lunga 1, Brasov",
        Cnp = "2960229410017",
        RegistrationNumber = "M001",
        PhoneNumbers = { new PhoneNumber { Value = "0268 123456" } },
        EmailAddresses = { new EmailAddress { Value = "ana@example.com" } },
    };

    public static Enrollment Enrollment(int courseId = 1, int semester = 1, decimal cost = 500m) =>
        new(Course(courseId, cost: cost), Semester(semester), Day);

    public static ExamAttempt Exam(int grade, int daysLater) =>
        new() { Grade = grade, Date = Day.AddDays(daysLater) };

    public static Enrollment WithExams(this Enrollment enrollment, params int[] grades)
    {
        for (var i = 0; i < grades.Length; i++)
        {
            enrollment.RecordExam(Exam(grades[i], i + 1), Settings);
        }

        return enrollment;
    }
}
