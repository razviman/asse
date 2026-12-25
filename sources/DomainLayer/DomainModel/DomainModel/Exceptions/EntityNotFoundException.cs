namespace DomainModel.Exceptions;

/// <summary>Thrown when a referenced entity does not exist.</summary>
public class EntityNotFoundException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="EntityNotFoundException"/> class.</summary>
    /// <param name="entityName">The kind of entity that was looked up.</param>
    /// <param name="key">The key used for the lookup.</param>
    public EntityNotFoundException(string entityName, object key)
        : base($"{entityName} '{key}' does not exist.")
    {
        EntityName = entityName;
        Key = key;
    }

    /// <summary>Gets the kind of entity that was looked up.</summary>
    public string EntityName { get; }

    /// <summary>Gets the key used for the lookup.</summary>
    public object Key { get; }
}
