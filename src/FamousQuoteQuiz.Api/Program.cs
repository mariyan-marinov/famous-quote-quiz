using FamousQuoteQuiz.Api.Middleware;
using FamousQuoteQuiz.Application.Interfaces;
using FamousQuoteQuiz.Application.Services;
using FamousQuoteQuiz.Domain.Interfaces;
using FamousQuoteQuiz.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using FamousQuoteQuiz.Infrastructure.Repositories;
using FamousQuoteQuiz.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// ──── Serilog ────
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// ──── Database ────
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=famousquotequiz.db"));

// ──── Repositories ────
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IQuoteRepository, QuoteRepository>();
builder.Services.AddScoped<IUserGameAnswerRepository, UserGameAnswerRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// ──── Application Services ────
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IQuoteService, QuoteService>();
builder.Services.AddScoped<IGameService, GameService>();
builder.Services.AddScoped<IIdempotencyService, IdempotencyService>();

// ──── Controllers ────
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(e => e.Value?.Errors.Count > 0)
                .SelectMany(e => e.Value!.Errors.Select(err => new
                {
                    field = e.Key,
                    message = err.ErrorMessage
                }))
                .ToList();

            var detail = string.Join("; " + Environment.NewLine, errors.Select(e =>
                string.IsNullOrEmpty(e.field) ? e.message : $"{e.field}: {e.message}"));

            var problemDetails = new ValidationProblemDetails(context.ModelState)
            {
                Status = 400,
                Title = "Validation Error",
                Detail = detail,
                Type = "https://tools.ietf.org/html/rfc7807"
            };

            return new BadRequestObjectResult(problemDetails);
        };
    });

// ──── Swagger ────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Famous Quote Quiz API",
        Version = "v1",
        Description = "A quiz game where users guess the author of famous quotes."
    });

    options.EnableAnnotations();

    // Include XML comments
    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFilename);
    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath);

    // Include Application layer XML comments
    var appXmlFilename = "FamousQuoteQuiz.Application.xml";
    var appXmlPath = Path.Combine(AppContext.BaseDirectory, appXmlFilename);
    if (File.Exists(appXmlPath))
        options.IncludeXmlComments(appXmlPath);
});

// ──── CORS (for React frontend) ────
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Future extension: Add JWT authentication
// builder.Services.AddAuthentication(...);

// Future extension: Add rate limiting
// builder.Services.AddRateLimiter(...);

// Future extension: Add response caching
// builder.Services.AddResponseCaching();

var app = builder.Build();

// ──── Middleware Pipeline ────
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Famous Quote Quiz API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseCors("AllowFrontend");

// Future extension: Add authentication/authorization middleware
// app.UseAuthentication();
// app.UseAuthorization();

app.MapControllers();

// ──── Database Migration & Seeding ────
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    await context.Database.MigrateAsync();
    await DatabaseSeeder.SeedAsync(context, logger);
}

Log.Information("Famous Quote Quiz API starting on {Environment}", app.Environment.EnvironmentName);

app.Run();

// Make Program class accessible for integration tests
public partial class Program { }
