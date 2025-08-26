using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SpaceWeather.Api.DTOs;
using SpaceWeather.Api.Entites;
using SpaceWeather.Api.Services.Auth;

namespace SpaceWeather.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IAuthService _authService;

        public AccountController(UserManager<AppUser> userManager, IAuthService authService)
        {
            _userManager = userManager;
            _authService = authService;
        }


        [HttpPost("login")]
        public async Task<Results<Ok<UserDto>, UnauthorizedHttpResult>> Login(LoginCredentials loginCredentials)
        {

            var user = await _userManager.FindByEmailAsync(loginCredentials.Email);
            if (user is null)
            {
                return TypedResults.Unauthorized();
            }

            var result = await _userManager.CheckPasswordAsync(user, loginCredentials.Password);
            if (!result)
            {
                return TypedResults.Unauthorized();
            }

            var claims = await _userManager.GetClaimsAsync(user);

            var token = _authService.CreateToken(claims.ToList());

            return TypedResults.Ok(new UserDto(user.FirstName, user.LastName, user.Email, token));

        }


        [HttpPost("register")]
        public async Task<Results<Ok<UserDto>, BadRequest>> Register(RegisterDto registerDto)
        {

            var user = new AppUser()
            {
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                Email = registerDto.Email,
                PhoneNumber = registerDto.Phone,
                UserName = registerDto.Email.Split("@")[0],
                Affiliation = registerDto.Affiliation,
                Country = registerDto.Country,
                Level = registerDto.Level,
            };


            var result = await _userManager.CreateAsync(user, registerDto.Password);
            if (result.Succeeded is false)
            {
                return TypedResults.BadRequest(); ;
            }

            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier , user.Id),
                new Claim(ClaimTypes.GivenName , user.UserName),
                new Claim(ClaimTypes.Email , user.Email),
                new Claim(ClaimTypes.Role , "user"),
            };

            await _userManager.AddClaimsAsync(user, claims);

            var token = _authService.CreateToken(claims);

            return TypedResults.Ok(new UserDto(user.FirstName, user.LastName, user.Email, token));


        }
    }
}
