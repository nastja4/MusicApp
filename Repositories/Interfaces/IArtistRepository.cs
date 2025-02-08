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
        Task<Artist> GetArtistByIdAsync(int id);
        Task<Artist> CreateArtistAsync(Artist artist);
        Task<Artist> UpdateArtistAsync(Artist artist);
        Task<bool> DeleteArtistAsync(int id);
    }    
}