using DomainModel.Entities;
using DomainModel.Exceptions;
using FluentValidation;
using Moq;
using ServiceLayer.Services;

namespace TestServiceLayer;

[TestFixture]
public class SemesterServiceTests : ServiceTestBase
{
    private SemesterService _service = null!;

    [SetUp]
    public void SetUp() => _service = new SemesterService(Semesters.Object, Courses.Object, UnitOfWork.Object);

    [Test]
    public void AddSemester_FirstSemester_IsSaved()
    {
        AddCourse(1);
        var semester = _service.AddSemester(1, 5, [1]);
        Semesters.Verify(r => r.Add(semester), Times.Once);
        VerifySaved();
    }

    [Test]
    public void AddSemester_CourseAlsoOfferedEarlier_IsAccepted()
    {
        AddSemester(1, 5, AddCourse(1));
        Assert.That(_service.AddSemester(2, 5, [1]).Offers(1), Is.True);
    }

    [Test]
    public void AddSemester_SkippedNumber_IsRejected()
    {
        AddCourse(1);
        Assert.Throws<BusinessRuleException>(() => _service.AddSemester(2, 5, [1]));
        VerifyNotSaved();
    }

    [Test]
    public void AddSemester_ExistingNumber_IsRejected()
    {
        AddSemester(1, 5, AddCourse(1));
        Assert.Throws<BusinessRuleException>(() => _service.AddSemester(1, 5, [1]));
    }

    [Test]
    public void AddSemester_TooFewOfferedCredits_IsRejected()
    {
        AddCourse(1);
        Assert.Throws<ValidationException>(() => _service.AddSemester(1, 6, [1]));
    }

    [Test]
    public void AddSemester_NegativeMinimumCredits_IsRejected()
    {
        AddCourse(1);
        Assert.Throws<ValidationException>(() => _service.AddSemester(1, -1, [1]));
    }

    [Test]
    public void AddSemester_NoCourses_IsRejected() =>
        Assert.Throws<ValidationException>(() => _service.AddSemester(1, 0, []));

    [Test]
    public void AddSemester_NullCourses_IsRejected() =>
        Assert.Throws<ArgumentNullException>(() => _service.AddSemester(1, 0, null!));

    [Test]
    public void AddSemester_UnknownCourse_IsRejected() =>
        Assert.Throws<EntityNotFoundException>(() => _service.AddSemester(1, 0, [9]));

    [Test]
    public void AddSemester_RepeatedCourse_IsRejected()
    {
        AddCourse(1);
        Assert.Throws<BusinessRuleException>(() => _service.AddSemester(1, 0, [1, 1]));
    }

    [Test]
    public void AddSemester_FirstSemesterWithPrerequisites_IsRejected()
    {
        AddCourse(1);
        Require(AddCourse(2), 1);
        Assert.Throws<BusinessRuleException>(() => _service.AddSemester(1, 0, [1, 2]));
        VerifyNotSaved();
    }

    [Test]
    public void AddSemester_PrerequisiteOfferedEarlier_IsAccepted()
    {
        AddSemester(1, 0, AddCourse(1));
        Require(AddCourse(2), 1);
        _service.AddSemester(2, 0, [2]);
        VerifySaved();
    }

    [Test]
    public void UpdateSemester_ValidData_IsSaved()
    {
        var semester = AddSemester(1, 5, AddCourse(1));
        AddCourse(2);
        _service.UpdateSemester(1, 10, [1, 2]);
        Assert.Multiple(() =>
        {
            Assert.That(semester.MinimumCredits, Is.EqualTo(10));
            Assert.That(semester.Courses.Select(c => c.Id), Is.EqualTo(new[] { 1, 2 }));
        });
        VerifySaved();
    }

    [Test]
    public void UpdateSemester_UnknownSemester_IsRejected() =>
        Assert.Throws<EntityNotFoundException>(() => _service.UpdateSemester(1, 0, []));

    [Test]
    public void UpdateSemester_TooFewOfferedCredits_LeavesTheSemesterUnchanged()
    {
        var semester = AddSemester(1, 5, AddCourse(1));
        Assert.Throws<ValidationException>(() => _service.UpdateSemester(1, 6, [1]));
        Assert.That(semester.MinimumCredits, Is.EqualTo(5));
    }

    [Test]
    public void UpdateSemester_RemovingAChosenCourse_IsRejected()
    {
        var semester = AddSemester(1, 0, AddCourse(1), AddCourse(2));
        Semesters.Setup(r => r.GetChosenCourseIds(1)).Returns([1]);
        Assert.Throws<BusinessRuleException>(() => _service.UpdateSemester(1, 0, [2]));
        Assert.That(semester.Offers(1), Is.True);
    }

    [Test]
    public void UpdateSemester_RemovingACourseNeededLater_IsRejected()
    {
        AddSemester(1, 0, AddCourse(1), AddCourse(2));
        var dependent = AddCourse(3);
        Require(dependent, 1);
        AddSemester(2, 0, dependent);
        Assert.Throws<BusinessRuleException>(() => _service.UpdateSemester(1, 0, [2]));
        VerifyNotSaved();
    }

    [Test]
    public void GetSemester_ExistingSemester_IsReturned()
    {
        var semester = AddSemester(1, 0, AddCourse(1));
        Assert.That(_service.GetSemester(1), Is.SameAs(semester));
    }

    [Test]
    public void GetSemester_UnknownSemester_IsRejected() =>
        Assert.Throws<EntityNotFoundException>(() => _service.GetSemester(1));

    [Test]
    public void GetSemesters_ReturnsAllSemesters()
    {
        AddSemester(1, 0, AddCourse(1));
        Assert.That(_service.GetSemesters(), Has.Count.EqualTo(1));
    }
}
