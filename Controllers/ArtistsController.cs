using Microsoft.AspNetCore.Mvc;
using MusicApp.DTOs.Request;
using MusicApp.DTOs.Response;
using MusicApp.Services.Interfaces;

// the controllers. These are the classes that will handle the requests and responses from the client.
namespace MusicApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]  // [controller] is automatically replaced with "artists".
    // The ArtistsController handles HTTP requests related to artists and maps service results to HTTP status codes.
    // Action names have no "Async" suffix: ASP.NET Core strips it from action names, which would break CreatedAtAction.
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
        [ProducesResponseType(typeof(List<ArtistResponse>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<ArtistResponse>>> GetAll()
        {
            return Ok(await _artistService.GetAllArtistsAsync());
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ArtistResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ArtistResponse>> GetById(int id)
        {
            var artist = await _artistService.GetArtistByIdAsync(id);
            return artist is null ? ArtistNotFound(id) : Ok(artist);
        }

        [HttpPost]
        [ProducesResponseType(typeof(ArtistResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        // Accepts: ArtistRequest from the request body.
        public async Task<ActionResult<ArtistResponse>> Create([FromBody] ArtistRequest artistRequest)
        {
            var created = await _artistService.CreateArtistAsync(artistRequest);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ArtistResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ArtistResponse>> Update(int id, [FromBody] ArtistRequest artistRequest)
        {
            var updated = await _artistService.UpdateArtistAsync(id, artistRequest);
            return updated is null ? ArtistNotFound(id) : Ok(updated);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _artistService.DeleteArtistAsync(id);
            return deleted ? NoContent() : ArtistNotFound(id);
        }

        private ObjectResult ArtistNotFound(int id) =>
            Problem(detail: $"Artist with ID {id} was not found.", statusCode: StatusCodes.Status404NotFound);
    }
}
