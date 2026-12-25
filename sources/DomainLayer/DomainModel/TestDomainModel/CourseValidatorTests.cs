using DomainModel.Entities;
using DomainModel.Validators;
using FluentValidation;
using FluentValidation.TestHelper;

namespace TestDomainModel;

[TestFixture]
public class CourseValidatorTests
{
    private readonly CourseValidator _validator = new();
    private Course _course = null!;

    [SetUp]
    public void SetUp() => _course = TestData.Course();

    [Test]
    public void ValidCourse_HasNoErrors() => Check().ShouldNotHaveAnyValidationErrors();

    [Test]
    public void NullName_IsRejected()
    {
        _course.Name = null!;
        Check().ShouldHaveValidationErrorFor(c => c.Name);
    }

    [Test]
    public void EmptyName_IsRejected()
    {
        _course.Name = string.Empty;
        Check().ShouldHaveValidationErrorFor(c => c.Name);
    }

    [Test]
    public void BlankName_IsRejected()
    {
        _course.Name = "    ";
        Check().ShouldHaveValidationErrorFor(c => c.Name);
    }

    [Test]
    public void NameBelowMinimumLength_IsRejected()
    {
        _course.Name = "A";
        Check().ShouldHaveValidationErrorFor(c => c.Name);
    }

    [Test]
    public void NameOfMinimumLength_IsAccepted()
    {
        _course.Name = "AI";
        Check().ShouldNotHaveValidationErrorFor(c => c.Name);
    }

    [Test]
    public void NameOfMaximumLength_IsAccepted()
    {
        _course.Name = new string('a', CourseValidator.MaxNameLength);
        Check().ShouldNotHaveValidationErrorFor(c => c.Name);
    }

    [Test]
    public void NameAboveMaximumLength_IsRejected()
    {
        _course.Name = new string('a', CourseValidator.MaxNameLength + 1);
        Check().ShouldHaveValidationErrorFor(c => c.Name);
    }

    [Test]
    public void EmptyDescription_IsRejected()
    {
        _course.Description = string.Empty;
        Check().ShouldHaveValidationErrorFor(c => c.Description);
    }

    [Test]
    public void ShortDescription_IsRejected()
    {
        _course.Description = "abcd";
        Check().ShouldHaveValidationErrorFor(c => c.Description);
    }

    [Test]
    public void LongDescription_IsRejected()
    {
        _course.Description = new string('a', CourseValidator.MaxDescriptionLength + 1);
        Check().ShouldHaveValidationErrorFor(c => c.Description);
    }

    [Test]
    public void ZeroCredits_IsRejected()
    {
        _course.Credits = 0;
        Check().ShouldHaveValidationErrorFor(c => c.Credits);
    }

    [Test]
    public void NegativeCredits_IsRejected()
    {
        _course.Credits = -1;
        Check().ShouldHaveValidationErrorFor(c => c.Credits);
    }

    [Test]
    public void TooManyCredits_IsRejected()
    {
        _course.Credits = CourseValidator.MaxCredits + 1;
        Check().ShouldHaveValidationErrorFor(c => c.Credits);
    }

    [Test]
    public void NegativeMinimumCostPerCredit_IsRejected()
    {
        _course.MinCostPerCredit = -1m;
        Check().ShouldHaveValidationErrorFor(c => c.MinCostPerCredit);
    }

    [Test]
    public void ZeroMinimumCostPerCredit_IsAccepted()
    {
        _course.MinCostPerCredit = 0m;
        Check().ShouldNotHaveAnyValidationErrors();
    }

    [Test]
    public void ZeroMaximumCostPerCredit_IsRejected()
    {
        _course.MinCostPerCredit = 0m;
        _course.MaxCostPerCredit = 0m;
        Check().ShouldHaveValidationErrorFor(c => c.MaxCostPerCredit);
    }

    [Test]
    public void MaximumCostPerCreditBelowMinimum_IsRejected()
    {
        _course.MaxCostPerCredit = 49m;
        Check().ShouldHaveValidationErrorFor(c => c.MaxCostPerCredit);
    }

    [Test]
    public void MaximumCostPerCreditAboveLimit_IsRejected()
    {
        _course.MaxCostPerCredit = CourseValidator.MaxCostPerCredit + 1m;
        Check().ShouldHaveValidationErrorFor(c => c.MaxCostPerCredit);
    }

    [Test]
    public void CostEqualToLowerLimit_IsAccepted()
    {
        _course.Cost = 250m;
        Check().ShouldNotHaveAnyValidationErrors();
    }

    [Test]
    public void CostBelowLowerLimit_IsRejected()
    {
        _course.Cost = 249.99m;
        Check().ShouldHaveValidationErrorFor(c => c.Cost);
    }

    [Test]
    public void CostEqualToUpperLimit_IsAccepted()
    {
        _course.Cost = 750m;
        Check().ShouldNotHaveAnyValidationErrors();
    }

    [Test]
    public void CostAboveUpperLimit_IsRejected()
    {
        _course.Cost = 750.01m;
        Check().ShouldHaveValidationErrorFor(c => c.Cost);
    }

    [Test]
    public void CostWithThreeDecimals_IsRejected()
    {
        _course.Cost = 500.123m;
        Check().ShouldHaveValidationErrorFor(c => c.Cost);
    }

    [Test]
    public void NullPrerequisites_AreRejected()
    {
        _course.Prerequisites = null!;
        Check().ShouldHaveValidationErrorFor(c => c.Prerequisites);
    }

    [Test]
    public void RepeatedPrerequisite_IsRejected()
    {
        _course.Prerequisites.Add(new CoursePrerequisite { CourseId = 1, RequiredCourseId = 2 });
        _course.Prerequisites.Add(new CoursePrerequisite { CourseId = 1, RequiredCourseId = 2 });
        Check().ShouldHaveValidationErrorFor(c => c.Prerequisites);
    }

    [Test]
    public void InvalidPrerequisite_IsRejected()
    {
        _course.Prerequisites.Add(new CoursePrerequisite { CourseId = 1, RequiredCourseId = 2, MinimumGrade = 11 });
        Check().ShouldHaveValidationErrorFor("Prerequisites[0].MinimumGrade");
    }

    [Test]
    public void DetailsRuleSet_IgnoresCost()
    {
        _course.Cost = -1m;
        var result = _validator.Validate(_course, o => o.IncludeRuleSets(CourseValidator.Details));
        Assert.That(result.IsValid, Is.True);
    }

    [Test]
    public void FinancialRuleSet_IgnoresName()
    {
        _course.Name = string.Empty;
        var result = _validator.Validate(_course, o => o.IncludeRuleSets(CourseValidator.Financial));
        Assert.That(result.IsValid, Is.True);
    }

    private TestValidationResult<Course> Check() => _validator.TestValidate(_course, o => o.IncludeAllRuleSets());
}
