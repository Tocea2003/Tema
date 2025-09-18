using FluentMigrator.Runner;
using Tema.Repositories;
using Tema.Services;
using Tema.Infrastructure;
using Tema.Validators;
using Tema.Models;
using System.Text.Json.Serialization;
using FluentValidation;
using FluentValidation.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Bon Application API", Version = "v1", Description = "API pentru aplica?ia de eliberare bonuri de ordine" });
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("Connection string 'DefaultConnection' nu a fost gasit in configuratie.");
}

builder.Services
    .AddFluentMigratorCore()
    .ConfigureRunner(rb => rb
        .AddSqlServer()
        .WithGlobalConnectionString(connectionString)
        .ScanIn(typeof(Program).Assembly).For.Migrations())
    .AddLogging(lb => lb.AddFluentMigratorConsole());

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IGhiseuRepository, GhiseuRepository>();
builder.Services.AddScoped<IBonRepository, BonRepository>();
builder.Services.AddScoped<IApplicationService, ApplicationService>();
builder.Services.AddScoped<IGhiseuService, GhiseuService>();
builder.Services.AddScoped<IBonService, BonService>();

builder.Services.AddTransient<DatabaseInitializer>(provider => 
    new DatabaseInitializer(
        connectionString, 
        provider, 
        provider.GetRequiredService<ILogger<DatabaseInitializer>>()
    ));

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();

builder.Services.AddScoped<IValidator<Tema.DTOs.CreateBonRequest>, CreateBonRequestValidator>();
builder.Services.AddScoped<IValidator<Tema.DTOs.CreateGhiseuRequest>, CreateGhiseuRequestValidator>();
builder.Services.AddScoped<IValidator<Tema.DTOs.UpdateGhiseuRequest>, UpdateGhiseuRequestValidator>();
builder.Services.AddScoped<IValidator<Tema.DTOs.ElibereazaBonRequest>, ElibereazaBonRequestValidator>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

try 
{
    using var scope = app.Services.CreateScope();
    var dbInitializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
    await dbInitializer.InitializeAsync();
}
catch (Exception ex)
{
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    logger.LogError(ex, "Eroare critica la initializarea bazei de date");
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Bon Application API v1");
        c.RoutePrefix = string.Empty;
    });
    app.UseCors("AllowAll");
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.MapGet("/api", () => new { 
    Message = "Bine ati venit la aplicatia de eliberare bonuri!", 
    StartUrl = "/api/application/start",
    SwaggerUrl = "/swagger",
    Endpoints = new[] {
        "GET /api/application/start",
        "GET /api/application/ghisee/{tipPersoana}",
        "POST /api/application/eliberare-bon",
        "POST /api/application/finalize/{bonId}",
        "GET /api/ghiseu",
        "GET /api/ghiseu/active",
        "POST /api/ghiseu",
        "GET /api/bon",
        "POST /api/bon"
    }
});

app.Run();
