using Fantasy.Shared.Realtime;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Fantasy.Api.Common.Auth;

public static class Policies
{
    public const string Admin = nameof(UserType.Admin);
}

public static class AuthExtensions
{
    public static bool IsAdmin(this ClaimsPrincipal user) => user.IsInRole(nameof(UserType.Admin));

    /// <summary>El token identifica al usuario por correo.</summary>
    public static string Email(this ClaimsPrincipal user) => user.Identity!.Name!;

    public static SymmetricSecurityKey JwtKey(this IConfiguration configuration) =>
        new(Encoding.UTF8.GetBytes(configuration["jwtKey"] ?? throw new InvalidOperationException("Falta jwtKey.")));

    public static IServiceCollection AddFantasyAuth(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddIdentity<User, IdentityRole>(x =>
        {
            x.Tokens.AuthenticatorTokenProvider = TokenOptions.DefaultAuthenticatorProvider;
            x.SignIn.RequireConfirmedEmail = true;
            x.User.RequireUniqueEmail = true;
            x.Password.RequireDigit = true;
            x.Password.RequiredUniqueChars = 0;
            x.Password.RequireLowercase = true;
            x.Password.RequireNonAlphanumeric = true;
            x.Password.RequireUppercase = true;
            x.Password.RequiredLength = 8;
            x.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            x.Lockout.MaxFailedAccessAttempts = 3;
            x.Lockout.AllowedForNewUsers = true;
        })
            .AddEntityFrameworkStores<DataContext>()
            .AddDefaultTokenProviders();

        // AddIdentity deja las cookies por defecto: aquí todo es JWT.
        services.AddAuthentication(x =>
        {
            x.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            x.DefaultForbidScheme = JwtBearerDefaults.AuthenticationScheme;
        })
            .AddJwtBearer(x =>
            {
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = configuration.JwtKey(),
                    ClockSkew = TimeSpan.Zero
                };
                // El navegador no permite cabeceras en WebSockets: SignalR manda el token en la query.
                x.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var token = context.Request.Query["access_token"];
                        if (!string.IsNullOrEmpty(token) && context.HttpContext.Request.Path.StartsWithSegments(HubEvents.Path))
                        {
                            context.Token = token;
                        }
                        return Task.CompletedTask;
                    }
                };
            });

        services.AddAuthorizationBuilder()
            .AddPolicy(Policies.Admin, x => x.RequireRole(nameof(UserType.Admin)));
        services.AddScoped<TokenService>();

        return services;
    }
}
