using System.ComponentModel.DataAnnotations;  // namespace which provides attributes used for data validation and annotations

namespace MusicApp.Models
{
    // The Artist class represents an entity in your application (e.g., an artist in a music app).
    // It will likely map to a table in a database when using an Object-Relational Mapper (ORM) like Entity Framework Core.
    public class Artist  
    {
        // Properties

        // It represents the unique identifier for an artist, typically used as the primary key in a database.
        // public ensures it can be accessed from other parts of the application.
        public int Id { get; set; }

        [Required (ErrorMessage = "Name is required")]  // Attributes like [Required] and others such as [Range], [StringLength], etc., are part of this namespace.
        public string Name { get; set; } = string.Empty;  // = string.Empty - empty string by default. This avoids null values.

        public string Genre { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}