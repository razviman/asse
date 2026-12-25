using DomainModel.Entities;
using DomainModel.Validators;
using FluentValidation;
using FluentValidation.TestHelper;

namespace TestDomainModel;

[TestFixture]
public class StudentValidatorTests
{
    private readonly StudentValidator _validator = new();
    private Student _student = null!;

    [SetUp]
    public void SetUp() => _student = TestData.Student();

    [Test]
    public void ValidStudent_HasNoErrors() => Check().ShouldNotHaveAnyValidationErrors();

    [Test]
    public void NullFirstName_IsRejected()
    {
        _student.FirstName = null!;
        Check().ShouldHaveValidationErrorFor(s => s.FirstName);
    }

    [Test]
    public void EmptyFirstName_IsRejected()
    {
        _student.FirstName = string.Empty;
        Check().ShouldHaveValidationErrorFor(s => s.FirstName);
    }

    [Test]
    public void OneLetterFirstName_IsRejected()
    {
        _student.FirstName = "A";
        Check().ShouldHaveValidationErrorFor(s => s.FirstName);
    }

    [Test]
    public void LongFirstName_IsRejected()
    {
        _student.FirstName = new string('a', StudentValidator.MaxNameLength + 1);
        Check().ShouldHaveValidationErrorFor(s => s.FirstName);
    }

    [Test]
    public void FirstNameWithDigits_IsRejected()
    {
        _student.FirstName = "Ana2";
        Check().ShouldHaveValidationErrorFor(s => s.FirstName);
    }

    [Test]
    public void FirstNameWithDiacritics_IsAccepted()
    {
        _student.FirstName = "Ștefăniță";
        Check().ShouldNotHaveValidationErrorFor(s => s.FirstName);
    }

    [Test]
    public void EmptyLastName_IsRejected()
    {
        _student.LastName = string.Empty;
        Check().ShouldHaveValidationErrorFor(s => s.LastName);
    }

    [Test]
    public void LastNameWithSymbols_IsRejected()
    {
        _student.LastName = "Pop@escu";
        Check().ShouldHaveValidationErrorFor(s => s.LastName);
    }

    [Test]
    public void LastNameEndingWithHyphen_IsRejected()
    {
        _student.LastName = "Popescu-";
        Check().ShouldHaveValidationErrorFor(s => s.LastName);
    }

    [Test]
    public void EmptyAddress_IsRejected()
    {
        _student.Address = string.Empty;
        Check().ShouldHaveValidationErrorFor(s => s.Address);
    }

    [Test]
    public void LongAddress_IsRejected()
    {
        _student.Address = new string('a', StudentValidator.MaxAddressLength + 1);
        Check().ShouldHaveValidationErrorFor(s => s.Address);
    }

    [Test]
    public void EmptyCnp_IsRejected()
    {
        _student.Cnp = string.Empty;
        Check().ShouldHaveValidationErrorFor(s => s.Cnp);
    }

    [Test]
    public void InvalidCnp_IsRejected()
    {
        _student.Cnp = "2960229410018";
        Check().ShouldHaveValidationErrorFor(s => s.Cnp);
    }

    [Test]
    public void EmptyRegistrationNumber_IsRejected()
    {
        _student.RegistrationNumber = string.Empty;
        Check().ShouldHaveValidationErrorFor(s => s.RegistrationNumber);
    }

    [Test]
    public void RegistrationNumberWithSpace_IsRejected()
    {
        _student.RegistrationNumber = "M 001";
        Check().ShouldHaveValidationErrorFor(s => s.RegistrationNumber);
    }

    [Test]
    public void RegistrationNumberWithSlash_IsAccepted()
    {
        _student.RegistrationNumber = "123/2026";
        Check().ShouldNotHaveValidationErrorFor(s => s.RegistrationNumber);
    }

    [Test]
    public void LongRegistrationNumber_IsRejected()
    {
        _student.RegistrationNumber = new string('1', StudentValidator.MaxRegistrationNumberLength + 1);
        Check().ShouldHaveValidationErrorFor(s => s.RegistrationNumber);
    }

    [Test]
    public void CurrentSemesterZero_IsRejected()
    {
        _student.CurrentSemester = 0;
        Check().ShouldHaveValidationErrorFor(s => s.CurrentSemester);
    }

    [Test]
    public void NoPhoneAndNoEmail_IsRejected()
    {
        _student.PhoneNumbers.Clear();
        _student.EmailAddresses.Clear();
        Assert.That(Check().Errors.Single().ErrorMessage, Does.Contain("At least one phone number"));
    }

    [Test]
    public void OnlyPhone_IsAccepted()
    {
        _student.EmailAddresses.Clear();
        Check().ShouldNotHaveAnyValidationErrors();
    }

    [Test]
    public void OnlyEmail_IsAccepted()
    {
        _student.PhoneNumbers.Clear();
        Check().ShouldNotHaveAnyValidationErrors();
    }

