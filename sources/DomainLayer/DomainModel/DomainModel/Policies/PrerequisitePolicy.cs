using DomainModel.Entities;

namespace DomainModel.Policies;

/// <summary>Rules about the prerequisites of all courses taken together.</summary>
public static class PrerequisitePolicy
{
    /// <summary>Checks whether a new prerequisite would create a circular dependency.</summary>
    /// <param name="courses">All existing courses with their prerequisites.</param>
    /// <param name="courseId">The course that would get the prerequisite.</param>
    /// <param name="requiredCourseId">The course that would become the prerequisite.</param>
    /// <returns><c>true</c> if the course already is, directly or not, required by its new prerequisite.</returns>
    public static bool CreatesCycle(IEnumerable<Course> courses, int courseId, int requiredCourseId)
    {
        ArgumentNullException.ThrowIfNull(courses);
        var requiredByCourse = courses.ToDictionary(
            c => c.Id,
            c => c.Prerequisites.Select(p => p.RequiredCourseId).ToList());

        var visited = new HashSet<int>();
        var pending = new Stack<int>();
        pending.Push(requiredCourseId);
        while (pending.Count > 0)
        {
            var current = pending.Pop();
            if (current == courseId)
            {
                return true;
            }

            if (visited.Add(current) && requiredByCourse.TryGetValue(current, out var next))
            {
                next.ForEach(pending.Push);
            }
        }

        return false;
    }

    /// <summary>
    /// Finds prerequisites that cannot be passed in time, because the required course is not offered in a
    /// semester before the first one that offers the dependent course.
    /// </summary>
    /// <param name="courses">All existing courses with their prerequisites.</param>
    /// <param name="offeredCourses">The identifiers of the courses offered in each semester number.</param>
    /// <returns>A description of each problem. Courses not offered yet are ignored.</returns>
    public static IReadOnlyList<string> FindOrderProblems(
        IEnumerable<Course> courses,
        IReadOnlyDictionary<int, IReadOnlyCollection<int>> offeredCourses)
    {
        ArgumentNullException.ThrowIfNull(courses);
        ArgumentNullException.ThrowIfNull(offeredCourses);

        var firstSemester = offeredCourses
            .SelectMany(s => s.Value.Select(courseId => (CourseId: courseId, Number: s.Key)))
            .GroupBy(x => x.CourseId)
            .ToDictionary(g => g.Key, g => g.Min(x => x.Number));

        var problems = new List<string>();
        foreach (var course in courses)
        {
            if (!firstSemester.TryGetValue(course.Id, out var courseSemester))
            {
                continue;
            }

            foreach (var requiredId in course.Prerequisites.Select(p => p.RequiredCourseId))
            {
                if (!firstSemester.TryGetValue(requiredId, out var requiredSemester)
                    || requiredSemester >= courseSemester)
                {
                    problems.Add(
                        $"The course '{course.Name}' is offered in semester {courseSemester}, but its prerequisite "
                        + $"{requiredId} is not offered in an earlier semester.");
                }
            }
        }

        return problems;
    }
}
