namespace ServiceLayer.Models;

/// <summary>The cost of one course in a selection.</summary>
/// <param name="CourseId">The identifier of the course.</param>
/// <param name="CourseName">The name of the course.</param>
/// <param name="BaseCost">The cost before the discount.</param>
/// <param name="DiscountPercentage">The granted discount.</param>
/// <param name="FinalCost">The cost to pay.</param>
public record SelectedCourseCost(
    int CourseId, string CourseName, decimal BaseCost, decimal DiscountPercentage, decimal FinalCost);
