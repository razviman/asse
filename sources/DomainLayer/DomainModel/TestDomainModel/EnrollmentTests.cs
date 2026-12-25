using DomainModel;
using DomainModel.Entities;
using DomainModel.Exceptions;

namespace TestDomainModel;

[TestFixture]
public class EnrollmentTests
{
    private Enrollment _enrollment = null!;

    [SetUp]
    public void SetUp() => _enrollment = TestData.Enrollment();

    [Test]
    public void NewEnrollment_KeepsCourseAndSemester()
    {
        Assert.Multiple(() =>
        {
            Assert.That(_enrollment.CourseId, Is.EqualTo(1));
            Assert.That(_enrollment.SemesterId, Is.EqualTo(1));
            Assert.That(_enrollment.Date, Is.EqualTo(TestData.Day));
        });
    }

    [Test]
    public void NewEnrollment_ChargesTheFullCost()
    {
        var payment = _enrollment.Payments.Single();
        Assert.Multiple(() =>
        {
            Assert.That(payment.Kind, Is.EqualTo(PaymentKind.Charge));
            Assert.That(payment.Amount, Is.EqualTo(500m));
            Assert.That(payment.Date, Is.EqualTo(TestData.Day));
        });
    }

    [Test]
    public void NewEnrollment_IsNeitherPassedNorRefunded()
    {
        Assert.Multiple(() =>
        {
            Assert.That(_enrollment.IsPassed, Is.False);
            Assert.That(_enrollment.FinalGrade, Is.Null);
            Assert.That(_enrollment.IsRefunded, Is.False);
        });
    }

    [Test]
    public void NullCourse_IsRejected() =>
        Assert.Throws<ArgumentNullException>(() => new Enrollment(null!, TestData.Semester(), TestData.Day));

    [Test]
    public void NullSemester_IsRejected() =>
        Assert.Throws<ArgumentNullException>(() => new Enrollment(TestData.Course(), null!, TestData.Day));

    [Test]
    public void LaterCostChange_DoesNotAffectTheEnrollment()
    {
        _enrollment.Course.Cost = 700m;
        Assert.That(_enrollment.DiscountedCost, Is.EqualTo(500m));
    }

    [Test]
    public void Discount_ReducesTheCost()
    {
        _enrollment.ApplyDiscount(10m, TestData.Day);
        Assert.Multiple(() =>
        {
            Assert.That(_enrollment.DiscountedCost, Is.EqualTo(450m));
            Assert.That(_enrollment.NetCost(TestData.Day), Is.EqualTo(450m));
        });
    }

    [Test]
    public void BetterDiscount_ReplacesTheCurrentOne()
    {
        _enrollment.ApplyDiscount(10m, TestData.Day);
        _enrollment.ApplyDiscount(20m, TestData.Day);
        Assert.That(_enrollment.NetCost(TestData.Day), Is.EqualTo(400m));
    }

    [Test]
    public void SmallerDiscount_IsIgnored()
    {
        _enrollment.ApplyDiscount(20m, TestData.Day);
        _enrollment.ApplyDiscount(10m, TestData.Day);
        Assert.That(_enrollment.DiscountPercentage, Is.EqualTo(20m));
    }

    [Test]
    public void ZeroDiscount_AddsNoPayment()
    {
        _enrollment.ApplyDiscount(0m, TestData.Day);
        Assert.That(_enrollment.Payments, Has.Count.EqualTo(1));
    }

