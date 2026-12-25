using DomainModel.Entities;
using DomainModel.Validators;
using FluentValidation.TestHelper;

namespace TestDomainModel;

[TestFixture]
public class SemesterTests
{
    private readonly SemesterValidator _validator = new();

    [Test]
    public void ValidSemester_HasNoErrors() =>
        _validator.TestValidate(TestData.Semester()).ShouldNotHaveAnyValidationErrors();

    [Test]
    public void NumberZero_IsRejected() =>
        _validator.TestValidate(TestData.Semester(0)).ShouldHaveValidationErrorFor(s => s.Number);

    [Test]
    public void NumberAboveLimit_IsRejected() =>
        _validator.TestValidate(TestData.Semester(SemesterValidator.MaxNumber + 1))
            .ShouldHaveValidationErrorFor(s => s.Number);

    [Test]
    public void NegativeMinimumCredits_AreRejected() =>
        _validator.TestValidate(TestData.Semester(1, -1)).ShouldHaveValidationErrorFor(s => s.MinimumCredits);

    [Test]
    public void ZeroMinimumCredits_AreAccepted() =>
        _validator.TestValidate(TestData.Semester(1, 0)).ShouldNotHaveAnyValidationErrors();

    [Test]
    public void OfferEqualToMinimumCredits_IsAccepted() =>
        _validator.TestValidate(TestData.Semester(1, 5)).ShouldNotHaveAnyValidationErrors();

    [Test]
    public void OfferBelowMinimumCredits_IsRejected() =>
        _validator.TestValidate(TestData.Semester(1, 6)).ShouldHaveValidationErrorFor(s => s.OfferedCredits);

    [Test]
    public void NoCourses_AreRejected()
    {
        var semester = new Semester { Number = 1 };
        _validator.TestValidate(semester).ShouldHaveValidationErrorFor(s => s.Courses);
    }

    [Test]
    public void NullCourses_AreRejected()
    {
        var semester = new Semester { Number = 1, Courses = null! };
        _validator.TestValidate(semester).ShouldHaveValidationErrorFor(s => s.Courses);
    }

    [Test]
    public void RepeatedCourse_IsRejected() =>
        _validator.TestValidate(TestData.Semester(1, 5, TestData.Course(1), TestData.Course(1)))
            .ShouldHaveValidationErrorFor(s => s.Courses);

    [Test]
    public void OfferedCredits_AreTheSumOfCourseCredits()
    {
        var semester = TestData.Semester(1, 5, TestData.Course(1, 5), TestData.Course(2, 7));
        Assert.That(semester.OfferedCredits, Is.EqualTo(12));
    }

    [Test]
    public void Offers_ReturnsTrueForAnOfferedCourse() =>
        Assert.That(TestData.Semester(1, 5, TestData.Course(3)).Offers(3), Is.True);

    [Test]
    public void Offers_ReturnsFalseForAnotherCourse() =>
        Assert.That(TestData.Semester(1, 5, TestData.Course(3)).Offers(4), Is.False);
}
