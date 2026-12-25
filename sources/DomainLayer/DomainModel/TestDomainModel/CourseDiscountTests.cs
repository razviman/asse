using DomainModel.Entities;
using DomainModel.Policies;
using DomainModel.Validators;
using FluentValidation.TestHelper;

namespace TestDomainModel;

[TestFixture]
public class CourseDiscountTests
{
    private readonly CourseDiscountValidator _validator = new();

    [Test]
    public void ValidDiscount_HasNoErrors() =>
        _validator.TestValidate(Discount(10m, 1, 2)).ShouldNotHaveAnyValidationErrors();

    [Test]
    public void EmptyName_IsRejected()
    {
        var discount = Discount(10m, 1, 2);
        discount.Name = string.Empty;
        _validator.TestValidate(discount).ShouldHaveValidationErrorFor(d => d.Name);
    }

    [Test]
    public void ZeroPercentage_IsRejected() =>
        _validator.TestValidate(Discount(0m, 1, 2)).ShouldHaveValidationErrorFor(d => d.Percentage);

    [Test]
    public void FullDiscount_IsAccepted() =>
        _validator.TestValidate(Discount(100m, 1, 2)).ShouldNotHaveAnyValidationErrors();

    [Test]
    public void PercentageAboveOneHundred_IsRejected() =>
        _validator.TestValidate(Discount(100.5m, 1, 2)).ShouldHaveValidationErrorFor(d => d.Percentage);

    [Test]
    public void SingleCourse_IsRejected() =>
        _validator.TestValidate(Discount(10m, 1)).ShouldHaveValidationErrorFor(d => d.Courses);

    [Test]
    public void RepeatedCourse_IsRejected() =>
        _validator.TestValidate(Discount(10m, 1, 1)).ShouldHaveValidationErrorFor(d => d.Courses);

    [Test]
    public void NullCourses_AreRejected() =>
        _validator.TestValidate(new CourseDiscount { Name = "Pack", Percentage = 10m, Courses = null! })
            .ShouldHaveValidationErrorFor(d => d.Courses);

    [Test]
    public void AppliesTo_WholeCombination_ReturnsTrue() =>
        Assert.That(Discount(10m, 1, 2).AppliesTo([1, 2, 3]), Is.True);

    [Test]
    public void AppliesTo_PartOfTheCombination_ReturnsFalse() =>
        Assert.That(Discount(10m, 1, 2).AppliesTo([1, 3]), Is.False);

    [Test]
    public void AppliesTo_EmptyCombination_ReturnsFalse() =>
        Assert.That(Discount(10m).AppliesTo([1]), Is.False);

    [Test]
    public void BestDiscounts_CoverEveryCourseOfTheCombination()
    {
        var best = DiscountPolicy.FindBestDiscounts([Discount(10m, 1, 2)], [1, 2, 3]);
        Assert.That(best, Is.EquivalentTo(new Dictionary<int, decimal> { [1] = 10m, [2] = 10m }));
    }

    [Test]
    public void BestDiscounts_KeepOnlyTheLargestForASharedCourse()
    {
        var best = DiscountPolicy.FindBestDiscounts([Discount(10m, 1, 2), Discount(20m, 2, 3)], [1, 2, 3]);
        Assert.That(best, Is.EquivalentTo(new Dictionary<int, decimal> { [1] = 10m, [2] = 20m, [3] = 20m }));
    }

    [Test]
    public void BestDiscounts_IgnoreIncompleteCombinations() =>
        Assert.That(DiscountPolicy.FindBestDiscounts([Discount(10m, 1, 2)], [1]), Is.Empty);

    [Test]
    public void BestDiscounts_RejectNullDiscounts() =>
        Assert.Throws<ArgumentNullException>(() => DiscountPolicy.FindBestDiscounts(null!, [1]));

    private static CourseDiscount Discount(decimal percentage, params int[] courseIds) => new()
    {
        Name = "Pack",
        Percentage = percentage,
        Courses = courseIds.Select(id => TestData.Course(id)).ToList(),
    };
}
