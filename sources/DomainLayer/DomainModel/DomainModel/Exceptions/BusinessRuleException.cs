namespace DomainModel.Exceptions;

/// <summary>Thrown when an operation is well formed but breaks a rule of the educational system.</summary>
public class BusinessRuleException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="BusinessRuleException"/> class.</summary>
    /// <param name="message">The rule that was broken.</param>
    public BusinessRuleException(string message)
        : base(message)
    {
    }
}
