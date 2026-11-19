using Market.Application.Modules.Payments.Shared;

namespace Market.Application.Modules.Payments.Payments.Queries.ListEarnings;

/// <summary>The logged-in tutor's payments (earnings). The tutor comes from the token; there is no id in the request.</summary>
public sealed class ListMyEarningsQuery : PaymentListQueryBase<PaymentListItemDto>;
