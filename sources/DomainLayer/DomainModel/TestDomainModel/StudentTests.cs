using DomainModel.Entities;
using DomainModel.Exceptions;

namespace TestDomainModel;

[TestFixture]
public class StudentTests
{
    private Student _student = null!;

    [SetUp]
    public void SetUp() => _student = TestData.Student();

    [Test]
    public void NewStudent_StartsInTheFirstSemester() => Assert.That(new Student().CurrentSemester, Is.EqualTo(1));

    [Test]
    public void FullName_StartsWithTheLastName() => Assert.That(_student.FullName, Is.EqualTo("Popescu Ana-Maria"));

    [Test]
    public void StudentWithoutCourses_IsNotIntegralist() => Assert.That(_student.IsIntegralist, Is.False);

    [Test]
    public void StudentWhoPassedEverything_IsIntegralist()
    {
        Choose(TestData.Enrollment(1).WithExams(4, 5), TestData.Enrollment(2).WithExams(9));
        Assert.That(_student.IsIntegralist, Is.True);
    }

    [Test]
    public void StudentWithOneUnfinishedCourse_IsNotIntegralist()
    {
        Choose(TestData.Enrollment(1).WithExams(5), TestData.Enrollment(2));
        Assert.That(_student.IsIntegralist, Is.False);
    }

    [Test]
    public void FindEnrollment_ReturnsTheChosenCourse()
    {
        var enrollment = TestData.Enrollment(2);
        Choose(enrollment);
        Assert.That(_student.FindEnrollment(2), Is.SameAs(enrollment));
    }

    [Test]
    public void FindEnrollment_ReturnsNullForAnotherCourse() => Assert.That(_student.FindEnrollment(2), Is.Null);

    [Test]
    public void EnrollmentsIn_ReturnsOnlyThatSemester()
    {
        Choose(TestData.Enrollment(1, 1), TestData.Enrollment(2, 2));
        Assert.That(_student.EnrollmentsIn(2).Single().CourseId, Is.EqualTo(2));
    }

    [Test]
    public void EarnedCredits_CountOnlyPassedCourses()
    {
        Choose(TestData.Enrollment(1).WithExams(5), TestData.Enrollment(2).WithExams(4));
        Assert.That(_student.EarnedCredits(1), Is.EqualTo(5));
    }

    [Test]
    public void EarnedCredits_CountOnlyThatSemester()
    {
        Choose(TestData.Enrollment(1, 1).WithExams(5));
        Assert.That(_student.EarnedCredits(2), Is.Zero);
    }

    [Test]
    public void SufficientGrade_SatisfiesThePrerequisite()
    {
        Choose(TestData.Enrollment(1).WithExams(7));
        Assert.That(_student.Satisfies(Requirement(7), 2, TestData.Day.AddDays(1)), Is.True);
    }

    [Test]
    public void PassingButInsufficientGrade_DoesNotSatisfyThePrerequisite()
    {
        Choose(TestData.Enrollment(1).WithExams(6));
        Assert.That(_student.Satisfies(Requirement(7), 2, TestData.Day.AddDays(1)), Is.False);
    }

    [Test]
    public void CourseNeverChosen_DoesNotSatisfyThePrerequisite() =>
        Assert.That(_student.Satisfies(Requirement(5), 2, TestData.Day), Is.False);

    [Test]
    public void ExamPassedLater_DoesNotSatisfyThePrerequisite()
    {
        Choose(TestData.Enrollment(1).WithExams(7));
        Assert.That(_student.Satisfies(Requirement(5), 2, TestData.Day), Is.False);
    }

    [Test]
    public void CoursePassedInTheSameSemester_DoesNotSatisfyThePrerequisite()
    {
        Choose(TestData.Enrollment(1, 2).WithExams(7));
        Assert.That(_student.Satisfies(Requirement(5), 2, TestData.Day.AddDays(1)), Is.False);
    }

    [Test]
    public void NullPrerequisite_IsRejected() =>
        Assert.Throws<ArgumentNullException>(() => _student.Satisfies(null!, 2, TestData.Day));

    [Test]
    public void HasExamOn_FindsExamsAtAnyCourse()
    {
        Choose(TestData.Enrollment(1), TestData.Enrollment(2).WithExams(4));
        Assert.Multiple(() =>
        {
            Assert.That(_student.HasExamOn(TestData.Day.AddDays(1)), Is.True);
            Assert.That(_student.HasExamOn(TestData.Day.AddDays(2)), Is.False);
        });
    }

    [Test]
    public void NetCost_AddsAllCoursesAndRefunds()
    {
        Choose(TestData.Enrollment(1, cost: 300m), TestData.Enrollment(2).WithExams(4, 4, 4));
        Assert.That(_student.NetCost(TestData.Day.AddDays(3)), Is.EqualTo(550m));
    }

    [Test]
    public void PhoneNumber_IsNormalizedWithoutSpace() =>
        Assert.That(new PhoneNumber { Value = "0268 123456" }.NormalizedValue, Is.EqualTo("0268123456"));

    [Test]
    public void EntityNotFoundException_DescribesTheLookup()
    {
        var exception = new EntityNotFoundException("Student", 7);
        Assert.Multiple(() =>
        {
            Assert.That(exception.EntityName, Is.EqualTo("Student"));
            Assert.That(exception.Key, Is.EqualTo(7));
            Assert.That(exception.Message, Is.EqualTo("Student '7' does not exist."));
        });
    }

    private static CoursePrerequisite Requirement(int grade) =>
        new() { CourseId = 9, RequiredCourseId = 1, MinimumGrade = grade };

    private void Choose(params Enrollment[] enrollments) => _student.Enrollments = enrollments.ToList();
}
