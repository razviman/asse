using DomainModel.Entities;

namespace TestDomainModel;

[TestFixture]
public class CourseTests
{
    [Test]
    public void NewCourse_HasNoPrerequisites() => Assert.That(new Course().Prerequisites, Is.Empty);

    [Test]
    public void MinimumCost_IsTheLowestCreditCostTimesCredits() =>
        Assert.That(TestData.Course(credits: 4).MinimumCost, Is.EqualTo(200m));

    [Test]
    public void MaximumCost_IsTheHighestCreditCostTimesCredits() =>
        Assert.That(TestData.Course(credits: 4).MaximumCost, Is.EqualTo(600m));

    [Test]
    public void Requires_ReturnsTrueForADirectPrerequisite()
    {
        var course = TestData.Course();
        course.Prerequisites.Add(new CoursePrerequisite { CourseId = 1, RequiredCourseId = 2 });
        Assert.That(course.Requires(2), Is.True);
    }

    [Test]
    public void Requires_ReturnsFalseForAnotherCourse() => Assert.That(TestData.Course().Requires(2), Is.False);
}
