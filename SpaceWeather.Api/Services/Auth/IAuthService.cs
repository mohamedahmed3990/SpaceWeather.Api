using System.Security.Claims;

namespace SpaceWeather.Api.Services.Auth
{
    public interface IAuthService
    {
        string CreateToken(List<Claim> claims);

    }
}
