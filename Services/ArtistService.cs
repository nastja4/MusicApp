using System.Runtime.CompilerServices;
using MusicApp.DTOs;
using MusicApp.DTOs.Request;
using MusicApp.Models;
using MusicApp.Repositories;
using MusicApp.Repositories.Interfaces;
using MusicApp.Services.Interfaces;
using MusicApp.Services;

namespace MusicApp.Services
{
    public class ArtistService : IArtistService
    {
        // Injecting the Repository
        // Uses Dependency Injection (DI) to inject IArtistRepository so that ArtistService can access database operations.
        
        // This declares a private field _artistRepository of type IArtistRepository.
        // readonly keyword - ensures that _artistRepository cannot be reassigned after initialization.
        private readonly IArtistRepository _artistRepository;

        public ArtistService(IArtistRepository artistRepository)
        {
            _artistRepository = artistRepository;
        }

        // Each method follows a standard pattern:
        // Calls the repository to perform a database operation.
        // Wraps the result in a Response<T> object.
        // Adds success or error messages.
        // Returns the response.
        public async Task<Response<List<Artist>>> GetAllArtistsAsync()
        {
            var response = new Response<List<Artist>>();
            var artists = await _artistRepository.GetAllArtistsAsync();
            response.Data = artists;
            response.Success = true;
            response.Message = "Artists retrieved successfully";
            return response;
        }

        public async Task<Response<Artist>> GetArtistByIdAsync(int id)
        {
            var response = new Response<Artist>();
            var artist = await _artistRepository.GetArtistByIdAsync(id);
            if (artist == null)
            {
                response.Success = false;
                response.Message = "Artist not found";
                return response;
            }
            response.Data = artist;
            response.Success = true;
            response.Message = "Artist retrieved successfully";
            return response;
        }

        // Receives ArtistRequest DTO instead of the full Artist model.
        // Creates a new Artist object from ArtistRequest and sends it to _artistRepository.CreateArtistAsync()
        public async Task<Response<Artist>> CreateArtistAsync(ArtistRequest artistRequest)
        {
            var response = new Response<Artist>();
            var artist = new Artist
            {
                Name = artistRequest.Name,
                Genre = artistRequest.Genre,
                Country = artistRequest.Country
            };
            var createdArtist = await _artistRepository.CreateArtistAsync(artist);
            response.Data = createdArtist;
            response.Success = true;
            response.Message = "Artist created successfully";
            return response;
        }

        public async Task<Response<Artist>> UpdateArtistAsync(int id, ArtistRequest artistRequest)
        {
            var response = new Response<Artist>();
            var artist = await _artistRepository.GetArtistByIdAsync(id);
            if (artist == null)
            {
                response.Success = false;
                response.Message = "Artist not found";
                return response;
            }
            artist.Name = artistRequest.Name;
            artist.Genre = artistRequest.Genre;
            artist.Country = artistRequest.Country;
            // Calls _artistRepository.UpdateArtistAsync(artist) to save changes.
            var updatedArtist = await _artistRepository.UpdateArtistAsync(artist);
            response.Data = updatedArtist;
            response.Success = true;
            response.Message = "Artist updated successfully";
            return response;
        }

        public async Task<Response<bool>> DeleteArtistAsync(int id)
        {
            var response = new Response<bool>();

            // var artist = await _artistRepository.GetArtistByIdAsync(id);
            // if (artist == null)
            // {
            //     response.Success = false;
            //     response.Message = "Artist not found";
            //     return response;
            // } 

            var deleted = await _artistRepository.DeleteArtistAsync(id);
            response.Data = deleted;
            response.Success = true;
            response.Message = "Artist deleted successfully";
            return response;
        }       
    }
}