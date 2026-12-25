using DomainModel.Entities;

namespace DataAccesLibrary.Interfaces;

/// <summary>Gives access to discounts.</summary>
public interface IDiscountRepository
{
    /// <summary>Adds a discount.</summary>
    /// <param name="discount">The discount to add.</param>
    void Add(CourseDiscount discount);

    /// <summary>Gets all discounts, with their courses.</summary>
    /// <returns>The discounts.</returns>
    IReadOnlyList<CourseDiscount> GetAll();

    /// <summary>Checks whether a discount has a given name.</summary>
    /// <param name="name">The name to look for.</param>
    /// <returns><c>true</c> if the name is used.</returns>
    bool NameExists(string name);
}
