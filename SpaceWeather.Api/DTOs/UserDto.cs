namespace SpaceWeather.Api.DTOs
{
    public record UserDto(string FirstName, string LastName, string Email, string? Token);
}
