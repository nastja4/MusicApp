using System.Collections.Generic;  // Allows using List<T> for storing multiple Artist objects.
using MusicApp.Models;

// This keeps repository-related interfaces separate from the rest of the code.
namespace MusicApp.Repositories.Interfaces
{
    // Interfaces only declare methods, they don’t provide implementations.
    public interface IArtistRepository
    {
        // Each method represents a CRUD (Create, Read, Update, Delete) operation on the Artist entity.
        Task<List<Artist>> GetAllArtistsAsync();
        // Returns null when no artist has this id; the service decides what that means.
        Task<Artist?> GetArtistByIdAsync(int id);
        Task<Artist> CreateArtistAsync(Artist artist);
        Task<Artist> UpdateArtistAsync(Artist artist);
        // Returns false when no artist has this id.
        Task<bool> DeleteArtistAsync(int id);
    }
}
