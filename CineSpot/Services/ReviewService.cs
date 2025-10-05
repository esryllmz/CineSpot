using CineSpot.DataAccess.Contexts;
using CineSpot.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CineSpot.Services
{
    public class ReviewService
    {
        private readonly BaseDbContext _db;

        public ReviewService(BaseDbContext db)
        {
            _db = db;
        }

        public async Task<List<Review>> GetReviewsForMovieAsync(int movieId)
        {
            return await _db.Reviews
                .Include(r => r.User)
                .Where(r => r.MovieId == movieId)
                .ToListAsync();
        }

        public async Task AddReviewAsync(Review review)
        {
            _db.Reviews.Add(review);
            await _db.SaveChangesAsync();

            // Ortalamayı güncelle
            var movie = await _db.Movies.Include(m => m.Reviews).FirstOrDefaultAsync(m => m.Id == review.MovieId);
            if (movie != null)
            {
                movie.AverageRating = movie.Reviews.Average(r => r.Rating);
                _db.Movies.Update(movie);
                await _db.SaveChangesAsync();
            }
        }
    }
}
