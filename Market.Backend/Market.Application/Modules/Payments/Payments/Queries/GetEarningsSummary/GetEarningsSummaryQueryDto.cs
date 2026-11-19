namespace Market.Application.Modules.Payments.Payments.Queries.GetEarningsSummary;

public sealed class GetEarningsSummaryQueryDto
{
    /// <summary>Sum of the tutor's share of every Succeeded payment.</summary>
    public required decimal EarnedAmount { get; init; }

    /// <summary>Part of <see cref="EarnedAmount"/> that an admin has marked as paid out.</summary>
    public required decimal PaidOutAmount { get; init; }

    /// <summary>Tutor's share of payments that are still Pending (approved, not paid yet).</summary>
    public required decimal PendingAmount { get; init; }

    public required decimal RefundedAmount { get; init; }
    public required int SucceededCount { get; init; }
    public required int PendingCount { get; init; }
}
