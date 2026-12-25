namespace DomainModel.Entities;

/// <summary>A phone number of a student.</summary>
public class PhoneNumber
{
    /// <summary>Gets or sets the identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the number: a 4-digit prefix and 6 digits, optionally separated by a space.</summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>Gets the number without the optional space, so that two spellings can be compared.</summary>
    public string NormalizedValue => Value.Replace(" ", string.Empty);
}
