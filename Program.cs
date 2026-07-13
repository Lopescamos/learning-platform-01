using Cortex.Mediator.Commands;
using Cortex.Mediator.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.OpenApi;
using si730ebu20241d958.API.Inventory.Application.Acl;
using si730ebu20241d958.API.Inventory.Application.CommandServices;
using si730ebu20241d958.API.Inventory.Application.Internal.CommandServices;
using si730ebu20241d958.API.Inventory.Application.Internal.QueryServices;
using si730ebu20241d958.API.Inventory.Application.QueryServices;
using si730ebu20241d958.API.Inventory.Domain.Repositories;
using si730ebu20241d958.API.Inventory.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using si730ebu20241d958.API.Inventory.Interfaces.Acl;
using si730ebu20241d958.API.Inventory.Resources;
using si730ebu20241d958.API.Observability.Application.CommandServices;
using si730ebu20241d958.API.Observability.Application.Internal.CommandServices;
using si730ebu20241d958.API.Observability.Domain.Repositories;
using si730ebu20241d958.API.Observability.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using si730ebu20241d958.API.Observability.Resources;
using si730ebu20241d958.API.Shared.Domain.Repositories;
using si730ebu20241d958.API.Shared.Infrastructure.Interfaces.AspNetCore.Configuration;
using si730ebu20241d958.API.Shared.Infrastructure.Mediator.Cortex.Configuration;
using si730ebu20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using si730ebu20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using si730ebu20241d958.API.Shared.Infrastructure.Pipeline.Middleware.Extensions;
using si730ebu20241d958.API.Shared.Resources;
using si730ebu20241d958.API.Shared.Resources.Errors;
using ProblemDetailsFactory = si730ebu20241d958.API.Shared.Interfaces.Rest.ProblemDetails.ProblemDetailsFactory;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllers(options => options.Conventions.Add(new KebabCaseRouteNamingConvention()))
    .AddDataAnnotationsLocalization();

builder.Services.AddProblemDetails();

builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrWhiteSpace(connectionString))
        throw new InvalidOperationException("Database connection string is not set in the configuration.");

    options.UseMySQL(connectionString)
        .UseLoggerFactory(serviceProvider.GetRequiredService<ILoggerFactory>())
        .EnableDetailedErrors();

    if (builder.Environment.IsDevelopment())
        options.EnableSensitiveDataLogging();
});

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

builder.Services.AddSingleton<IStringLocalizer<ErrorMessages>, StringLocalizer<ErrorMessages>>();
builder.Services.AddSingleton<IStringLocalizer<CommonMessages>, StringLocalizer<CommonMessages>>();
builder.Services.AddSingleton<IStringLocalizer<InventoryMessages>, StringLocalizer<InventoryMessages>>();
builder.Services.AddSingleton<IStringLocalizer<ObservabilityMessages>, StringLocalizer<ObservabilityMessages>>();

builder.Services.AddSingleton<ProblemDetailsFactory>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "si730ebu20241d958.API",
        Version = "v1",
        Description = "IRRIOT Embedded IoT System API",
        TermsOfService = new Uri("https://irriot.com/tos"),
        Contact = new OpenApiContact { Name = "Kevin Lopez", Email = "u20241d958@upc.edu.pe" },
        License = new OpenApiLicense
        {
            Name = "Apache 2.0",
            Url = new Uri("https://www.apache.org/licenses/LICENSE-2.0.html")
        }
    });
    options.EnableAnnotations();
});

// Shared Bounded Context
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Inventory Bounded Context
builder.Services.AddScoped<IThingRepository, ThingRepository>();
builder.Services.AddScoped<IThingCommandService, ThingCommandService>();
builder.Services.AddScoped<IThingQueryService, ThingQueryService>();

// Observability Bounded Context
builder.Services.AddScoped<IThingStateRepository, ThingStateRepository>();
builder.Services.AddScoped<IThingStateCommandService, ThingStateCommandService>();

// Anti-Corruption Layer (Inventory exposed to Observability)
builder.Services.AddScoped<IInventoryContextFacade, InventoryContextFacade>();

builder.Services.AddScoped(typeof(ICommandPipelineBehavior<>), typeof(LoggingCommandBehavior<>));
builder.Services.AddCortexMediator([typeof(Program)]);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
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
