using Cortex.Mediator.Commands;
using Cortex.Mediator.DependencyInjection;
using eb12258u20241d958.API.Assets.Application.CommandServices;
using eb12258u20241d958.API.Assets.Application.Internal.CommandServices;
using eb12258u20241d958.API.Assets.Application.Internal.QueryServices;
using eb12258u20241d958.API.Assets.Application.QueryServices;
using eb12258u20241d958.API.Assets.Application.Acl;
using eb12258u20241d958.API.Assets.Domain.Repositories;
using eb12258u20241d958.API.Assets.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using eb12258u20241d958.API.Assets.Interfaces.Acl;
using eb12258u20241d958.API.Assets.Resources;
using eb12258u20241d958.API.Operations.Application.CommandServices;
using eb12258u20241d958.API.Operations.Application.Internal.CommandServices;
using eb12258u20241d958.API.Operations.Domain.Model.Entities;
using eb12258u20241d958.API.Operations.Domain.Repositories;
using eb12258u20241d958.API.Operations.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using eb12258u20241d958.API.Operations.Resources;
using eb12258u20241d958.API.Shared.Domain.Repositories;
using eb12258u20241d958.API.Shared.Infrastructure.Interfaces.AspNetCore.Configuration;
using eb12258u20241d958.API.Shared.Infrastructure.Mediator.Cortex.Configuration;
using eb12258u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using eb12258u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using eb12258u20241d958.API.Shared.Infrastructure.Pipeline.Middleware.Extensions;
using eb12258u20241d958.API.Shared.Resources;
using eb12258u20241d958.API.Shared.Resources.Errors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.OpenApi;
using ProblemDetailsFactory = eb12258u20241d958.API.Shared.Interfaces.Rest.ProblemDetails.ProblemDetailsFactory;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllers(options => options.Conventions.Add(new KebabCaseRouteNamingConvention()))
    .AddDataAnnotationsLocalization();

builder.Services.AddProblemDetails();

// Add Database Connection with automatic seeding of Students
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
            var studentSet = context.Set<Student>();
            if (studentSet.Any()) return;

            studentSet.AddRange(
                new Student("Emma", "Smith", 1, 101),
                new Student("Liam", "Smith", 1, 101),
                new Student("Olivia", "Johnson", 1, 102),
                new Student("Noah", "Johnson", 1, 102),
                new Student("Ava", "Wilson", 2, 103),
                new Student("James", "Wilson", 2, 103),
                new Student("Sophia", "Anderson", 2, 104),
                new Student("William", "Anderson", 2, 104),
                new Student("Isabella", "Jackson", 3, 105),
                new Student("Lucas", "Jackson", 3, 105)
            );
            context.SaveChanges();
        })
        .UseAsyncSeeding(async (context, _, cancellationToken) =>
        {
            var studentSet = context.Set<Student>();
            if (await studentSet.AnyAsync(cancellationToken)) return;

            studentSet.AddRange(
                new Student("Emma", "Smith", 1, 101),
                new Student("Liam", "Smith", 1, 101),
                new Student("Olivia", "Johnson", 1, 102),
                new Student("Noah", "Johnson", 1, 102),
                new Student("Ava", "Wilson", 2, 103),
                new Student("James", "Wilson", 2, 103),
                new Student("Sophia", "Anderson", 2, 104),
                new Student("William", "Anderson", 2, 104),
                new Student("Isabella", "Jackson", 3, 105),
                new Student("Lucas", "Jackson", 3, 105)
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
builder.Services.AddSingleton<IStringLocalizer<AssetsMessages>, StringLocalizer<AssetsMessages>>();
builder.Services.AddSingleton<IStringLocalizer<OperationsMessages>, StringLocalizer<OperationsMessages>>();

builder.Services.AddSingleton<ProblemDetailsFactory>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1",
        new OpenApiInfo
        {
            Title = "eb12258u20241d958.API",
            Version = "v1",
            Description = "FIRSTstudent Manufacturing Platform API",
            TermsOfService = new Uri("https://firststudentinc.com/tos"),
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

// Assets Bounded Context
builder.Services.AddScoped<IBusRepository, BusRepository>();
builder.Services.AddScoped<IBusCommandService, BusCommandService>();
builder.Services.AddScoped<IBusQueryService, BusQueryService>();
builder.Services.AddScoped<IAssetsContextFacade, AssetsContextFacade>();

// Operations Bounded Context
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IAssignmentRepository, AssignmentRepository>();
builder.Services.AddScoped<IAssignmentCommandService, AssignmentCommandService>();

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
