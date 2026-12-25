using DomainModel.Entities;
using DomainModel.Policies;

namespace TestDomainModel;

[TestFixture]
public class PrerequisitePolicyTests
{
    [Test]
    public void IndependentCourses_CreateNoCycle() =>
        Assert.That(PrerequisitePolicy.CreatesCycle([Course(1), Course(2)], 1, 2), Is.False);

    [Test]
    public void CourseRequiringItself_CreatesCycle() =>
        Assert.That(PrerequisitePolicy.CreatesCycle([Course(1)], 1, 1), Is.True);

    [Test]
    public void TwoCoursesRequiringEachOther_CreateCycle() =>
        Assert.That(PrerequisitePolicy.CreatesCycle([Course(1), Course(2, 1)], 1, 2), Is.True);

    [Test]
    public void LongChainBackToTheCourse_CreatesCycle()
    {
        Course[] courses = [Course(1), Course(2, 1), Course(3, 2), Course(4, 3)];
        Assert.That(PrerequisitePolicy.CreatesCycle(courses, 1, 4), Is.True);
    }

    [Test]
    public void SharedPrerequisite_CreatesNoCycle()
    {
        Course[] courses = [Course(1), Course(2, 1), Course(3, 1), Course(4, 2)];
        Assert.That(PrerequisitePolicy.CreatesCycle(courses, 4, 3), Is.False);
    }

    [Test]
    public void ExistingCycleElsewhere_DoesNotLoopForever()
    {
        Course[] courses = [Course(1), Course(2, 3), Course(3, 2)];
        Assert.That(PrerequisitePolicy.CreatesCycle(courses, 1, 2), Is.False);
    }

    [Test]
    public void NullCourses_AreRejected() =>
        Assert.Throws<ArgumentNullException>(() => PrerequisitePolicy.CreatesCycle(null!, 1, 2));

    [Test]
    public void PrerequisiteInAnEarlierSemester_IsAccepted() =>
        Assert.That(FindProblems([Course(1), Course(2, 1)], (1, [1]), (2, [2])), Is.Empty);

    [Test]
    public void PrerequisiteOnlyInTheSameSemester_IsReported() =>
        Assert.That(FindProblems([Course(1), Course(2, 1)], (2, [1, 2])), Has.Count.EqualTo(1));

    [Test]
    public void PrerequisiteOnlyInALaterSemester_IsReported() =>
        Assert.That(FindProblems([Course(1), Course(2, 1)], (2, [2]), (3, [1])), Has.Count.EqualTo(1));

    [Test]
    public void PrerequisiteNeverOffered_IsReported() =>
        Assert.That(FindProblems([Course(1), Course(2, 1)], (2, [2])), Has.Count.EqualTo(1));

    [Test]
    public void CourseWithPrerequisiteInTheFirstSemester_IsReported() =>
        Assert.That(FindProblems([Course(1), Course(2, 1)], (1, [1, 2])), Has.Count.EqualTo(1));

    [Test]
    public void PrerequisiteMissingBeforeOneOfTheSemesters_IsReported() =>
        Assert.That(FindProblems([Course(1), Course(2, 1)], (2, [2, 1]), (3, [2])), Has.Count.EqualTo(1));

    [Test]
    public void CourseNotOfferedYet_IsIgnored() =>
        Assert.That(FindProblems([Course(1), Course(2, 1)], (1, [1])), Is.Empty);

    private static Course Course(int id, params int[] requiredIds)
    {
        var course = TestData.Course(id);
        foreach (var requiredId in requiredIds)
        {
            course.Prerequisites.Add(new CoursePrerequisite { CourseId = id, RequiredCourseId = requiredId });
        }

        return course;
    }

    private static IReadOnlyList<string> FindProblems(Course[] courses, params (int Number, int[] CourseIds)[] offer) =>
        PrerequisitePolicy.FindOrderProblems(
            courses, offer.ToDictionary(s => s.Number, s => (IReadOnlyCollection<int>)s.CourseIds));
}
