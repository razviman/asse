using DataAccesLibrary.Interfaces;
using DomainModel;
using DomainModel.Entities;
using DomainModel.Policies;
using DomainModel.Validators;
using ServiceLayer.Models;

namespace ServiceLayer.Services;

/// <summary>Helps students choose courses and records their choices.</summary>
public class EnrollmentService : ServiceBase
{
    private readonly IStudentRepository _students;
    private readonly ISemesterRepository _semesters;
    private readonly IDiscountRepository _discounts;
    private readonly IUnitOfWork _unitOfWork;
    private readonly AcademicSettings _settings;
    private readonly TimeProvider _clock;

    /// <summary>Initializes a new instance of the <see cref="EnrollmentService"/> class.</summary>
    /// <param name="students">The student repository.</param>
    /// <param name="semesters">The semester repository.</param>
    /// <param name="discounts">The discount repository.</param>
    /// <param name="unitOfWork">Saves the changes.</param>
    /// <param name="settings">The application-wide constants.</param>
    /// <param name="clock">Gives the current day.</param>
    public EnrollmentService(
        IStudentRepository students,
        ISemesterRepository semesters,
        IDiscountRepository discounts,
        IUnitOfWork unitOfWork,
        AcademicSettings settings,
        TimeProvider clock)
    {
        Validate(new AcademicSettingsValidator(), settings);
        _students = students;
        _semesters = semesters;
        _discounts = discounts;
        _unitOfWork = unitOfWork;
        _settings = settings;
        _clock = clock;
    }

    /// <summary>Lists the courses of the student's current semester and tells which ones can be chosen.</summary>
    /// <param name="studentId">The identifier of the student.</param>
    /// <returns>The courses, each with the reasons why it cannot be chosen, if any.</returns>
    public IReadOnlyList<CourseAvailability> GetAvailableCourses(int studentId)
    {
        var student = Require(_students.GetById(studentId), studentId);
        var semester = Require(_semesters.GetByNumber(student.CurrentSemester), student.CurrentSemester);
        return semester.Courses
            .OrderBy(c => c.Name)
            .Select(c => new CourseAvailability(
                c.Id, c.Name, c.Credits, c.Cost, FindCourseProblems(student, c, semester.Number, _clock.Today())))
            .ToList();
    }

    /// <summary>Checks a selection and computes its cost, without saving anything.</summary>
    /// <param name="studentId">The identifier of the student.</param>
    /// <param name="semesterNumber">The semester for which the courses are chosen.</param>
    /// <param name="courseIds">The chosen courses.</param>
    /// <param name="date">The day of the choice.</param>
    /// <returns>The credits, the cost and the broken rules.</returns>
    public SelectionPreview PreviewSelection(
        int studentId, int semesterNumber, IReadOnlyCollection<int> courseIds, DateOnly date)
    {
        ArgumentNullException.ThrowIfNull(courseIds);
        var student = Require(_students.GetById(studentId), studentId);
        var semester = Require(_semesters.GetByNumber(semesterNumber), semesterNumber);
        return CheckSelection(student, semester, courseIds, date).Preview;
    }

    /// <summary>Records the courses chosen by a student and charges their cost, reduced by discounts.</summary>
    /// <param name="studentId">The identifier of the student.</param>
    /// <param name="semesterNumber">The semester for which the courses are chosen.</param>
    /// <param name="courseIds">The chosen courses.</param>
    /// <param name="date">The day of the choice.</param>
    /// <returns>The saved selection, with its cost.</returns>
    public SelectionPreview Enroll(
        int studentId, int semesterNumber, IReadOnlyCollection<int> courseIds, DateOnly date)
    {
        ArgumentNullException.ThrowIfNull(courseIds);
        var student = Require(_students.GetById(studentId), studentId);
        var semester = Require(_semesters.GetByNumber(semesterNumber), semesterNumber);
        var (preview, discounts) = CheckSelection(student, semester, courseIds, date);
        if (!preview.IsValid)
        {
            throw Reject(string.Join(" ", preview.Problems));
        }

        foreach (var selected in preview.Courses)
        {
            var course = semester.Courses.First(c => c.Id == selected.CourseId);
            student.Enrollments.Add(new Enrollment(course, semester, date));
        }

        foreach (var enrollment in student.EnrollmentsIn(semesterNumber))
        {
            enrollment.ApplyDiscount(discounts.GetValueOrDefault(enrollment.CourseId), date);
        }

        _unitOfWork.SaveChanges();
        Log.Info($"Student {studentId} chose {preview.Courses.Count} courses in semester {semesterNumber}.");
        return preview;
    }

    private static List<string> FindCourseProblems(
        Student student, Course course, int semesterNumber, DateOnly date)
    {
        var problems = new List<string>();
        if (student.FindEnrollment(course.Id) is not null)
        {
            problems.Add($"The course '{course.Name}' was already chosen.");
        }

        problems.AddRange(course.Prerequisites
            .Where(p => !student.Satisfies(p, semesterNumber, date))
            .Select(p => $"The course '{course.Name}' requires course {p.RequiredCourseId} "
                + $"to be passed in an earlier semester with at least {p.MinimumGrade}."));
        return problems;
    }

    private (SelectionPreview Preview, IReadOnlyDictionary<int, decimal> Discounts) CheckSelection(
        Student student, Semester semester, IReadOnlyCollection<int> courseIds, DateOnly date)
    {
        var problems = new List<string>();
        if (date > _clock.Today())
        {
            problems.Add("The day of the choice cannot be in the future.");
        }

        if (semester.Number != student.CurrentSemester)
        {
            problems.Add($"The student is in semester {student.CurrentSemester}, not {semester.Number}.");
        }

        if (courseIds.Count == 0)
        {
            problems.Add("At least one course must be chosen.");
        }

        if (courseIds.Distinct().Count() != courseIds.Count)
        {
            problems.Add("The same course was chosen more than once.");
        }

        problems.AddRange(courseIds
            .Where(id => !semester.Offers(id))
            .Select(id => $"Course {id} is not offered in semester {semester.Number}."));

        var courses = semester.Courses.Where(c => courseIds.Contains(c.Id)).ToList();
        problems.AddRange(courses.SelectMany(c => FindCourseProblems(student, c, semester.Number, date)));

        var earlier = student.EnrollmentsIn(semester.Number);
        var added = courses.Where(c => student.FindEnrollment(c.Id) is null).ToList();
        var credits = earlier.Sum(e => e.Course.Credits) + added.Sum(c => c.Credits);
        if (credits < semester.MinimumCredits)
        {
            problems.Add(
                $"The selection has {credits} credits, but semester {semester.Number} "
                + $"requires at least {semester.MinimumCredits}.");
        }

        var chosenIds = earlier.Select(e => e.CourseId).Concat(added.Select(c => c.Id)).ToList();
        var discounts = DiscountPolicy.FindBestDiscounts(_discounts.GetAll(), chosenIds);
        var costs = added.Select(c =>
        {
            var percentage = discounts.GetValueOrDefault(c.Id);
            return new SelectedCourseCost(
                c.Id, c.Name, c.Cost, percentage, Enrollment.CalculateDiscountedCost(c.Cost, percentage));
        }).ToList();
        var reduction = earlier
            .Where(e => !e.IsRefunded && discounts.GetValueOrDefault(e.CourseId) > e.DiscountPercentage)
            .Sum(e => e.DiscountedCost - Enrollment.CalculateDiscountedCost(e.BaseCost, discounts[e.CourseId]));

        var preview = new SelectionPreview(
            costs, credits, semester.MinimumCredits, reduction, _settings.Currency, problems);
        return (preview, discounts);
    }
}
