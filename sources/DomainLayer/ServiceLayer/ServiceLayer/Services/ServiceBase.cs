using DataAccesLibrary.Interfaces;
using DomainModel.Entities;
using DomainModel.Exceptions;
using FluentValidation;
using log4net;

namespace ServiceLayer.Services;

/// <summary>Validation, lookup and logging shared by all services.</summary>
public abstract class ServiceBase
{
    /// <summary>Initializes a new instance of the <see cref="ServiceBase"/> class.</summary>
    protected ServiceBase() => Log = LogManager.GetLogger(GetType());

    /// <summary>Gets the logger. It writes nothing unless the application configures log4net.</summary>
    protected ILog Log { get; }

    /// <summary>Validates an object and throws if it is not valid.</summary>
    /// <typeparam name="T">The type of the object.</typeparam>
    /// <param name="validator">The validator to use.</param>
    /// <param name="instance">The object to validate.</param>
    /// <param name="ruleSets">The rule sets to check, or none for a complete validation.</param>
    /// <exception cref="ValidationException">The object is not valid.</exception>
    protected void Validate<T>(IValidator<T> validator, T instance, params string[] ruleSets)
    {
        ArgumentNullException.ThrowIfNull(instance);

        var result = validator.Validate(instance, options =>
        {
            if (ruleSets.Length == 0)
            {
                options.IncludeAllRuleSets();
            }
            else
            {
                options.IncludeRuleSets(ruleSets);
            }
        });

        if (!result.IsValid)
        {
            // Only property names are logged, because the messages may contain personal data.
            var properties = string.Join(", ", result.Errors.Select(e => e.PropertyName).Distinct());
            Log.Warn($"Invalid {typeof(T).Name}: {properties}.");
            throw new ValidationException(result.Errors);
        }
    }

    /// <summary>Logs a broken rule and creates the exception for it.</summary>
    /// <param name="message">The rule that was broken.</param>
    /// <returns>The exception to throw.</returns>
    protected BusinessRuleException Reject(string message)
    {
        Log.Warn($"Rejected: {message}");
        return new BusinessRuleException(message);
    }

    /// <summary>Returns an entity, or throws if it was not found.</summary>
    /// <typeparam name="T">The type of the entity.</typeparam>
    /// <param name="entity">The result of the lookup.</param>
    /// <param name="key">The key used for the lookup.</param>
    /// <returns>The entity.</returns>
    /// <exception cref="EntityNotFoundException">The entity was not found.</exception>
    protected T Require<T>(T? entity, object key)
        where T : class
    {
        if (entity is null)
        {
            Log.Warn($"{typeof(T).Name} '{key}' was not found.");
            throw new EntityNotFoundException(typeof(T).Name, key);
        }

        return entity;
    }

    /// <summary>Loads several courses and throws if one of them does not exist or is repeated.</summary>
    /// <param name="repository">The course repository.</param>
    /// <param name="courseIds">The identifiers of the courses.</param>
    /// <returns>The courses, in the given order.</returns>
    protected List<Course> RequireCourses(ICourseRepository repository, IEnumerable<int> courseIds)
    {
        ArgumentNullException.ThrowIfNull(courseIds);
        var ids = courseIds.ToList();
        if (ids.Distinct().Count() != ids.Count)
        {
            throw Reject("The same course was specified more than once.");
        }

        return ids.Select(id => Require(repository.GetById(id), id)).ToList();
    }
}
