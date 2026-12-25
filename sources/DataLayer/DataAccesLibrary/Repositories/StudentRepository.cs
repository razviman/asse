using DataAccesLibrary.Interfaces;
using DomainModel.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccesLibrary.Repositories;

/// <summary>Reads and writes students through the data mapper.</summary>
public class StudentRepository : IStudentRepository
{
    private readonly EducationalSystemContext _context;

    /// <summary>Initializes a new instance of the <see cref="StudentRepository"/> class.</summary>
    /// <param name="context">The data mapper context.</param>
    public StudentRepository(EducationalSystemContext context) => _context = context;

    private IQueryable<Student> CompleteStudents => _context.Students
        .Include(s => s.PhoneNumbers)
        .Include(s => s.EmailAddresses)
        .Include(s => s.Enrollments).ThenInclude(e => e.Course).ThenInclude(c => c.Prerequisites)
        .Include(s => s.Enrollments).ThenInclude(e => e.Semester)
        .Include(s => s.Enrollments).ThenInclude(e => e.Exams)
        .Include(s => s.Enrollments).ThenInclude(e => e.Payments)
        .AsSplitQuery();

    /// <inheritdoc />
    public void Add(Student student) => _context.Students.Add(student);

    /// <inheritdoc />
    public Student? GetById(int id) => CompleteStudents.FirstOrDefault(s => s.Id == id);

    /// <inheritdoc />
    public IReadOnlyList<Student> GetAll() =>
        CompleteStudents.OrderBy(s => s.LastName).ThenBy(s => s.FirstName).ThenBy(s => s.Id).ToList();

    /// <inheritdoc />
    public bool CnpExists(string cnp) => _context.Students.Any(s => s.Cnp == cnp);

    /// <inheritdoc />
    public bool RegistrationNumberExists(string registrationNumber) =>
        _context.Students.Any(s => s.RegistrationNumber == registrationNumber);
}
