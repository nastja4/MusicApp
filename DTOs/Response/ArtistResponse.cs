namespace MusicApp.DTOs.Response
{
    // What the API returns for an artist. Decouples the public contract from the EF entity.
    public record ArtistResponse(int Id, string Name, string Genre, string Country, DateTime CreatedAt);
}
