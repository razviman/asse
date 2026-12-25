namespace DomainModel.Entities;

/// <summary>An email address of a student.</summary>
public class EmailAddress
{
    /// <summary>Gets or sets the identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the address.</summary>
    public string Value { get; set; } = string.Empty;
}
