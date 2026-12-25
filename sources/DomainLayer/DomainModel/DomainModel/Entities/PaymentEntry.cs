namespace DomainModel.Entities;

/// <summary>A movement of money for a chosen course. The history allows the cost to be computed at any date.</summary>
public class PaymentEntry
{
    /// <summary>Gets or sets the identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the reason for the movement.</summary>
    public PaymentKind Kind { get; set; }

    /// <summary>Gets or sets the amount: positive when paid by the student, negative when given back.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the day of the movement.</summary>
    public DateOnly Date { get; set; }
}
