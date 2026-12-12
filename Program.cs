using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using TeledocClients.Api.Application;
using TeledocClients.Api.Infrastructure;
using TeledocClients.Api.Web.Errors;

var builder = WebApplication.CreateBuilder(args);

// --- База данных: SQL Server (Docker или LocalDB, строка подключения в appsettings) ---
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// UnitOfWork реализует сам DbContext, поэтому регистрируем его же
builder.Services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());

// --- DI: репозитории и сервисы ---
builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IFounderService, FounderService>();

// --- Обработка ошибок (ProblemDetails) и контроллеры ---
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// --- OpenAPI: документ строит .NET, интерфейс отображает Swagger UI ---
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();
app.MapOpenApi();                                   // /openapi/v1.json
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/v1.json", "Teledoc Clients API v1");
    options.RoutePrefix = "swagger";                // интерфейс: /swagger
});

app.MapControllers();

// --- Code First: применяем миграции при старте ---
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
}

app.Run();
