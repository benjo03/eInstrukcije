using Market.Application.Modules.Payments.Shared;

namespace Market.Application.Modules.Payments.Payments.Queries.ListMy;

/// <summary>The logged-in student's own payments. The student comes from the token; there is no id in the request (professor item 18).</summary>
public sealed class ListMyPaymentsQuery : PaymentListQueryBase<PaymentListItemDto>;
