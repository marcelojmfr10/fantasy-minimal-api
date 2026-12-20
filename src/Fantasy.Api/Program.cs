using Fantasy.Api.Common.Mail;
using Fantasy.Shared.Realtime;
using Microsoft.AspNetCore.SignalR;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(x =>
{
    x.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    // Los esquemas OpenAPI de las entidades (grafo muy enlazado) superan los 64 niveles por defecto.
    x.SerializerOptions.MaxDepth = 256;
});
builder.Services.AddOpenApi(options => options.AddDocumentTransformer((document, _, _) =>
{
    document.Components ??= new OpenApiComponents();
    document.Components.SecuritySchemes = new Dictionary<string, IOpenApiSecurityScheme>
    {
        ["Bearer"] = new OpenApiSecurityScheme { Type = SecuritySchemeType.Http, Scheme = "bearer" }
    };
    return Task.CompletedTask;
}));

builder.Services.AddDbContextPool<DataContext>(x =>
    x.UseSqlServer("name=DatabaseConnection", sql => sql.EnableRetryOnFailure()));
builder.Services.AddResponseCompression(x => x.EnableForHttps = true);
builder.Services.AddCors();

// Fuera de desarrollo no se registra cada sentencia SQL.
if (!builder.Environment.IsDevelopment())
{
    builder.Logging.AddFilter("Microsoft.EntityFrameworkCore.Database.Command", LogLevel.Warning);
}

builder.Services.AddFantasyAuth(builder.Configuration);
builder.Services.AddSignalR();
builder.Services.AddSingleton<IUserIdProvider, EmailUserIdProvider>();
builder.Services.AddScoped<IRealtimeNotifier, RealtimeNotifier>();
builder.Services.AddScoped<IFileStorage, FileStorage>();
builder.Services.AddScoped<IMailHelper, MailHelper>();
builder.Services.AddTransient<SeedDb>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<SeedDb>().SeedAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseResponseCompression();

// Orígenes permitidos (AllowedOrigins__0, AllowedOrigins__1...). Sin configurar se permite cualquiera.
var allowedOrigins = app.Configuration.GetSection("AllowedOrigins").Get<string[]>();
app.UseCors(x =>
{
    x.AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials()
        .SetPreflightMaxAge(TimeSpan.FromHours(1));

    if (allowedOrigins is { Length: > 0 })
    {
        x.WithOrigins(allowedOrigins);
    }
    else
    {
        x.SetIsOriginAllowed(_ => true);
    }
});

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapFeatures();
app.MapHub<FantasyHub>(HubEvents.Path);

app.Run();
