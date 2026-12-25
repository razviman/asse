using DomainModel.Entities;
using DomainModel.Validators;
using FluentValidation.TestHelper;

namespace TestDomainModel;

[TestFixture]
public class CoursePrerequisiteValidatorTests
{
    private readonly CoursePrerequisiteValidator _validator = new();

    [Test]
    public void DefaultMinimumGrade_IsThePassingGrade() =>
        Assert.That(new CoursePrerequisite().MinimumGrade, Is.EqualTo(5));

    [Test]
    public void ValidPrerequisite_IsAccepted() => Check(2, 7).ShouldNotHaveAnyValidationErrors();

    [Test]
    public void CourseRequiringItself_IsRejected() =>
        Check(1, 5).ShouldHaveValidationErrorFor(p => p.RequiredCourseId);

    [Test]
    public void MissingRequiredCourse_IsRejected() =>
        Check(0, 5).ShouldHaveValidationErrorFor(p => p.RequiredCourseId);

    [Test]
    public void FailingMinimumGrade_IsRejected() =>
        Check(2, 4).ShouldHaveValidationErrorFor(p => p.MinimumGrade);

    [Test]
    public void HighestMinimumGrade_IsAccepted() => Check(2, 10).ShouldNotHaveAnyValidationErrors();

    [Test]
    public void MinimumGradeAboveTen_IsRejected() =>
        Check(2, 11).ShouldHaveValidationErrorFor(p => p.MinimumGrade);

    private TestValidationResult<CoursePrerequisite> Check(int requiredId, int grade) =>
        _validator.TestValidate(new CoursePrerequisite
        {
            CourseId = 1,
            RequiredCourseId = requiredId,
            MinimumGrade = grade,
        });
}
