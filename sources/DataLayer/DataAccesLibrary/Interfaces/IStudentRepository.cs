using DomainModel.Entities;

namespace DataAccesLibrary.Interfaces;

/// <summary>Gives access to students.</summary>
public interface IStudentRepository
{
    /// <summary>Adds a student.</summary>
    /// <param name="student">The student to add.</param>
    void Add(Student student);

    /// <summary>Finds a student, with contact data, chosen courses, exams and payments.</summary>
    /// <param name="id">The identifier of the student.</param>
    /// <returns>The student, or <c>null</c> if the student does not exist.</returns>
    Student? GetById(int id);

    /// <summary>Gets all students, with chosen courses, exams and payments.</summary>
    /// <returns>The students.</returns>
    IReadOnlyList<Student> GetAll();

    /// <summary>Checks whether a personal numeric code is already registered.</summary>
    /// <param name="cnp">The code to look for.</param>
    /// <returns><c>true</c> if the code is used.</returns>
    bool CnpExists(string cnp);

    /// <summary>Checks whether a registration number is already used.</summary>
    /// <param name="registrationNumber">The number to look for.</param>
    /// <returns><c>true</c> if the number is used.</returns>
    bool RegistrationNumberExists(string registrationNumber);
}
