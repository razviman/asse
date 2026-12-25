using DataAccesLibrary.Interfaces;
using DomainModel;
using DomainModel.Entities;
using DomainModel.Validators;
using ServiceLayer.Models;

namespace ServiceLayer.Services;

/// <summary>Computes the reports about credits, grades and costs.</summary>
public class ReportService : ServiceBase
{
    private readonly IStudentRepository _students;
    private readonly ICourseRepository _courses;
    private readonly AcademicSettings _settings;
    private readonly TimeProvider _clock;

    /// <summary>Initializes a new instance of the <see cref="ReportService"/> class.</summary>
    /// <param name="students">The student repository.</param>
    /// <param name="courses">The course repository.</param>
    /// <param name="settings">The application-wide constants.</param>
    /// <param name="clock">Gives the current day.</param>
    public ReportService(
        IStudentRepository students, ICourseRepository courses, AcademicSettings settings, TimeProvider clock)
    {
        Validate(new AcademicSettingsValidator(), settings);
        _students = students;
        _courses = courses;
        _settings = settings;
        _clock = clock;
    }

    /// <summary>Reports the credits earned in each past semester and, so far, in the current one.</summary>
    /// <param name="studentId">The identifier of the student.</param>
    /// <returns>The credits for each semester, in order.</returns>
    public IReadOnlyList<SemesterCredits> GetCredits(int studentId)
    {
        var student = Require(_students.GetById(studentId), studentId);
        return Enumerable.Range(1, student.CurrentSemester)
            .Select(n => new SemesterCredits(n, student.EarnedCredits(n), n == student.CurrentSemester))
            .ToList();
    }

    /// <summary>Computes the total paid by a student until today, after discounts and refunds.</summary>
    /// <param name="studentId">The identifier of the student.</param>
    /// <returns>The net amount.</returns>
    public StudentCost GetTotalCost(int studentId) =>
        ToCost(Require(_students.GetById(studentId), studentId), _clock.Today());

    /// <summary>Computes the total paid by each student until a given day, after discounts and refunds.</summary>
    /// <param name="asOf">The last day taken into account.</param>
    /// <returns>The net amount for each student.</returns>
    public IReadOnlyList<StudentCost> GetCostsAsOf(DateOnly asOf) =>
        _students.GetAll().Select(s => ToCost(s, asOf)).ToList();

    /// <summary>Counts the students who passed every course they chose, whatever the number of attempts.</summary>
    /// <returns>The number of students.</returns>
    public int CountIntegralists() => _students.GetAll().Count(s => s.IsIntegralist);

    /// <summary>Counts the students who chose a course.</summary>
    /// <param name="courseId">The identifier of the course.</param>
    /// <returns>The number of students.</returns>
    public int CountStudentsAtCourse(int courseId)
    {
        Require(_courses.GetById(courseId), courseId);
        return _students.GetAll().Count(s => s.FindEnrollment(courseId) is not null);
    }

    /// <summary>Computes the average of the passing grades at a course.</summary>
    /// <param name="courseId">The identifier of the course.</param>
    /// <returns>The average, or <c>null</c> if nobody passed the course.</returns>
    public decimal? GetAverageGrade(int courseId)
    {
        Require(_courses.GetById(courseId), courseId);
        return _students.GetAll()
            .Select(s => (decimal?)s.FindEnrollment(courseId)?.FinalGrade)
            .Average();
    }

    /// <summary>Computes the average number of courses chosen by a student.</summary>
    /// <returns>The average, or 0 if there are no students.</returns>
    public decimal GetAverageCoursesPerStudent() =>
        _students.GetAll().Select(s => (decimal)s.Enrollments.Count).DefaultIfEmpty(0m).Average();

    /// <summary>Computes the average amount paid by a student until today, after discounts and refunds.</summary>
    /// <returns>The average rounded to two decimals, or 0 if there are no students.</returns>
    public decimal GetAverageCostPerStudent()
    {
        var today = _clock.Today();
        var average = _students.GetAll().Select(s => s.NetCost(today)).DefaultIfEmpty(0m).Average();
        return Math.Round(average, 2, MidpointRounding.AwayFromZero);
    }

    private StudentCost ToCost(Student student, DateOnly asOf) =>
        new(student.Id, student.FullName, student.NetCost(asOf), _settings.Currency);
}
