using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SpaceWeather.Api.Entites;

namespace SpaceWeather.Api.Context
{
    public class SpaceWeatherDbContext : IdentityDbContext<AppUser>
    {
        public SpaceWeatherDbContext(DbContextOptions<SpaceWeatherDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }

    }
}
