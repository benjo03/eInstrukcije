namespace Market.Application.Modules.Payments.Payments.Commands.ProcessWebhook;

public sealed class ProcessStripeWebhookCommandValidator : AbstractValidator<ProcessStripeWebhookCommand>
{
    public ProcessStripeWebhookCommandValidator()
    {
        RuleFor(x => x.Payload)
            .NotEmpty().WithMessage("The webhook body is empty.");

        RuleFor(x => x.Signature)
            .NotEmpty().WithMessage("The Stripe-Signature header is missing.");
    }
}
