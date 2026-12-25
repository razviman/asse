using System.Globalization;

namespace DomainModel.Validators;

/// <summary>Checks Romanian personal numeric codes (CNP).</summary>
public static class CnpRules
{
    private const string Weights = "279146358279";

    /// <summary>Checks the length, the birth date and the control digit of a code.</summary>
    /// <param name="cnp">The code to check.</param>
    /// <returns><c>true</c> if the code is valid.</returns>
    public static bool IsValid(string? cnp)
    {
        if (cnp is null || cnp.Length != 13 || !cnp.All(char.IsAsciiDigit) || cnp[0] == '0')
        {
            return false;
        }

        return HasValidBirthDate(cnp) && HasValidControlDigit(cnp);
    }

    private static bool HasValidBirthDate(string cnp)
    {
        // The first digit gives the century. For residents and foreigners (7, 8, 9) it is not specified.
        string[] centuries = cnp[0] switch
        {
            '1' or '2' => ["19"],
            '3' or '4' => ["18"],
            '5' or '6' => ["20"],
            _ => ["19", "20"],
        };

        return centuries.Any(century => DateOnly.TryParseExact(
            century + cnp.Substring(1, 6),
            "yyyyMMdd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out _));
    }

    private static bool HasValidControlDigit(string cnp)
    {
        var remainder = Weights.Select((weight, i) => (weight - '0') * (cnp[i] - '0')).Sum() % 11;
        var expected = remainder == 10 ? 1 : remainder;
        return cnp[12] - '0' == expected;
    }
}
