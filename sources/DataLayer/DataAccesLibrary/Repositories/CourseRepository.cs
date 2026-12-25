using DataAccesLibrary.Interfaces;
using DomainModel.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccesLibrary.Repositories;

/// <summary>Reads and writes courses through the data mapper.</summary>
public class CourseRepository : ICourseRepository
{
    private readonly EducationalSystemContext _context;

    /// <summary>Initializes a new instance of the <see cref="CourseRepository"/> class.</summary>
    /// <param name="context">The data mapper context.</param>
    public CourseRepository(EducationalSystemContext context) => _context = context;

    /// <inheritdoc />
    public void Add(Course course) => _context.Courses.Add(course);

    /// <inheritdoc />
    public Course? GetById(int id) =>
        _context.Courses.Include(c => c.Prerequisites).FirstOrDefault(c => c.Id == id);

    /// <inheritdoc />
    public IReadOnlyList<Course> GetAll() =>
        _context.Courses.Include(c => c.Prerequisites).OrderBy(c => c.Name).ToList();

    /// <inheritdoc />
    public bool NameExists(string name) => _context.Courses.Any(c => c.Name == name);

    /// <inheritdoc />
    public bool HasEnrollments(int courseId) => _context.Enrollments.Any(e => e.CourseId == courseId);
}
