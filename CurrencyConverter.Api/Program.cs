using CurrencyConverter.Core.Formatters;
using CurrencyConverter.Core.Interfaces;
using CurrencyConverter.Core.Interfaces.Helpers;
using CurrencyConverter.Core.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// ============================================================================
// 1. SERVICES REGISTRATION (Dependency Injection Container)
// ============================================================================

// Register Controller support for Web API endpoints
builder.Services.AddControllers();

// Register Core Domain Services (Singleton Lifetimes - Stateless Domain Logic)
builder.Services.AddSingleton<IInputValidator, CurrencyInputValidator>();
builder.Services.AddSingleton<INumberToWordsConverter, NumberToWordsConverter>();
builder.Services.AddSingleton<ICurrencyFormatter, UsdCurrencyFormatter>();
builder.Services.AddSingleton<ICurrencyFormatterFactory, CurrencyFormatterFactory>();
builder.Services.AddSingleton<ICurrencyConversionService, CurrencyConversionService>();

// Configure Cross-Origin Resource Sharing (CORS) for frontend client calls
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// ============================================================================
// 2. HTTP REQUEST PIPELINE MIDDLEWARE CONFIGURATION
// ============================================================================

// Enable CORS middleware
app.UseCors();

// Serves default documents (e.g., index.html) when accessing the root URL
app.UseDefaultFiles();

// Enables static file serving from the wwwroot directory (CSS, JS, HTML)
app.UseStaticFiles();

// Maps controller route attributes (e.g., [Route("api/convert")])
app.MapControllers();

// Start the Web Application
app.Run();