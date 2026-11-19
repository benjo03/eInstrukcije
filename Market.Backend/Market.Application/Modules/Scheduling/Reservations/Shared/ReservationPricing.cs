namespace Market.Application.Modules.Scheduling.Reservations.Shared;

/// <summary>Amounts of one reservation. The currency is not applied here (see Technical debt: KM vs EUR).</summary>
public sealed record ReservationPrice(decimal Amount, decimal SystemFee, decimal TutorAmount);

/// <summary>
/// The ONE place that calculates the price of a lesson (professor items 10 and 11): the tutor's decimal HourlyRate times the
/// lesson length in hours (TotalMinutes, never .Minutes), and the one system fee percentage. Nothing is parsed from text.
/// </summary>
public static class ReservationPricing
{
    public const int SystemFeePercent = 10;

    public static ReservationPrice Calculate(decimal hourlyRate, DateTime start, DateTime end)
    {
        var minutes = (decimal)(end - start).TotalMinutes;
        var amount = Math.Round(hourlyRate * minutes / 60m, 2, MidpointRounding.AwayFromZero);
        var fee = Math.Round(amount * SystemFeePercent / 100m, 2, MidpointRounding.AwayFromZero);

        return new ReservationPrice(amount, fee, amount - fee);
    }
}
