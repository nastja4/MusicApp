using Microsoft.EntityFrameworkCore;
using MusicApp.Models;

namespace MusicApp.Data
{
    // This class is the Entity Framework Core (EF Core) database context, which is responsible for interacting 
    // with the database. 
    // AppDbContext is a custom class that extends DbContext, which is the base class for EF Core database 
    // operations. It acts as a bridge between your C# application and the database.
    public class AppDbContext : DbContext
    {
        // Constructor 
        // DbContextOptions<AppDbContext> options: Provides configuration options (e.g., which database to 
        // connect to).
        // : base(options) Passes these options to the base class (DbContext) so that EF Core can set up the 
        // database connection.
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        // Create a DbSet for each model class
        // DbSet<Artist> represents a table in the database. Artists is the database table that will store 
        // Artist objects.
        // null! - to prevent warnings in nullable-enabled projects.
        // EF Core will automatically initialize it, so you don't need to assign a value manually.
        public DbSet<Artist> Artists { get; set; } = null!;
    }
}
