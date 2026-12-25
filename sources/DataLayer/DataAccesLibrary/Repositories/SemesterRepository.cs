using DataAccesLibrary.Interfaces;
using DomainModel.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccesLibrary.Repositories;

/// <summary>Reads and writes semesters through the data mapper.</summary>
public class SemesterRepository : ISemesterRepository
{
    private readonly EducationalSystemContext _context;

    /// <summary>Initializes a new instance of the <see cref="SemesterRepository"/> class.</summary>
    /// <param name="context">The data mapper context.</param>
    public SemesterRepository(EducationalSystemContext context) => _context = context;

    /// <inheritdoc />
    public void Add(Semester semester) => _context.Semesters.Add(semester);

    /// <inheritdoc />
    public Semester? GetByNumber(int number) =>
        _context.Semesters
            .Include(s => s.Courses).ThenInclude(c => c.Prerequisites)
            .FirstOrDefault(s => s.Number == number);

    /// <inheritdoc />
    public IReadOnlyList<Semester> GetAll() =>
        _context.Semesters.Include(s => s.Courses).OrderBy(s => s.Number).ToList();

    /// <inheritdoc />
    public IReadOnlyCollection<int> GetChosenCourseIds(int semesterId) =>
        _context.Enrollments.Where(e => e.SemesterId == semesterId).Select(e => e.CourseId).Distinct().ToList();
}