    [Test]
    public void NegativeDiscount_IsRejected() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => _enrollment.ApplyDiscount(-1m, TestData.Day));

    [Test]
    public void DiscountAboveOneHundred_IsRejected() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => _enrollment.ApplyDiscount(101m, TestData.Day));

    [Test]
    public void DiscountAfterRefund_IsIgnored()
    {
        _enrollment.WithExams(4, 4, 4).ApplyDiscount(10m, TestData.Day.AddDays(9));
        Assert.That(_enrollment.NetCost(TestData.Day.AddDays(9)), Is.EqualTo(250m));
    }

    [Test]
    public void DiscountedCost_IsRoundedToTwoDecimals() =>
        Assert.That(Enrollment.CalculateDiscountedCost(99.99m, 50m), Is.EqualTo(50.00m));

    [Test]
    public void PassingGrade_PassesTheCourse()
    {
        _enrollment.WithExams(5);
        Assert.That(_enrollment.FinalGrade, Is.EqualTo(5));
    }

    [Test]
    public void PassingAtASecondAttempt_KeepsBothGrades()
    {
        _enrollment.WithExams(3, 8);
        Assert.Multiple(() =>
        {
            Assert.That(_enrollment.FinalGrade, Is.EqualTo(8));
            Assert.That(_enrollment.Exams, Has.Count.EqualTo(2));
        });
    }

    [Test]
    public void ExamAfterPassing_IsRejected()
    {
        _enrollment.WithExams(5);
        Assert.Throws<BusinessRuleException>(
            () => _enrollment.RecordExam(TestData.Exam(10, 5), TestData.Settings));
    }

    [Test]
    public void ExamAfterTheLastAttempt_IsRejected()
    {
        _enrollment.WithExams(4, 4, 4);
        Assert.Throws<BusinessRuleException>(
            () => _enrollment.RecordExam(TestData.Exam(10, 5), TestData.Settings));
    }

    [Test]
    public void ExamBeforeEnrollment_IsRejected() =>
        Assert.Throws<BusinessRuleException>(
            () => _enrollment.RecordExam(TestData.Exam(10, -1), TestData.Settings));

    [Test]
    public void ExamOnTheDayOfAPreviousAttempt_IsRejected()
    {
        _enrollment.WithExams(4);
        Assert.Throws<BusinessRuleException>(
            () => _enrollment.RecordExam(TestData.Exam(10, 1), TestData.Settings));
    }

    [Test]
    public void RejectedExam_IsNotKept()
    {
        Assert.Throws<BusinessRuleException>(
            () => _enrollment.RecordExam(TestData.Exam(10, -1), TestData.Settings));
        Assert.That(_enrollment.Exams, Is.Empty);
    }

    [Test]
    public void NullExam_IsRejected() =>
        Assert.Throws<ArgumentNullException>(() => _enrollment.RecordExam(null!, TestData.Settings));

    [Test]
    public void NullSettings_AreRejected() =>
        Assert.Throws<ArgumentNullException>(() => _enrollment.RecordExam(TestData.Exam(5, 1), null!));

    [Test]
    public void FailingBeforeTheLastAttempt_RefundsNothing()
    {
        _enrollment.WithExams(4, 4);
        Assert.That(_enrollment.IsRefunded, Is.False);
    }

    [Test]
    public void FailingTheLastAttempt_RefundsHalf()
    {
        _enrollment.WithExams(4, 4, 4);
        var refund = _enrollment.Payments.Single(p => p.Kind == PaymentKind.Refund);
        Assert.That(refund.Amount, Is.EqualTo(-250m));
    }

    [Test]
    public void PassingTheLastAttempt_RefundsNothing()
    {
        _enrollment.WithExams(4, 4, 5);
        Assert.That(_enrollment.IsRefunded, Is.False);
    }

    [Test]
    public void Refund_IsHalfOfTheDiscountedCost()
    {
        _enrollment.ApplyDiscount(10m, TestData.Day);
        _enrollment.WithExams(4, 4, 4);
        Assert.That(_enrollment.NetCost(TestData.Day.AddDays(3)), Is.EqualTo(225m));
    }

    [Test]
    public void ConfiguredAttempts_AreRespected()
    {
        _enrollment.RecordExam(TestData.Exam(4, 1), new AcademicSettings { MaxExamAttempts = 1 });
        Assert.That(_enrollment.IsRefunded, Is.True);
    }

    [Test]
    public void NetCostBeforeEnrollment_IsZero() =>
        Assert.That(_enrollment.NetCost(TestData.Day.AddDays(-1)), Is.Zero);

    [Test]
    public void NetCostBeforeTheRefund_IsTheFullCost()
    {
        _enrollment.WithExams(4, 4, 4);
        Assert.That(_enrollment.NetCost(TestData.Day.AddDays(2)), Is.EqualTo(500m));
    }
}
