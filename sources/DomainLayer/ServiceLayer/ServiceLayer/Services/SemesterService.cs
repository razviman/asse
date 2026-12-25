using DataAccesLibrary.Interfaces;
using DomainModel.Entities;
using DomainModel.Policies;
using DomainModel.Validators;

namespace ServiceLayer.Services;

/// <summary>Manages semesters and the courses offered in them.</summary>
public class SemesterService : ServiceBase
{
    private readonly ISemesterRepository _semesters;
    private readonly ICourseRepository _courses;
    private readonly IUnitOfWork _unitOfWork;
    private readonly SemesterValidator _validator = new();

    /// <summary>Initializes a new instance of the <see cref="SemesterService"/> class.</summary>
    /// <param name="semesters">The semester repository.</param>
    /// <param name="courses">The course repository.</param>
    /// <param name="unitOfWork">Saves the changes.</param>
    public SemesterService(ISemesterRepository semesters, ICourseRepository courses, IUnitOfWork unitOfWork)
    {
        _semesters = semesters;
        _courses = courses;
        _unitOfWork = unitOfWork;
    }

    /// <summary>Adds the next semester.</summary>
    /// <param name="number">The number of the semester. Semesters are added in order, starting with 1.</param>
    /// <param name="minimumCredits">The minimum number of credits a student must take.</param>
    /// <param name="courseIds">The courses offered in the semester.</param>
    /// <returns>The new semester.</returns>
    public Semester AddSemester(int number, int minimumCredits, IEnumerable<int> courseIds)
    {
        var semester = new Semester
        {
            Number = number,
            MinimumCredits = minimumCredits,
            Courses = RequireCourses(_courses, courseIds),
        };
        Validate(_validator, semester);

        var existing = _semesters.GetAll();
        var expectedNumber = existing.Count + 1;
        if (number != expectedNumber)
        {
            throw Reject($"The next semester must have the number {expectedNumber}.");
        }

        EnsurePrerequisitesComeFirst(existing, semester);
        _semesters.Add(semester);
        _unitOfWork.SaveChanges();
        Log.Info($"Semester {number} was added with {semester.Courses.Count} courses.");
        return semester;
    }

    /// <summary>Replaces the minimum number of credits and the offered courses of a semester.</summary>
    /// <param name="number">The number of the semester.</param>
    /// <param name="minimumCredits">The new minimum number of credits.</param>
    /// <param name="courseIds">The new offer. Courses already chosen by students must stay.</param>
    public void UpdateSemester(int number, int minimumCredits, IEnumerable<int> courseIds)
    {
        var semester = Require(_semesters.GetByNumber(number), number);
        var candidate = new Semester
        {
            Number = number,
            MinimumCredits = minimumCredits,
            Courses = RequireCourses(_courses, courseIds),
        };
        Validate(_validator, candidate);

        if (_semesters.GetChosenCourseIds(semester.Id).Any(id => !candidate.Offers(id)))
        {
            throw Reject("A course already chosen by students cannot be removed from the semester.");
        }

        EnsurePrerequisitesComeFirst(_semesters.GetAll().Where(s => s.Number != number), candidate);

        semester.MinimumCredits = minimumCredits;
        semester.Courses.Clear();
        foreach (var course in candidate.Courses)
        {
            semester.Courses.Add(course);
        }

        _unitOfWork.SaveChanges();
        Log.Info($"Semester {number} was changed.");
    }

    /// <summary>Finds a semester.</summary>
    /// <param name="number">The number of the semester.</param>
    /// <returns>The semester.</returns>
    public Semester GetSemester(int number) => Require(_semesters.GetByNumber(number), number);

    /// <summary>Gets all semesters, in order.</summary>
    /// <returns>The semesters.</returns>
    public IReadOnlyList<Semester> GetSemesters() => _semesters.GetAll();

    private void EnsurePrerequisitesComeFirst(IEnumerable<Semester> others, Semester candidate)
    {
        var offer = others.Append(candidate).ToDictionary(
            s => s.Number,
            s => (IReadOnlyCollection<int>)s.Courses.Select(c => c.Id).ToList());
        var problems = PrerequisitePolicy.FindOrderProblems(_courses.GetAll(), offer);
        if (problems.Count > 0)
        {
            throw Reject(string.Join(" ", problems));
        }
    }
}
