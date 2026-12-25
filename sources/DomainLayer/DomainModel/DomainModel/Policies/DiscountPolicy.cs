using DomainModel.Entities;

namespace DomainModel.Policies;

/// <summary>Rules for combining the available discounts.</summary>
public static class DiscountPolicy
{
    /// <summary>Finds the discount of each chosen course. Discounts do not add up: the largest one wins.</summary>
    /// <param name="discounts">The available discounts.</param>
    /// <param name="chosenCourseIds">The courses chosen in one semester.</param>
    /// <returns>The percentage for each course that gets a discount.</returns>
    public static IReadOnlyDictionary<int, decimal> FindBestDiscounts(
        IEnumerable<CourseDiscount> discounts,
        IReadOnlyCollection<int> chosenCourseIds)
    {
        ArgumentNullException.ThrowIfNull(discounts);
        ArgumentNullException.ThrowIfNull(chosenCourseIds);

        return discounts
            .Where(d => d.AppliesTo(chosenCourseIds))
            .SelectMany(d => d.Courses.Select(c => (CourseId: c.Id, d.Percentage)))
            .GroupBy(x => x.CourseId)
            .ToDictionary(g => g.Key, g => g.Max(x => x.Percentage));
    }
}
