using System.Net.Mime;
using BackendPlatform.API.Iam.Application.CommandServices;
using BackendPlatform.API.Iam.Application.Internal.CommandServices;
using BackendPlatform.API.Iam.Application.Internal.OutboundServices;
using BackendPlatform.API.Iam.Application.Internal.QueryServices;
using BackendPlatform.API.Iam.Application.QueryServices;
using BackendPlatform.API.Iam.Domain.Repositories;
using BackendPlatform.API.Iam.Infrastructure.Hashing.BCrypt.Services;
using BackendPlatform.API.Iam.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using BackendPlatform.API.Iam.Infrastructure.Persistence.EntityFrameworkCore.Seeders;
using BackendPlatform.API.Iam.Infrastructure.Pipeline.Middleware.Extensions;
using BackendPlatform.API.Iam.Infrastructure.Tokens.Jwt.Configuration;
using BackendPlatform.API.Iam.Infrastructure.Tokens.Jwt.Services;
using BackendPlatform.API.Nutrition.Application.CommandServices;
using BackendPlatform.API.Nutrition.Application.Internal.CommandServices;
using BackendPlatform.API.Nutrition.Application.Internal.QueryServices;
using BackendPlatform.API.Nutrition.Application.QueryServices;
using BackendPlatform.API.Nutrition.Domain.Model.Commands;
using BackendPlatform.API.Nutrition.Domain.Repositories;
using BackendPlatform.API.Nutrition.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using BackendPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using BackendPlatform.API.Shared.Interfaces.ASP.Configuration;
using Microsoft.EntityFrameworkCore;
using BackendPlatform.API.Resources;
using BackendPlatform.API.Shared.Domain.Repositories;
using BackendPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using BackendPlatform.API.UserProfileManagement.Application.CommandServices;
using BackendPlatform.API.UserProfileManagement.Application.Internal.CommandServices;
using BackendPlatform.API.UserProfileManagement.Application.Internal.QueryServices;
using BackendPlatform.API.UserProfileManagement.Application.QueryServices;
using BackendPlatform.API.UserProfileManagement.Domain.Repositories;
using BackendPlatform.API.UserProfileManagement.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using BackendPlatform.API.ProgressMonitoring.Application.Internal.CommandServices;
using BackendPlatform.API.ProgressMonitoring.Application.Internal.QueryServices;
using BackendPlatform.API.ProgressMonitoring.Domain.Repositories;
using BackendPlatform.API.ProgressMonitoring.Domain.Services;
using BackendPlatform.API.ProgressMonitoring.Infrastructure.Persistence.EFC.Repositories;
using BackendPlatform.API.UserProfileManagement.Infrastructure.Persistence.EntityFrameworkCore.Seeders;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.Localization;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Configure Lower Case URLs
builder.Services.AddRouting(options => options.LowercaseUrls = true);

// Add CORS Policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllPolicy",
        policy => policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

// Localization Configuration
builder.Services.AddLocalization();

builder.Services.AddOpenApi();

//Configure Kebab Case Naming Convention for Controllers
builder.Services.AddControllers(options => options.Conventions.Add(new KebabCaseRouteNamingConvention()))
    .AddDataAnnotationsLocalization(options => 
        options.DataAnnotationLocalizerProvider = (_, factory) => factory.Create(typeof(SharedResource)))
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var localizer = context.HttpContext.RequestServices
                .GetRequiredService<IStringLocalizer<SharedResource>>();
            var problemDetailsFactory = context.HttpContext.RequestServices
                .GetRequiredService<ProblemDetailsFactory>();
            var problemDetails = problemDetailsFactory.CreateValidationProblemDetails(
                context.HttpContext,
                context.ModelState,
                statusCode: StatusCodes.Status400BadRequest,
                title: localizer["InvalidModelStateTitle"].Value);

            var result = new BadRequestObjectResult(problemDetails);
            result.ContentTypes.Add(MediaTypeNames.Application.Json);
            return result;
        };
    });

// Register RFC 7807 ProblemDetails Payloads for centralized exception handling and error reporting
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        if (context.ProblemDetails.Status is null or >= 500)
        {
            var localizer = context.HttpContext.RequestServices
                .GetRequiredService<IStringLocalizer<SharedResource>>();
            context.ProblemDetails.Title = localizer["UnexpectedServerError"].Value;
            context.ProblemDetails.Detail = localizer["UnexpectedErrorProcessingRequest"].Value;
        }
    };
});

// Generate the OpenAPI document with ASP.NET Core's built-in support
/*builder.Services.AddOpenApi(options =>
{
    options.AddOperationTransformer(LocalizedOpenApiAssembler.TransformOperationAsync);
    options.AddSchemaTransformer(LocalizedOpenApiAssembler.TransformSchemaAsync);
});*/

// Add Database Connection

builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
{
    
    var connectionStringTemplate = builder.Configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrEmpty(connectionStringTemplate))
        throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    
    var connectionString = Environment.ExpandEnvironmentVariables(connectionStringTemplate);
    if (string.IsNullOrEmpty(connectionString))
        throw new InvalidOperationException("Connection string 'DefaultConnection' is empty after expanding environment variables.");

    options.UseMySQL(connectionString)
        .UseLoggerFactory(serviceProvider.GetRequiredService<ILoggerFactory>())
        .EnableDetailedErrors();

    if (builder.Environment.IsDevelopment())
        options.EnableSensitiveDataLogging();
});

