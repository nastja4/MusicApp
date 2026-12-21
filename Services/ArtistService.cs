using MusicApp.DTOs.Request;
using MusicApp.DTOs.Response;
using MusicApp.Models;
using MusicApp.Repositories.Interfaces;
using MusicApp.Services.Interfaces;

namespace MusicApp.Services
{
    public class ArtistService : IArtistService
    {
        // Injecting the Repository
        // Uses Dependency Injection (DI) to inject IArtistRepository so that ArtistService can access database operations.
        private readonly IArtistRepository _artistRepository;

        public ArtistService(IArtistRepository artistRepository)
        {
            _artistRepository = artistRepository;
        }

        // The service maps entities to ArtistResponse DTOs.
        // "Not found" is expressed as null (or false for delete); the controller turns that into a 404.
        public async Task<List<ArtistResponse>> GetAllArtistsAsync()
        {
            var artists = await _artistRepository.GetAllArtistsAsync();
            return artists.Select(ToResponse).ToList();
        }

        public async Task<ArtistResponse?> GetArtistByIdAsync(int id)
        {
            var artist = await _artistRepository.GetArtistByIdAsync(id);
            return artist is null ? null : ToResponse(artist);
        }

        // Receives ArtistRequest DTO instead of the full Artist model.
        public async Task<ArtistResponse> CreateArtistAsync(ArtistRequest artistRequest)
        {
            var artist = new Artist
            {
                Name = artistRequest.Name,
                Genre = artistRequest.Genre,
                Country = artistRequest.Country
            };
            var createdArtist = await _artistRepository.CreateArtistAsync(artist);
            return ToResponse(createdArtist);
        }

        public async Task<ArtistResponse?> UpdateArtistAsync(int id, ArtistRequest artistRequest)
        {
            var artist = await _artistRepository.GetArtistByIdAsync(id);
            if (artist is null)
            {
                return null;
            }
            artist.Name = artistRequest.Name;
            artist.Genre = artistRequest.Genre;
            artist.Country = artistRequest.Country;
            var updatedArtist = await _artistRepository.UpdateArtistAsync(artist);
            return ToResponse(updatedArtist);
        }

        public Task<bool> DeleteArtistAsync(int id)
        {
            return _artistRepository.DeleteArtistAsync(id);
        }

        private static ArtistResponse ToResponse(Artist artist) =>
            new(artist.Id, artist.Name, artist.Genre, artist.Country, artist.CreatedAt);
    }
}
