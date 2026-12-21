// the services. These are the classes that will handle the business logic.
// This will be an interface that will be implemented by the service implementation class


using MusicApp.DTOs.Request;
using MusicApp.DTOs.Response;

namespace MusicApp.Services.Interfaces
{
    // Defines method signatures but does not provide implementations.
    // A null (or false for delete) result means "artist not found".
    public interface IArtistService
    {
        Task<List<ArtistResponse>> GetAllArtistsAsync();
        Task<ArtistResponse?> GetArtistByIdAsync(int id);
        Task<ArtistResponse> CreateArtistAsync(ArtistRequest artistRequest);
        Task<ArtistResponse?> UpdateArtistAsync(int id, ArtistRequest artistRequest);
        Task<bool> DeleteArtistAsync(int id);
    }
}
