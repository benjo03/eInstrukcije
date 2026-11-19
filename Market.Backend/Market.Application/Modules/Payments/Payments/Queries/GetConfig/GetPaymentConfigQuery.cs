namespace Market.Application.Modules.Payments.Payments.Queries.GetConfig;

/// <summary>The Stripe publishable key for the browser. It is served by the backend because no key may be written in a repository file.</summary>
public sealed class GetPaymentConfigQuery : IRequest<GetPaymentConfigQueryDto>;
