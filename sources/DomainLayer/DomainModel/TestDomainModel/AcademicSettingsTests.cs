using DomainModel;
using DomainModel.Validators;
using FluentValidation.TestHelper;

namespace TestDomainModel;

[TestFixture]
public class AcademicSettingsTests
{
    private readonly AcademicSettingsValidator _validator = new();

    [Test]
    public void Defaults_AreValid() =>
        _validator.TestValidate(new AcademicSettings()).ShouldNotHaveAnyValidationErrors();

    [Test]
    public void DefaultAttempts_AreThree() => Assert.That(new AcademicSettings().MaxExamAttempts, Is.EqualTo(3));

    [Test]
    public void DefaultRefund_IsHalf() => Assert.That(new AcademicSettings().RefundPercentage, Is.EqualTo(50m));

    [Test]
    public void ZeroAttempts_AreRejected() =>
        _validator.TestValidate(new AcademicSettings { MaxExamAttempts = 0 })
            .ShouldHaveValidationErrorFor(s => s.MaxExamAttempts);

    [Test]
    public void NegativeRefund_IsRejected() =>
        _validator.TestValidate(new AcademicSettings { RefundPercentage = -1m })
            .ShouldHaveValidationErrorFor(s => s.RefundPercentage);

    [Test]
    public void RefundAboveOneHundred_IsRejected() =>
        _validator.TestValidate(new AcademicSettings { RefundPercentage = 101m })
            .ShouldHaveValidationErrorFor(s => s.RefundPercentage);

    [Test]
    public void EmptyCurrency_IsRejected() =>
        _validator.TestValidate(new AcademicSettings { Currency = string.Empty })
            .ShouldHaveValidationErrorFor(s => s.Currency);

    [Test]
    public void LowercaseCurrency_IsRejected() =>
        _validator.TestValidate(new AcademicSettings { Currency = "ron" })
            .ShouldHaveValidationErrorFor(s => s.Currency);
}
