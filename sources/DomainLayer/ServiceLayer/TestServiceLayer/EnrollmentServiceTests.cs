using DomainModel;
using DomainModel.Entities;
using DomainModel.Exceptions;
using FluentValidation;
using ServiceLayer.Services;

namespace TestServiceLayer;

[TestFixture]
public class EnrollmentServiceTests : ServiceTestBase
{
    private EnrollmentService _service = null!;
    private Student _student = null!;
    private Course _first = null!;
    private Course _second = null!;
    private Course _advanced = null!;
    private Semester _semesterOne = null!;
    private Semester _semesterTwo = null!;

    [SetUp]
    public void SetUp()
    {
        _service = CreateService(Settings);
        _first = AddCourse(1);
        _second = AddCourse(2, cost: 400m);
        _advanced = AddCourse(3);
        Require(_advanced, 1, 7);
        _semesterOne = AddSemester(1, 5, _first, _second);
        _semesterTwo = AddSemester(2, 5, _second, _advanced);
        _student = AddStudent();
    }

    [Test]
    public void Constructor_InvalidSettings_AreRejected() =>
        Assert.Throws<ValidationException>(() => CreateService(new AcademicSettings { MaxExamAttempts = 0 }));

    [Test]
    public void Enroll_ValidSelection_IsSaved()
    {
        var result = _service.Enroll(1, 1, [1, 2], Today);
        Assert.Multiple(() =>
        {
            Assert.That(_student.Enrollments.Select(e => e.CourseId), Is.EquivalentTo(new[] { 1, 2 }));
            Assert.That(result.AmountDue, Is.EqualTo(900m));
            Assert.That(result.TotalCredits, Is.EqualTo(10));
            Assert.That(result.Currency, Is.EqualTo("RON"));
        });
        VerifySaved();
    }

    [Test]
    public void Enroll_CourseOfAnotherSemester_IsRejected()
    {
        Assert.Throws<BusinessRuleException>(() => _service.Enroll(1, 1, [1, 3], Today));
        Assert.That(_student.Enrollments, Is.Empty);
        VerifyNotSaved();
    }

    [Test]
    public void Enroll_SemesterOtherThanTheCurrentOne_IsRejected() =>
        Assert.Throws<BusinessRuleException>(() => _service.Enroll(1, 2, [2], Today));

    [Test]
    public void Enroll_CourseAlreadyChosen_IsRejected()
    {
        Choose(_student, _first, _semesterOne);
        Assert.Throws<BusinessRuleException>(() => _service.Enroll(1, 1, [1], Today));
        Assert.That(_student.Enrollments, Has.Count.EqualTo(1));
    }

    [Test]
    public void Enroll_CourseChosenInAnEarlierSemester_IsRejected()
    {
        Choose(_student, _second, _semesterOne);
        _student.CurrentSemester = 2;
        Assert.Throws<BusinessRuleException>(() => _service.Enroll(1, 2, [2], Today));
    }

    [Test]
    public void Enroll_SameCourseTwiceInTheSelection_IsRejected() =>
        Assert.Throws<BusinessRuleException>(() => _service.Enroll(1, 1, [1, 1], Today));

    [Test]
    public void Enroll_EmptySelection_IsRejected() =>
        Assert.Throws<BusinessRuleException>(() => _service.Enroll(1, 1, [], Today));

    [Test]
    public void Enroll_NullSelection_IsRejected() =>
        Assert.Throws<ArgumentNullException>(() => _service.Enroll(1, 1, null!, Today));

    [Test]
    public void Enroll_FutureDate_IsRejected() =>
        Assert.Throws<BusinessRuleException>(() => _service.Enroll(1, 1, [1], Today.AddDays(1)));

    [Test]
    public void Enroll_UnknownStudent_IsRejected() =>
        Assert.Throws<EntityNotFoundException>(() => _service.Enroll(9, 1, [1], Today));

    [Test]
    public void Enroll_UnknownSemester_IsRejected() =>
        Assert.Throws<EntityNotFoundException>(() => _service.Enroll(1, 9, [1], Today));

