using DomainModel.Validators;

namespace TestDomainModel;

[TestFixture]
public class CnpRulesTests
{
    [Test]
    public void BornInTheTwentiethCentury_IsValid() => Assert.That(CnpRules.IsValid("1800101221144"), Is.True);

    [Test]
    public void BornOnLeapDayOfACommonYear_IsInvalid() => Assert.That(CnpRules.IsValid("5020229410012"), Is.False);

    [Test]
    public void BornOnLeapDay_IsValid() => Assert.That(CnpRules.IsValid("6000229410034"), Is.True);

    [Test]
    public void BornInTheNineteenthCentury_IsValid() => Assert.That(CnpRules.IsValid("3000101410016"), Is.True);

    [Test]
    public void Resident_IsValid() => Assert.That(CnpRules.IsValid("7000101410013"), Is.True);

    [Test]
    public void ControlSumWithRemainderTen_UsesControlDigitOne() =>
        Assert.That(CnpRules.IsValid("1800101410031"), Is.True);

    [Test]
    public void Null_IsInvalid() => Assert.That(CnpRules.IsValid(null), Is.False);

    [Test]
    public void TwelveDigits_AreInvalid() => Assert.That(CnpRules.IsValid("180010122114"), Is.False);

    [Test]
    public void FourteenDigits_AreInvalid() => Assert.That(CnpRules.IsValid("18001012211440"), Is.False);

    [Test]
    public void Letters_AreInvalid() => Assert.That(CnpRules.IsValid("18001012211a4"), Is.False);

    [Test]
    public void FirstDigitZero_IsInvalid() => Assert.That(CnpRules.IsValid("0800101221144"), Is.False);

    [Test]
    public void MonthThirteen_IsInvalid() => Assert.That(CnpRules.IsValid("1801301221144"), Is.False);

    [Test]
    public void WrongControlDigit_IsInvalid() => Assert.That(CnpRules.IsValid("1800101221145"), Is.False);
}
