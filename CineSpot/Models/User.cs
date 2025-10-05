using Microsoft.AspNetCore.Identity;

namespace CineSpot.Models.Entities
{
    public class User : IdentityUser
    {
       
        public string FullName { get; set; }
    }
}
