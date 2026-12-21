// ##### Connect the app to the database

// This code is the entry point of your ASP.NET Core Web API application.
// It sets up the database connection, configures Swagger, and defines the HTTP request pipeline.

using Microsoft.EntityFrameworkCore;
using MusicApp.Infrastructure;
using MusicApp.Repositories;
using MusicApp.Repositories.Interfaces;
// Required to use Entity Framework Core (EF Core) for database access.
using MusicApp.Data;  // Imports the namespace that contains your AppDbContext class.
using MusicApp.Services;
using MusicApp.Services.Interfaces;


// Creates a Web Application Builder
var builder = WebApplication.CreateBuilder(args);

// This part is responsible for configuring services in the ASP.NET Core Dependency Injection (DI) container.

// connect to database
// Configure Database Connection (SQLite)
// Specifies that AppDbContext should use SQLite; the connection string comes from appsettings.json.

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found in appsettings.json");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddScoped<IArtistRepository, ArtistRepository>();
builder.Services.AddScoped<IArtistService, ArtistService>();

// Registers API controllers so they can handle HTTP requests.
//builder.Services.AddControllers();
builder.Services.AddControllers().AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.WriteIndented = true;
    });
// Lowercase URLs so generated links (e.g. the Location header) look like /api/artists/1.
builder.Services.AddRouting(options => options.LowercaseUrls = true);
// Errors are returned as RFC 9457 ProblemDetails; unexpected exceptions go through GlobalExceptionHandler (500, no stack trace).
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
// Enables support for minimal APIs (optional for your project).
builder.Services.AddEndpointsApiExplorer();
// Registers Swagger, which automatically generates API documentation.
builder.Services.AddSwaggerGen();

// finalizes the configuration and creates the app instance.
var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();  // must be first so it catches exceptions from everything after it.
app.UseStatusCodePages();   // gives bare 404/405 responses a ProblemDetails body.

if (app.Environment.IsDevelopment())  // checks if the app is running in Development mode
{
    app.UseSwagger();  // if yes, enables Swagger
    app.UseSwaggerUI();  // Creates a UI at http://localhost:5000/swagger to test API endpoints.

    // Creates the SQLite database and applies pending migrations, so the app runs right after cloning.
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
}

app.UseHttpsRedirection();  // Redirects all HTTP requests to HTTPS for security.

app.UseAuthorization();  // Enables authorization middleware (but authentication needs to be configured separately).

app.MapControllers();  // This activates your API controllers, so requests like: GET /api/artists

app.Run();  // starts the ASP.NET Core web server and listens for incoming HTTP requests.