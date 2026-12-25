namespace ServiceLayer.Models;

/// <summary>The result of checking a selection of courses, before it is saved.</summary>
/// <param name="Courses">The cost of each new course.</param>
/// <param name="TotalCredits">The credits taken in the semester, including courses chosen earlier.</param>
/// <param name="MinimumCredits">The credits required by the semester.</param>
/// <param name="EarlierCoursesReduction">The amount given back for courses chosen earlier that now get a discount.</param>
/// <param name="Currency">The currency of all amounts.</param>
/// <param name="Problems">The rules broken by the selection.</param>
public record SelectionPreview(
    IReadOnlyList<SelectedCourseCost> Courses,
    int TotalCredits,
    int MinimumCredits,
    decimal EarlierCoursesReduction,
    string Currency,
    IReadOnlyList<string> Problems)
{
    /// <summary>Gets a value indicating whether the selection can be saved.</summary>
    public bool IsValid => Problems.Count == 0;

    /// <summary>Gets the amount the student has to pay now. Negative if more is given back than charged.</summary>
    public decimal AmountDue => Courses.Sum(c => c.FinalCost) - EarlierCoursesReduction;
}
