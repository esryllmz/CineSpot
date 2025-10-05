using System.ComponentModel.DataAnnotations.Schema;

namespace CineSpot.Models.Entities
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public DateTime ReleaseDate { get; set; }

        // Foreign Key
        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public Category Category { get; set; }

        // Rating hesaplanacak
        public double AverageRating { get; set; }

        public ICollection<Review> Reviews { get; set; }
    }
}
