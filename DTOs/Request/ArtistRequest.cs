using System.ComponentModel.DataAnnotations;

namespace MusicApp.DTOs.Request
{
    public class ArtistRequest
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name must be at most 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Genre is required")]
        [StringLength(50, ErrorMessage = "Genre must be at most 50 characters")]
        public string Genre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Country is required")]
        [StringLength(100, ErrorMessage = "Country must be at most 100 characters")]
        public string Country { get; set; } = string.Empty;
    }
}