    [Test]
    public void NullPhoneList_IsRejected()
    {
        _student.PhoneNumbers = null!;
        Check().ShouldHaveValidationErrorFor(s => s.PhoneNumbers);
    }

    [Test]
    public void NullEmailList_IsRejected()
    {
        _student.EmailAddresses = null!;
        Check().ShouldHaveValidationErrorFor(s => s.EmailAddresses);
    }

    [Test]
    public void PhoneWithoutSpace_IsAccepted() => Assert.That(IsPhoneValid("0268123456"), Is.True);

    [Test]
    public void PhoneWithSpaceAfterPrefix_IsAccepted() => Assert.That(IsPhoneValid("0722 123456"), Is.True);

    [Test]
    public void PhoneWithTwoSpaces_IsRejected() => Assert.That(IsPhoneValid("0268  123456"), Is.False);

    [Test]
    public void PhoneWithMisplacedSpace_IsRejected() => Assert.That(IsPhoneValid("026 8123456"), Is.False);

    [Test]
    public void ShortPhone_IsRejected() => Assert.That(IsPhoneValid("0268 12345"), Is.False);

    [Test]
    public void LongPhone_IsRejected() => Assert.That(IsPhoneValid("0268 1234567"), Is.False);

    [Test]
    public void PhoneWithLetters_IsRejected() => Assert.That(IsPhoneValid("0268 12345a"), Is.False);

    [Test]
    public void PhoneNotStartingWithZero_IsRejected() => Assert.That(IsPhoneValid("1268 123456"), Is.False);

    [Test]
    public void PhoneFollowedByNewLine_IsRejected() => Assert.That(IsPhoneValid("0268 123456\n"), Is.False);

    [Test]
    public void NullPhone_IsRejected() => Assert.That(IsPhoneValid(null!), Is.False);

    [Test]
    public void SamePhoneWithAndWithoutSpace_IsRejected()
    {
        _student.PhoneNumbers.Add(new PhoneNumber { Value = "0268123456" });
        Check().ShouldHaveValidationErrorFor(s => s.PhoneNumbers);
    }

    [Test]
    public void EmailWithSubdomain_IsAccepted() =>
        Assert.That(IsEmailValid("ana.pop@student.unitbv.ro"), Is.True);

    [Test]
    public void EmailWithoutAt_IsRejected() => Assert.That(IsEmailValid("ana.example.com"), Is.False);

    [Test]
    public void EmailWithTwoAts_IsRejected() => Assert.That(IsEmailValid("ana@pop@example.com"), Is.False);

    [Test]
    public void EmailWithoutDomainEnding_IsRejected() => Assert.That(IsEmailValid("ana@example"), Is.False);

    [Test]
    public void EmailWithConsecutiveDomainDots_IsRejected() =>
        Assert.That(IsEmailValid("ana@example..com"), Is.False);

    [Test]
    public void EmailWithoutUser_IsRejected() => Assert.That(IsEmailValid("@example.com"), Is.False);

    [Test]
    public void EmailWithSpace_IsRejected() => Assert.That(IsEmailValid("ana pop@example.com"), Is.False);

    [Test]
    public void EmptyEmail_IsRejected() => Assert.That(IsEmailValid(string.Empty), Is.False);

    [Test]
    public void LongEmail_IsRejected() =>
        Assert.That(IsEmailValid(new string('a', StudentValidator.MaxEmailLength) + "@example.com"), Is.False);

    [Test]
    public void SameEmailInDifferentCase_IsRejected()
    {
        _student.EmailAddresses.Add(new EmailAddress { Value = "ANA@example.com" });
        Check().ShouldHaveValidationErrorFor(s => s.EmailAddresses);
    }

    [Test]
    public void ContactRuleSet_IgnoresIdentity()
    {
        _student.FirstName = string.Empty;
        var result = _validator.Validate(_student, o => o.IncludeRuleSets(StudentValidator.Contact));
        Assert.That(result.IsValid, Is.True);
    }

    [Test]
    public void IdentityRuleSet_IgnoresContact()
    {
        _student.PhoneNumbers.Clear();
        _student.EmailAddresses.Clear();
        var result = _validator.Validate(_student, o => o.IncludeRuleSets(StudentValidator.Identity));
        Assert.That(result.IsValid, Is.True);
    }

    private bool IsPhoneValid(string value)
    {
        _student.PhoneNumbers = new List<PhoneNumber> { new() { Value = value } };
        return Check().IsValid;
    }

    private bool IsEmailValid(string value)
    {
        _student.EmailAddresses = new List<EmailAddress> { new() { Value = value } };
        return Check().IsValid;
    }

    private TestValidationResult<Student> Check() => _validator.TestValidate(_student, o => o.IncludeAllRuleSets());
}
