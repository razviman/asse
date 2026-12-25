using DomainModel.Entities;
using DomainModel.Exceptions;
using FluentValidation;
using Moq;
using ServiceLayer.Services;

namespace TestServiceLayer;

[TestFixture]
public class CourseServiceTests : ServiceTestBase
{
    private CourseService _service = null!;

    [SetUp]
    public void SetUp() => _service = new CourseService(Courses.Object, Semesters.Object, UnitOfWork.Object);

    [Test]
    public void AddCourse_ValidCourse_IsSaved()
    {
        var course = NewCourse();
        _service.AddCourse(course);
        Courses.Verify(r => r.Add(course), Times.Once);
        VerifySaved();
    }

    [Test]
    public void AddCourse_Null_IsRejected() =>
        Assert.Throws<ArgumentNullException>(() => _service.AddCourse(null!));

    [Test]
    public void AddCourse_CostOutsideTheInterval_IsNotSaved()
    {
        var course = NewCourse(cost: 10m);
        Assert.Throws<ValidationException>(() => _service.AddCourse(course));
        Courses.Verify(r => r.Add(It.IsAny<Course>()), Times.Never);
        VerifyNotSaved();
    }

    [Test]
    public void AddCourse_EmptyName_IsRejected()
    {
        var course = NewCourse();
        course.Name = string.Empty;
        Assert.Throws<ValidationException>(() => _service.AddCourse(course));
    }

    [Test]
    public void AddCourse_DuplicateName_IsRejected()
    {
        Courses.Setup(r => r.NameExists("Course 0")).Returns(true);
        Assert.Throws<BusinessRuleException>(() => _service.AddCourse(NewCourse()));
        VerifyNotSaved();
    }

    [Test]
    public void AddCourse_ExistingPrerequisite_IsSaved()
    {
        AddCourse(1);
        var course = NewCourse();
        Require(course, 1);
        _service.AddCourse(course);
        VerifySaved();
    }

    [Test]
    public void AddCourse_UnknownPrerequisite_IsRejected()
    {
        var course = NewCourse();
        Require(course, 99);
        Assert.Throws<EntityNotFoundException>(() => _service.AddCourse(course));
        VerifyNotSaved();
    }

    [Test]
    public void UpdateDetails_ValidData_IsSaved()
    {
        var course = AddCourse(1);
        _service.UpdateDetails(1, "Algorithms", "Sorting and searching");
        Assert.Multiple(() =>
        {
            Assert.That(course.Name, Is.EqualTo("Algorithms"));
            Assert.That(course.Description, Is.EqualTo("Sorting and searching"));
        });
        VerifySaved();
    }

    [Test]
    public void UpdateDetails_SameName_IsNotReportedAsDuplicate()
    {
        AddCourse(1);
        Courses.Setup(r => r.NameExists("Course 1")).Returns(true);
        _service.UpdateDetails(1, "Course 1", "Another description");
        VerifySaved();
    }

    [Test]
    public void UpdateDetails_NameOfAnotherCourse_IsRejected()
    {
        var course = AddCourse(1);
        Courses.Setup(r => r.NameExists("Logic")).Returns(true);
        Assert.Throws<BusinessRuleException>(() => _service.UpdateDetails(1, "Logic", "Another description"));
        Assert.That(course.Name, Is.EqualTo("Course 1"));
    }

    [Test]
    public void UpdateDetails_InvalidName_LeavesTheCourseUnchanged()
    {
        var course = AddCourse(1);
        Assert.Throws<ValidationException>(() => _service.UpdateDetails(1, string.Empty, "Another description"));
        Assert.That(course.Name, Is.EqualTo("Course 1"));
    }

    [Test]
    public void UpdateDetails_UnknownCourse_IsRejected() =>
        Assert.Throws<EntityNotFoundException>(() => _service.UpdateDetails(9, "Logic", "Another description"));

    [Test]
    public void UpdateFinancials_ValidData_IsSaved()
    {
        var course = AddCourse(1);
        _service.UpdateFinancials(1, 6, 660m, 100m, 120m);
        Assert.Multiple(() =>
        {
            Assert.That(course.Credits, Is.EqualTo(6));
            Assert.That(course.Cost, Is.EqualTo(660m));
            Assert.That(course.MinCostPerCredit, Is.EqualTo(100m));
            Assert.That(course.MaxCostPerCredit, Is.EqualTo(120m));
        });
        VerifySaved();
    }

    [Test]
    public void UpdateFinancials_CostOutsideTheInterval_LeavesTheCourseUnchanged()
    {
        var course = AddCourse(1);
        Assert.Throws<ValidationException>(() => _service.UpdateFinancials(1, 5, 1000m, 50m, 150m));
        Assert.That(course.Cost, Is.EqualTo(500m));
        VerifyNotSaved();
    }

