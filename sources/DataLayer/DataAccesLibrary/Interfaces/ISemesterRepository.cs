using DomainModel.Entities;

namespace DataAccesLibrary.Interfaces;

/// <summary>Gives access to semesters.</summary>
public interface ISemesterRepository
{
    /// <summary>Adds a semester.</summary>
    /// <param name="semester">The semester to add.</param>
    void Add(Semester semester);

    /// <summary>Finds a semester, with its courses and their prerequisites.</summary>
    /// <param name="number">The number of the semester.</param>
    /// <returns>The semester, or <c>null</c> if it does not exist.</returns>
    Semester? GetByNumber(int number);

    /// <summary>Gets all semesters in order, with their courses.</summary>
    /// <returns>The semesters.</returns>
    IReadOnlyList<Semester> GetAll();

    /// <summary>Gets the courses that were chosen by at least one student in a semester.</summary>
    /// <param name="semesterId">The identifier of the semester.</param>
    /// <returns>The identifiers of the courses.</returns>
    IReadOnlyCollection<int> GetChosenCourseIds(int semesterId);
}
