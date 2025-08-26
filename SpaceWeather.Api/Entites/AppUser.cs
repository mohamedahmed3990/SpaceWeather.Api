using Microsoft.AspNetCore.Identity;

namespace SpaceWeather.Api.Entites
{
    public class AppUser : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string Affiliation { get; set; } 

        public string Level { get; set; }

        public string Country { get; set; }

        public List<RefreshToken> RefreshTokens { get; set; }
    }

}