    [Test]
    public void Enroll_TooFewCredits_IsRejected()
    {
        _semesterOne.MinimumCredits = 6;
        Assert.Throws<BusinessRuleException>(() => _service.Enroll(1, 1, [1], Today));
    }

    [Test]
    public void Enroll_CoursesChosenEarlierInTheSemester_CountForTheCredits()
    {
        Choose(_student, _first, _semesterOne);
        _semesterOne.MinimumCredits = 10;
        _service.Enroll(1, 1, [2], Today);
        VerifySaved();
    }

    [Test]
    public void Enroll_PrerequisitePassed_IsAccepted()
    {
        Choose(_student, _first, _semesterOne, 7);
        _student.CurrentSemester = 2;
        _service.Enroll(1, 2, [3], Today);
        Assert.That(_student.FindEnrollment(3), Is.Not.Null);
    }

    [Test]
    public void Enroll_PrerequisiteGradeTooLow_IsRejected()
    {
        Choose(_student, _first, _semesterOne, 6);
        _student.CurrentSemester = 2;
        Assert.Throws<BusinessRuleException>(() => _service.Enroll(1, 2, [3], Today));
    }

    [Test]
    public void Enroll_PrerequisiteFailed_IsRejected()
    {
        Choose(_student, _first, _semesterOne, 4);
        _student.CurrentSemester = 2;
        Assert.Throws<BusinessRuleException>(() => _service.Enroll(1, 2, [3], Today));
    }

    [Test]
    public void Enroll_PrerequisiteNeverChosen_IsRejected()
    {
        _student.CurrentSemester = 2;
        Assert.Throws<BusinessRuleException>(() => _service.Enroll(1, 2, [3], Today));
    }

    [Test]
    public void Enroll_CompleteCombination_GetsTheDiscountForEachCourse()
    {
        Discounts.Setup(r => r.GetAll()).Returns([NewDiscount(10m, _first, _second)]);
        _service.Enroll(1, 1, [1, 2], Today);
        Assert.Multiple(() =>
        {
            Assert.That(_student.FindEnrollment(1)!.DiscountedCost, Is.EqualTo(450m));
            Assert.That(_student.FindEnrollment(2)!.DiscountedCost, Is.EqualTo(360m));
        });
    }

    [Test]
    public void Enroll_IncompleteCombination_PaysTheFullCost()
    {
        Discounts.Setup(r => r.GetAll()).Returns([NewDiscount(10m, _first, _second)]);
        _service.Enroll(1, 1, [1], Today);
        Assert.That(_student.NetCost(Today), Is.EqualTo(500m));
    }

    [Test]
    public void Enroll_OverlappingCombinations_UseOnlyTheLargestDiscount()
    {
        Discounts.Setup(r => r.GetAll())
            .Returns([NewDiscount(10m, _first, _second), NewDiscount(25m, _first, _second)]);
        _service.Enroll(1, 1, [1, 2], Today);
        Assert.That(_student.NetCost(Today), Is.EqualTo(675m));
    }

    [Test]
    public void Enroll_CompletingACombinationLater_AlsoReducesTheEarlierCourse()
    {
        Discounts.Setup(r => r.GetAll()).Returns([NewDiscount(10m, _first, _second)]);
        Choose(_student, _first, _semesterOne);
        var result = _service.Enroll(1, 1, [2], Today);
        Assert.Multiple(() =>
        {
            Assert.That(result.EarlierCoursesReduction, Is.EqualTo(50m));
            Assert.That(result.AmountDue, Is.EqualTo(310m));
            Assert.That(_student.NetCost(Today), Is.EqualTo(810m));
        });
    }

    [Test]
    public void Enroll_CoursesFromDifferentSemesters_DoNotFormACombination()
    {
        Discounts.Setup(r => r.GetAll()).Returns([NewDiscount(10m, _first, _advanced)]);
        Choose(_student, _first, _semesterOne, 9);
        _student.CurrentSemester = 2;
        _service.Enroll(1, 2, [3], Today);
        Assert.That(_student.NetCost(Today), Is.EqualTo(1000m));
    }

