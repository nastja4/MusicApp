// ArtistRepository class implements the IArtistRepository interface and is responsible 
// for handling CRUD (Create, Read, Update, Delete) operations for the Artist entity 
// using Entity Framework Core (EF Core).

using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MusicApp.Data;
using MusicApp.Models;
using MusicApp.Repositories.Interfaces;

namespace MusicApp.Repositories
{
    // this class implements CRUD methods; follows the defined interface.
    public class ArtistRepository : IArtistRepository
    {
        // This allows ArtistRepository to interact with the database via _context.Artists.
        private readonly AppDbContext _context;

        public ArtistRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Artist>> GetAllArtistsAsync()
        {
            return await _context.Artists.ToListAsync();
        }

        public async Task<Artist> GetArtistByIdAsync(int id)
        {
            // return await _context.Artists.FindAsync(id);
            var artist = await _context.Artists.FindAsync(id) ?? throw new KeyNotFoundException($"Artist with ID {id} not found.");
            return artist;
        }

        public async Task<Artist> CreateArtistAsync(Artist artist)
        {
            _context.Artists.Add(artist);
            await _context.SaveChangesAsync();
            return artist;
        }

        public async Task<Artist> UpdateArtistAsync(Artist artist)
        {
            _context.Artists.Update(artist);
            await _context.SaveChangesAsync();
            return artist;
        }

        public async Task<bool> DeleteArtistAsync(int id)
        {
            var artist = await GetArtistByIdAsync(id);
            if (artist == null) return false;
            _context.Artists.Remove(artist);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