// Configure Dependency Injection

// IAM
builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddScoped<IUserCommandService, UserCommandService>();
builder.Services.AddScoped<IUserQueryService, UserQueryService>();

builder.Services.AddScoped<IHashingService, HashingService>();
builder.Services.AddScoped<ITokenService, TokenService>();

builder.Services.AddScoped<IamSeeder>();

builder.Services.Configure<TokenSettings>(builder.Configuration.GetSection("TokenSettings"));

// Progress Monitoring
builder.Services.AddScoped<IProgressEntryCommandService, ProgressEntryCommandService>();
builder.Services.AddScoped<IProgressEntryQueryService, ProgressEntryQueryService>();
builder.Services.AddScoped<IProgressEntryRepository, ProgressEntryRepository>();

// Shared bounded context Injection Configuration
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Nutrition Bounded Context 
builder.Services.AddScoped<INutritionPlanRepository, NutritionPlanRepository>();
builder.Services.AddScoped<IMealPlanRepository, MealPlanRepository>();
builder.Services.AddScoped<IFoodRecommendationRepository, FoodRecommendationRepository>();

builder.Services.AddScoped<INutritionPlanCommandService, NutritionPlanCommandService>();
builder.Services.AddScoped<INutritionPlanQueryService, NutritionPlanQueryService>();

builder.Services.AddScoped<IMealPlanCommandService, MealPlanCommandService>();
builder.Services.AddScoped<IMealPlanQueryService, MealPlanQueryService>();

builder.Services.AddScoped<IFoodRecommendationCommandService, FoodRecommendationCommandService>();
builder.Services.AddScoped<IFoodRecommendationQueryService, FoodRecommendationQueryService>();

builder.Services.AddSingleton<BackendPlatform.API.Shared.Interfaces.Rest.ProblemDetails.ProblemDetailsFactory>();

// User Profile Management
builder.Services.AddScoped<IPatientProfileRepository, PatientProfileRepository>();
builder.Services.AddScoped<INutritionistProfileRepository, NutritionistProfileRepository>();

builder.Services.AddScoped<IPatientProfileCommandService, PatientProfileCommandService>();
builder.Services.AddScoped<INutritionistProfileCommandService, NutritionistProfileCommandService>();
builder.Services.AddScoped<IPatientProfileQueryService, PatientProfileQueryService>();
builder.Services.AddScoped<INutritionistProfileQueryService, NutritionistProfileQueryService>();

builder.Services.AddScoped<UserProfileManagementSeeder>();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await context.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    await using var seedScope = app.Services.CreateAsyncScope();

    var iamSeeder = seedScope.ServiceProvider.GetRequiredService<IamSeeder>();

    var userIds = await iamSeeder.SeedAsync(CancellationToken.None);

    var userProfileManagementSeeder = seedScope.ServiceProvider.GetRequiredService<UserProfileManagementSeeder>();

    await userProfileManagementSeeder.SeedAsync(userIds.PatientUserId, userIds.NutritionistUserId, CancellationToken.None);
}

await using (var scope = app.Services.CreateAsyncScope())
{
    var nutritionPlanCommandService =
        scope.ServiceProvider.GetRequiredService<INutritionPlanCommandService>();

    var result = await nutritionPlanCommandService.Handle(
        new SeedNutritionPlansCommand(),
        CancellationToken.None);

    if (!result.IsSuccess)
        throw new InvalidOperationException(
            $"The Nutrition Plans could not be loaded.: {result.Message}");
}

await using (var scope = app.Services.CreateAsyncScope())
{
    var mealPlanCommandService =
        scope.ServiceProvider.GetRequiredService<IMealPlanCommandService>();

    var result = await mealPlanCommandService.Handle(
        new SeedMealPlansCommand(),
        CancellationToken.None);

    if (!result.IsSuccess)
        throw new InvalidOperationException(
            $"The Meal Plans could not be loaded.: {result.Message}");
}

await using (var scope = app.Services.CreateAsyncScope())
{
    var foodRecommendationCommandService =
        scope.ServiceProvider.GetRequiredService<IFoodRecommendationCommandService>();

    var result = await foodRecommendationCommandService.Handle(
        new SeedFoodRecommendationsCommand(),
        CancellationToken.None);

    if (!result.IsSuccess)
        throw new InvalidOperationException(
            $"The Food Recommendations could not be loaded.: {result.Message}");
}

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

//Localization Configuration
var supportedCultures = new[] { "en", "en-US", "es", "es-PE" };
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture(supportedCultures[0])
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);
localizationOptions.ApplyCurrentCultureToResponseHeaders = true;
app.UseRequestLocalization(localizationOptions);

app.UseHttpsRedirection();

//app.UseAuthorization();

app.UseRouting();

// Apply CORS Policy
app.UseCors("AllowAllPolicy");

app.UseRequestAuthorization();


// OpenAPI and Scalar are kept available in all environments to preserve the existing API explorer behavior.
app.MapOpenApi();
app.MapScalarApiReference();
app.MapControllers();

app.Run();
