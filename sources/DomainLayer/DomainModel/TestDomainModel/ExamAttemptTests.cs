using DomainModel.Entities;
using DomainModel.Validators;
using FluentValidation.TestHelper;

namespace TestDomainModel;

[TestFixture]
public class ExamAttemptTests
{
    private readonly ExamAttemptValidator _validator = new();

    [Test]
    public void GradeZero_IsRejected() =>
        _validator.TestValidate(TestData.Exam(0, 0)).ShouldHaveValidationErrorFor(e => e.Grade);

    [Test]
    public void GradeOne_IsAccepted() =>
        _validator.TestValidate(TestData.Exam(1, 0)).ShouldNotHaveAnyValidationErrors();

    [Test]
    public void GradeTen_IsAccepted() =>
        _validator.TestValidate(TestData.Exam(10, 0)).ShouldNotHaveAnyValidationErrors();

    [Test]
    public void GradeEleven_IsRejected() =>
        _validator.TestValidate(TestData.Exam(11, 0)).ShouldHaveValidationErrorFor(e => e.Grade);

    [Test]
    public void MissingDate_IsRejected() =>
        _validator.TestValidate(new ExamAttempt { Grade = 5 }).ShouldHaveValidationErrorFor(e => e.Date);

    [Test]
    public void GradeFour_DoesNotPass() => Assert.That(TestData.Exam(4, 0).IsPassing, Is.False);

    [Test]
    public void GradeFive_Passes() => Assert.That(TestData.Exam(5, 0).IsPassing, Is.True);
}