    [Test]
    public void Enroll_RefundedEarlierCourse_KeepsItsCost()
    {
        Discounts.Setup(r => r.GetAll()).Returns([NewDiscount(10m, _first, _second)]);
        Choose(_student, _first, _semesterOne, 4, 4, 4);
        var result = _service.Enroll(1, 1, [2], Today);
        Assert.Multiple(() =>
        {
            Assert.That(result.EarlierCoursesReduction, Is.Zero);
            Assert.That(_student.NetCost(Today), Is.EqualTo(610m));
        });
    }

    [Test]
    public void PreviewSelection_ValidSelection_SavesNothing()
    {
        var preview = _service.PreviewSelection(1, 1, [1, 2], Today);
        Assert.Multiple(() =>
        {
            Assert.That(preview.IsValid, Is.True);
            Assert.That(preview.AmountDue, Is.EqualTo(900m));
            Assert.That(_student.Enrollments, Is.Empty);
        });
        VerifyNotSaved();
    }

    [Test]
    public void PreviewSelection_ShowsTheCostOfEachCourse()
    {
        Discounts.Setup(r => r.GetAll()).Returns([NewDiscount(10m, _first, _second)]);
        var cost = _service.PreviewSelection(1, 1, [1, 2], Today).Courses.Single(c => c.CourseId == 1);
        Assert.Multiple(() =>
        {
            Assert.That(cost.CourseName, Is.EqualTo("Course 1"));
            Assert.That(cost.BaseCost, Is.EqualTo(500m));
            Assert.That(cost.DiscountPercentage, Is.EqualTo(10m));
            Assert.That(cost.FinalCost, Is.EqualTo(450m));
        });
    }

    [Test]
    public void PreviewSelection_InvalidSelection_ReportsEveryProblem()
    {
        var preview = _service.PreviewSelection(1, 1, [3], Today.AddDays(1));
        Assert.Multiple(() =>
        {
            Assert.That(preview.IsValid, Is.False);
            Assert.That(preview.MinimumCredits, Is.EqualTo(5));
            Assert.That(preview.Problems, Has.Count.EqualTo(3), "future date, course not offered, too few credits");
        });
    }

    [Test]
    public void PreviewSelection_NullSelection_IsRejected() =>
        Assert.Throws<ArgumentNullException>(() => _service.PreviewSelection(1, 1, null!, Today));

    [Test]
    public void GetAvailableCourses_ListsOnlyTheCurrentSemester()
    {
        var courses = _service.GetAvailableCourses(1);
        Assert.Multiple(() =>
        {
            Assert.That(courses.Select(c => c.CourseId), Is.EqualTo(new[] { 1, 2 }));
            Assert.That(courses.All(c => c.CanBeChosen), Is.True);
            Assert.That(courses[0].Credits, Is.EqualTo(5));
            Assert.That(courses[0].Cost, Is.EqualTo(500m));
        });
    }

    [Test]
    public void GetAvailableCourses_ExplainsWhyACourseCannotBeChosen()
    {
        Choose(_student, _second, _semesterOne);
        _student.CurrentSemester = _semesterTwo.Number;
        var courses = _service.GetAvailableCourses(1);
        Assert.Multiple(() =>
        {
            Assert.That(courses.Single(c => c.CourseId == 2).Problems.Single(), Does.Contain("already chosen"));
            Assert.That(courses.Single(c => c.CourseId == 3).Problems.Single(), Does.Contain("requires"));
        });
    }

    [Test]
    public void GetAvailableCourses_UnknownStudent_IsRejected() =>
        Assert.Throws<EntityNotFoundException>(() => _service.GetAvailableCourses(9));

    private EnrollmentService CreateService(AcademicSettings settings) => new(
        Students.Object, Semesters.Object, Discounts.Object, UnitOfWork.Object, settings, Clock.Object);
}
