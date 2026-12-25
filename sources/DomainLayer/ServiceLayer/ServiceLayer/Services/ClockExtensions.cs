namespace ServiceLayer.Services;

/// <summary>Date helpers for the system clock.</summary>
internal static class ClockExtensions
{
    /// <summary>Gets the current day in the local time zone.</summary>
    /// <param name="clock">The clock to read.</param>
    /// <returns>The current day.</returns>
    public static DateOnly Today(this TimeProvider clock) => DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
}
