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

// Add services to the container.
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

// Configurare connection string
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("Connection string 'DefaultConnection' nu a fost gasit in configuratie.");
}

// Configurare FluentMigrator
builder.Services
    .AddFluentMigratorCore()
    .ConfigureRunner(rb => rb
        .AddSqlServer()
        .WithGlobalConnectionString(connectionString)
        .ScanIn(typeof(Program).Assembly).For.Migrations())
    .AddLogging(lb => lb.AddFluentMigratorConsole());

// Inregistrare Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Inregistrare repository-uri
builder.Services.AddScoped<IGhiseuRepository, GhiseuRepository>();
builder.Services.AddScoped<IBonRepository, BonRepository>();

// Inregistrare servicii business
builder.Services.AddScoped<IApplicationService, ApplicationService>();
builder.Services.AddScoped<IGhiseuService, GhiseuService>();
builder.Services.AddScoped<IBonService, BonService>();

// Inregistrare DatabaseInitializer
builder.Services.AddTransient<DatabaseInitializer>(provider => 
    new DatabaseInitializer(
        connectionString, 
        provider, 
        provider.GetRequiredService<ILogger<DatabaseInitializer>>()
    ));

// Configurare FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();

// Inregistrare validatori
builder.Services.AddScoped<IValidator<Tema.DTOs.CreateBonRequest>, CreateBonRequestValidator>();
builder.Services.AddScoped<IValidator<Tema.DTOs.CreateGhiseuRequest>, CreateGhiseuRequestValidator>();
builder.Services.AddScoped<IValidator<Tema.DTOs.UpdateGhiseuRequest>, UpdateGhiseuRequestValidator>();
builder.Services.AddScoped<IValidator<Tema.DTOs.ElibereazaBonRequest>, ElibereazaBonRequestValidator>();

// CORS pentru dezvoltare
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

// Initializare baza de date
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

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Bon Application API v1");
        c.RoutePrefix = string.Empty; // Swagger UI la root
    });
    app.UseCors("AllowAll");
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Endpoint pentru ruta root cu informatii despre aplicatie
app.MapGet("/api", () => new { 
    Message = "Bine ati venit la aplicatia de eliberare bonuri!", 
    StartUrl = "/api/application/start",
    SwaggerUrl = "/swagger",
    Endpoints = new[] {
        "GET /api/application/start - Incepe procesul",
        "GET /api/application/ghisee/{tipPersoana} - Lista ghiseelor (1=Fizica, 2=Juridica)",
        "POST /api/application/eliberare-bon - Elibereaza bon",
        "POST /api/application/finalize/{bonId} - Finalizeaza si imprima chitanta",
        "GET /api/ghiseu - Toate ghiseele",
        "GET /api/ghiseu/active - Ghiseele active",
        "POST /api/ghiseu - Adauga ghiseu nou",
        "GET /api/bon - Toate bonurile",
        "POST /api/bon - Adauga bon nou"
    }
});

app.Run();
