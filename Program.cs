using Cortex.Mediator.Commands;
using Cortex.Mediator.DependencyInjection;
using LetPot.Platform.u20241d958.Allocation.Application.Acl;
using LetPot.Platform.u20241d958.Allocation.Application.QueryServices;
using LetPot.Platform.u20241d958.Allocation.Application.Internal.QueryServices;
using LetPot.Platform.u20241d958.Allocation.Domain.Model.Aggregates;
using LetPot.Platform.u20241d958.Allocation.Domain.Repositories;
using LetPot.Platform.u20241d958.Allocation.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using LetPot.Platform.u20241d958.Allocation.Interfaces.Acl;
using LetPot.Platform.u20241d958.Allocation.Resources;
using LetPot.Platform.u20241d958.Shared.Domain.Model.ValueObjects;
using LetPot.Platform.u20241d958.Shared.Domain.Repositories;
using LetPot.Platform.u20241d958.Shared.Infrastructure.Interfaces.AspNetCore.Configuration;
using LetPot.Platform.u20241d958.Shared.Infrastructure.Mediator.Cortex.Configuration;
using LetPot.Platform.u20241d958.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using LetPot.Platform.u20241d958.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using LetPot.Platform.u20241d958.Shared.Infrastructure.Pipeline.Middleware.Extensions;
using LetPot.Platform.u20241d958.Shared.Resources;
using LetPot.Platform.u20241d958.Shared.Resources.Errors;
using LetPot.Platform.u20241d958.Telemetry.Application.CommandServices;
using LetPot.Platform.u20241d958.Telemetry.Application.Internal.CommandServices;
using LetPot.Platform.u20241d958.Telemetry.Domain.Repositories;
using LetPot.Platform.u20241d958.Telemetry.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using LetPot.Platform.u20241d958.Telemetry.Resources;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.OpenApi;
using ProblemDetailsFactory = LetPot.Platform.u20241d958.Shared.Interfaces.Rest.ProblemDetails.ProblemDetailsFactory;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllers(options => options.Conventions.Add(new KebabCaseRouteNamingConvention()))
    .AddDataAnnotationsLocalization();

builder.Services.AddProblemDetails();

// Add Database Connection with automatic seeding of Pots
builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
{
    var connectionStringTemplate = builder.Configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrWhiteSpace(connectionStringTemplate))
        throw new InvalidOperationException("Database connection string is not set in the configuration.");

    var connectionString = Environment.ExpandEnvironmentVariables(connectionStringTemplate);
    if (string.IsNullOrWhiteSpace(connectionString))
        throw new InvalidOperationException("Database connection string is not set in the configuration.");

    options.UseMySQL(connectionString)
        .UseLoggerFactory(serviceProvider.GetRequiredService<ILoggerFactory>())
        .EnableDetailedErrors()
        .UseSeeding((context, _) =>
        {
            var potSet = context.Set<Pot>();
            if (potSet.Any()) return;

            potSet.AddRange(
                new Pot(new MacAddress("67-E0-B5-2B-DB-67"), 2, 40.0m),
                new Pot(new MacAddress("69-3D-91-E2-AA-DC"), 4, 70.0m),
                new Pot(new MacAddress("37-AA-35-CE-E6-C2"), 3, 45.5m),
                new Pot(new MacAddress("FA-8C-71-C2-C4-79"), 1, 57.5m)
            );
            context.SaveChanges();
        })
        .UseAsyncSeeding(async (context, _, cancellationToken) =>
        {
            var potSet = context.Set<Pot>();
            if (await potSet.AnyAsync(cancellationToken)) return;

            potSet.AddRange(
                new Pot(new MacAddress("67-E0-B5-2B-DB-67"), 2, 40.0m),
                new Pot(new MacAddress("69-3D-91-E2-AA-DC"), 4, 70.0m),
                new Pot(new MacAddress("37-AA-35-CE-E6-C2"), 3, 45.5m),
                new Pot(new MacAddress("FA-8C-71-C2-C4-79"), 1, 57.5m)
            );
            await context.SaveChangesAsync(cancellationToken);
        });

    if (builder.Environment.IsDevelopment())
        options.EnableSensitiveDataLogging();
});

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

// Explicitly register IStringLocalizer for ErrorMessages and Commons
builder.Services.AddSingleton<IStringLocalizer<ErrorMessages>, StringLocalizer<ErrorMessages>>();
builder.Services.AddSingleton<IStringLocalizer<CommonMessages>, StringLocalizer<CommonMessages>>();
builder.Services.AddSingleton<IStringLocalizer<TelemetryMessages>, StringLocalizer<TelemetryMessages>>();
builder.Services.AddSingleton<IStringLocalizer<AllocationMessages>, StringLocalizer<AllocationMessages>>();

builder.Services.AddSingleton<ProblemDetailsFactory>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1",
        new OpenApiInfo
        {
            Title = "LetPot.Platform.u20241d958",
            Version = "v1",
            Description = "LetPot Operation Data System API",
            TermsOfService = new Uri("https://letpot.com/tos"),
            Contact = new OpenApiContact
            {
                Name = "Kevin Lopez",
                Email = "u20241d958@upc.edu.pe"
            },
            License = new OpenApiLicense
            {
                Name = "Apache 2.0",
                Url = new Uri("https://www.apache.org/licenses/LICENSE-2.0.html")
            }
        });
    options.EnableAnnotations();
});

// Dependency Injection

// Shared Bounded Context
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Telemetry Bounded Context
builder.Services.AddScoped<IDataRecordRepository, DataRecordRepository>();
builder.Services.AddScoped<IDataRecordCommandService, DataRecordCommandService>();

// Allocation Bounded Context
builder.Services.AddScoped<IPotRepository, PotRepository>();
builder.Services.AddScoped<IPotQueryService, PotQueryService>();

// Anti-Corruption Layer
builder.Services.AddScoped<IAllocationContextFacade, AllocationContextFacade>();

// Mediator Configuration
builder.Services.AddScoped(typeof(ICommandPipelineBehavior<>), typeof(LoggingCommandBehavior<>));
builder.Services.AddCortexMediator([typeof(Program)]);

var app = builder.Build();

// Apply pending migrations on startup (triggers seeding)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    context.Database.Migrate();
}

app.UseGlobalExceptionHandler();

var supportedCultures = new[] { "en", "en-US", "es", "es-PE" };
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture(supportedCultures[0])
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);

app.UseRequestLocalization(localizationOptions);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
