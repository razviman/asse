using DomainModel;
using DomainModel.Entities;
using DomainModel.Exceptions;
using FluentValidation;
using ServiceLayer.Services;

namespace TestServiceLayer;

[TestFixture]
public class ExamServiceTests : ServiceTestBase
{
    private ExamService _service = null!;
    private Student _student = null!;
    private Course _course = null!;
    private Semester _semester = null!;

    [SetUp]
    public void SetUp()
    {
        _service = new ExamService(Students.Object, UnitOfWork.Object, Settings, Clock.Object);
        _course = AddCourse(1);
        _semester = AddSemester(1, 0, _course);
        _student = AddStudent();
    }

    [Test]
    public void Constructor_NullSettings_AreRejected() =>
        Assert.Throws<ArgumentNullException>(
            () => new ExamService(Students.Object, UnitOfWork.Object, null!, Clock.Object));

    [Test]
    public void Constructor_InvalidSettings_AreRejected() =>
        Assert.Throws<ValidationException>(() => new ExamService(
            Students.Object, UnitOfWork.Object, new AcademicSettings { Currency = "lei" }, Clock.Object));

    [Test]
    public void RecordGrade_ValidGrade_IsSavedWithItsDate()
    {
        var enrollment = Choose(_student, _course, _semester);
        _service.RecordGrade(1, 1, 8, Today);
        Assert.Multiple(() =>
        {
            Assert.That(enrollment.Exams.Single().Grade, Is.EqualTo(8));
            Assert.That(enrollment.Exams.Single().Date, Is.EqualTo(Today));
        });
        VerifySaved();
    }

    [Test]
    public void RecordGrade_GradeZero_IsRejected()
    {
        Choose(_student, _course, _semester);
        Assert.Throws<ValidationException>(() => _service.RecordGrade(1, 1, 0, Today));
        VerifyNotSaved();
    }

    [Test]
    public void RecordGrade_GradeEleven_IsRejected()
    {
        Choose(_student, _course, _semester);
        Assert.Throws<ValidationException>(() => _service.RecordGrade(1, 1, 11, Today));
    }

    [Test]
    public void RecordGrade_FutureDate_IsRejected()
    {
        Choose(_student, _course, _semester);
        Assert.Throws<BusinessRuleException>(() => _service.RecordGrade(1, 1, 5, Today.AddDays(1)));
    }

    [Test]
    public void RecordGrade_UnknownStudent_IsRejected() =>
        Assert.Throws<EntityNotFoundException>(() => _service.RecordGrade(9, 1, 5, Today));

    [Test]
    public void RecordGrade_CourseNotChosen_IsRejected() =>
        Assert.Throws<BusinessRuleException>(() => _service.RecordGrade(1, 1, 5, Today));

    [Test]
    public void RecordGrade_CourseAlreadyPassed_IsRejected()
    {
        Choose(_student, _course, _semester, 5);
        Assert.Throws<BusinessRuleException>(() => _service.RecordGrade(1, 1, 10, Today));
        VerifyNotSaved();
    }

    [Test]
    public void RecordGrade_AfterAllAttempts_IsRejected()
    {
        Choose(_student, _course, _semester, 4, 3, 2);
        Assert.Throws<BusinessRuleException>(() => _service.RecordGrade(1, 1, 10, Today));
    }

    [Test]
    public void RecordGrade_LastAttemptFailed_RefundsHalf()
    {
        Choose(_student, _course, _semester, 4, 3);
        _service.RecordGrade(1, 1, 2, Today);
        Assert.That(_student.NetCost(Today), Is.EqualTo(250m));
    }

    [Test]
    public void RecordGrade_SecondExamOnTheSameDay_IsRejected()
    {
        var other = AddCourse(2);
        Choose(_student, _course, _semester);
        var second = Choose(_student, other, _semester);
        _service.RecordGrade(1, 1, 5, Today);
        Assert.Throws<BusinessRuleException>(() => _service.RecordGrade(1, 2, 5, Today));
        Assert.That(second.Exams, Is.Empty);
    }

    [Test]
    public void RecordGrade_ExamsOnDifferentDays_AreAccepted()
    {
        var other = AddCourse(2);
        Choose(_student, _course, _semester);
        var second = Choose(_student, other, _semester);
        _service.RecordGrade(1, 1, 5, Today.AddDays(-1));
        _service.RecordGrade(1, 2, 5, Today);
        Assert.That(second.IsPassed, Is.True);
    }

    [Test]
    public void RecordGrade_PrerequisiteNotPassed_IsRejected()
    {
        var dependent = AddCourse(2);
        Require(dependent, 1);
        Choose(_student, _course, _semester, 4);
        Choose(_student, dependent, AddSemester(2, 0, dependent));
        Assert.Throws<BusinessRuleException>(() => _service.RecordGrade(1, 2, 9, Today));
    }

    [Test]
    public void RecordGrade_PrerequisitePassed_IsAccepted()
    {
        var dependent = AddCourse(2);
        Require(dependent, 1);
        Choose(_student, _course, _semester, 9);
        Choose(_student, dependent, AddSemester(2, 0, dependent));
        _service.RecordGrade(1, 2, 9, Today);
        VerifySaved();
    }

    [Test]
    public void GetGrades_ReturnsAllGradesInChronologicalOrder()
    {
        var other = AddCourse(2);
        Choose(_student, other, _semester, 6);
        Choose(_student, _course, _semester, 4, 7);
        var grades = _service.GetGrades(1);
        Assert.Multiple(() =>
        {
            Assert.That(grades.Select(g => g.Grade), Is.EqualTo(new[] { 4, 7, 6 }));
            Assert.That(grades[0].CourseName, Is.EqualTo("Course 1"));
            Assert.That(grades[0].CourseId, Is.EqualTo(1));
            Assert.That(grades, Is.Ordered.By("Date"));
        });
    }

    [Test]
    public void GetGrades_UnknownStudent_IsRejected() =>
        Assert.Throws<EntityNotFoundException>(() => _service.GetGrades(9));
}
