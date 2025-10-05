using CineSpot.DataAccess.Contexts;
using CineSpot.Models;
using CineSpot.Models.Entities;

namespace CineSpot.DataAccess
{
    public static class SeedData
    {
        public static void Initialize(BaseDbContext db)
        {
            if (db.Movies.Any()) return;

            var categories = new[]
            {
                new Category { Name = "Action" },
                new Category { Name = "Drama" },
                new Category { Name = "Comedy" }
            };
            db.Categories.AddRange(categories);
            db.SaveChanges();

            db.Movies.AddRange(new[]
            {
                new Movie { Title="Inception", Description="Mind-bending thriller", ReleaseDate= new DateTime(2010,7,16), CategoryId=categories[0].Id, ImageUrl="/images/inception.jpg" },
                new Movie { Title="The Godfather", Description="Crime classic", ReleaseDate= new DateTime(1972,3,24), CategoryId=categories[1].Id, ImageUrl="/images/godfather.jpg" },
                new Movie { Title="Superbad", Description="Teen comedy", ReleaseDate= new DateTime(2007,8,17), CategoryId=categories[2].Id, ImageUrl="/images/superbad.jpg" }
            });

            db.SaveChanges();
        }
    }
}
