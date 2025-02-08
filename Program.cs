// ##### Connect the app to the database

// This code is the entry point of your ASP.NET Core Web API application.
// It sets up the database connection, configures Swagger, and defines the HTTP request pipeline.

using Microsoft.EntityFrameworkCore;
using MusicApp.Repositories;
using MusicApp.Repositories.Interfaces;
// Required to use Entity Framework Core (EF Core) for database access.
using MusicApp.Data;  // Imports the namespace that contains your AppDbContext class.
using MusicApp.Services;
using MusicApp.Services.Interfaces;
using DotNetEnv;


// Creates a Web Application Builder
var builder = WebApplication.CreateBuilder(args);

// This part is responsible for configuring services in the ASP.NET Core Dependency Injection (DI) container.

// connect to database
// Configure Database Connection (SQL Server)
// Specifies that AppDbContext should use SQL Server.

// Load .env variables
Env.Load();

var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
    ?? throw new Exception("Database connection string not found. Set it in the .env file");

builder.Services.AddDbContext<AppDbContext>(options =>
    // options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))); //  from appsettings.json
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IArtistRepository, ArtistRepository>();
builder.Services.AddScoped<IArtistService, ArtistService>();

// Registers API controllers so they can handle HTTP requests.
//builder.Services.AddControllers();
builder.Services.AddControllers().AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.WriteIndented = true;
    });
// Enables support for minimal APIs (optional for your project).
builder.Services.AddEndpointsApiExplorer();
// Registers Swagger, which automatically generates API documentation.
builder.Services.AddSwaggerGen();

// finalizes the configuration and creates the app instance.
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())  // checks if the app is running in Development mode
{
    app.UseSwagger();  // if yes, enables Swagger
    app.UseSwaggerUI();  // Creates a UI at http://localhost:5000/swagger to test API endpoints.
}

app.UseHttpsRedirection();  // Redirects all HTTP requests to HTTPS for security.

app.UseAuthorization();  // Enables authorization middleware (but authentication needs to be configured separately).

app.MapControllers();  // This activates your API controllers, so requests like: GET /api/artists

app.Run();  // starts the ASP.NET Core web server and listens for incoming HTTP requests.