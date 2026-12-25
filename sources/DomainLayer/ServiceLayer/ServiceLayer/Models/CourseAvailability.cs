namespace ServiceLayer.Models;

/// <summary>Tells a student whether a course of the current semester can be chosen.</summary>
/// <param name="CourseId">The identifier of the course.</param>
/// <param name="CourseName">The name of the course.</param>
/// <param name="Credits">The credits of the course.</param>
/// <param name="Cost">The cost before discounts.</param>
/// <param name="Problems">The reasons why the course cannot be chosen.</param>
public record CourseAvailability(
    int CourseId, string CourseName, int Credits, decimal Cost, IReadOnlyList<string> Problems)
{
    /// <summary>Gets a value indicating whether the course can be chosen.</summary>
    public bool CanBeChosen => Problems.Count == 0;
}
