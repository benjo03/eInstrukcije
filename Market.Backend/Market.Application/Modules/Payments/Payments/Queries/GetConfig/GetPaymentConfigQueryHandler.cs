namespace Market.Application.Modules.Payments.Payments.Queries.GetConfig;

public sealed class GetPaymentConfigQueryHandler(IPaymentGateway gateway)
    : IRequestHandler<GetPaymentConfigQuery, GetPaymentConfigQueryDto>
{
    public Task<GetPaymentConfigQueryDto> Handle(GetPaymentConfigQuery request, CancellationToken ct)
        => Task.FromResult(new GetPaymentConfigQueryDto { PublishableKey = gateway.GetPublishableKey() });
}
