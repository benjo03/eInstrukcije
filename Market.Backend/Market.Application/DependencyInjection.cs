using Market.Application.Common.Behaviors;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Market.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        // MediatR only from the Application layer
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));

        // FluentValidation from the Application layer
        services.AddValidatorsFromAssembly(assembly);

        // Pipeline behaviors (npr. ValidationBehavior)
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        // TimeProvider — if used by handlers
        services.AddSingleton(TimeProvider.System);

        // Sarajevo wall-clock "now" for lesson times (D17)
        services.AddSingleton<Market.Application.Common.Time.SarajevoClock>();

        // Reservation -> Payment seam (D11). The Payment step replaces this no-op with the real implementation.
        services.AddScoped<Market.Application.Modules.Scheduling.Reservations.Shared.IReservationPaymentHook,
            Market.Application.Modules.Scheduling.Reservations.Shared.NoReservationPaymentHook>();

        return services;
    }
}