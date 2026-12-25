using DataAccesLibrary.Interfaces;
using DomainModel;
using DomainModel.Entities;
using Moq;

namespace TestServiceLayer;

/// <summary>Mocks the data layer and the clock, and creates valid objects.</summary>
public abstract class ServiceTestBase
{
    protected static readonly DateOnly Today = new(2026, 12, 1);

    private Dictionary<int, Course> _courseStore = null!;
    private List<Semester> _semesterStore = null!;

    protected Mock<ICourseRepository> Courses { get; private set; } = null!;

    protected Mock<ISemesterRepository> Semesters { get; private set; } = null!;

    protected Mock<IStudentRepository> Students { get; private set; } = null!;

    protected Mock<IDiscountRepository> Discounts { get; private set; } = null!;

    protected Mock<IUnitOfWork> UnitOfWork { get; private set; } = null!;

    protected Mock<TimeProvider> Clock { get; private set; } = null!;

    protected AcademicSettings Settings { get; private set; } = null!;

    [SetUp]
    public void SetUpMocks()
    {
        _courseStore = new Dictionary<int, Course>();
        _semesterStore = new List<Semester>();

        Courses = new Mock<ICourseRepository>();
        Courses.Setup(r => r.GetById(It.IsAny<int>())).Returns((int id) => _courseStore.GetValueOrDefault(id));
        Courses.Setup(r => r.GetAll()).Returns(() => _courseStore.Values.ToList());

        Semesters = new Mock<ISemesterRepository>();
        Semesters.Setup(r => r.GetByNumber(It.IsAny<int>()))
            .Returns((int number) => _semesterStore.FirstOrDefault(s => s.Number == number));
        Semesters.Setup(r => r.GetAll()).Returns(() => _semesterStore.ToList());
        Semesters.Setup(r => r.GetChosenCourseIds(It.IsAny<int>())).Returns([]);

        Students = new Mock<IStudentRepository>();
        Discounts = new Mock<IDiscountRepository>();
        Discounts.Setup(r => r.GetAll()).Returns([]);
        UnitOfWork = new Mock<IUnitOfWork>();

        Clock = new Mock<TimeProvider>();
        Clock.Setup(c => c.GetUtcNow()).Returns(new DateTimeOffset(2026, 12, 1, 12, 0, 0, TimeSpan.Zero));
        Clock.Setup(c => c.LocalTimeZone).Returns(TimeZoneInfo.Utc);

        Settings = new AcademicSettings();
    }

    protected static Course NewCourse(int id = 0, int credits = 5, decimal cost = 500m) => new()
    {
        Id = id,
        Name = $"Course {id}",
        Description = "A valid description",
        Credits = credits,
        Cost = cost,
        MinCostPerCredit = 50m,
        MaxCostPerCredit = 150m,
    };

    protected static Student NewStudent(int id = 0) => new()
    {
        Id = id,
        FirstName = "Ana",
        LastName = "Popescu",
        Address = "Str. Lunga 1, Brasov",
        Cnp = "2960229410017",
        RegistrationNumber = "M001",
        EmailAddresses = { new EmailAddress { Value = "ana@example.com" } },
    };

    protected static CourseDiscount NewDiscount(decimal percentage, params Course[] courses) =>
        new() { Name = $"Pack {percentage}", Percentage = percentage, Courses = courses.ToList() };

    protected static void Require(Course course, int requiredId, int grade = 5) =>
        course.Prerequisites.Add(new CoursePrerequisite
        {
            CourseId = course.Id,
            RequiredCourseId = requiredId,
            MinimumGrade = grade,
        });

    protected Course AddCourse(int id, int credits = 5, decimal cost = 500m)
    {
        var course = NewCourse(id, credits, cost);
        _courseStore.Add(id, course);
        return course;
    }

    protected Semester AddSemester(int number, int minimumCredits, params Course[] courses)
    {
        var semester = new Semester
        {
            Id = number,
            Number = number,
            MinimumCredits = minimumCredits,
            Courses = courses.ToList(),
        };
        _semesterStore.Add(semester);
        return semester;
    }

    protected Student AddStudent(int id = 1, int semester = 1)
    {
        var student = NewStudent(id);
        student.CurrentSemester = semester;
        Students.Setup(r => r.GetById(id)).Returns(student);
        return student;
    }

    protected Enrollment Choose(Student student, Course course, Semester semester, params int[] grades)
    {
        // Each course uses its own days, because a student has at most one exam a day.
        var start = Today.AddDays(-100 + (course.Id * 10));
        var enrollment = new Enrollment(course, semester, start);
        for (var i = 0; i < grades.Length; i++)
        {
            enrollment.RecordExam(new ExamAttempt { Grade = grades[i], Date = start.AddDays(i + 1) }, Settings);
        }

        student.Enrollments.Add(enrollment);
        return enrollment;
    }

    protected void VerifySaved() => UnitOfWork.Verify(u => u.SaveChanges(), Times.Once);

    protected void VerifyNotSaved() => UnitOfWork.Verify(u => u.SaveChanges(), Times.Never);
}