    [Test]
    public void UpdateFinancials_CreditsOfAChosenCourse_AreRejected()
    {
        AddCourse(1);
        Courses.Setup(r => r.HasEnrollments(1)).Returns(true);
        Assert.Throws<BusinessRuleException>(() => _service.UpdateFinancials(1, 6, 600m, 50m, 150m));
    }

    [Test]
    public void UpdateFinancials_CostOfAChosenCourse_IsAccepted()
    {
        AddCourse(1);
        Courses.Setup(r => r.HasEnrollments(1)).Returns(true);
        _service.UpdateFinancials(1, 5, 600m, 50m, 150m);
        VerifySaved();
    }

    [Test]
    public void UpdateFinancials_TooFewCreditsLeftInASemester_IsRejected()
    {
        AddSemester(1, 5, AddCourse(1));
        Assert.Throws<BusinessRuleException>(() => _service.UpdateFinancials(1, 4, 400m, 50m, 150m));
    }

    [Test]
    public void UpdateFinancials_UnknownCourse_IsRejected() =>
        Assert.Throws<EntityNotFoundException>(() => _service.UpdateFinancials(9, 5, 500m, 50m, 150m));

    [Test]
    public void AddPrerequisite_EarlierCourse_IsSaved()
    {
        var first = AddCourse(1);
        var second = AddCourse(2);
        AddSemester(1, 0, first);
        AddSemester(2, 0, second);
        _service.AddPrerequisite(2, 1, 7);
        Assert.That(second.Prerequisites.Single().MinimumGrade, Is.EqualTo(7));
        VerifySaved();
    }

    [Test]
    public void AddPrerequisite_CourseOnItself_IsRejected()
    {
        AddCourse(1);
        Assert.Throws<ValidationException>(() => _service.AddPrerequisite(1, 1, 5));
    }

    [Test]
    public void AddPrerequisite_InvalidGrade_IsRejected()
    {
        AddCourse(1);
        AddCourse(2);
        Assert.Throws<ValidationException>(() => _service.AddPrerequisite(2, 1, 4));
    }

    [Test]
    public void AddPrerequisite_UnknownCourse_IsRejected()
    {
        AddCourse(1);
        Assert.Throws<EntityNotFoundException>(() => _service.AddPrerequisite(9, 1, 5));
    }

    [Test]
    public void AddPrerequisite_UnknownRequiredCourse_IsRejected()
    {
        AddCourse(1);
        Assert.Throws<EntityNotFoundException>(() => _service.AddPrerequisite(1, 9, 5));
    }

    [Test]
    public void AddPrerequisite_Twice_IsRejected()
    {
        AddCourse(1);
        Require(AddCourse(2), 1);
        Assert.Throws<BusinessRuleException>(() => _service.AddPrerequisite(2, 1, 5));
    }

    [Test]
    public void AddPrerequisite_DirectCycle_IsRejected()
    {
        var first = AddCourse(1);
        Require(AddCourse(2), 1);
        var exception = Assert.Throws<BusinessRuleException>(() => _service.AddPrerequisite(1, 2, 5));
        Assert.That(exception!.Message, Does.Contain("circular"));
        Assert.That(first.Prerequisites, Is.Empty);
        VerifyNotSaved();
    }

    [Test]
    public void AddPrerequisite_IndirectCycle_IsRejected()
    {
        AddCourse(1);
        Require(AddCourse(2), 1);
        Require(AddCourse(3), 2);
        Assert.Throws<BusinessRuleException>(() => _service.AddPrerequisite(1, 3, 5));
    }

    [Test]
    public void AddPrerequisite_CourseOfTheFirstSemester_IsRejected()
    {
        var first = AddCourse(1);
        var second = AddCourse(2);
        AddSemester(1, 0, first, second);
        Assert.Throws<BusinessRuleException>(() => _service.AddPrerequisite(2, 1, 5));
        Assert.That(second.Prerequisites, Is.Empty);
    }

    [Test]
    public void GetCourse_ExistingCourse_IsReturned()
    {
        var course = AddCourse(1);
        Assert.That(_service.GetCourse(1), Is.SameAs(course));
    }

    [Test]
    public void GetCourse_UnknownCourse_IsRejected() =>
        Assert.Throws<EntityNotFoundException>(() => _service.GetCourse(1));

    [Test]
    public void GetCourses_ReturnsAllCourses()
    {
        AddCourse(1);
        AddCourse(2);
        Assert.That(_service.GetCourses(), Has.Count.EqualTo(2));
    }
}
