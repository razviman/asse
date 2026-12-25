using DataAccesLibrary.Interfaces;
using DomainModel.Entities;
using DomainModel.Validators;

namespace ServiceLayer.Services;

/// <summary>Manages students and their promotion between semesters.</summary>
public class StudentService : ServiceBase
{
    private readonly IStudentRepository _students;
    private readonly ISemesterRepository _semesters;
    private readonly IUnitOfWork _unitOfWork;
    private readonly StudentValidator _validator = new();

    /// <summary>Initializes a new instance of the <see cref="StudentService"/> class.</summary>
    /// <param name="students">The student repository.</param>
    /// <param name="semesters">The semester repository.</param>
    /// <param name="unitOfWork">Saves the changes.</param>
    public StudentService(IStudentRepository students, ISemesterRepository semesters, IUnitOfWork unitOfWork)
    {
        _students = students;
        _semesters = semesters;
        _unitOfWork = unitOfWork;
    }

    /// <summary>Registers a new student, who starts in the first semester.</summary>
    /// <param name="student">The student to register.</param>
    public void Register(Student student)
    {
        Validate(_validator, student);
        if (student.CurrentSemester != 1 || student.Enrollments.Count > 0)
        {
            throw Reject("A new student starts in the first semester, without chosen courses.");
        }

        if (_students.CnpExists(student.Cnp))
        {
            throw Reject("A student with the same CNP already exists.");
        }

        if (_students.RegistrationNumberExists(student.RegistrationNumber))
        {
            throw Reject($"The registration number '{student.RegistrationNumber}' is already used.");
        }

        _students.Add(student);
        _unitOfWork.SaveChanges();
        Log.Info($"Student {student.Id} was registered.");
    }

    /// <summary>Replaces the phone numbers and email addresses of a student.</summary>
    /// <param name="studentId">The identifier of the student.</param>
    /// <param name="phoneNumbers">The new phone numbers.</param>
    /// <param name="emailAddresses">The new email addresses.</param>
    public void UpdateContact(int studentId, IEnumerable<string> phoneNumbers, IEnumerable<string> emailAddresses)
    {
        ArgumentNullException.ThrowIfNull(phoneNumbers);
        ArgumentNullException.ThrowIfNull(emailAddresses);

        var student = Require(_students.GetById(studentId), studentId);
        var candidate = new Student
        {
            PhoneNumbers = phoneNumbers.Select(value => new PhoneNumber { Value = value }).ToList(),
            EmailAddresses = emailAddresses.Select(value => new EmailAddress { Value = value }).ToList(),
        };
        Validate(_validator, candidate, StudentValidator.Contact);

        student.PhoneNumbers.Clear();
        student.EmailAddresses.Clear();
        foreach (var phone in candidate.PhoneNumbers)
        {
            student.PhoneNumbers.Add(phone);
        }

        foreach (var email in candidate.EmailAddresses)
        {
            student.EmailAddresses.Add(email);
        }

        _unitOfWork.SaveChanges();
        Log.Info($"The contact data of student {studentId} was changed.");
    }

    /// <summary>Moves a student to the next semester, if enough credits were earned in the current one.</summary>
    /// <param name="studentId">The identifier of the student.</param>
    /// <returns>The number of the new semester.</returns>
    public int Promote(int studentId)
    {
        var student = Require(_students.GetById(studentId), studentId);
        var current = Require(_semesters.GetByNumber(student.CurrentSemester), student.CurrentSemester);
        var earned = student.EarnedCredits(current.Number);
        if (earned < current.MinimumCredits)
        {
            throw Reject(
                $"Student {studentId} earned {earned} of the {current.MinimumCredits} credits "
                + $"required by semester {current.Number}.");
        }

        if (_semesters.GetByNumber(current.Number + 1) is null)
        {
            throw Reject($"There is no semester after semester {current.Number}.");
        }

        student.CurrentSemester = current.Number + 1;
        _unitOfWork.SaveChanges();
        Log.Info($"Student {studentId} was promoted to semester {student.CurrentSemester}.");
        return student.CurrentSemester;
    }

    /// <summary>Finds a student.</summary>
    /// <param name="studentId">The identifier of the student.</param>
    /// <returns>The student.</returns>
    public Student GetStudent(int studentId) => Require(_students.GetById(studentId), studentId);

    /// <summary>Gets all students.</summary>
    /// <returns>The students.</returns>
    public IReadOnlyList<Student> GetStudents() => _students.GetAll();
}
