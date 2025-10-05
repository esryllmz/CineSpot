using CineSpot.DataAccess.Contexts;
using CineSpot.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CineSpot.Services
{
    public class MovieService
    {
        private readonly BaseDbContext _db;
        public MovieService(BaseDbContext db)
        {
            _db = db;
        }

        public async Task<List<Movie>> GetAllMoviesAsync()
        {
            return await _db.Movies.Include(m => m.Category)
                                   .Include(m => m.Reviews)
                                   .ToListAsync();
        }

        public async Task<Movie> GetMovieByIdAsync(int id)
        {
            return await _db.Movies.Include(m => m.Category)
                                   .Include(m => m.Reviews)
                                   .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task AddMovieAsync(Movie movie)
        {
            _db.Movies.Add(movie);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateMovieAsync(Movie movie)
        {
            _db.Movies.Update(movie);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteMovieAsync(int id)
        {
            var movie = await _db.Movies.FindAsync(id);
            if (movie != null)
            {
                _db.Movies.Remove(movie);
                await _db.SaveChangesAsync();
            }
        }
    }
}
