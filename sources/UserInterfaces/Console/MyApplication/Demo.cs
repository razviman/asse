using DataAccesLibrary;
using DataAccesLibrary.Repositories;
using DomainModel;
using DomainModel.Entities;
using DomainModel.Exceptions;
using ServiceLayer.Services;

namespace MyApplication;

/// <summary>A short scenario that uses every service against the real database.</summary>
public class Demo
{
    private readonly DateOnly _today = DateOnly.FromDateTime(DateTime.Now);
    private readonly CourseService _courses;
    private readonly SemesterService _semesters;
    private readonly DiscountService _discounts;
    private readonly StudentService _students;
    private readonly EnrollmentService _enrollments;
    private readonly ExamService _exams;
    private readonly ReportService _reports;

    /// <summary>Initializes a new instance of the <see cref="Demo"/> class.</summary>
    /// <param name="context">The data mapper context.</param>
    /// <param name="settings">The application-wide constants.</param>
    public Demo(EducationalSystemContext context, AcademicSettings settings)
    {
        var courses = new CourseRepository(context);
        var semesters = new SemesterRepository(context);
        var students = new StudentRepository(context);
        var discounts = new DiscountRepository(context);
        var unitOfWork = new UnitOfWork(context);

        _courses = new CourseService(courses, semesters, unitOfWork);
        _semesters = new SemesterService(semesters, courses, unitOfWork);
        _discounts = new DiscountService(discounts, courses, semesters, unitOfWork);
        _students = new StudentService(students, semesters, unitOfWork);
        _enrollments = new EnrollmentService(
            students, semesters, discounts, unitOfWork, settings, TimeProvider.System);
        _exams = new ExamService(students, unitOfWork, settings, TimeProvider.System);
        _reports = new ReportService(students, courses, settings, TimeProvider.System);
    }

    /// <summary>Adds sample data through the services, if the database has no courses.</summary>
    public void SeedIfEmpty()
    {
        if (_courses.GetCourses().Count > 0)
        {
            return;
        }

        var algorithms = AddCourse("Algorithms", 6, 600m);
        var logic = AddCourse("Logic", 5, 500m);
        var algebra = AddCourse("Algebra", 4, 400m);
        var structures = AddCourse("Data Structures", 6, 660m);
        var databases = AddCourse("Databases", 5, 550m);

        _semesters.AddSemester(1, 10, [algorithms, logic, algebra]);
        _semesters.AddSemester(2, 5, [structures, databases, algebra]);
        _courses.AddPrerequisite(structures, algorithms, 6);
        _discounts.AddDiscount("Algorithms and Logic", 10m, [algorithms, logic]);

        var ana = AddStudent("Ana", "Popescu", "2960229410017", "M001");
        var ion = AddStudent("Ion", "Ionescu", "1800101221144", "M002");

        _enrollments.Enroll(ana, 1, [algorithms, logic], _today.AddDays(-100));
        _exams.RecordGrade(ana, algorithms, 9, _today.AddDays(-40));
        _exams.RecordGrade(ana, logic, 7, _today.AddDays(-39));
        _students.Promote(ana);
        _enrollments.Enroll(ana, 2, [structures], _today.AddDays(-30));

        _enrollments.Enroll(ion, 1, [algorithms, algebra], _today.AddDays(-100));
        _enrollments.Enroll(ion, 1, [logic], _today.AddDays(-90));
        _exams.RecordGrade(ion, algebra, 4, _today.AddDays(-40));
        _exams.RecordGrade(ion, algebra, 3, _today.AddDays(-30));
        _exams.RecordGrade(ion, algebra, 2, _today.AddDays(-20));
        _students.UpdateContact(ion, ["0268 123456"], ["ion@example.com", "ionescu@example.com"]);
        ShowRejection(() => _exams.RecordGrade(ion, algebra, 10, _today));
        ShowRejection(() => _students.Promote(ion));
        ShowRejection(() => _courses.AddPrerequisite(algorithms, structures, 5));
    }

    /// <summary>Writes all reports to the console.</summary>
    public void PrintReports()
    {
        foreach (var student in _students.GetStudents())
        {
            var cost = _reports.GetTotalCost(student.Id);
            Console.WriteLine($"{cost.StudentName}: {cost.Amount:F2} {cost.Currency}");
            foreach (var credits in _reports.GetCredits(student.Id))
            {
                var state = credits.IsCurrent ? "current" : "past";
                Console.WriteLine($"  semester {credits.SemesterNumber} ({state}): {credits.EarnedCredits} credits");
            }

            foreach (var grade in _exams.GetGrades(student.Id))
            {
                Console.WriteLine($"  {grade.Date:yyyy-MM-dd} {grade.CourseName}: {grade.Grade}");
            }

            foreach (var course in _enrollments.GetAvailableCourses(student.Id))
            {
                var state = course.CanBeChosen ? "can be chosen" : string.Join(" ", course.Problems);
                Console.WriteLine($"  {course.CourseName}: {state}");
            }
        }

        foreach (var course in _courses.GetCourses())
        {
            var average = _reports.GetAverageGrade(course.Id)?.ToString("F2") ?? "no passing grade";
            Console.WriteLine($"{course.Name}: {_reports.CountStudentsAtCourse(course.Id)} students, {average}");
        }

        Console.WriteLine($"Integralists: {_reports.CountIntegralists()}");
        Console.WriteLine($"Average courses per student: {_reports.GetAverageCoursesPerStudent():F2}");
        Console.WriteLine($"Average cost per student: {_reports.GetAverageCostPerStudent():F2}");
    }

    private static void ShowRejection(Action action)
    {
        try
        {
            action();
        }
        catch (BusinessRuleException exception)
        {
            Console.WriteLine($"Rejected as expected: {exception.Message}");
        }
    }

    private int AddCourse(string name, int credits, decimal cost)
    {
        var course = new Course
        {
            Name = name,
            Description = $"Introduction to {name}",
            Credits = credits,
            Cost = cost,
            MinCostPerCredit = 50m,
            MaxCostPerCredit = 150m,
        };
        _courses.AddCourse(course);
        return course.Id;
    }

    private int AddStudent(string firstName, string lastName, string cnp, string registrationNumber)
    {
        var student = new Student
        {
            FirstName = firstName,
            LastName = lastName,
            Address = "Str. Exemplu 1, Brasov",
            Cnp = cnp,
            RegistrationNumber = registrationNumber,
            EmailAddresses = { new EmailAddress { Value = $"{firstName.ToLowerInvariant()}@example.com" } },
        };
        _students.Register(student);
        return student.Id;
    }
}
