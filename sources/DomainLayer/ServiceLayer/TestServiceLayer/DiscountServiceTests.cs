using DomainModel.Entities;
using DomainModel.Exceptions;
using FluentValidation;
using Moq;
using ServiceLayer.Services;

namespace TestServiceLayer;

[TestFixture]
public class DiscountServiceTests : ServiceTestBase
{
    private DiscountService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _service = new DiscountService(Discounts.Object, Courses.Object, Semesters.Object, UnitOfWork.Object);
        AddSemester(1, 0, AddCourse(1), AddCourse(2));
        AddSemester(2, 0, AddCourse(3));
    }

    [Test]
    public void AddDiscount_ValidCombination_IsSaved()
    {
        var discount = _service.AddDiscount("Pack", 10m, [1, 2]);
        Discounts.Verify(r => r.Add(discount), Times.Once);
        VerifySaved();
    }

    [Test]
    public void AddDiscount_InvalidPercentage_IsRejected()
    {
        Assert.Throws<ValidationException>(() => _service.AddDiscount("Pack", 0m, [1, 2]));
        VerifyNotSaved();
    }

    [Test]
    public void AddDiscount_SingleCourse_IsRejected() =>
        Assert.Throws<ValidationException>(() => _service.AddDiscount("Pack", 10m, [1]));

    [Test]
    public void AddDiscount_DuplicateName_IsRejected()
    {
        Discounts.Setup(r => r.NameExists("Pack")).Returns(true);
        Assert.Throws<BusinessRuleException>(() => _service.AddDiscount("Pack", 10m, [1, 2]));
    }

    [Test]
    public void AddDiscount_UnknownCourse_IsRejected() =>
        Assert.Throws<EntityNotFoundException>(() => _service.AddDiscount("Pack", 10m, [1, 9]));

    [Test]
    public void AddDiscount_CoursesNeverOfferedTogether_IsRejected() =>
        Assert.Throws<BusinessRuleException>(() => _service.AddDiscount("Pack", 10m, [1, 3]));

    [Test]
    public void GetDiscounts_ReturnsAllDiscounts()
    {
        Discounts.Setup(r => r.GetAll()).Returns([new CourseDiscount()]);
        Assert.That(_service.GetDiscounts(), Has.Count.EqualTo(1));
    }
}
