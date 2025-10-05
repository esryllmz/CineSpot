using CineSpot.Models.Entities;
using CineSpot.Services;
using Microsoft.AspNetCore.Mvc;

namespace CineSpot.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewController : ControllerBase
    {
        private readonly ReviewService _reviewService;

        public ReviewController(ReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpGet("movie/{movieId}")]
        public async Task<IActionResult> GetForMovie(int movieId)
        {
            var reviews = await _reviewService.GetReviewsForMovieAsync(movieId);
            return Ok(reviews);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Review review)
        {
            await _reviewService.AddReviewAsync(review);
            return Ok(review);
        }
    }
}
