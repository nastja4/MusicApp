using Microsoft.AspNetCore.Mvc;
using MusicApp.DTOs;
using MusicApp.DTOs.Request;
using MusicApp.Services.Interfaces;

// the controllers. These are the classes that will handle the requests and responses from the client.
namespace MusicApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]  // [controller] is automatically replaced with "artist".
    // The ArtistController is a RESTful API controller responsible for handling HTTP requests related to artists.
    // It communicates with the ArtistService to process requests and return responses.
    public class ArtistsController : ControllerBase  // ControllerBase → Base class for API controllers (without views).
    {
        // Injecting the Service (IArtistService) so that the controller can call business logic methods.
        private readonly IArtistService _artistService;

        public ArtistsController(IArtistService artistService)
        {
            _artistService = artistService;
        }

        // API Endpoints (Routes & Methods)
        [HttpGet]
        public async Task<IActionResult> GetAllArtistsAsync()
        {
            return Ok(await _artistService.GetAllArtistsAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetArtistByIdAsync(int id)
        {
            return Ok(await _artistService.GetArtistByIdAsync(id));
        }

        [HttpPost]
        // Accepts: ArtistRequest from the request body.
        public async Task<IActionResult> CreateArtistAsync([FromBody] ArtistRequest artistRequest)
        {
            return Ok(await _artistService.CreateArtistAsync(artistRequest));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateArtistAsync(int id, [FromBody] ArtistRequest artistRequest)
        {
            return Ok(await _artistService.UpdateArtistAsync(id, artistRequest));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteArtistAsync(int id)
        {
            return Ok(await _artistService.DeleteArtistAsync(id));
        }
    }
}