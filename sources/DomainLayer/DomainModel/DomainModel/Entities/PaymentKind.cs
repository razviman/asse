namespace DomainModel.Entities;

/// <summary>The reason for a movement of money.</summary>
public enum PaymentKind
{
    /// <summary>The full cost, paid when the course is chosen.</summary>
    Charge = 0,

    /// <summary>A reduction granted for a combination of courses.</summary>
    Discount = 1,

    /// <summary>The part of the cost returned when the course is definitively failed.</summary>
    Refund = 2,
}
