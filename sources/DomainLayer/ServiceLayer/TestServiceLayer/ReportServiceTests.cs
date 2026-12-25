using DomainModel;
using DomainModel.Entities;
using DomainModel.Exceptions;
using FluentValidation;
using ServiceLayer.Models;
using ServiceLayer.Services;

namespace TestServiceLayer;

[TestFixture]
public class ReportServiceTests : ServiceTestBase
{
    private ReportService _service = null!;
    private Student _ana = null!;
    private Student _ion = null!;
    private Course _first = null!;
    private Course _second = null!;
    private Semester _semester = null!;

    [SetUp]
    public void SetUp()
    {
        _service = new ReportService(Students.Object, Courses.Object, Settings, Clock.Object);
        _first = AddCourse(1);
        _second = AddCourse(2, 4, 400m);
        _semester = AddSemester(1, 0, _first, _second);
        _ana = AddStudent(1);
        _ion = AddStudent(2);
        Students.Setup(r => r.GetAll()).Returns([_ana, _ion]);
    }

    [Test]
    public void Constructor_InvalidSettings_AreRejected() =>
        Assert.Throws<ValidationException>(() => new ReportService(
            Students.Object, Courses.Object, new AcademicSettings { RefundPercentage = 200m }, Clock.Object));

    [Test]
    public void GetCredits_ReportsPastAndCurrentSemesters()
    {
        var later = AddSemester(2, 0, _second);
        _ana.CurrentSemester = 2;
        Choose(_ana, _first, _semester, 8);
        Choose(_ana, _second, later, 4);
        Assert.That(_service.GetCredits(1), Is.EqualTo(new[]
        {
            new SemesterCredits(1, 5, false),
            new SemesterCredits(2, 0, true),
        }));
    }

    [Test]
    public void GetCredits_UnknownStudent_IsRejected() =>
        Assert.Throws<EntityNotFoundException>(() => _service.GetCredits(9));

    [Test]
    public void GetTotalCost_IncludesDiscountsAndRefunds()
    {
        Choose(_ana, _first, _semester).ApplyDiscount(10m, Today);
        Choose(_ana, _second, _semester, 4, 4, 4);
        Assert.That(_service.GetTotalCost(1), Is.EqualTo(new StudentCost(1, "Popescu Ana", 650m, "RON")));
    }

    [Test]
    public void GetTotalCost_UnknownStudent_IsRejected() =>
        Assert.Throws<EntityNotFoundException>(() => _service.GetTotalCost(9));

    [Test]
    public void GetCostsAsOf_ReportsEachStudent()
    {
        Choose(_ana, _first, _semester);
        Assert.That(_service.GetCostsAsOf(Today).Select(c => c.Amount), Is.EqualTo(new[] { 500m, 0m }));
    }

    [Test]
    public void GetCostsAsOf_IgnoresLaterPayments()
    {
        var enrollment = Choose(_ana, _first, _semester, 4, 4, 4);
        var beforeRefund = enrollment.Date.AddDays(2);
        Assert.Multiple(() =>
        {
            Assert.That(_service.GetCostsAsOf(beforeRefund)[0].Amount, Is.EqualTo(500m));
            Assert.That(_service.GetCostsAsOf(Today)[0].Amount, Is.EqualTo(250m));
            Assert.That(_service.GetCostsAsOf(enrollment.Date.AddDays(-1))[0].Amount, Is.Zero);
        });
    }

    [Test]
    public void CountIntegralists_CountsStudentsWhoPassedEverything()
    {
        Choose(_ana, _first, _semester, 4, 5);
        Choose(_ion, _first, _semester, 9);
        Choose(_ion, _second, _semester, 4);
        Assert.That(_service.CountIntegralists(), Is.EqualTo(1));
    }

    [Test]
    public void CountIntegralists_IgnoresStudentsWithoutCourses() =>
        Assert.That(_service.CountIntegralists(), Is.Zero);

    [Test]
    public void CountStudentsAtCourse_CountsOnlyThatCourse()
    {
        Choose(_ana, _first, _semester);
        Choose(_ion, _first, _semester);
        Choose(_ion, _second, _semester);
        Assert.Multiple(() =>
        {
            Assert.That(_service.CountStudentsAtCourse(1), Is.EqualTo(2));
            Assert.That(_service.CountStudentsAtCourse(2), Is.EqualTo(1));
        });
    }

    [Test]
    public void CountStudentsAtCourse_UnknownCourse_IsRejected() =>
        Assert.Throws<EntityNotFoundException>(() => _service.CountStudentsAtCourse(9));

    [Test]
    public void GetAverageGrade_IgnoresFailingGrades()
    {
        Choose(_ana, _first, _semester, 2, 6);
        Choose(_ion, _first, _semester, 9);
        Assert.That(_service.GetAverageGrade(1), Is.EqualTo(7.5m));
    }

    [Test]
    public void GetAverageGrade_NobodyPassed_ReturnsNull()
    {
        Choose(_ana, _first, _semester, 4);
        Assert.That(_service.GetAverageGrade(1), Is.Null);
    }

    [Test]
    public void GetAverageGrade_UnknownCourse_IsRejected() =>
        Assert.Throws<EntityNotFoundException>(() => _service.GetAverageGrade(9));

    [Test]
    public void GetAverageCoursesPerStudent_IncludesStudentsWithoutCourses()
    {
        Choose(_ana, _first, _semester);
        Assert.That(_service.GetAverageCoursesPerStudent(), Is.EqualTo(0.5m));
    }

    [Test]
    public void GetAverageCoursesPerStudent_NoStudents_ReturnsZero()
    {
        Students.Setup(r => r.GetAll()).Returns([]);
        Assert.That(_service.GetAverageCoursesPerStudent(), Is.Zero);
    }

    [Test]
    public void GetAverageCostPerStudent_IncludesRefunds()
    {
        Choose(_ana, _first, _semester, 4, 4, 4);
        Choose(_ion, _second, _semester);
        Assert.That(_service.GetAverageCostPerStudent(), Is.EqualTo(325m));
    }

    [Test]
    public void GetAverageCostPerStudent_IsRoundedToTwoDecimals()
    {
        var third = AddStudent(3);
        Students.Setup(r => r.GetAll()).Returns([_ana, _ion, third]);
        Choose(_ana, _first, _semester);
        Assert.That(_service.GetAverageCostPerStudent(), Is.EqualTo(166.67m));
    }

    [Test]
    public void GetAverageCostPerStudent_NoStudents_ReturnsZero()
    {
        Students.Setup(r => r.GetAll()).Returns([]);
        Assert.That(_service.GetAverageCostPerStudent(), Is.Zero);
    }
}
