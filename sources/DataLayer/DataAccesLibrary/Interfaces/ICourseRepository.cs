using DomainModel.Entities;

namespace DataAccesLibrary.Interfaces;

/// <summary>Gives access to courses.</summary>
public interface ICourseRepository
{
    /// <summary>Adds a course.</summary>
    /// <param name="course">The course to add.</param>
    void Add(Course course);

    /// <summary>Finds a course, with its prerequisites.</summary>
    /// <param name="id">The identifier of the course.</param>
    /// <returns>The course, or <c>null</c> if it does not exist.</returns>
    Course? GetById(int id);

    /// <summary>Gets all courses, with their prerequisites.</summary>
    /// <returns>The courses.</returns>
    IReadOnlyList<Course> GetAll();

    /// <summary>Checks whether a course has a given name.</summary>
    /// <param name="name">The name to look for.</param>
    /// <returns><c>true</c> if the name is used.</returns>
    bool NameExists(string name);

    /// <summary>Checks whether any student chose a course.</summary>
    /// <param name="courseId">The identifier of the course.</param>
    /// <returns><c>true</c> if the course was chosen at least once.</returns>
    bool HasEnrollments(int courseId);
}
