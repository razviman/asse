using DomainModel.Exceptions;
using FluentValidation;
using Moq;
using ServiceLayer.Services;

namespace TestServiceLayer;

[TestFixture]
public class StudentServiceTests : ServiceTestBase
{
    private StudentService _service = null!;

    [SetUp]
    public void SetUp() => _service = new StudentService(Students.Object, Semesters.Object, UnitOfWork.Object);

    [Test]
    public void Register_ValidStudent_IsSaved()
    {
        var student = NewStudent();
        _service.Register(student);
        Students.Verify(r => r.Add(student), Times.Once);
        VerifySaved();
    }

    [Test]
    public void Register_Null_IsRejected() =>
        Assert.Throws<ArgumentNullException>(() => _service.Register(null!));

    [Test]
    public void Register_NoContactData_IsRejected()
    {
        var student = NewStudent();
        student.EmailAddresses.Clear();
        Assert.Throws<ValidationException>(() => _service.Register(student));
        VerifyNotSaved();
    }

    [Test]
    public void Register_InvalidCnp_IsRejected()
    {
        var student = NewStudent();
        student.Cnp = "123";
        Assert.Throws<ValidationException>(() => _service.Register(student));
    }

    [Test]
    public void Register_DuplicateCnp_IsRejected()
    {
        Students.Setup(r => r.CnpExists("2960229410017")).Returns(true);
        Assert.Throws<BusinessRuleException>(() => _service.Register(NewStudent()));
        VerifyNotSaved();
    }

    [Test]
    public void Register_DuplicateRegistrationNumber_IsRejected()
    {
        Students.Setup(r => r.RegistrationNumberExists("M001")).Returns(true);
        Assert.Throws<BusinessRuleException>(() => _service.Register(NewStudent()));
    }

    [Test]
    public void Register_StudentInALaterSemester_IsRejected()
    {
        var student = NewStudent();
        student.CurrentSemester = 2;
        Assert.Throws<BusinessRuleException>(() => _service.Register(student));
    }

    [Test]
    public void Register_StudentWithChosenCourses_IsRejected()
    {
        var student = NewStudent();
        var course = NewCourse(1);
        Choose(student, course, AddSemester(1, 0, course));
        Assert.Throws<BusinessRuleException>(() => _service.Register(student));
    }

    [Test]
    public void UpdateContact_ValidData_ReplacesTheOldData()
    {
        var student = AddStudent();
        _service.UpdateContact(1, ["0268123456"], ["new@example.com"]);
        Assert.Multiple(() =>
        {
            Assert.That(student.PhoneNumbers.Single().Value, Is.EqualTo("0268123456"));
            Assert.That(student.EmailAddresses.Single().Value, Is.EqualTo("new@example.com"));
        });
        VerifySaved();
    }

    [Test]
    public void UpdateContact_NoData_LeavesTheStudentUnchanged()
    {
        var student = AddStudent();
        Assert.Throws<ValidationException>(() => _service.UpdateContact(1, [], []));
        Assert.That(student.EmailAddresses, Has.Count.EqualTo(1));
        VerifyNotSaved();
    }

    [Test]
    public void UpdateContact_InvalidPhone_IsRejected()
    {
        AddStudent();
        Assert.Throws<ValidationException>(() => _service.UpdateContact(1, ["12345"], []));
    }

    [Test]
    public void UpdateContact_IgnoresInvalidIdentity()
    {
        AddStudent().Address = string.Empty;
        _service.UpdateContact(1, ["0268123456"], []);
        VerifySaved();
    }

    [Test]
    public void UpdateContact_NullPhones_AreRejected() =>
        Assert.Throws<ArgumentNullException>(() => _service.UpdateContact(1, null!, []));

    [Test]
    public void UpdateContact_NullEmails_AreRejected() =>
        Assert.Throws<ArgumentNullException>(() => _service.UpdateContact(1, [], null!));

    [Test]
    public void UpdateContact_UnknownStudent_IsRejected() =>
        Assert.Throws<EntityNotFoundException>(() => _service.UpdateContact(9, ["0268123456"], []));

    [Test]
    public void Promote_EnoughCredits_MovesTheStudent()
    {
        var student = AddStudent();
        var course = AddCourse(1);
        Choose(student, course, AddSemester(1, 5, course), 5);
        AddSemester(2, 0, course);
        Assert.Multiple(() =>
        {
            Assert.That(_service.Promote(1), Is.EqualTo(2));
            Assert.That(student.CurrentSemester, Is.EqualTo(2));
        });
        VerifySaved();
    }

    [Test]
    public void Promote_FailedCourse_IsRejected()
    {
        var student = AddStudent();
        var course = AddCourse(1);
        Choose(student, course, AddSemester(1, 5, course), 4);
        AddSemester(2, 0, course);
        Assert.Throws<BusinessRuleException>(() => _service.Promote(1));
        Assert.That(student.CurrentSemester, Is.EqualTo(1));
        VerifyNotSaved();
    }

    [Test]
    public void Promote_OneFailedCourseButEnoughCredits_IsAccepted()
    {
        var student = AddStudent();
        var passed = AddCourse(1);
        var failed = AddCourse(2);
        var semester = AddSemester(1, 5, passed, failed);
        AddSemester(2, 0, passed);
        Choose(student, passed, semester, 5);
        Choose(student, failed, semester, 4);
        Assert.That(_service.Promote(1), Is.EqualTo(2));
    }

    [Test]
    public void Promote_CreditsFromAnEarlierSemester_DoNotCount()
    {
        var student = AddStudent(semester: 2);
        var course = AddCourse(1);
        Choose(student, course, AddSemester(1, 5, course), 9);
        AddSemester(2, 5, AddCourse(2));
        AddSemester(3, 0, course);
        Assert.Throws<BusinessRuleException>(() => _service.Promote(1));
    }

    [Test]
    public void Promote_FromTheLastSemester_IsRejected()
    {
        AddStudent();
        AddSemester(1, 0, AddCourse(1));
        Assert.Throws<BusinessRuleException>(() => _service.Promote(1));
    }

    [Test]
    public void Promote_UnknownStudent_IsRejected() =>
        Assert.Throws<EntityNotFoundException>(() => _service.Promote(9));

    [Test]
    public void GetStudent_ExistingStudent_IsReturned()
    {
        var student = AddStudent();
        Assert.That(_service.GetStudent(1), Is.SameAs(student));
    }

    [Test]
    public void GetStudent_UnknownStudent_IsRejected() =>
        Assert.Throws<EntityNotFoundException>(() => _service.GetStudent(9));

    [Test]
    public void GetStudents_ReturnsAllStudents()
    {
        Students.Setup(r => r.GetAll()).Returns([NewStudent(1), NewStudent(2)]);
        Assert.That(_service.GetStudents(), Has.Count.EqualTo(2));
    }
}
