// the services. These are the classes that will handle the business logic.
// This will be an interface that will be implemented by the service implementation class


using MusicApp.DTOs;
using MusicApp.DTOs.Request;
using MusicApp.Models;

namespace MusicApp.Services.Interfaces
{
    // Defines method signatures but does not provide implementations.
    public interface IArtistService
    {
        Task<Response<List<Artist>>> GetAllArtistsAsync();
        Task<Response<Artist>> GetArtistByIdAsync(int id);
        Task<Response<Artist>> CreateArtistAsync(ArtistRequest artistRequest);
        Task<Response<Artist>> UpdateArtistAsync(int id, ArtistRequest artistRequest);
        Task<Response<bool>> DeleteArtistAsync(int id);
    }
}