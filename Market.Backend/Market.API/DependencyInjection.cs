using Market.Infrastructure.Common;
using Market.Shared.Dtos;
using Market.Shared.Options;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

namespace Market.API;

/// <summary>
/// Names of the authorization policies, used in [Authorize(Policy = ...)].
/// </summary>
public static class AuthPolicies
{
    public const string Admin = "Admin";
    public const string Tutor = "Tutor";
    public const string Student = "Student";
}

public static class DependencyInjection
{
    /// <summary>Path of the SignalR chat hub (mapped in Program.cs).</summary>
    public const string ChatHubPath = "/hubs/chat";

    public static IServiceCollection AddAPI(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment env)
    {
        // Controllers + uniform BadRequest
        services.AddControllers()
            .ConfigureApiBehaviorOptions(opts =>
            {
                opts.InvalidModelStateResponseFactory = ctx =>
                {
                    var msg = string.Join("; ",
                        ctx.ModelState.Values.SelectMany(v => v.Errors)
                                             .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage)
                                                 ? "Validation error"
                                                 : e.ErrorMessage));
                    return new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(new ErrorDto
                    {
                        Code = "validation.failed",
                        Message = msg
                    });
                };
            });

        // Typed options + validation on startup
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // JWT auth (reads from IOptions<JwtOptions>)
        services.AddAuthentication(o =>
        {
            o.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            o.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer((o) =>
        {
            var jwt = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()!;

            o.TokenValidationParameters = new()
            {
                ValidateIssuer = true,
                ValidIssuer = jwt.Issuer,
                ValidateAudience = true,
                ValidAudience = jwt.Audience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };

            // Browsers cannot set an Authorization header on a WebSocket, so SignalR sends the token as ?access_token=...
            // It is read only for the chat hub path; every REST endpoint still needs the header.
            o.Events = new JwtBearerEvents
            {
                OnMessageReceived = ctx =>
                {
                    var token = ctx.Request.Query["access_token"];
                    if (!string.IsNullOrEmpty(token)
                        && ctx.HttpContext.Request.Path.StartsWithSegments(ChatHubPath, StringComparison.OrdinalIgnoreCase))
                    {
                        ctx.Token = token;
                    }

                    return Task.CompletedTask;
                }
            };
        });

        // Chat: SignalR is part of the ASP.NET Core shared framework (no package). The hub only pushes; sending is REST.
        services.AddSignalR();
        services.AddScoped<Market.Application.Abstractions.IChatNotifier, Market.API.Hubs.SignalRChatNotifier>();

        services.AddAuthorization(o =>
        {
            o.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();

            // Role policies (flags come from the JWT claims is_admin / is_tutor / is_student)
            o.AddPolicy(AuthPolicies.Admin, p => p.RequireAuthenticatedUser().RequireClaim("is_admin", "true"));
            o.AddPolicy(AuthPolicies.Tutor, p => p.RequireAuthenticatedUser().RequireClaim("is_tutor", "true"));
            o.AddPolicy(AuthPolicies.Student, p => p.RequireAuthenticatedUser().RequireClaim("is_student", "true"));
        });

        // Swagger with Bearer auth
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "Market API", Version = "v1" });
            var xml = Path.Combine(AppContext.BaseDirectory, "Market.API.xml");
            if (File.Exists(xml))
                c.IncludeXmlComments(xml, includeControllerXmlComments: true);

            var bearer = new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Description = "Unesi JWT token. Format: **Bearer {token}**",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            };
            c.AddSecurityDefinition("Bearer", bearer);
            c.AddSecurityRequirement(new OpenApiSecurityRequirement { { bearer, Array.Empty<string>() } });
        });

        services.AddExceptionHandler<MarketExceptionHandler>();
        services.AddProblemDetails();

        return services;
    }
}