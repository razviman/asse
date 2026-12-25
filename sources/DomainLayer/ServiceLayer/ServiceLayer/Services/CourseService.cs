using DataAccesLibrary.Interfaces;
using DomainModel.Entities;
using DomainModel.Policies;
using DomainModel.Validators;

namespace ServiceLayer.Services;

/// <summary>Manages courses and their prerequisites.</summary>
public class CourseService : ServiceBase
{
    private readonly ICourseRepository _courses;
    private readonly ISemesterRepository _semesters;
    private readonly IUnitOfWork _unitOfWork;
    private readonly CourseValidator _validator = new();

    /// <summary>Initializes a new instance of the <see cref="CourseService"/> class.</summary>
    /// <param name="courses">The course repository.</param>
    /// <param name="semesters">The semester repository.</param>
    /// <param name="unitOfWork">Saves the changes.</param>
    public CourseService(ICourseRepository courses, ISemesterRepository semesters, IUnitOfWork unitOfWork)
    {
        _courses = courses;
        _semesters = semesters;
        _unitOfWork = unitOfWork;
    }

    /// <summary>Adds a course. Its prerequisites, if any, must already exist.</summary>
    /// <param name="course">The course to add.</param>
    public void AddCourse(Course course)
    {
        Validate(_validator, course);
        EnsureNameIsFree(course.Name);
        RequireCourses(_courses, course.Prerequisites.Select(p => p.RequiredCourseId));

        _courses.Add(course);
        _unitOfWork.SaveChanges();
        Log.Info($"Course {course.Id} was added.");
    }

    /// <summary>Changes the name and description of a course.</summary>
    /// <param name="courseId">The identifier of the course.</param>
    /// <param name="name">The new name.</param>
    /// <param name="description">The new description.</param>
    public void UpdateDetails(int courseId, string name, string description)
    {
        var course = Require(_courses.GetById(courseId), courseId);
        Validate(_validator, new Course { Name = name, Description = description }, CourseValidator.Details);
        if (!string.Equals(name, course.Name, StringComparison.OrdinalIgnoreCase))
        {
            EnsureNameIsFree(name);
        }

        course.Name = name;
        course.Description = description;
        _unitOfWork.SaveChanges();
        Log.Info($"The details of course {courseId} were changed.");
    }

    /// <summary>Changes the credits and cost of a course. Students who already chose it keep the old cost.</summary>
    /// <param name="courseId">The identifier of the course.</param>
    /// <param name="credits">The new number of credits.</param>
    /// <param name="cost">The new cost.</param>
    /// <param name="minCostPerCredit">The new lowest cost of one credit.</param>
    /// <param name="maxCostPerCredit">The new highest cost of one credit.</param>
    public void UpdateFinancials(
        int courseId, int credits, decimal cost, decimal minCostPerCredit, decimal maxCostPerCredit)
    {
        var course = Require(_courses.GetById(courseId), courseId);
        var candidate = new Course
        {
            Credits = credits,
            Cost = cost,
            MinCostPerCredit = minCostPerCredit,
            MaxCostPerCredit = maxCostPerCredit,
        };
        Validate(_validator, candidate, CourseValidator.Financial);

        if (credits != course.Credits)
        {
            EnsureCreditsCanChange(course, credits);
        }

        course.Credits = credits;
        course.Cost = cost;
        course.MinCostPerCredit = minCostPerCredit;
        course.MaxCostPerCredit = maxCostPerCredit;
        _unitOfWork.SaveChanges();
        Log.Info($"The credits and cost of course {courseId} were changed.");
    }

    /// <summary>Makes a course depend on another one.</summary>
    /// <param name="courseId">The course that gets the condition.</param>
    /// <param name="requiredCourseId">The course that must be passed first.</param>
    /// <param name="minimumGrade">The lowest grade accepted for the required course.</param>
    public void AddPrerequisite(int courseId, int requiredCourseId, int minimumGrade)
    {
        var prerequisite = new CoursePrerequisite
        {
            CourseId = courseId,
            RequiredCourseId = requiredCourseId,
            MinimumGrade = minimumGrade,
        };
        Validate(new CoursePrerequisiteValidator(), prerequisite);

        var course = Require(_courses.GetById(courseId), courseId);
        Require(_courses.GetById(requiredCourseId), requiredCourseId);
        if (course.Requires(requiredCourseId))
        {
            throw Reject($"Course {requiredCourseId} is already a prerequisite of course {courseId}.");
        }

        if (PrerequisitePolicy.CreatesCycle(_courses.GetAll(), courseId, requiredCourseId))
        {
            throw Reject($"Course {requiredCourseId} depends on course {courseId}, so the dependency is circular.");
        }

        // The check uses a copy, so that a rejected prerequisite never reaches the tracked course.
        var candidate = new Course { Id = courseId, Name = course.Name, Prerequisites = { prerequisite } };
        var offer = _semesters.GetAll().ToDictionary(
            s => s.Number,
            s => (IReadOnlyCollection<int>)s.Courses.Select(c => c.Id).ToList());
        var problems = PrerequisitePolicy.FindOrderProblems([candidate], offer);
        if (problems.Count > 0)
        {
            throw Reject(string.Join(" ", problems));
        }

        course.Prerequisites.Add(prerequisite);
        _unitOfWork.SaveChanges();
        Log.Info($"Course {requiredCourseId} is now a prerequisite of course {courseId}.");
    }

    /// <summary>Finds a course.</summary>
    /// <param name="courseId">The identifier of the course.</param>
    /// <returns>The course.</returns>
    public Course GetCourse(int courseId) => Require(_courses.GetById(courseId), courseId);

    /// <summary>Gets all courses.</summary>
    /// <returns>The courses.</returns>
    public IReadOnlyList<Course> GetCourses() => _courses.GetAll();

    private void EnsureNameIsFree(string name)
    {
        if (_courses.NameExists(name))
        {
            throw Reject($"A course named '{name}' already exists.");
        }
    }

    private void EnsureCreditsCanChange(Course course, int credits)
    {
        if (_courses.HasEnrollments(course.Id))
        {
            throw Reject("The credits cannot change after the course was chosen by students.");
        }

        var affected = _semesters.GetAll().FirstOrDefault(s =>
            s.Offers(course.Id) && s.OfferedCredits - course.Credits + credits < s.MinimumCredits);
        if (affected is not null)
        {
            throw Reject($"Semester {affected.Number} would no longer offer enough credits.");
        }
    }
}
