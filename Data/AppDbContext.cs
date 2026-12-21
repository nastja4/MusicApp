using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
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

        // SQLite stores DateTime as TEXT without a time zone, so values come back with Kind=Unspecified
        // (serialized without "Z"). These converters make every DateTime / DateTime? UTC, so the JSON gets "Z".
        // The column type stays TEXT, so no migration is needed.
        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
            configurationBuilder.Properties<DateTime?>().HaveConversion<NullableUtcDateTimeConverter>();
        }

        // Write: Utc stays as is, Local is converted, Unspecified is assumed to be UTC (never shifted).
        // Read: always mark as Utc.
        private static DateTime ToUtcForStorage(DateTime value) => value.Kind switch
        {
            DateTimeKind.Local => value.ToUniversalTime(),
            DateTimeKind.Unspecified => DateTime.SpecifyKind(value, DateTimeKind.Utc),
            _ => value
        };

        private class UtcDateTimeConverter : ValueConverter<DateTime, DateTime>
        {
            public UtcDateTimeConverter() : base(
                v => ToUtcForStorage(v),
                v => DateTime.SpecifyKind(v, DateTimeKind.Utc))
            {
            }
        }

        private class NullableUtcDateTimeConverter : ValueConverter<DateTime?, DateTime?>
        {
            public NullableUtcDateTimeConverter() : base(
                v => v.HasValue ? ToUtcForStorage(v.Value) : v,
                v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v)
            {
            }
        }
    }
}
