namespace Market.Application.Common.Time;

/// <summary>
/// "Now" as wall-clock time in Europe/Sarajevo (D17). Lesson start and end times are stored as wall-clock values,
/// so everything compared with them (future check, "has ended", upcoming) uses this clock.
/// It is built on <see cref="TimeProvider"/>, so tests can fake the time.
/// </summary>
public sealed class SarajevoClock(TimeProvider clock)
{
    private static readonly TimeZoneInfo Zone = FindZone();

    /// <summary>Current Sarajevo wall-clock time (Kind = Unspecified).</summary>
    public DateTime Now => ToLocal(clock.GetUtcNow().UtcDateTime);

    /// <summary>Converts a UTC time to Sarajevo wall-clock time (Kind = Unspecified).</summary>
    public static DateTime ToLocal(DateTime utc)
    {
        var local = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Zone);
        return DateTime.SpecifyKind(local, DateTimeKind.Unspecified);
    }

    // The zone id differs between Linux / macOS (IANA) and Windows.
    private static TimeZoneInfo FindZone()
    {
        foreach (var id in new[] { "Europe/Sarajevo", "Central Europe Standard Time" })
        {
            try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
            catch (TimeZoneNotFoundException) { }
            catch (InvalidTimeZoneException) { }
        }

        throw new InvalidOperationException("The Europe/Sarajevo time zone was not found on this machine.");
    }
}
