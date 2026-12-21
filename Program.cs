using Lokallagsportalen.Data;
using Lokallagsportalen.Exceptions;
using Lokallagsportalen.Repositories;
using Lokallagsportalen.Repositories.Interfaces;
using Lokallagsportalen.Services;
using Lokallagsportalen.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default"),
        sql => sql.EnableRetryOnFailure()));

builder.Services.AddExceptionHandler<AppExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);
builder.Services.AddControllers().AddJsonOptions(o => o.JsonSerializerOptions.NumberHandling = JsonNumberHandling.Strict);

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<IEventRepository, EventRepository>();
builder.Services.AddScoped<IEventDetailsService, EventDetailsService>();
builder.Services.AddScoped<IEventService, EventService>();

// Setting up CORS
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy => policy
        .WithOrigins(allowedOrigins)
        .SetIsOriginAllowedToAllowWildcardSubdomains() // Allows "https://*.example.com", used for PR previews
        .AllowAnyHeader()           // Lets the authorization bearer <token> through
        .AllowAnyMethod()));
        // .AllowCredentials()));   // Only needed if the login token is sent as a cookie (Might add later)

var app = builder.Build();

// `dotnet run -- seed` / `dotnet run -- reset`: run once and exit instead of starting the API.
if (args is ["seed" or "reset"])
{
    // Reset drops the database, so never allow this outside local development.
    if (!app.Environment.IsDevelopment())
    {
        Console.Error.WriteLine($"'{args[0]}' is only allowed in the Development environment.");
        return 1;
    }

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (args[0] == "reset") Seed.Reset(db);
    else Seed.Run(db);
    return 0;
}

if (app.Configuration.GetValue<bool>("Database:MigrateAndSeed"))
{
    using var scope = app.Services.CreateScope();
    Seed.Run(scope.ServiceProvider.GetRequiredService<AppDbContext>());
}

// Configure the HTTP request pipeline.
// First, so it catches exceptions thrown anywhere after it.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("Swagger:Enabled"))
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
    });
}

app.UseHttpsRedirection();

app.UseCors();

app.UseAuthorization();

app.MapControllers();

app.Run();
return 0;